using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using SafeLoop.BCL;
 
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Dialogs;
using SafeLoop.Droid.Messages;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class SettingsFragment : SLFragment
    {

        public new static string TAG = nameof(SettingsFragment);
        public override string getTag() { return TAG; }


        //private settingBoolController masterMode;
//        private settingBoolController nightscoutUpload;
        //private settingBoolController advancedAAPS;
//        private settingBoolController playSoundOnAAPSCommand;
        private settingButtonController ignoreBattery;
        private settingNumberController quickBolusAmount;
        private settingStringController nightscoutURL;
        private settingStringController aapsNumber;

        private CloudSettings cs;

        public override string getTitle()
        {
            return "Settings";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Create your fragment here
        }
        public override void OnResume()
        {
            base.OnResume();

            this.View.FindViewById(Resource.Id.settingIgnoreBattery).setVisible(ViewUtils.batteryOptimizationTurnedOff());

            this.receiveUpdate(new CloudSettingsUpdate(this.getCloudSettings()));
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.SettingsFragment, null);
        }

        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);

            if (pUpdate is CloudSettingsUpdate || pUpdate is SettingsUpdate)
            {
                foreach (var item in this.subController)
                    item.refresh();
            }
            
        }

        public override async void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

        //    View.FindViewById(Resource.Id.settingsDebugBox).setVisible(true);
            //View.FindViewById(Resource.Id.settingReceiveAllEvents).setVisible(false);
            //View.FindViewById(Resource.Id.settingPlaySoundOnSuccess).setVisible(false);
            
            //this.manageNightscoutVisibility();

   //         View.FindViewById(Resource.Id.settingReceiveAllEvents).setVisible((Activity as MainActivity).inMasterMode() == false);

            //SL.storage.setString(Storage.SETTING_NS_URL, this.getCloudSettings().nightscoutURL);
            //SL.storage.setString(Storage.SETTING_AAPS_PHONENUMBER, this.getCloudSettings().aapsNumber);

            this.nightscoutURL = AddController<settingStringController>(Resource.Id.settingsNSURL, new settingStringController("Nightscout URL", ()=>this.getCloudSettings().nightscoutURL, verifyURL));
          
            this.aapsNumber = AddController<settingStringController>(Resource.Id.settingAAPSPhoneNumber, new settingStringController("AAPS Phonenumber", ()=>this.getCloudSettings().aapsNumber, changeAAPSPhoneNumber));
            this.aapsNumber.setPhoneInputMask();

            AddController<settingStringController>(Resource.Id.settingUsername, new settingStringController("User name", () => SL.storage.getString(Storage.SETTING_USERNAME, SL.storage.getDeviceName()), syncUser));

            //            AddController<settingBoolController>(Resource.Id.settingReceiveAllEvents, new settingBoolController("Receive all treatments", Storage.SETTING_RECEIVE_ALL_EVENTS, BCL.Settings.SETTING_RECEIVE_ALL_EVENTS)).setCallback(syncUser);
            /*
                        this.masterMode = AddController<settingBoolController>(Resource.Id.settingMasterMode, new settingBoolController("Run SafeLoop in master mode", ()=>Coordinator.inMasterMode(), switchMasterMode));

                        this.advancedAAPS = AddController<settingBoolController>(Resource.Id.settingAdvancedAAPSMode, new settingBoolController("Advanced AAPS mode", () => Coordinator.haveAdvancedAAPSConnection(), switchAAPSMode));
            */

            AddController<settingButtonController>(Resource.Id.setupAAPS, new settingButtonController("AAPS connection", "Setup", ()=> { (this.Activity as MainActivity).loadFragment(SetupFragment.TAG, false);  }));


            AddController<settingBoolController>(Resource.Id.settingOpenDirectly, new settingBoolController("Open after phone unlock", ()=> SL.storage.getBoolValue(Storage.SETTING_USER_PRESENT_FEATURE, BCL.Settings.SETTING_DEFAULT_USER_PRESENT_FEATURE), async (bool x)=> { SL.storage.setBoolValue(Storage.SETTING_USER_PRESENT_FEATURE, x); return true; }));

            AddController<settingBoolController>(Resource.Id.settingStartOnBoot, new settingBoolController("Start on device start", () => SL.storage.getBoolValue(Storage.SETTING_START_ONBOOT_ENABLED, BCL.Settings.SETTING_DEFAULT_START_ONBOOT_ENABLED), async (bool x) => { SL.storage.setBoolValue(Storage.SETTING_START_ONBOOT_ENABLED, x); return true; }));

            AddController<settingBoolController>(Resource.Id.settingDebugLogging, new settingBoolController("Enable debug logging", () => SL.storage.getBoolValue(Storage.SETTING_DEBUG_LOGGING, BCL.Settings.SETTING_DEFAULT_DEBUG_LOGGING), async (bool x) => { SL.storage.setBoolValue(Storage.SETTING_DEBUG_LOGGING, x); return true; }));

            AddController<settingBoolController>(Resource.Id.settingFabric, new settingBoolController("Share crash reports", () => SL.storage.getBoolValue(Storage.SETTING_FABRIC, BCL.Settings.SETTING_DEFAULT_FABRIC), async (bool x) => { SL.storage.setBoolValue(Storage.SETTING_FABRIC, x); return true; }));

            ignoreBattery = AddController<settingButtonController>(Resource.Id.settingIgnoreBattery, new settingButtonController("Ignore battery optimizations", "Configure", startOptimizeBatteryActivity));

            AddController<settingNumberController>(Resource.Id.settingMaxCarbs, new settingNumberController("Maximum Carbs allowed", () => this.getCloudSettings().maximumCarbs, async (x) => {  this.getCloudSettings().maximumCarbs = (long)x; return this.getCloudSettings().saveAs<CloudSettings>(true); }, true));

            AddController<settingNumberController>(Resource.Id.insulinPeakTime, new settingNumberController("Insulin peak time", () => this.getCloudSettings().loopConfiguration.insulinEffectPeaktime, async (x) => { this.getCloudSettings().loopConfiguration.insulinEffectPeaktime = (int)x; return this.getCloudSettings().saveAs<CloudSettings>(true); }, true));

            AddController<settingNumberController>(Resource.Id.insulinHalfTime, new settingNumberController("Insulin Halftime", () => this.getCloudSettings().loopConfiguration.insulinEffectHalfLife, async (x) => { this.getCloudSettings().loopConfiguration.insulinEffectHalfLife = (int)x; return this.getCloudSettings().saveAs<CloudSettings>(true); }, true));

            quickBolusAmount = AddController<settingNumberController>(Resource.Id.quickBolusAmount, new settingNumberController("Quick bolus dose",()=> this.getCloudSettings().quickBolusDose, adaptQuickBolus,  false));

            AddController<settingNumberController>(Resource.Id.bolusSafetyPromptLimit, new settingNumberController("Bolus safety prompt after", () => this.getCloudSettings().safetyPromptOnHighBolus,  async(x) => { this.getCloudSettings().safetyPromptOnHighBolus = (double)x; return this.getCloudSettings().saveAs<CloudSettings>(true);  }, false));

            AddController<settingButtonController>(Resource.Id.settingAlertButton, new settingButtonController("Edit alert settings", "Configure", () => new AlarmSettingsDialog(this.Activity as MainActivity).Show()));

