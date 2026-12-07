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
    class BroadcastSatellite : BroadcastReceiver, iBackgroundHandler
    {
        public const string TAG = "BroadcastSatellite";

     
        BackgroundService service;

        public BroadcastSatellite(BackgroundService pService)
        {
            this.service = pService;

        }

        async public Task<bool> start()
        {
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Tiramisu)
                service.RegisterReceiver(this, new IntentFilter(Intent.ActionUserPresent), ReceiverFlags.NotExported);
            else
                service.RegisterReceiver(this, new IntentFilter(Intent.ActionUserPresent));

            return true;
        }

        async public Task<bool> stop()
        {
            this.service.UnregisterReceiver(this);

            return true;
        }

        public override void OnReceive(Context context, Intent intent)
        {
            if (SL.isInited() == false)
                return;      

            if (intent.Action.Equals(Android.Content.Intent.ActionUserPresent))
            {
                this.startActivity();
                return;
            }

            this.service.receiveIntent(intent, (int) ResultCode);
        }

        public void ModeChange(ModeChange pUpdate)
        {
        }

        public void receiveIntent(Intent pIntent, int pResultcode)
        {
        }

     

        private void startActivity()
        {
            Log.d(TAG, "User is present, launching activity");

            if (SL.storage.getBoolValue(Storage.SETTING_USER_PRESENT_FEATURE, BCL.Settings.SETTING_DEFAULT_USER_PRESENT_FEATURE))
            {
                var i = new Intent(service, typeof(MainActivity));
                i.AddFlags(ActivityFlags.NewTask);

                service.StartActivity(i);
            }
        }

        public void receiveUpdate(Update pUpdate)
        {
        }
    }
}