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
    public class SynchronizeHandler : BackgroundHandler
    {

        public const string TAG = "SynchronizeHandler";
 

        public SynchronizeHandler(BackgroundService pS) : base(pS)
        {
        }

        public async override Task<bool> start()
        {

            Intent intent = new Intent(Application.Context, typeof(FMSService));
            Application.Context.StartService(intent);

            if (this.service.inMasterMode())
            {
                await synchronizeCloudSettings();
                await synchronizeProfiles();
            }

            service.getHandler<Notifications>().updateNotification("SafeLoop", "Awaiting data", true);

            return true;
        }

        private async Task synchronizeProfiles()
        {
            service.getHandler<Notifications>().updateNotification("SafeLoop synchronization", "Synchronizing profiles", true);

            var profiles = await CloudEntity.fetch<BCL.Profiles>(null, true);

            if (profiles != null)
                service.getHandler<Notifications>().updateNotification("SafeLoop synchronization", "Profiles updated", true);
        }

        private async Task synchronizeCloudSettings()
        {
            service.getHandler<Notifications>().updateNotification("SafeLoop synchronization", "Synchronizing settings", true);

            var cs = await CloudEntity.fetch<CloudSettings>(null, true);

            if (cs!=null)
                service.getHandler<Notifications>().updateNotification("SafeLoop synchronization", "Settings updated", true);   
        }

        async public override Task<bool> stop()
        {
            Intent intent = new Intent(Application.Context, typeof(FMSService));
            Application.Context.StopService(intent);

            return true;
        }
    }
}
