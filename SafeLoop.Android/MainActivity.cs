using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Media;
using Android.OS;
using Android.Runtime;
using Android.Transitions;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Background;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Firebase.Messaging;
using Android.Util;
using Android.Gms.Common;
using Java.Interop;
using SafeLoop.Droid.Messages;
using Android.Views.InputMethods;
using SafeLoop.Droid.Dialogs;
//using static Android.App.Actiont;
using static Android.Views.ViewGroup;
using Google.Android.Material.BottomNavigation;
using Firebase.Installations;
using Firebase;
using AndroidX.Core.Content;
using Android;
using SafeLoop.Loop;

namespace SafeLoop.Droid
{
    [Activity(Label = "@string/app_name", Exported = true, LaunchMode = Android.Content.PM.LaunchMode.SingleInstance, WindowSoftInputMode = SoftInput.StateAlwaysHidden | SoftInput.StateHidden, Theme = "@style/SafeLoop.MainTheme", MainLauncher = true, ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait)]
    public class MainActivity : AndroidX.AppCompat.App.AppCompatActivity, BottomNavigationView.IOnNavigationItemSelectedListener, BCL.ifContext    {

        internal class ClassIOnCompleteListener<IInstanceIdResult> : Java.Lang.Object, Android.Gms.Tasks.IOnCompleteListener
        {
            public void OnComplete(Android.Gms.Tasks.Task task)
            {
                try
                {
                    if (task.IsSuccessful)
                    {
                        var token = task.Result?.ToString();

                        if (token != null)
                        {
                            SL.storage.setString(Storage.FCM_TOKEN, token);
                            Users.syncLocalSettings();
                        }
                    }
                    else
                        Log.w(TAG, "Couldn't get fcm token");

                }
                catch (Exception e)
                {
                    Log.e(TAG, "Error during installationToken completion (" + e.Message + ")", e);
                }
            }
        }
        public const int REQUEST_ACTIVITY_REQUESTCODE_ERROR_NOTIFICATION = 1;
        public const int REQUEST_ACTIVITY_REQUESTCODE_SUCCSESS_NOTIFICATION = 1;

        public const string TAG = "MainActivity";

        Status status;

        Dictionary<string, WeakReference<SLFragment>> fragments;
        private SLFragment active;
        private SLFragment lastMainActive;
        public BottomNavigationView navigation;

        //public Feedback feedback;
        public Progress progress;
        private View dashboardBadge;
        private View notificationBadge;
        private View analyticsBadge;
        private string lastHandledIntentAction;
        bool doubleBackToExitPressedOnce;
        CloudSettings cloudSettings;
        private bool optionsEnabled;

        protected async override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(null);


            optionsEnabled = false;

            doubleBackToExitPressedOnce = false;

            fragments = new Dictionary<string, WeakReference<SLFragment>>();


            if (SL.isInited() == false)
                new SL(this).Init();                


            //    Xamarin.Forms.ini
            SetContentView(Resource.Layout.main);
            setupProgressAndTimer();
            setupView();
            setupNavigation();

            Alerts.resetState();

            try
            {
                if (SL.session.isSane() == false)
                    SL.session.logout();

                if (SL.session.haveSession())
                {
                    initSessionState();

                    if (SL.session.finishedSetup())
                        setupPermissions();
                }
                else
                    initAuthState();

              startBackgroundService();

                //Firebase.Installations.FirebaseInstallations.Instance.GetToken(true).AddOnCompleteListener(this, new ClassIOnCompleteListener<InstallationTokenResult>());
                //var token = FirebaseInstanceId.Instance.GetToken(FirebaseApp.Instance.Options.GcmSenderId, "FCM");  // https://firebase.google.com/docs/reference/android/com/google/firebase/iid/FirebaseInstanceId.html#public-string-gettoken-string-senderid,-string-scope
                FirebaseMessaging.Instance.GetToken().AddOnCompleteListener(this, new ClassIOnCompleteListener<Java.Lang.String>());
                //   var tokenRequest = FirebaseMessaging.Instance.GetToken();

                //       var token = tokenRequest.Class.GetMethod("getToken").Invoke(tokenRequest.Result).ToString();

                if (SL.session.haveSession() && !ExactAlarmPermissionHelper.HasExactAlarmPermission(this))
                {
                    // Ask the user to enable it in Settings
                    ExactAlarmPermissionHelper.OpenExactAlarmPermissionSettings(this);
                    return;
                }



            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during onResume on MainActivity (" + e.Message + ")", e);
            }
            finally
            {

            }
        }


