using Android.App;
using Android.Content;
using Android.OS;
using Java.Interop;
using Newtonsoft.Json;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;

using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using SafeLoop.Common;
using SafeLoop.Loop;
using Status = SafeLoop.BCL.Status;

namespace SafeLoop.Droid.Background
{
    //[BroadcastReceiver(Enabled = true, Exported = false)]
    public class MessageBroker : BackgroundHandler
    {
        private const string TAG = "BackgrounServiceReceiver";


        public MessageBroker(BackgroundService pService) : base(pService)
        {
        }

        async public override Task<bool> start()
        {

            if (await base.start() == false)
                return false;

            //Connectivity.ConnectivityChanged += connectivityChanged;
#if UAT

            if (this.service.inMasterMode())
                sgvDemon.setAlarm<sgvDemon>(this.service, 30);
#endif

            SafeLoop.Droid.MessagingCenter.Subscribe<ActivityStateChange>(this, "", receiveActivityStateChange);
            SafeLoop.Droid.MessagingCenter.Subscribe<StatusLoadRequest>(this, "", receiveLoadDataRequest);
            SafeLoop.Droid.MessagingCenter.Subscribe<StatusImport>(this, "", receiveStatusImport);
            SafeLoop.Droid.MessagingCenter.Subscribe<AlarmCancel>(this, "", receiveAlarmCancelation);
            SafeLoop.Droid.MessagingCenter.Subscribe<Update>(this, "", receiveUpdate);
            SafeLoop.Droid.MessagingCenter.Subscribe<Authenticated>(this, "", receiveAuthentication);
            SafeLoop.Droid.MessagingCenter.Subscribe<SessionEnded>(this, "", receiveSessionEnded);
            SafeLoop.Droid.MessagingCenter.Subscribe<AlarmRequest>(this, "", receiveAlarmRequest);
            SafeLoop.Droid.MessagingCenter.Subscribe<ProfilesUpdate>(this, "", receiveProfiles);
            SafeLoop.Droid.MessagingCenter.Subscribe<CloudSettingsUpdate>(this, "", receiveCloudSettings);
            SafeLoop.Droid.MessagingCenter.Subscribe<StatusUpdate>(this, "", receiveStatus);
            SafeLoop.Droid.MessagingCenter.Subscribe<EventUpdate>(this, "", receiveEvent);
            SafeLoop.Droid.MessagingCenter.Subscribe<LoopDebug>(this, "", receiveLoopEvent);
            SafeLoop.Droid.MessagingCenter.Subscribe<BGReadingUpdate>(this, "", receiveBGReadingUpdate);
            SafeLoop.Droid.MessagingCenter.Subscribe<ReRunStatusUpdate>(this, "", receiveStatusReRunRequest);
            SafeLoop.Droid.MessagingCenter.Subscribe<TimeoutCheck>(this, "", receiveTimeoutCheck);
            SafeLoop.Droid.MessagingCenter.Subscribe<RequestOptimizer>(this, "", receiveOptimizerRequest);
            SafeLoop.Droid.MessagingCenter.Subscribe<ModeChange>(this, "", receiveModeChange);

            return true;
        }

        async public override Task<bool> stop()
        {
            SafeLoop.Droid.MessagingCenter.Unsubscribe<ActivityStateChange>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<StatusLoadRequest>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<StatusImport>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<AlarmCancel>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<Update>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<Authenticated>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<SessionEnded>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<AlarmRequest>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<ProfilesUpdate>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<CloudSettingsUpdate>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<StatusUpdate>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<EventUpdate>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<LoopDebug>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<BGReadingUpdate>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<ReRunStatusUpdate>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<TimeoutCheck>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<RequestOptimizer>(this, "");
            SafeLoop.Droid.MessagingCenter.Unsubscribe<ModeChange>(this, "");

            return true;
        }

        public void receiveModeChange(ModeChange pUpdate)
        {
            this.service.changeMode(pUpdate.isMasterEnabled());
        }

        private void connectivityChanged(object sender, EventArgs e)
        {
            if (SL.settings.haveInternet())
            {
                Log.i(TAG, "Internet is working again");
            }
            else
            {
                Log.i(TAG, "Internet is gone");
            }
        }

        public void receiveOptimizerRequest(RequestOptimizer pUpdate)
        {
            Log.i(TAG, "Optimizer request made through message");

            _ = this.service.executeContext("Optimizer", async () =>
              {
                  try
                  {
                      if (await new LoopContainer(this.service).runOptimizer() == false)
                          return new Common.Result(false, "Couldn't run loop Optimizer");

                      return new Common.Result(true, "Optimizer ran successfully");

                  }
                  catch (Exception e)
                  {
                      Log.e(TAG, "Error during loop optimizer invocation (" + e.Message + ")", e);
                  }

                  return new Common.Result(false, "Exception during optimizer execution");

              }, false);
        }

