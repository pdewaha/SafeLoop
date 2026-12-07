using System;
using System.Threading.Tasks;
using Android.Graphics;
using Android.OS;
//using Android.Support.V4.Widget;
using Android.Views;
using Android.Widget;
using BCL.Common;
using SafeLoop.BCL;
using SafeLoop.BCL.Messages;
 
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Dialogs;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    public class DashboardFragment : SLFragment, NativeToolTipsManager.ITipListener
    {
        public new static string TAG = nameof(DashboardFragment);


        protected bool profileSwitchActive;
        protected bgHeaderController bgHeader;
        protected warningAlertsController alertController;
        protected Timer timer;
        protected NativeToolTipsManager toolTipsManager;
        protected bool tipShowing;
        protected bool tipsBlocked;

        public enum TIPS
        {
            NONE = 0,
            BG = 1,
            AGE = 2,
            CARBS = 3,
            BOLUS = 4
        };


        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Dashboard";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            profileSwitchActive = false;

            timer = new Timer("DashboardAge", this.Activity, () =>
            {

                refreshDataAge(false);
            }, BCL.Settings.DASHBOARD_AGECLOCK_UPDATE_INTERVAL);

            toolTipsManager = new NativeToolTipsManager(this);

            tipShowing = false;
        }

        public override void OnResume()
        {
            base.OnResume();

            Log.d(TAG, "onResume");

            timer.start();

            (this.Activity as MainActivity).setOptionsVisible(true);

            verifiyLoadingDisclaimer();
            verifyPlatformState();

        }

        protected void verifiyLoadingDisclaimer()
        {
            if (this.getStatus() == null || this.getStatus().datetime < DateTimeOffset.UtcNow.AddMinutes(-21))
                showAwait(true);
            else
                showAwait(false);
        }

        protected async void verifyPlatformState()
        {/*
            var state = PlatformState.get<PlatformState>(null);

            if (state != null)
                state.invokeNecessaryDialog(this.Activity, true, true);
            */
        }


        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);

            if (pUpdate is PlatformStateUpdate)
            {
                verifyPlatformState();
            }

            if (pUpdate is NightscoutFetcherUpdate)
            {
                var nsUpdate = pUpdate as NightscoutFetcherUpdate;

                if (nsUpdate.isFinished())
                    showAwait(false);


                if (this.getStatus() == null || this.getStatus().getAge().Value.TotalMinutes > 11)
                    showAwait(true);

            }

            if (pUpdate is StatusUpdate && this.getStatus().datetime < DateTimeOffset.UtcNow.AddMinutes(-11))
            {
                showAwait(true);
                //showTips();
            }

            if (pUpdate is StatusUpdate && this.getStatus().datetime > DateTimeOffset.UtcNow.AddMinutes(-6))
            {
                showAwait(false);
            }

        }


        public void showAwait(bool pEnabled)
        {
            var view = this.View.FindViewById<TextView>(Resource.Id.AwaitingDataText);

            if (pEnabled)
            {
/*
                if (NightscoutFetcher.isBusy())
                {
                    think(true);
                    view.Text = "Importing data";
                }
                else
                    view.Text = "Awaiting data";
*/

                view.setVisible(true);
            }
            else
            {
                think(false);
                view.setVisible(false);
            }

        }

        public void refreshDataAge(bool pForceBlink = true)
        {
            this.turnOffRefresher();

            foreach (var item in subController)
                item.timerUpdate();
        }

        public override void OnStart()
        {
            base.OnStart();

        }

        public override void OnPause()
        {
            base.OnPause();
            timer.stop();

        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.DashboardFragment, null);
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            bgHeader = AddController<bgHeaderController>(Resource.Id.bgHeader);

            AddController<analyticsPreviewController>(Resource.Id.analyticsPreview);
#if UAT
            AddController<metaProfilesController>(Resource.Id.metaProfiles);
#endif
            AddController<chartController>(Resource.Id.bgChart);
            AddController<ProfileController>(Resource.Id.ProfileHeader);

            AddController<activeDeferredController>(Resource.Id.activeDeferred);
            AddController<lastTreatmentController>(Resource.Id.lastTreatment);

            this.alertController = AddController<warningAlertsController>(Resource.Id.stopAllInsulin);

            AddController<targetController>(Resource.Id.stopAllInsulin);

            setupSwipeRefresh(Resource.Id.dashboardSwipeRefresh, async () =>
            {
                SL.bus.post<StatusLoadRequest>(new StatusLoadRequest(true));
            });

        }

        protected void showTips()
        {
            try
            {
                if (tipShowing)
                    return;

                var next = (int)SL.storage.getIntValue(Storage.TIP_TRACKER, 0) + 1;
                //next = 1;

                if (Enum.IsDefined(typeof(TIPS), next) == false)
                    return;

                switch ((TIPS)next)
                {

                    case TIPS.BG:
                        showTip((TIPS)next, Resource.Id.dbBGBox, "Your bloodglucose value", NativeToolTip.AlignLeft);
                        break;

                    case TIPS.AGE:
                        showTip((TIPS)next, Resource.Id.dbAgeBox, "Indicates the age of your data", NativeToolTip.AlignRight);
                        break;

                    case TIPS.CARBS:
                        showTip((TIPS)next, Resource.Id.LastCarbsInfo, "Shows your last carbs", NativeToolTip.AlignCenter);
                        break;

                    case TIPS.BOLUS:
                        showTip((TIPS)next, Resource.Id.LastBolusInfo, "Tap on bubbles for actions", NativeToolTip.AlignRight);
                        break;

                }
            }
            catch (Exception e)
            {

            }
        }

        private void showTip(TIPS pTip, int pResource, string pText, int pAlign = NativeToolTip.AlignCenter)
        {
            var tipBuilder = new NativeToolTip.Builder(
                                       this.Activity,
                                       this.View.FindViewById(pResource),
                                       this.Activity.FindViewById<RelativeLayout>(Resource.Id.dashboardIndicators),
                                       pText,
                                       NativeToolTip.PositionBelow);

            tipBuilder.SetAlign(pAlign);   /* arrow align */

            SL.storage.setIntValue(Storage.TIP_TRACKER, (int)pTip);

            tipBuilder.SetBackgroundColor(Color.ParseColor("#3333AA"));
            tipBuilder.SetTextSize(16);
            tipBuilder.SetTextColor(Color.ParseColor("#EEEEEE"));

            tipShowing = true;
            toolTipsManager.Show(tipBuilder.Build());
        }

        public override async Task<bool> showDialog(Dialog<bool> pDialog)
        {
            this.toolTipsManager.Clear();
            tipsBlocked = true;
            return await base.showDialog(pDialog);
        }


        void NativeToolTipsManager.ITipListener.OnTipDismissed(View p0, int pAnchor, bool pByUser)
        {
            tipShowing = false;

            if (tipsBlocked==false)
                showTips();
        }
    }
}