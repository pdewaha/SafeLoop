using Android.Views;
using Android.Widget;
using Java.Interop;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
 
//using Android.Support.V4.Widget;
using Android.App;
using Android.Content;
using Android.OS;
using System.Threading.Tasks;
using SafeLoop.Droid.Dialogs;
using SafeLoop.Common;
using AndroidX.SwipeRefreshLayout.Widget;

namespace SafeLoop.Droid
{
    public abstract class SLFragment : Fragment //Android.Support.V4.App.
    {
        public static string TAG = nameof(SLFragment);

        protected List<viewController> subController;
        // private bool isBackendBusy;
        //private DateTimeOffset backendBusySince;
        private bool rendered;
        protected SwipeRefreshLayout refresh;
        public SLFragment()
        {
            subController = new List<viewController>();
        }

        public void think(bool pEnabled)
        {
            if (this.Activity!=null && (this.Activity as MainActivity).progress?.bar != null)
                (this.Activity as MainActivity).progress.bar.Indeterminate = pEnabled;
        }

        public override void OnDetach()
        {
            (this.Activity as MainActivity).removeFragment(this.getTag());
            base.OnDetach();
        }
        public abstract string getTag();


        public virtual void loadData(Object pData)
        {

        }

        public abstract string getTitle();

        public void resetAlerts()
        {
            foreach (var item in subController)
            {
                item.resetAlerts();
            }
        }
        public override void OnStart()
        {
            base.OnStart();

        }

        public override void OnStop()
        {
            base.OnStop();

        }

        public virtual async Task<bool> showDialog(Dialog<bool> pDialog)
        {
         
            return await pDialog.Show();                
         /*
            if (pDialog is InstructionsDialog && PermissionRequestDialog.needRequestSMSPermission(this.Activity) == false)
            {
                if (await new PermissionRequestDialog(this.Activity).Show())
                {
                    await Task.Delay(1500);
                    await pDialog.Show();
                    return true;
                }
            } else
                return await pDialog.Show();

            return false;*/
        }

        public override void OnResume()
        {
            base.OnResume();
            //  SL.bus.register(this);

            foreach (var item in subController)
            {
                item.OnResume();
            }

        }

        public override void OnPause()
        {
            base.OnPause();
            // SL.bus.unregister(this);
        }

        public virtual int getAlerts()
        {
            int alerts = 0;
            foreach (var item in subController)
            {
                alerts = item.getAlerts();
            }

            return alerts;
        }

        public T AddController<T>(int pResource, viewController pController) where T : class
        {
            pController.setContext(this, View.FindViewById(pResource));
            subController.Add(pController);
            return pController as T;
        }

        public T AddController<T>(int pResource) where T : viewController, new()
        {
            return AddController<T>(pResource, new T() as viewController);
        }

        public virtual void receiveUpdate(Update pUpdate)
        {


            viewController lastExecutedController = null;

            try
            {
                foreach (var item in subController)
                {
                    lastExecutedController = item;
                    item.receiveUpdate(pUpdate);
                }
            }

            catch (Exception e)
            {
                Log.e(TAG, "Had error during subController (" + lastExecutedController.GetType().Name + ") update receival (" + e.Message + ")", e);
            }

            /*
            if (pUpdate is AAPSBusyIndicator)
            {

                var isBusy = (pUpdate as AAPSBusyIndicator).isBusy();

                if (isBackendBusy == false && isBusy)
                {
                    backendBusySince = DateTimeOffset.Now;
                }

                Log.i(TAG, "Putting backend in busy mode (" + isBusy.ToString() + ")");

                isBackendBusy = isBusy;
            }*/

        }

       
        public Status getStatus()
        {
            return (Activity as MainActivity).getStatus();
        }

        public CloudSettings getCloudSettings()
        {
            return (Activity as MainActivity).getCloudSettings();
        }

        public bool hasStatus()
        {
            return (Activity as MainActivity).hasStatus();
        }

        public bool isInstructionSystemAvailable(bool pInformUser = false)
        {/*
            if (isBackendBusy)
            {
                Log.d(TAG, "BackendService busy, can't invoke new commands");
                showToast("Busy contacting AAPS for last commands", ViewUtils.ATTENTION_LEVEL.WARNING);
                return false;
            }
            */
            if (Android.Provider.Settings.Global.GetInt(Activity.ContentResolver, Android.Provider.Settings.Global.AirplaneModeOn) != 0)
            {
                Log.d(TAG, "Airplane mode on");
                showToast("Can't send SMS due to Airplane mode", ViewUtils.ATTENTION_LEVEL.WARNING);
                return false;
            }

            return true;
        }
        public override void OnDestroy()
        {
            base.OnDestroy();
        }


        public override void OnDestroyView()
        {

            base.OnDestroyView();

        }

        public void showToast(string pMessage, ViewUtils.ATTENTION_LEVEL pLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL)
        {
            if (Activity != null)
            {
                (Activity as MainActivity).showToast(pMessage, pLevel);
            }
        }

        protected void updateText(int pID, double? pValue, string pFormat = "{0:0.##}")
        {
            if (pValue.HasValue)
            {
                updateText(pID, string.Format(pFormat, pValue.Value));
            }
            else
            {
                updateText(pID, "-");
            }
        }

        public void setRendered(bool pRendered)
        {
            rendered = pRendered;
        }

        public bool isRendered()
        {
            return rendered;
        }

        public CheckBox addCheckBoxHandler(int pResourceID, Action<CheckBox, bool> pCB)
        {
            var cb = View.FindViewById<CheckBox>(pResourceID);
            if (cb == null)
            {
                return null;
            }

            cb.CheckedChange += (sender, e) =>
            {
                pCB((sender as CheckBox), e.IsChecked);
            };

            return cb;
        }

        public virtual void onReAppear()
        {

        }

        public override bool UserVisibleHint
        {
            get
            {
                return base.UserVisibleHint;
            }
            set
            {
                base.UserVisibleHint = value;
                if (value)
                {
                    onReAppear();
                }
            }
        }

        public void setVisibile(int pResource, bool pVisible)
        {
            var v = View.FindViewById<View>(pResource);
            if (v != null)
            {
                v.Visibility = pVisible ? ViewStates.Visible : ViewStates.Gone;
            }
        }

        protected void updateText(int pID, int? pValue, string pFormat)
        {
            updateText(pID, (double?)pValue, "{0:0}");
        }

        protected void updateAge(int pID, int pUnitID, TimeSpan? pValue)
        {
            if (pValue.HasValue)
            {
                updateText(pUnitID, CommonUtils.TimeSpanToStringUnit(pValue));
            }

            updateText(pID, CommonUtils.TimeSpanToStringValue(pValue));
        }

        public void turnOffRefresher()
        {
            if (refresh != null && refresh.Refreshing)
                refresh.Refreshing = false;
        }

        public void setupSwipeRefresh(int pID, Action pCB, bool pAutoCloseRefresh=true)
        {
            refresh = this.View.FindViewById<AndroidX.SwipeRefreshLayout.Widget.SwipeRefreshLayout>(pID);

            if (refresh == null)
                return;

            var weakTarget = new WeakReference<SLFragment>(this);

            refresh.Refresh += async (sender, e) =>
                    {
                        if (weakTarget.TryGetTarget(out SLFragment target))
                        {
                            pCB();

                            if (pAutoCloseRefresh)
                                turnOffRefresher();
                        }
                    };

        }


        protected void updateText(int pID, string pText)
        {
            var v = View.FindViewById<TextView>(pID);
            if (v != null)
            {
                v.Text = pText != null ? pText : "-";
            }
        }

    }
}