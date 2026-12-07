using Android.OS;
//using Android.Support.V4.Widget;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class TuningFragment : SLFragment
    {

        public new static string TAG = nameof(TuningFragment);

        public override string getTag() { return TAG; }

        private Tuning optimizations;
        private bool configured;

        public override string getTitle()
        {
            return "Tuning";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            configured = false;
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);



            this.View.FindViewById<Button>(Resource.Id.tfRefreshButton).Click += invokeRefresh;

            this.setupSwipeRefresh(Resource.Id.protocolSwipeRefresh, async () => {
                await this.load();
                this.refresh();
            });

            refreshFragment();
        }

        private void invokeRefresh(object sender, EventArgs e)
        {
            SL.eventMng.execute(new EventRequestOptimizer().createNew(Event.SOURCE.HUMAN));
        }

        public override int getAlerts()
        {
            return 0;// return (int)SL.storage.getIntValue(Storage.STORAGE_UNREAD_EVENT, 0);
        }

        public async Task load()
        {
            try
            {                        
                this.optimizations = await Tuning.fetch<Tuning>();
                if (this.optimizations.optimizations.Count() == 0)
                    this.showToast("No recommandations for the moment");
            } catch (Exception e)
            {
                Log.e(TAG, "Had error during fetch of events ("+e.Message+")", e);
                (this.Activity as MainActivity).showToast("Couldn't load data from the cloud", ViewUtils.ATTENTION_LEVEL.WARNING);
            }
        }

        private void refresh()
        {
            var header = this.View.FindViewById<TextView>(Resource.Id.tfTuningDate);

            if (this.optimizations != null)
                header.setHTMLWithFading(String.Format("Recommandations <i>{0}</i>", CommonUtils.getPrettyDateDelta(this.optimizations.datetime)), null, false);
            else
                header.Text = "No recommandations yet";

            establishGlyco(this.View.FindViewById<LinearLayout>(Resource.Id.tfGlycogen));
            establishBasal(this.View.FindViewById<LinearLayout>(Resource.Id.tfBasal));
            establishInsulin(this.View.FindViewById<LinearLayout>(Resource.Id.tfInsulin));
            establishCarbs(this.View.FindViewById<LinearLayout>(Resource.Id.tfCarbs));

            configured = true;
        }

        protected List<Optimization> getOfType(Optimization.TYPE pType)
        {
            return this.optimizations!=null &&  this.optimizations.optimizations.ContainsKey((int)pType) ? this.optimizations.optimizations[(int)pType] : new List<Optimization>();
        }


        private double getRelevantItemsCount(Optimization.TYPE pType)
        {
            var items = getOfType(pType);

            var valid = 0;
            foreach (var item in items)
                if (item.getPercentageOff() > 20)
                    valid++;

            return valid;
        }

        private void setDetailsFor(LinearLayout pParent, Optimization.TYPE pType)
        {
            setDetails(string.Format("{0:##0}/{1:##0} worth", getRelevantItemsCount(pType), getOfType(pType).Count()), pParent);
            
        }
        private void setButton(Optimization.TYPE pType, LinearLayout pParent)
        {
            if (configured)
                return;

            var button = pParent.FindViewById<Button>(Resource.Id.tsButton);
            button.Click += (object sender, EventArgs e) =>
            {
                (this.Activity as MainActivity).loadFragment(OptimizationFragment.TAG, false, false, pType);
            };
        }


        protected void establishGlyco(LinearLayout pParent)
        {

            pParent.setVisible(getOfType(Optimization.TYPE.GLYCOGEN).Count() > 0);

            setTitle("Glycogen", pParent);
            setDetailsFor(pParent, Optimization.TYPE.GLYCOGEN);
            setButton(Optimization.TYPE.GLYCOGEN, pParent);


        }

        protected void establishBasal(LinearLayout pParent)
        {

            pParent.setVisible(getOfType(Optimization.TYPE.BASAL).Count() > 0);
            
            setTitle("Basal", pParent);
            setDetailsFor(pParent, Optimization.TYPE.BASAL);
            setButton(Optimization.TYPE.BASAL, pParent);
        }

        protected void establishInsulin(LinearLayout pParent)
        {
            pParent.setVisible(getOfType(Optimization.TYPE.INSULIN_SENSITIVITY).Count() + getOfType(Optimization.TYPE.INSULIN_PEAKTIME).Count() + getOfType(Optimization.TYPE.INSULIN_HALFTIME).Count() > 0);

            setTitle("Insulin", pParent);
            setButton(Optimization.TYPE.INSULIN_SENSITIVITY, pParent);
        }

        protected void establishCarbs(LinearLayout pParent)
        {
            pParent.setVisible(false);
         //   pParent.setVisible(getOfType(Optimization.TYPE.INSULIN_SENSITIVITY).Count() + getOfType(Optimization.TYPE.INSULIN_PEAKTIME).Count() + getOfType(Optimization.TYPE.INSULIN_HALFTIME).Count() > 0);

            setTitle("Carbohydrates", pParent);
            //setButton(pParent, Optimization.TYPE.INSULIN_SENSITIVITY);
            //setDetailsFor(pParent, Optimization.TYPE.CARB);
        }

        private void setTitle(string pTitle, LinearLayout pParent)
        {
            pParent.FindViewById<TextView>(Resource.Id.tsTitle).Text = pTitle;
        }

        private void setDetails(string pTitle, LinearLayout pParent)
        {
            pParent.FindViewById<TextView>(Resource.Id.tsDetails).Text = pTitle;
        }

        private void enableClick(bool pEnable, LinearLayout pParent)
        {
            var button = pParent.FindViewById<Button>(Resource.Id.tsTitle);
            /*if (button.HasOnClickListeners()==false)
                button.SetOnClickListenerHasOnClickListeners = pTitle;*/
        }


        public override void onReAppear()
        {
            base.onReAppear();

            refreshFragment();
        }
        
        public async override void OnResume()
        {

            base.OnResume();
           // refreshFragment();
           
        }

        private async void refreshFragment()
        {
            if (true)
            {
                await this.load();
                this.refresh();
            }
            else
                refresh();
        }

        public override void receiveUpdate(Update pUpdate)
        {
            /*if (pUpdate is EventUpdate && (pUpdate as EventUpdate).get() is Event)
                deprecated = true;*/
        }

        public async override void OnStart()
        {
            base.OnStart();
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {

            var ignored = base.OnCreateView(inflater, container, savedInstanceState);
            var view = inflater.Inflate(Resource.Layout.TuningFragment, null);
            var table = view.FindViewById<ListView>(Resource.Id.OptimizationView);

       
            return view;
        }


    }
}