        public IBinder getWindowToken()
        {
            return this.FindViewById(Resource.Id.content_frame).WindowToken;
        }
        /*
        public void setupAuthentication()
        {
            Log.d(TAG, "Trying authenticating anonymously");
            _ = new FAuth().anonymous();
        }
        */

        private bool isMainFragment(string pTag)
        {
            return pTag == DashboardFragment.TAG || pTag == AnalyticsFragment.TAG;
        }

        public override void OnBackPressed()
        {
   
            if (SL.session.haveSession() && lastMainActive!=null && isMainFragment(lastMainActive.getTag()) !=null && isMainFragment(active.getTag())==false)
            {
                loadFragment(lastMainActive.Tag, true, true);
                return;
            }


            if (doubleBackToExitPressedOnce)
            {
                base.OnBackPressed();
                return;
            }

            doubleBackToExitPressedOnce = true;

            showToast("Press back twice to exit");

            new Handler().PostDelayed(() =>
            {

                doubleBackToExitPressedOnce = false;
            }, 2000);
        }

        protected void setupView()
        {
#if UAT
            setTitleBarColor("#AA0000");

#endif
            /*
            var f = this.FindViewById(Resource.Id.content_frame);
            var n = this.FindViewById(Resource.Id.navigation);

            f.LayoutParameters.Height -= n.Height;
            f.requestLayout();*/
        }