        async public void receiveTimeoutCheck(TimeoutCheck pUpdate)
        {

                Common.Result result;

                DateTimeOffset? nextTimeoutCheck = null;
                DateTimeOffset? expectedStatusDateTime = null;
                
                try
                {
                    if (SL.session.haveSession() == false || Coordinator.get().inMasterMode() == false)
                    {
                        nextTimeoutCheck = null;
                        result = new Common.Result(false, "No session or no master mode, ignoring timeoutCheck");
                    }

                    Log.i(TAG, "Received timeoutcheck at clock (" + (pUpdate as TimeoutCheck).getInvocationTS().ToString() + ")");
            
                    nextTimeoutCheck = DateTimeOffset.UtcNow.AddSeconds(Configuration.READING_INTERVAL);
                    expectedStatusDateTime = DateTimeOffset.UtcNow.AddSeconds(-Configuration.TIMEOUT_CHECK_GAP);

                    var status = this.service.getStatus();

                    if (status == null)
                        result = new Common.Result(false, "Timeoutcheck stoppig, no status materialized yet");

                    var gaps = Math.Floor((DateTimeOffset.UtcNow - status.datetime).TotalSeconds / Configuration.READING_INTERVAL);

                    expectedStatusDateTime = status.datetime.AddSeconds(gaps * Configuration.READING_INTERVAL);
                    nextTimeoutCheck = expectedStatusDateTime.Value.AddSeconds(Configuration.READING_INTERVAL + Configuration.TIMEOUT_CHECK_GAP); // status.datetime.AddSeconds(((gaps + 1) * Configuration.READING_INTERVAL) + Configuration.TIMEOUT_CHECK_GAP);

                    if (status.datetime.AddSeconds(Configuration.READING_INTERVAL) < DateTimeOffset.UtcNow)
                        this.executeLoopContainer(new Reading(null, expectedStatusDateTime.Value));

                    result = new Common.Result(true, "Timeout check finished, scheduling next invocation");
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Receive timeout check exception (" + e.Message + ")", e);
                    result = new Common.Result(false, "Exception during execution");
                }
                finally
                {
                    if (nextTimeoutCheck.HasValue)
                    {

                        timeoutDaemon.cancelAlarm<timeoutDaemon>(Application.Context);

                        var gap = nextTimeoutCheck.Value - DateTimeOffset.UtcNow;
                        if (gap.TotalSeconds > 0)
                        {
                            Log.d(TAG, "Setting timeoutcheck in (" + gap.TotalSeconds + "s )");

                            timeoutDaemon.setAlarm<timeoutDaemon>(Application.Context, (long)gap.TotalSeconds);
                        }
                    }

                }
        }

        async private Task<Common.Result> executeLoopContainer(Reading pReading)
        {
            return await this.service.executeContext("ExecuteLoopContainer", async () =>
            {
                try
                {
                    if (await this.service.getHandler<LoopContainer>().execute(pReading) == false)
                        return new Common.Result(false, "Couldn't run LoopContainer");                    

                    return new Common.Result(true, "LoopContainer invocation finished");
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during loopContainer invocation (" + e.Message + ")", e);
                }

                return new Common.Result(false, "Exception during loop container run");
            }, true);

        }

        public async void receiveActivityStateChange(ActivityStateChange pUpdate)
        {

            if (pUpdate.isActive())
                receiveLoadDataRequest(new StatusLoadRequest(false));

        }


        async public void receiveStatusReRunRequest(ReRunStatusUpdate pUpdate)
        {

            try
            {

                if (this.service.inMasterMode() == false)
                {
                    Log.e(TAG, "Couldn't run BGReading update, as not in Master Mode");
                    return;
                }

                var status = Status.getFreshest<Status>();

                if (status == null)
                    return;

/*                if (Math.Abs((DateTimeOffset.UtcNow - status.datetime).TotalMinutes) > 4.8)
                    return;*/

                Log.i(TAG, "Re-Running loop on request with no reading data");

                this.executeLoopContainer(null);

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during status receiveStatusReRunRequest (" + e.Message + ")", e);

            }

        }

        public async void receiveBGReadingUpdate(BGReadingUpdate pReadingUpdate)
        {
            var reading = pReadingUpdate.getReading();

            reading.activity = this.service.getHandler<StepMonitor>().getSlotCount(reading.ts.AddMinutes(-5), reading.ts);

            this.executeLoopContainer(reading);
        }


