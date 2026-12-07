using Android.App;
using Android.Content;
using Android.OS;
using Android.Provider;
using Android.Runtime;
using Android.Telephony;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Result = SafeLoop.Common.Result;

namespace SafeLoop.Droid.Background
{
    class ComHandler : BackgroundHandler
    {
        public const string TAG = "ComHandler";

        public const string INTENT_REPLY_ACTION = "info.nightscout.client.safeloop";
        public const string INTENT_SEND_ACTION = "org.safeloop.app.commands";

        public const string SMS_SENT_ACTION = "org.safeloop.app.SMSSent";
        public const string SMS_DELIVERED_ACTION = "org.safeloop.app.SMSDelivererd";

        private int sequence;

        public ComHandler(BackgroundService pService) : base(pService)
        {
            this.sequence = 0;
        }

        public override void receiveIntent(Intent pIntent, int pResultCode)
        {

            if (pIntent.Action.Equals(INTENT_REPLY_ACTION))
            {
                handleReceivedIntentChannel(pIntent, pResultCode);
            }

            if (pIntent.Action.Equals(Telephony.Sms.Intents.SmsReceivedAction))
            {
                handleReceivedSMSChannel(pIntent, pResultCode);
            }

            if (pIntent.Action.Equals(SMS_SENT_ACTION))
            {
                handleSentSMSChannel(pIntent, pResultCode);
            }

            if (pIntent.Action.Equals(SMS_DELIVERED_ACTION))
            {
                handleDeliveredSMSChannel(pIntent, pResultCode);
            }

        }

        public async override Task<bool> start()
        {
            if (await base.start()==false)
                return false;

            SafeLoop.Droid.MessagingCenter.Subscribe<ComMessage>(this, "", spoolMessage);

            service.registerIntentFilter(new IntentFilter(INTENT_REPLY_ACTION));
            service.registerIntentFilter(new IntentFilter(Telephony.Sms.Intents.SmsReceivedAction) { Priority = 31001 });
            service.registerIntentFilter(new IntentFilter(SMS_SENT_ACTION));
            service.registerIntentFilter(new IntentFilter(SMS_DELIVERED_ACTION));

            return true;
        }

        async public Task<bool> stop()
        {
            SafeLoop.Droid.MessagingCenter.Unsubscribe<ComMessage>(this, "");
            return true;
        }

        public void handleDeliveredSMSChannel(Intent pIntent, int pResultCode)
        {
            switch ((int)pResultCode)
            {
                case (int)Android.App.Result.Ok:
                    Log.d(TAG, "SMS Delivered");
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_DELIVERED, new Result(true)));

                    return;
                case (int)Android.App.Result.Canceled:
                    Log.e(TAG, "Delivery canceled");
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_DELIVERED, new Result(false, "Delivery canceled")));
                    return;
            }
        }


        public void handleSentSMSChannel(Intent pIntent, int pResultCode)
        {
            switch ((int)pResultCode)
            {
                case (int)Android.App.Result.Ok:
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_CONFIRMED, new Result(true)));
                    return;

                case (int)SmsResultError.GenericFailure:
                    Log.e(TAG, "SMS Error: Generic Failure");
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_CONFIRMED, new Result(false, "Generic Failure")));
                    return;
                case (int)SmsResultError.NoService:
                    Log.e(TAG, "SMS Error: No Service");
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_CONFIRMED, new Result(false, "No Service")));
                    return;
                case (int)SmsResultError.NullPdu:
                    Log.e(TAG, "SMS Error: Null PDU");
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_CONFIRMED, new Result(false, "Null PDU")));
                    return;
                case (int)SmsResultError.RadioOff:
                    Log.e(TAG, "SMS Error: Radio Off");
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_CONFIRMED, new Result(true, "Radio Off")));
                    return;
            }
        }

        public void handleReceivedSMSChannel(Intent pIntent, int pResultCode)
        {


            var msgs = Telephony.Sms.Intents.GetMessagesFromIntent(pIntent);

            if (msgs.Length == 0)
            {
                return;
            }

            var smstext = new StringBuilder();
            foreach (var item in msgs)
            {
                smstext.Append(item.DisplayMessageBody.ToString());
            }

            var msg = msgs[0];

            var sender = msg.OriginatingAddress.Replace(" ", String.Empty);

            var aapsPhonenumber = CommonUtils.filterPhonenumber(SL.settings.getAAPSPhoneNumber());

            Log.c(TAG, string.Format("{0}> Received SMS: {1}", sequence++, smstext.ToString()));

            /*    if (sender != null && aapsPhonenumber != null && (CommonUtils.filterPhonenumber(sender).Contains(aapsPhonenumber) || aapsPhonenumber.Contains(CommonUtils.filterPhonenumber(sender))))
                {
                    Log.d(TAG, "Received SMS from AAPS HOST with payload (" + msg.MessageBody + ")");
                    //InvokeAbortBroadcast();
            */
            SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.RECEIVED_SMS, new Result(true, smstext.ToString()), sender));
          /*  }
            else
            {
                Log.i(TAG, "Received sms from non AAPS phonenumber, not looking into it");
            }*/
        }

        public void handleReceivedIntentChannel(Intent pIntent, int pResultCode)
        {

            var msg = pIntent.GetStringExtra("response");

            if (msg.Length == 0)
            {
                Log.i(TAG, "Received empty intent response from AAPS");
                return;
            }

            Log.d(TAG, "Received SMS from AAPS HOST with payload (" + msg + ")");
            Log.c(TAG, string.Format("{0}> Received INTENT: {1}", sequence++, msg));

            SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.RECEIVED_INTENT, new SafeLoop.Common.Result(true, msg)));
        }


        public void spoolMessage(ComMessage pMsg)
        {

            new Handler(this.service.MainLooper).Post(() =>
            {

                if (pMsg.getType() == ComMessage.TYPE.COMMAND_SEND_SMS)
                {
                    var mng = SmsManager.Default;

                    var number = pMsg.getPhonenumber()!=null ? pMsg.getPhonenumber() : SL.settings.getAAPSPhoneNumber();
                    var piSent = Android.App.PendingIntent.GetBroadcast(this.service, 0, new Intent(SMS_SENT_ACTION), Android.App.PendingIntentFlags.Immutable);
                    var piDelivered = Android.App.PendingIntent.GetBroadcast(this.service, 0, new Intent(SMS_DELIVERED_ACTION), Android.App.PendingIntentFlags.Immutable);

                    Log.i(TAG, "Sending command to AAPS (" + number + ") with content (" + pMsg.getMessage() + ")");

                    Log.c(TAG, String.Format("{0}> SMS sent to {1}: {2}", sequence++, number, pMsg.getMessage()));

                    SmsManager.Default.SendTextMessage(number, null, pMsg.getMessage(), piSent, piDelivered);
                }

                if (pMsg.getType() == ComMessage.TYPE.COMMAND_SEND_INTENT)
                {
                    var intent = new Intent(INTENT_SEND_ACTION);
                    intent.PutExtra("command", pMsg.getMessage());
                    intent.AddFlags(ActivityFlags.IncludeStoppedPackages);
                    intent.SetPackage(ImportReceiver.AAPS_PACKAGE);

                    Application.Context.SendBroadcast(intent);
                    
                    Log.c(TAG, String.Format("{0}> INTENT sent: {1}", sequence++, pMsg.getMessage()));

                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_CONFIRMED, new Result(true)));
                    SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_DELIVERED, new Result(true)));
                }

            });

        }

    }
}