        public void setTitleBarColor(String pColor)
        {
            

            var title = Window.FindViewById<View>(Resource.Id.action_bar);
            if (title != null)
            {
                title.SetBackgroundColor(Color.ParseColor(pColor));
            }
        }



        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == (int)Permissions.PERMISSIONS.SMS_PERMISSION_CODE)
            {

                if (grantResults.Length == 1 && grantResults[0] == Android.Content.PM.Permission.Granted)
                {
                    Log.i(TAG, "Received permissions for sms from user.");
                    SL.bus.post<PermissionUpdate>(new PermissionUpdate(Permissions.PERMISSIONS.SMS_PERMISSION_CODE, Permissions.ACCESS.GRANTED));
                }
                else
                {
                    Log.i(TAG, "No permission from user, for SMS");
                    SL.bus.post<PermissionUpdate>(new PermissionUpdate(Permissions.PERMISSIONS.SMS_PERMISSION_CODE, Permissions.ACCESS.DENIED));
                }
            }

            if (requestCode == (int)Permissions.PERMISSIONS.STORAGE_PERMISSION_CODE)
            {
                if (grantResults.Length == 1 && grantResults[0] == Android.Content.PM.Permission.Granted)
                {
                    Log.i(TAG, "Received permissions for storage from user.");
                    SL.bus.post<PermissionUpdate>(new PermissionUpdate(Permissions.PERMISSIONS.STORAGE_PERMISSION_CODE, Permissions.ACCESS.GRANTED));
                }
                else
                {
                    Log.i(TAG, "No permission from user, for stroage");
                    SL.bus.post<PermissionUpdate>(new PermissionUpdate(Permissions.PERMISSIONS.STORAGE_PERMISSION_CODE, Permissions.ACCESS.DENIED));
                }
            }

            if (Coordinator.get().inMasterMode())
            {

                if (requestCode == (int)Permissions.PERMISSIONS.ACTIVITY)
                {
                    if (grantResults.Length == 1 && grantResults[0] == Android.Content.PM.Permission.Granted)
                    {
                        Log.i(TAG, "Received permissions for activity monitoring");
                        SL.bus.post<PermissionUpdate>(new PermissionUpdate(Permissions.PERMISSIONS.ACTIVITY, Permissions.ACCESS.GRANTED));
                    }
                }
            }
        }

        private void setupProgressAndTimer()
        {
            progress = new Progress(this);
           }

        private void setupNavigation()
        {

            navigation = FindViewById<BottomNavigationView>(Resource.Id.navigation);

            var firstInit = navigation.Menu.Size() == 0;

            navigation.Menu.Clear();
            analyticsBadge = null;

            int menu = Resource.Menu.expertNavigation;

            if (SL.settings.inTeacherMode())
                menu = Resource.Menu.teacherNavigation;

            navigation.InflateMenu(menu);


            navigation.SelectedItemId = Resource.Id.menuDashboard;

            if (firstInit)
            {
                navigation.SetOnNavigationItemSelectedListener(this);
            }
            else
            {
                InvalidateOptionsMenu();
            }

            navigation.setVisible(optionsEnabled);
            updateAnalyticsAlertBadge(this.status);

            //navigation.getMenu().add(Menu.NONE, 1, Menu.NONE, "Home").setIcon(R.drawable.ic_home_black_24dp);
        }

        public void switchUserMode(int pItemID)
        {

            Log.d(TAG, "Switching user mode");

            //SL.storage.setBoolValue(Storage.SETTING_TEACHER_MODE, pItemID.Equals(Resource.Id.menuSwitchModeTeacher));

            setupNavigation();

            loadHomeFragment(true);
        }

        public BottomNavigationView getNavigation()
        {
            return navigation;
        }

        protected override void OnResume()
        {
            base.OnResume();

            if (SL.isInited() == false)
                return;

            try
            {
                MessagingCenter.Subscribe<Update>(this, "", receiveAllUpdates);
                MessagingCenter.Subscribe<CloudSettingsUpdate>(this, "", receiveEventUpdate);
                MessagingCenter.Subscribe<EventUpdate>(this, "", receiveEventUpdate);
                MessagingCenter.Subscribe<StatusUpdate>(this, "", receiveStatusUpdate);
                MessagingCenter.Subscribe<Authenticated>(this, "", receiveAuthentication);
                MessagingCenter.Subscribe<TransactionChanged>(this, "", receiveUpdate);

                this.progress.Start();
                this.progress.resume();

                if (this.status == null && SL.session.haveSession())
                    this.status = CloudEntity.getFreshest<Status>();

                updateAnalyticsAlertBadge(this.status);

                //_ = loadData();       

                SL.bus.post<ActivityStateChange>(new ActivityStateChange(true));
            } catch (Exception e)
            {
                Log.e(TAG, "Exception during resume (" + e.Message + ")", e);
            }

        }

        public void initSessionState(bool pReplaceCurrent = false)
        {

            if (Intent.HasExtra("fragment") && (lastHandledIntentAction == null || lastHandledIntentAction != Intent.Action))
            {
                lastHandledIntentAction = Intent.Action;
                var tag = Intent.GetStringExtra("fragment");
                Log.d(TAG, "Got intent with fragment loading intention (" + tag + ")");
                loadFragment(tag);
            }

        //    Users.syncLocalSettings();

            if (this.status == null)
                this.status = CloudEntity.getFreshest<Status>();

            if (active == null || pReplaceCurrent)
                this.loadHomeFragment(false, true);

            setOptionsVisible(true);
            updateAnalyticsAlertBadge(this.status);

            SL.bus.post<StatusLoadRequest>(new StatusLoadRequest(false));
            //_ = loadData();
        }

        public void initAuthState()
        {
            this.status = null;
            updateAnalyticsAlertBadge(null);
            setOptionsVisible(false);
            this.loadHomeFragment(false, true);
        }

        public bool IsServiceRunning(System.Type ClassTypeof)
        {
            ActivityManager manager = (ActivityManager)base.ApplicationContext.GetSystemService(Android.Content.Context.ActivityService);
            foreach (var service in manager.GetRunningServices(int.MaxValue))
            {
                if (service.Service.ShortClassName == ClassTypeof.ToString())
                {
                    return true;
                }
            }
            return false;
        }

        protected override void OnNewIntent(Android.Content.Intent intent)
        {
            base.OnNewIntent(intent);
            Intent = intent;
        }

        protected override void OnPause()
        {
            base.OnPause();

            SL.bus.post<ActivityStateChange>(new ActivityStateChange(false));

            MessagingCenter.Unsubscribe<Update>(this, "");
            MessagingCenter.Unsubscribe<CloudSettingsUpdate>(this, "");
            MessagingCenter.Unsubscribe<EventUpdate>(this, "");
            MessagingCenter.Unsubscribe<StatusUpdate>(this, "");
            MessagingCenter.Unsubscribe<Authenticated>(this, "");
            MessagingCenter.Unsubscribe<TransactionChanged>(this, "");

            this.progress.pause();
        }


        public void setOptionsVisible(bool pEnabled)
        {
            optionsEnabled = pEnabled;
            InvalidateOptionsMenu();
            this.navigation.setVisible(pEnabled);

            var layout = this.FindViewById<FrameLayout>(Resource.Id.content_frame);
            if (layout.LayoutParameters is MarginLayoutParams)
            {
                var parms = layout.LayoutParameters as MarginLayoutParams;
                parms.BottomMargin = pEnabled ? 56 : 0;
                layout.RequestLayout();
            }

        }

        public override bool OnPrepareOptionsMenu(IMenu menu)
        {
            //view.setVisible(optionsEnabled);

            menu.SetGroupVisible(Resource.Id.optionGroup, optionsEnabled);

            return base.OnPrepareOptionsMenu(menu);
        }
        

        protected async override void OnStart()
        {
            base.OnStart();
        }

        public void loadHomeFragment(bool pWithData, bool pCleanStack = false)
        {
            if (pCleanStack)
                fragments = new Dictionary<string, WeakReference<SLFragment>>();

            if (SL.session.haveSession() && SL.session.finishedSetup())
            {
                if (SL.settings.inTeacherMode())
                    loadFragment(TeacherFragment.TAG, pWithData, true);
                else
                    loadFragment(DashboardFragment.TAG, pWithData, true);
            }
            else
            {

                var destination = AuthFragment.TAG;

                if (SL.session.haveSession())
                    destination = SL.storage.getBoolValue(Storage.AGREED_TO_TERMS, false) ? SetupFragment.TAG : DisclaimerFragment.TAG;

                loadFragment(destination, false);                    
            }
        }

        public async void setupPermissions()
        {
            return;

            if (Dialogs.PermissionRequestDialog.needRequestSMSPermission(this) == false && Dialogs.PermissionRequestDialog.haveActivityPermission(this)==false) ///* || Dialogs.PermissionRequestDialog.haveStoragePermissions(this) == false*/)
            {
                Log.d(TAG, "Don't have necessary rights, asking for it");

                await new Dialogs.PermissionRequestDialog(this).Show();
            }

        

#if !UAT
            if (ViewUtils.batteryOptimizationTurnedOff())
            {
                var dialog = new ConfirmationDialog(this, "Whitelist Safeloop", "Safeloop needs to be whitelisted to reliably receive BG values without delay.");
                dialog.addNegativeButton();

                if (await dialog.Show())
                {
                    ViewUtils.startBatteryOptimizationActivity(this);
                }                    
            }
#endif
        }

        public override void OnRestoreInstanceState(Bundle savedInstanceState, PersistableBundle persistentState)
        {
            base.OnRestoreInstanceState(savedInstanceState, persistentState);
        }

        protected override void OnStop()
        {
            base.OnStop();
            // this.UnbindService(this.serviceConnection);

        }

        protected override void OnDestroy()
        {
            //  Log.init();
            fragments = null;
            base.OnDestroy();
        }

        private void setupFeedback()
        {
            //     feedback = new Feedback(this, FindViewById<LinearLayout>(Resource.Id.feedback));
        }

        public string idToTag(int pID)

        {
            switch (pID)
            {
                case Resource.Id.menuCare: return CareFragment.TAG;
                case Resource.Id.menuDashboard:

                    if (SL.settings.inTeacherMode())
                        return TeacherFragment.TAG;


                    return DashboardFragment.TAG;

                //                case Resource.Id.menuTreatment: return TreatmentFragment.TAG;
                case Resource.Id.menuAnalytics: return AnalyticsFragment.TAG;
                case Resource.Id.menuNotification: return EventFragment.TAG;
                //case Resource.Id.menuNightscout: return NightscoutFragment.TAG;
                case Resource.Id.menuLogs: return LogFragment.TAG;
                case Resource.Id.menuSettings: return SettingsFragment.TAG;
                    //       case Resource.Id.menuMaster: return MasterFragment.TAG;

            }

            return null;
        }

        public SLFragment createFragmentController(string pTAG)
        {


            if (pTAG.Equals(SetupFragment.TAG))
            {
                return new SetupFragment();
            }
            if (pTAG.Equals(AuthFragment.TAG))
            {
                return new AuthFragment();
            }

            if (pTAG.Equals(DisclaimerFragment.TAG))
            {
                return new DisclaimerFragment();
            }

            if (pTAG.Equals(TeacherFragment.TAG))
            {
                return new TeacherFragment();
            }

            if (pTAG.Equals(DashboardFragment.TAG))
            {
                return new DashboardFragment();
            }

            if (pTAG.Equals(TreatmentFragment.TAG))
            {
                return new TreatmentFragment();
            }

            if (pTAG.Equals(AnalyticsFragment.TAG))
            {
                return new AnalyticsFragment();
            }

            if (pTAG.Equals(EventFragment.TAG))
            {
                return new EventFragment();
            }

            if (pTAG.Equals(OptimizationFragment.TAG))
            {
                return new OptimizationFragment();

            }
            if (pTAG.Equals(TuningFragment.TAG))
            {
                return new TuningFragment();

            }
            if (pTAG.Equals(NightscoutFragment.TAG))
            {
                return new NightscoutFragment();
            }

            if (pTAG.Equals(LogFragment.TAG))
            {
                return new LogFragment();
            }

            if (pTAG.Equals(SettingsFragment.TAG))
            {
                return new SettingsFragment();
            }

            if (pTAG.Equals(CareFragment.TAG))
            {
                return new CareFragment();
            }
            return null;
        }


        public bool loadFragment(string pTAG, bool pLoadWithData = true, bool pRemoveCurrent = false, Object pData=null)
        {

            var removeCurrent = pRemoveCurrent;

            if (active != null && active.getTag() == pTAG)
            {
                return true;
            }

            var next = FragmentManager.FindFragmentByTag<SLFragment>(pTAG);

            if (next == null)
            {
                next = createFragmentController(pTAG);
                if (next == null)
                {
                    return false;
                }

                fragments[pTAG] = new WeakReference<SLFragment>(next, false);
            }

            var tr = FragmentManager.BeginTransaction();

            if (active != null)
            {
                if (removeCurrent || active.getTag() == OptimizationFragment.TAG)
                    tr.Remove(active);
                else
                    tr.Hide(active);
            }

            var freshlyAdded = false;

            if (FragmentManager.FindFragmentByTag(next.getTag()) == null)
            {
                next.EnterTransition = new Fade();
                if (active == null)
                {
                    tr.Replace(Resource.Id.content_frame, next, next.getTag());
                    freshlyAdded = true;
                }
                else
                {
                    tr.Add(Resource.Id.content_frame, next, next.getTag());
                    freshlyAdded = true;
                }
                /*
                if (pTAG!=DashboardFragment.TAG && pTAG!=OptimizationFragment.TAG)
                    tr.AddToBackStack("MAIN");
                */

            }
            else
            {
                tr.Show(next);
            }

            tr.Commit();

            FragmentManager.ExecutePendingTransactions();

         
            if (pLoadWithData && freshlyAdded && status != null && status.hasData())
            {
                try
                {
                    next.receiveUpdate(new StatusUpdate(this.status));
         
                }
                catch (Exception)
                {
                }
            }

            if (pData != null)
                next.loadData(pData);

            this.SupportActionBar.Title = next.getTitle();


            if (active != null)
            {
                active.UserVisibleHint = false;
            }

            next.UserVisibleHint = true;

            if (active!=null && isMainFragment(active.getTag())) 
                lastMainActive = active;

            active = next;
            return true;
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {

            int resource = Resource.Menu.expertHome;

            if (SL.settings.inTeacherMode())
                resource = Resource.Menu.teacherHome;

            MenuInflater.Inflate(resource, menu);

            return base.OnCreateOptionsMenu(menu);
        }

        private async Task askLogout()
        {
            var dialog = new ConfirmationDialog(this, "Logout", "Are you sure you want to logout?");
            dialog.addNegativeButton();

            if (await dialog.Show())
                logout();

        }

        private void logout()
        {
            try
            {
                SL.session.logout();
                this.status = null;
                lastMainActive = null;
                updateAnalyticsAlertBadge(null);
                setOptionsVisible(false);
                loadHomeFragment(false, true);

                cron.cleanDB();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Couldn't log out (" + e.Message + ")", e);
            }
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {

            if (item.ItemId.Equals(Resource.Id.menuAbout))
            {
                new AboutDialog(this).Show();
                return true;

            }
            if (item.ItemId.Equals(Resource.Id.menuLogout))
            {
                _ = askLogout();
                return true;
            }

            if (item.ItemId.Equals(Resource.Id.menuCare))
            {
                loadFragment(idToTag(item.ItemId));
            }

            else
            /*if (item.ItemId.Equals(Resource.Id.menuSwitchModeExpert) || item.ItemId.Equals(Resource.Id.menuSwitchModeTeacher))
            {
                switchUserMode(item.ItemId);
            }
            else*/
            {
                loadFragment(idToTag(item.ItemId));
            }

            navigation.Menu.SetGroupCheckable(0, false, true);

            return true;
        }
        public bool OnNavigationItemSelected(IMenuItem item)
        {
            /*      if (item.ItemId.Equals(Resource.Id.menuSwitchModeExpert) || item.ItemId.Equals(Resource.Id.menuSwitchModeTeacher))
                  {
                      switchUserMode(item.ItemId);
                  }
                  else*/
            {
                loadFragment(idToTag(item.ItemId));
            }

            return true;
        }

        public bool hasStatus()
        {
            return status != null;
        }

        public CloudSettings getCloudSettings()
        {
            if (this.cloudSettings == null)
            {
                this.cloudSettings = CloudSettings.get<CloudSettings>();
            }

            return this.cloudSettings;
        }

        public Status getStatus()
        {
            return status;
        }

        public void removeFragment(string pTag)
        {
            fragments.Remove(pTag);
        }

        
      //  [Subscribe(Priority = 9, Mode = 1)]
        public async void receiveAllUpdates(Update pUpdate)
        {
            this.RunOnUiThread(() =>
            {
                SLFragment fragment;

                foreach (var key in fragments.Keys)
                {

                    if (fragments[key].TryGetTarget(out fragment) != false && fragment.Activity != null)
                    {
                        fragment.receiveUpdate(pUpdate);
                    }
                }
            });
        }

        
        public async void receiveEventUpdate(CloudSettingsUpdate pUpdate)
        {
            cloudSettings = pUpdate.get();
        }


        public async void receiveEventUpdate(EventUpdate pUpdate)
        {
            this.RunOnUiThread(() => { 
            if (pUpdate.get() is ExecutionEvent && pUpdate.get().state.Equals(Event.STATE.PENDING))
            {
                this.showToast("Executing in background", ViewUtils.ATTENTION_LEVEL.OK);
            }
            });
        }

        public async void receiveStatusUpdate(StatusUpdate pUpdate)
        {
            this.RunOnUiThread(() =>
            {
                this.status = pUpdate.get();
                this.progress.handleDataUpdate(pUpdate);
                updateAnalyticsAlertBadge(this.status);
            });
        }

        private void updateAnalyticsAlertBadge(Status pStatus)
        {
            if (navigation == null)
                return;

            var analyticsTab = navigation.FindViewById<ViewGroup>(Resource.Id.menuAnalytics);
            if (analyticsTab == null)
                return;

            bool showAlert = pStatus != null && pStatus.hasAnalyticsAgeAlert();
            if (!showAlert)
            {
                if (analyticsBadge != null)
                    analyticsBadge.Visibility = ViewStates.Gone;
                return;
            }

            if (analyticsBadge == null)
            {
                analyticsBadge = LayoutInflater.From(this).Inflate(Resource.Layout.badge, analyticsTab, false);
                var badgeText = analyticsBadge.FindViewById<TextView>(Resource.Id.notificationsBadgeTextView);
                if (badgeText != null)
                {
                    badgeText.Text = "!";
                    badgeText.SetTypeface(badgeText.Typeface, Android.Graphics.TypefaceStyle.Bold);
                    badgeText.SetTextSize(Android.Util.ComplexUnitType.Dip, 11);
                }
                analyticsTab.AddView(analyticsBadge);
            }

            analyticsBadge.Visibility = ViewStates.Visible;
        }

        public async void receiveAuthentication(Authenticated pUpdate)
        {

            this.RunOnUiThread(() => { 
            if (pUpdate.isAuthenticated())
                startBackgroundService();
            });
            //Log.d(TAG, "User authentificated, now initing MainActivity state");
            // _ = initializeState();
        }

        public void startBackgroundService()
        {

            if (SL.session.haveSession() == false)
                return;

            var bsIntent = new Android.Content.Intent(Application.Context, typeof(BackgroundService));

            bsIntent.PutExtra(BackgroundService.COMMAND_KEY, BackgroundService.COMMAND_START);

            StartForegroundService(bsIntent);
        }
        /*
 public void updateAttentionBadges()
 {
     setAlertBadgeForFrom(dashboardBadge, DashboardFragment.TAG);
     setAlertBadgeForFrom(notificationBadge, EventFragment.TAG);
 }

 private void setAlertBadgeForFrom(View pView, string pFragmentTAG)
 {

     if (fragments == null || fragments.ContainsKey(pFragmentTAG) == false || pView == null)
     {
         return;
     }

     SLFragment fragment;
     int alerts = 0;

     if (fragments[pFragmentTAG].TryGetTarget(out fragment) != false)
     {
         alerts = fragment.getAlerts();
     }
     var nBadge = pView.FindViewById<TextView>(Resource.Id.notificationsBadgeTextView);
     if (nBadge != null)
         nBadge.Text = alerts.ToString();

     pView.Visibility = alerts == 0 ? ViewStates.Gone : ViewStates.Visible;
 }

*/

        public void receiveUpdate(TransactionChanged pUpdate)
        {
            this.RunOnUiThread(() => { 
            if (pUpdate.getTransaction().wasSuccess())
            {
                showToast(string.Format("{0}, was successful", pUpdate.getEvent().getDescription()), ViewUtils.ATTENTION_LEVEL.OK);
            }
            else
            {
                showToast("Error during background execution\nPlease check notifications page", ViewUtils.ATTENTION_LEVEL.ALERT);
            }
            });

        }

        public bool IsPlayServicesAvailable()
        {
            int resultCode = GoogleApiAvailability.Instance.IsGooglePlayServicesAvailable(this);
            string msgText = "";

            if (resultCode != ConnectionResult.Success)
            {
                if (GoogleApiAvailability.Instance.IsUserResolvableError(resultCode))
                    msgText = GoogleApiAvailability.Instance.GetErrorString(resultCode);
                else
                {
                    msgText = "This device is not supported";
                    Finish();
                }
                return false;
            }
            else
            {
                msgText = "Google Play Services is available.";
                return true;
            }
        }

        protected override void OnActivityResult(int requestCode, Android.App.Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);

            if (resultCode != Android.App.Result.Ok)
            {
                return;
            }

            switch (requestCode)
            {
                case REQUEST_ACTIVITY_REQUESTCODE_ERROR_NOTIFICATION:

                    Android.Net.Uri ring = (Android.Net.Uri)data.GetParcelableExtra(RingtoneManager.ExtraRingtonePickedUri);
                    break;
            }
        }

        public void showToast(string pMessage, ViewUtils.ATTENTION_LEVEL pLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL)
        {
            RunOnUiThread(() =>
            {
                var toast = Toast.MakeText(this, pMessage, ToastLength.Long);
                toast.View.updateAttentionLevel(pLevel);
                toast.Show();
            });
        }

        public T spawnEvent<T>(DateTimeOffset? pOptionalDateIndiciation = null) where T : Event, new()
        {
            return Event.spawnFromStatus<T>(this.getStatus(), pOptionalDateIndiciation);
        }

        public void showKeyboard()
        {
            var imm = ((InputMethodManager)base.GetSystemService(Android.Content.Context.InputMethodService));
            // imm.ShowSoftInput(this.FindViewById(Resource.Id.content_frame), ShowFlags.Implicit);
            //imm.ToggleSoftInput(InputMethodManager.ShowImplicit, 0);
            imm.ToggleSoftInput(Android.Views.InputMethods.ShowFlags.Implicit, 0);
        }

        public void requestFocus()
        {
            this.FindViewById(Resource.Id.content_frame).RequestFocus();
        }

        public void hideKeyboard()
        {
            var imm = ((InputMethodManager)base.GetSystemService(Android.Content.Context.InputMethodService));

            if (this.CurrentFocus != null)
                imm.HideSoftInputFromWindow(this.CurrentFocus.WindowToken, HideSoftInputFlags.None);
            else
                imm.HideSoftInputFromWindow(this.getWindowToken(), HideSoftInputFlags.None);
            //imm.HideSoftInputFromWindow(0, HideSoftInputFlags.ImplicitOnly);
        }

        public bool inMasterMode()
        {
            return SL.storage.getDeviceID().Equals(this.getCloudSettings().masterDeviceID);
        }

        public Loop.SafePump getPump()
        {
            throw new NotImplementedException();
        }

        public Loop.LoopRunner getLoopRunner()
        {
            throw new NotImplementedException();
        }

        public iLoopInterface getLoopInterface()
        {
            return null;
        }
    }
}

