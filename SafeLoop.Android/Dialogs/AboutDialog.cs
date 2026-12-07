using System;
using Android.App;
using Android.Content;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Droid.Background;

namespace SafeLoop.Droid.Dialogs
{
    class AboutDialog : Dialog<bool>
    {

        public AboutDialog(Activity pActivity) : base(pActivity, "About")
        {


            alert.SetPositiveButton("Close", (senderAlert, args) =>
            {
                setResult(true);
            });

        }

        protected override void createView(int pLayout = Resource.Layout.aboutDialog)
        {
            view = setCustomView(Resource.Layout.aboutDialog);

            var context = this.activity as ifContext;
            var profiles = CloudEntity.get<Profiles>();
            var cSettings = CloudEntity.get<CloudSettings>();
            var status = Status.getFreshest<Status>();
            var version = this.activity.PackageManager.GetPackageInfo(this.activity.PackageName, 0).VersionName;

            string mode = "Datasource: ";

            if (Coordinator.get().haveAAPSReception())
                mode += Coordinator.get().inMasterMode() ? "Local AAPS" : "Remote AAPS";
            else
                if (Coordinator.get().isNightscoutWorkable())
                mode += "Nightscout polling";
            else
                mode += "None";

            string commandMode = "Command execution: ";

//            if (Coordinator.get().haveAdvancedAAPSConnection())
                commandMode += "Cloud"; 
            /*else
                commandMode += Coordinator.get().haveAAPSPhonenumber() ? "SMS" : "None";*/

            view.FindViewById<TextView>(Resource.Id.aboutDeviceName).Text = "Device " + SL.storage.getDeviceName();
            view.FindViewById<TextView>(Resource.Id.aboutVersion).Text = "SafeLoop "+version;
            view.FindViewById<TextView>(Resource.Id.aboutProfileAge).Text = profiles == null ? "No profile data" : "Profile age " + CommonUtils.getPrettyDateDelta(profiles.getDate());
            view.FindViewById<TextView>(Resource.Id.aboutLastStatus).Text = status == null ? "No status data" : "Status age " + CommonUtils.getPrettyDateDelta(status.getDate());
            view.FindViewById<TextView>(Resource.Id.aboutLastStatusRefresh).Text = status == null ? "Not refreshed yet" : "Status refreshed " + CommonUtils.getPrettyDateDelta(status.updated);
            view.FindViewById<TextView>(Resource.Id.aboutCloudSettingsAge).Text = cSettings == null ? "No cloud settings" : "Cloud refreshed " + CommonUtils.getPrettyDateDelta(cSettings.updated);
            view.FindViewById<TextView>(Resource.Id.aboutMode).Text = mode;
            view.FindViewById<TextView>(Resource.Id.aboutCommandMode).Text = commandMode;

        }
    }
}