        public async void receiveLoadDataRequest(StatusLoadRequest pRequest)
        {

            try
            {
                var current = Statuses.getLatest();

                if (this.service.inMasterMode() || (pRequest.isForcedRefresh() == false && (current != null && current.isActualStatus())))
                {
                    Log.d(TAG, "Taking local status as update");

                    if (current != null)
                        SL.bus.post<StatusUpdate>(new StatusUpdate(current));

                    return;
                }

                if (this.service.inMasterMode())
                    return;

                Log.i(TAG, "Force fetching of status");

                var status = await Statuses.fetchCurrent();

                if (status != null)
                    SL.bus.post<StatusImport>(new StatusImport(status));

            }
            catch (Exception e)
            {
                Log.e(TAG, "Force Status update error (" + e.Message + ")", e);
            }
        }

        public async void receiveStatusImport(StatusImport pStatusImport)
        {

            try
            {
                var status = pStatusImport.get();

                Log.d(TAG, "Received status to import with index (" + status.index + ")");


                if (Coordinator.get().inMasterMode() == false && Store.save<Metrics>(status.metrics, status.index.ToString()) == false)
                    Log.e(TAG, "Couldn't save metrics update");

                if (status.isFreshest())
                {

                    timeoutDaemon.cancelAlarm<timeoutDaemon>(Application.Context);

                    if (Coordinator.get().inMasterMode())
                    {
                        var gap = (status.datetime.AddSeconds(Configuration.TIMEOUT_CHECK_GAP + Configuration.READING_INTERVAL) - DateTimeOffset.UtcNow).TotalSeconds;

                        if (gap > 0)
                        {
                            Log.i(TAG, "Scheduling timeoutchecker with gap (" + gap.Text() + ")");
                            timeoutDaemon.setAlarm<timeoutDaemon>(Application.Context, (long)gap);
                        }
                    }

                    SL.bus.post<StatusUpdate>(new StatusUpdate(status));
                }

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during StatusImport receiver (" + e.Message + ")", e);
            }
        }


        public void receiveAlarmCancelation(AlarmCancel pUpdate)
        {
            this.service.removeAlarmNotification();
        }

        public void receiveUpdate(Update pUpdate)
        {
            
            if (SL.session.finishedSetup() == false)
                return;

            this.service.receiveUpdate(pUpdate);

            try
            {

                Coordinator.get().receiveUpdate(pUpdate);

                if (pUpdate is SetupFinished)
                {
                    this.service.getHandler<Notifications>().updateNotification("SafeLoop", "Awaiting data", false);
                }
                /*
                if ((pUpdate is Authenticated || pUpdate is SetupFinished) && SL.session.haveSession())
                {
                    Coordinator.get().startStatusSourceFetcher(this.service);
                }

                if (pUpdate is CloudSettingsUpdate)
                {
                    if (Coordinator.get().inMasterMode() == false)
                        Coordinator.get().stopStatusFetcher(this.service);

                    if (Coordinator.get().inMasterMode() && NightscoutFetcher.isSet(this.service) == false)
                        Coordinator.get().startStatusSourceFetcher(this.service);
                }

                if (pUpdate is SessionEnded)
                    Coordinator.get().stopStatusFetcher(this.service);

                */

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate on coordinator (" + e.Message + ")", e);
            }
        }

        public void receiveAuthentication(Authenticated pUpdate)
        {
            if (pUpdate.isAuthenticated())
            {
                Log.i(TAG, "User got authenticated, starting datamaster");
                //this.service.getDataMaster().changeMode(SL.settings.inMasterMode()); // start();
            }
            else
            {
                this.service.stop();
            }
        }


        public void receiveSessionEnded(SessionEnded pUpdate)
        {
            this.service.stop();
        }

        public void receiveAlarmRequest(AlarmRequest pUpdate)
        {
            Log.i(TAG, "Received alarm request");

//            this.service.createAlarmNotification("Alarm", pUpdate.getEvent().getDescription(), pUpdate.getEvent().getIntensity());
        }


        public void receiveProfiles(ProfilesUpdate pUpdate)
        {
            this.service.setProfiles(pUpdate.get());
        }


        public void receiveCloudSettings(CloudSettingsUpdate pUpdate)
        {
            this.service.setCloudSettings(pUpdate.get());
        }


        public void receiveStatus(StatusUpdate pUpdate)
        {
            Common.Result result;
         /*   _ = this.service.executeContext("StatusUpdate", async () =>
             {*/
                 try
                 {
                     this.service.setStatus(pUpdate);
                     this.service.getHandler<Notifications>().updateNotification();

                     result = new Common.Result(true, "Status import finished");
                 }
                 catch (Exception e)
                 {
                     Log.e(TAG, "Error during status backgroundreceiver (" + e.Message + ")", e);

                 }

                 result = new Common.Result(false, "Exception during execution of status update");
       //      }, false, false);
        }
        /*
        private void receiveFinishedEventsForStatusUpdate(Event pEvent)
        {

            try
            {
                if (this.service.inMasterMode() == false || pEvent.state.Equals(Event.STATE.SUCCESS) == false)
                    return;

                var status = Status.get<Status>(pEvent.index.ToString());

                if (status == null || this.service.hasProfiles() == false)
                    return;

                if (new DeviceStatusSync(this.service, status, this.service.getProfiles()).execute())
                {
                    Log.d(TAG, "Updating status for new infills");

                    if (status.saveAs<Status>(true))
                        SL.bus.post<StatusImport>(new StatusImport(status));
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during DeviceStatusSync (" + e.Message + ")", e);
            }

        }
        */

