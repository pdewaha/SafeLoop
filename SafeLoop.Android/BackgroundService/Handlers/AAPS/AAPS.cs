using System;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using SafeLoop.BCL.Nightscout;
using SafeLoop.BCL;
using System.Collections.Generic;
using System.Collections;
using SafeLoop.Droid.Messages;
using System.Linq;
using Android.Provider;
using System.Text;
using Java.Interop;
using Android.Telephony;
using SafeLoop.Droid.Background.FCM;
using SafeLoop.Common;
using Result = SafeLoop.Common.Result;
using SafeLoop.Loop;
using Android.Hardware;

namespace SafeLoop.Droid.Background
{
    public class AAPS : BackgroundHandler
    {
        public const string TAG = "AAPS";

        private const string AAPS_PREFIX = "info.nightscout.client.";

        private ImportReceiver importer;

        public AAPS(BackgroundService pS) : base(pS)
        {
        }

        public async override Task<bool> start()
        {
            if (await base.start() == false)
                return false;

            this.importer = new ImportReceiver(this.service);
         
            service.registerIntentFilter(new IntentFilter(ImportReceiver.ACTION_NEW_TREATMENT));
            service.registerIntentFilter(new IntentFilter(ImportReceiver.ACTION_NEW_DEVICESTATUS));
            service.registerIntentFilter(new IntentFilter(ImportReceiver.ACTION_NEW_PROFILE));
            service.registerIntentFilter(new IntentFilter(ImportReceiver.ACTION_NEW_SGV));

            if (await synchronizeAAPS() == false)
                return false;

            return true;
        }


        public override void receiveIntent(Intent pIntent, int pResultCode)
        {

            if (pIntent.Action.StartsWith(AAPS_PREFIX, StringComparison.CurrentCulture) == false)
                return;


            this.importer.receive(new ImportRequest(pIntent.Action.Split('.').Last(), pIntent, pIntent.GetBooleanExtra("delta", false)));
        }

        private async Task<bool> synchronizeAAPS()
        {
            service.getHandler<Notifications>().updateNotification("Synchronization", "Contacting AAPS", true);

            if (this.service.inMasterMode() == false)
            {
                Log.i(TAG, "No synching AAPS as not in complete master mode");
                return true;
            }
                

            Result result = null;

            if (service.getCloudSettings().loopConfiguration.status.getStatus().Equals(LoopStatus.STATUS.AAPS))
                result = await service.getPump().executeStartLoop();
            else
                result = await service.getPump().executeOpenLoop();

            if (result.isSuccess()==false)
                service.getHandler<Notifications>().updateNotification("Failed", "AAPS didn't respond", true);
            else
                service.getHandler<Notifications>().updateNotification("Synchronization", "AAPS synched", true);

            return result.isSuccess();
   
        }


    }
}