//            AddController<settingButtonController>(Resource.Id.settingRequestOptimizer, new settingButtonController("Invoke optimizer", "Request", () => { SL.eventMng.execute(new EventRequestOptimizer().createNew(Event.SOURCE.HUMAN)); }));
            
            // AddController<settingNumberController>(Resource.Id.settingIOBThreshold, new settingNumberController("Make Insulin recommendation if IOB less", Storage.SETTING_RECOMMENDATION_IOB_THRESHOLD, BCL.Settings.SETTING_RECOMMENDATION_IOB_THRESHOLD, false));

            /*
            AddController<settingButtonController>(Resource.Id.startBackgroundService, new settingButtonController("Start Backgroundservice", "Launch", () => {
                var bsIntent = new Android.Content.Intent(Application.Context, typeof(BackgroundService.BackgroundService));

                bsIntent.PutExtra(BackgroundService.BackgroundService.COMMAND_KEY, BackgroundService.BackgroundService.COMMAND_START);

                this.Activity.StartForegroundService(bsIntent);
            }));

            AddController<settingButtonController>(Resource.Id.testBackgroundService, new settingButtonController("Check backgroundService", "", () => {

                var isRunning = BackgroundService.BackgroundService.isBackgroundServiceRunning();
                showToast(isRunning ? "Service is running" : "Service is not running", isRunning ? ViewUtils.ATTENTION_LEVEL.OK : ViewUtils.ATTENTION_LEVEL.ALERT);

            }));

            */

