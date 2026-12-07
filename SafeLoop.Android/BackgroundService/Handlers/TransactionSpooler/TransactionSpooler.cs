using SafeLoop.Droid.Background;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SafeLoop.Common;
using Android.App;
using SafeLoop.Droid;
using Result = SafeLoop.Common.Result;

namespace SafeLoop.BCL
{
    public class TransactionSpooler : BackgroundHandler
    {
        public const string TAG = "TransactionSpooler";

        private ExecutionEvent current;

        public TransactionSpooler(BackgroundService pService) : base(pService)
        {
            current = null;
        }

        public bool isBusy()
        {
            return (current != null);
        }

    
        async public Task<bool> execute(ExecutionEvent pEvt)
        {
            try
            {
                Log.d(TAG, "Trying to start new transaction, if any present");

                if (pEvt.id == null)
                {
                    Log.e(TAG, "Received event with no id");

                    return false;
                }

                pEvt.transaction.channel =  (Coordinator.get().inMasterMode() ? Transaction.CHANNEL.INTENT : Transaction.CHANNEL.SMS);

                if (isBusy())
                    return finalize(new Result(false, "Busy"));

                var id = SL.storage.getString(Storage.LAST_EVENT_ID_SPOOLED, null);

                if (id != null && id.Equals(pEvt.id))
                {
                    Log.e(TAG, "Major safety concern, event (" + id + ") got respooled");
                    return false;
                }

                SL.storage.setString(Storage.LAST_EVENT_ID_SPOOLED, pEvt.id);

                current = pEvt;
      
                if (await runExecution(current) == false)
                {
                    Log.e(TAG, "Execution of event (" + pEvt.id + ") failed");
                    return false;
                }

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during execution of event in spooler invocation (" + e.Message + ")", e);

                return false;
            } finally
            {
                current = null;
            }


            return true;
        }

        async private Task<bool> runExecution(ExecutionEvent pE)
        {
            try
            {
                if (service != null)
                    transactionChanged(this.current, this.current.transaction, Transaction.PROGRESS.STARTED, null);

                Log.d(TAG, $"Event before send: state={pE.state}, serverts={pE.serverts}, transaction={pE.transaction != null}");

                this.current.state = Event.STATE.EXECUTING;
                this.current.update<Event>(true, new { state = (int)Event.STATE.EXECUTING, transaction = this.current.transaction, updater=pE.updater });

                // Run through contexto serialize access to critical resources (pump).
                var result = await this.service.executeContext("EventExecution", async () => await current.execute(this.service), true, false);

                return finalize(result);
            }
            catch (Exception e)
            {
                Log.e(TAG, "Exception during event execution (" + e.Message + ")", e);                
            }

            return finalize(new Result(false, "Technical error"));
        }

        private bool finalize(Result pResult)
        {

            var evt = current;

            current.datetime = DateTimeOffset.UtcNow;
            current.index = this.service.getStatus() != null ? this.service.getStatus().index : SafeLoop.Loop.Utils.generateTimeIndex(DateTime.UtcNow);
            current.state = (pResult.isSuccess() ? Event.STATE.SUCCESS : Event.STATE.FAILED);
            current.transaction.ended = DateTimeOffset.UtcNow;

            if (pResult.isSuccess()) {
                current.transaction.state = Transaction.STATE.FINISHED;
                current.transaction.message = pResult.getMessage() ?? "Successfully executed";
            }else
            {
                current.transaction.state = Transaction.STATE.FAILED;
                current.transaction.message = pResult.getMessage() ?? "Unknown error occurred";
            }
            
            /*
            if (pResult.isSuccess() == false && pResult.getMessage() != null)
                current.transaction.log.Add(pResult.getMessage());*/

            current.update<Event>(true);
            current = null;

            if (service != null)
                transactionChanged(evt, evt.transaction, Transaction.PROGRESS.ENDED, pResult);

            SL.bus.post<EventUpdate>(new EventUpdate(evt));

            return pResult.isSuccess();
        }


        public void transactionChanged(Event pEvent, Transaction pT, Transaction.PROGRESS pProgress, SafeLoop.Common.Result pResult)
        {

            Notification notification = null;

            var notifications = this.service.getHandler<Notifications>();

            if (pProgress.Equals(Transaction.PROGRESS.STARTED))
            {
                notifications.incrementProgressID();
            }

            var isByRemoteSMS = pEvent.getDeliveryMethod().Equals(Event.DELIVERY.CLOUD) && Coordinator.get().inMasterMode() == false;

            if (pProgress.Equals(Transaction.PROGRESS.PROGRESS) && isByRemoteSMS && pEvent.state.Equals(Event.STATE.EXECUTING))
            {
                var playSound = true; /* SL.settings.inMasterMode() == false/* && pT.isSilent() == false*/;
                var channel = playSound ? Notifications.CHANNEL_PROGRESS : Notifications.CHANNEL_SILENT_PROGRESS;

                notification = notifications.createProgressNotification(pEvent.getDescription(), pResult.getMessage(), channel).Build();
                notifications.getNotificationManager().Notify(notifications.getIDFor(notification.ChannelId), notification);
                return;
            }

            if (pProgress.Equals(Transaction.PROGRESS.ENDED) && pResult != null)
            {

                SL.bus.post<TransactionChanged>(new TransactionChanged(pEvent, pT, pProgress, pResult));

                if (pResult != null && pResult.isSuccess())
                {
                    var playSound = (Coordinator.get().inMasterMode() && this.settings != null && this.settings.playSoundOnBolus) || (Coordinator.get().inMasterMode() == false && pT.isSilent() == false);

                    notification = notifications.createTransactionFinished(pEvent, pT, pResult, playSound ? Notifications.CHANNEL_SUCCESS : Notifications.CHANNEL_SILENT_SUCCESS).Build();
                }
                else
                {
                    notification = notifications.createTransactionFinished(pEvent, pT, pResult, Notifications.CHANNEL_ERRORS).Build();
                }

                if ((pEvent is ifExecutionEvent) == false || Coordinator.get().inMasterMode() == false)
                {
                    Task.Delay(1000).ContinueWith((t) =>
                    {
                        notifications.getNotificationManager().Notify(notifications.getIDFor(notification.ChannelId), notification);
                    });
                }

                return;
            }

            if (pProgress.Equals(Transaction.PROGRESS.STALLING))
            {
                notification = notifications.createProgressNotification(pEvent.getDescription(), "Communication stalling..", Notifications.CHANNEL_SILENT_PROGRESS).Build();
                notifications.getNotificationManager().Notify(notifications.getIDFor(notification.ChannelId), notification);
                return;
            }


            // all the rest is progress
            notification = notifications.createTransactionNotification(pEvent, pT, pEvent.isFinished()).Build();
            notifications.getNotificationManager().Notify(notifications.getIDFor(notification.ChannelId), notification);
        }
    }
}