        private void receiveEventToExecute(Event pEvent)
        {

            try
            {

                if ((pEvent is ExecutionEvent) == false || pEvent.state.Equals(Event.STATE.PENDING) == false)
                    return;

                if (this.service.inMasterMode() && (pEvent.getDeliveryMethod().Equals(Event.DELIVERY.CLOUD)) || (this.service.inMasterMode() == false && pEvent.getDeliveryMethod().Equals(Event.DELIVERY.SMS)))
                {
                    this.service.getHandler<TransactionSpooler>().execute(pEvent as ExecutionEvent);
                }
                else
                {
                    Log.d(TAG, "Have remote execution, should start timer");
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during DeviceStatusSync (" + e.Message + ")", e);
            }

        }

        public void receiveLoopEvent(Update pUpdate)

        {
            try
            {
                if (pUpdate is LoopDebug)
                {/*
                    var update = pUpdate as LoopDebug;

                    if (update.getMode().Equals(LoopDebug.MODE.RECALCULATE))
                    {
                        var loop = new SafeLoop.Loop.Loop(this.service);
                        loop.init(this.service.getCloudSettings());
                        loop.runAnalysis(DateTimeOffset.UtcNow);
                    }*/
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during Statusupdate (" + e.Message + ")", e);
            }
        }


        public void receiveEvent(EventUpdate pUpdate)
        {
            
            try
            {
                var evt = pUpdate.get().normalize<Event>();

                if (evt == null)
                    return;

                Log.d(TAG, "Received event (" + evt.getTag() + ")");

                //     this.receiveFinishedEventsForStatusUpdate(evt);

                this.receiveEventToExecute(evt);

                // only track result, if not executing myself
                if (this.service.inMasterMode() == false && evt.getDeliveryMethod().Equals(Event.DELIVERY.CLOUD))
                {
                    if (evt is ExecutionEvent)
                    {
                        var react = SL.storage.getBoolValue(Storage.SETTING_RECEIVE_ALL_EVENTS, Settings.SETTING_RECEIVE_ALL_EVENTS) || evt.creator.id.Equals(SL.storage.getDeviceID());

                        if (react)
                        {
                            if (evt.isFinished())
                            {
                                var success = evt.state.Equals(Event.STATE.SUCCESS);
                                var message = (success ? "Executed successfully" : (evt.transaction.message ?? " Failed execution"));

                                this.service.getHandler<TransactionSpooler>().transactionChanged(evt, evt.transaction, Transaction.PROGRESS.ENDED, new SafeLoop.Common.Result(success, message));
                            }

                            if (evt.state.Equals(Event.STATE.EXECUTING))
                            {
                                this.service.getHandler<TransactionSpooler>().transactionChanged(evt, evt.transaction, Transaction.PROGRESS.PROGRESS, new SafeLoop.Common.Result(true, "Request accepted by AAPS"));
                            }

                            if (evt.state.Equals(Event.STATE.PENDING))
                            {
                                if (this.service.inMasterMode() == false)
                                    _ = verifyEventExpiration(evt);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during Statusupdate (" + e.Message + ")", e);
            }

        }

        public async Task verifyEventExpiration(Event pE)
        {

            if (pE is ExecutionEvent == false)
                return;

            _ = Task.Delay(new TimeSpan(0, 0, (int)Settings.AAPS_COMMAND_TIMEOUTS)).ContinueWith(async (pT) =>
             {
                 Log.d(TAG, "Checking on event (" + pE.id + ")");

                 var evt = Event.get<Event>(pE.id);

                 if (evt != null && evt.isFinished())
                 {
                     Log.d(TAG, "Event verification successful, it progressed (" + pE.id + ")");
                     return;
                 }

                 evt = await Event.fetch<Event>(pE.id, true);

                 if (evt != null && evt.isFinished())
                 {
                     Log.d(TAG, "Event verification successful, it progressed (" + pE.id + ")");
                     return;
                 }

                 Log.d(TAG, "No evolution on event, declaring it as failed");

                 evt.state = Event.STATE.FAILED;
                 evt.transaction.message = "Probable timeout";
                 evt.saveAs<Event>(true);

                 SL.bus.post<EventUpdate>(new EventUpdate(evt));
             });


        }

     
    }
}