#if DEBUG
            // AddController<settingBoolController>(Resource.Id.settingSimulateSMS, new settingBoolController("Simulate SMS & NS interaction", Storage.SETTING_SIMULATE_INTERACTION, BCL.Settings.SETTING_SIMULATE_INTERACTION_ENABLED));

            //AddController<settingBoolController>(Resource.Id.settingRelayToUATNS, new settingBoolController("UAT NS relay mode", Storage.SETTING_UAT_RELAY_MODE, BCL.Settings.SETTING_UAT_RELAY_MODE));

            //  AddController<settingButtonController>(Resource.Id.testSuccessNotification, new settingButtonController("Test success notification", "Launch", () => { invokeTestNotification(Notifications.CHANNEL_SUCCESS); }));

            //AddController<settingButtonController>(Resource.Id.testErrorNotification, new settingButtonController("Test error notification", "Launch", () => { invokeTestNotification(Notifications.CHANNEL_ERRORS); }));
#endif


            //  View.FindViewById<View>(Resource.Id.settingSyncAll).setVisible(true);

            //this.AddController<settingButtonController>(Resource.Id., new settingButtonController("Choose AAPS error sound", "Pick", invokeRingtoneManagerForError));

            //this.AddController<settingButtonController>(Resource.Id., new settingButtonController("Choose AAPS success sound", "Pick", invokeRingtoneManagerForSuccess));
        }

        private async Task<bool> adaptQuickBolus(double x)
        {
            
            this.getCloudSettings().quickBolusDose = Math.Min(x, Settings.HARD_MAX_QUICK_BOLUS_AMOUNT);
            quickBolusAmount.input.Text = string.Format("{0:0.##}", this.getCloudSettings().quickBolusDose);

            return this.getCloudSettings().saveAs<CloudSettings>(true);
        }

        private void startOptimizeBatteryActivity()
        {
            ViewUtils.startBatteryOptimizationActivity(this.Activity);
        }

        private void manageNightscoutVisibility()
        {/*
            var isMaster = SL.settings.inMasterMode();

            this.View.FindViewById(Resource.Id.settingsNSURL).setVisible(isMaster);
            this.View.FindViewById(Resource.Id.settingNSSecret).setVisible(isMaster);

            this.View.FindViewById(Resource.Id.nightscoutTitleID).setVisible(isMaster || this.getCloudSettings().nightscoutWorking);
            this.View.FindViewById(Resource.Id.settingNSSyncEnabled).setVisible(isMaster || this.getCloudSettings().nightscoutWorking);
            */
        }


        /*
        public bool enableAAPSSound(bool pEnabled)
        {
            this.getCloudSettings().playSoundOnBolus = pEnabled;

            if (this.getCloudSettings().saveAs<CloudSettings>(true) == false)
            {
                (this.Activity as MainActivity).showToast("Can't execute right now", ViewUtils.ATTENTION_LEVEL.ALERT);
                return false;
            }

            return true;
        }


        public bool enableNightscoutUpload(bool pEnabled)
        {

            if (this.getCloudSettings().nightscoutWorking == false)
            {
                showToast("No working nightscout setup", ViewUtils.ATTENTION_LEVEL.ALERT);
                return false;
            }

            this.getCloudSettings().nightscoutSync = pEnabled;

            if (this.getCloudSettings().saveAs<CloudSettings>(true) == false)
            {
                showToast("Can't execute right now", ViewUtils.ATTENTION_LEVEL.ALERT);
                return false;
            }

            return true;
        }
        */

        public async Task<bool> syncUser(string pName)
        {
            SL.storage.setString(Storage.SETTING_USERNAME, pName);
            Users.syncLocalSettings();

            return true;
        }

        private async Task<bool> changeAAPSPhoneNumber(string pNew)
        {
            this.getCloudSettings().aapsNumber = pNew.Length>0 ? pNew : null;
            return this.getCloudSettings().saveAs<CloudSettings>(true);
        }
        /*
        private void invokeTestNotification(string pWhich)
        {

            var n = new Notifications(Activity);
            Notification notification = null;

            switch (pWhich)
            {
                case Notifications.CHANNEL_ERRORS:

                    notification = new NotificationCreator(Activity, n).createAAPCommandserviceResult("Testing Notification", "Do you hear the sound?", pWhich).Build();

                    break;

                case Notifications.CHANNEL_SUCCESS:

                    notification = new NotificationCreator(Activity, n).createAAPCommandserviceResult("Testing Notification", "Do you hear the sound?", pWhich).Build();

                    break;

                case Notifications.CHANNEL_PROGRESS:

                    notification = new NotificationCreator(Activity, n).createAAPCommandserviceResult("Testing progress", "Do you see progressbar?", pWhich).Build();

                    break;


            }
            if (notification != null)
            {
                n.getNotificationManager().Notify(new Random().Next(), notification);
            }

            showToast("You should see and hear the test notification");

        }
        */

        public async Task<bool> switchMasterMode(bool pEnabled)
        {
            Log.d(TAG, "Master mode set to (" + pEnabled.ToString() + ")");

            if (pEnabled)
                Coordinator.get().requestMasterMode();
            else
                Coordinator.get().resetMasterMode();

            Users.syncLocalSettings();

            return true;
        }


        public bool setDebugLogging(bool pEnabled)
        {
            Log.d(TAG, "Debug logging set to (" + pEnabled.ToString() + ")");
            SL.log.setDebugLogLevel(pEnabled);

            return true;
        }

        private async Task<bool> verifyURL(string pString)
        {
            var url = pString.StartsWith("http") ? pString : "https://" + pString;

            this.showToast("Checking nightscout", ViewUtils.ATTENTION_LEVEL.NEUTRAL);

            if (await Coordinator.get().probeNightscoutURL(url)==false)
            {
                this.showToast("URL not valid", ViewUtils.ATTENTION_LEVEL.ALERT);
                return false;
            }
            return true;
        }


        /*
        private bool verifySecret(string pString)
        {

            if (pString != null && pString.Length > 0)
            {
                _ = probeNightscoutWorkability();

                return true;
            }


            SL.storage.setString(Storage.SETTING_NS_SECRET, null);

            return false;
        }*/


        /*

                private void sendRingtoneIntent(int pRequestCode, string pTitle)
                {
                    Intent intent = new Intent(RingtoneManager.ActionRingtonePicker);
                    intent.PutExtra(RingtoneManager.ExtraRingtoneTitle, pTitle);
                    intent.PutExtra(RingtoneManager.ExtraRingtoneShowSilent, false);
                    intent.PutExtra(RingtoneManager.ExtraRingtoneShowDefault, true);
                    intent.PutExtra(RingtoneManager.ExtraRingtoneExistingUri, RingtoneManager.GetDefaultUri(RingtoneType.Alarm));
                    this.Activity.StartActivityForResult(intent, MainActivity.REQUEST_ACTIVITY_REQUESTCODE_ERROR_NOTIFICATION);
                }

                private void invokeRingtoneManagerForSuccess()
                {
                    sendRingtoneIntent(MainActivity.REQUEST_ACTIVITY_REQUESTCODE_SUCCESS_NOTIFICATION, "AAPS success notification sound");
                }

                private void invokeRingtoneManagerForError()
                {
                    sendRingtoneIntent(MainActivity.REQUEST_ACTIVITY_REQUESTCODE_ERROR_NOTIFICATION, "AAPS success notification sound");
                }
                */

        private void invokeNSSyncGeneral()
        {
            Log.d(TAG, "Invoking manual NS data sync");

            _ = Task.Run(() =>
            {
                //Activity.StartService(new Intent(Activity, typeof(DataFetcherJob)));
                showToast("Syncing in progress..");
            });
        }
    }
}
/*            this.playSoundOnAAPSCommand = AddController<settingBoolController>(Resource.Id.settingPlaySoundOnSuccess, new settingBoolController("Sound on AAPS success", null, false));
            this.playSoundOnAAPSCommand.setCallback(enableAAPSSound);*/
/*
this.nightscoutUpload = AddController<settingBoolController>(Resource.Id.settingNSSyncEnabled, new settingBoolController("Nightscout upload", null, false));
this.nightscoutUpload.setCallback(enableNightscoutUpload);
*/
//AddController<settingStringController>(Resource.Id.settingNSSecret, new settingStringController("Nightscout Secret", Storage.SETTING_NS_SECRET, BCL.Settings.SETTING_NS_DEFAULT_NS_SECRET)).setCallback(verifySecret);

