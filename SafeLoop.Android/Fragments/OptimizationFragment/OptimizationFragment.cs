using Android.OS;
//using Android.Support.V4.Widget;
using Android.Views;
using Android.Widget;
using OxyPlot.Xamarin.Android;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class OptimizationFragment : SLFragment
    {

        public new static string TAG = nameof(OptimizationFragment);

        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Tuning - " + this.type.ToString();
        }

        bool deprecated;
        private CheckBox logFilterHuman;
        private CheckBox logFilterAPS;

        private ArrayAdapter<Optimization> itemsAdapter;

        private Tuning optimizations;

        private List<Optimization> items;
        private Optimization.TYPE type;

        DateTimeOffset? lastVisit;

        private PlotView plotView;
        private VizTuning controller;

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            deprecated = true;
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            logFilterHuman = View.FindViewById<CheckBox>(Resource.Id.eventHuman);
            logFilterAPS = View.FindViewById<CheckBox>(Resource.Id.eventAPS);

            addCheckBoxHandler(Resource.Id.eventHuman, filterChecked);
            addCheckBoxHandler(Resource.Id.eventAPS, filterChecked);

       //     logFilterHuman.setVisible(false);
         ///   logFilterAPS.setVisible(false);

            this.setupSwipeRefresh(Resource.Id.protocolSwipeRefresh, async () => {
                await this.load();
                this.displayEvents();
            });

            controller = new VizTuning();
            controller.init();

            plotView = this.View.FindViewById<PlotView>(Resource.Id.tuningPlot);
            plotView.Model = controller.getModel();

        }
     
        public override void loadData(Object pData)
        {
            type = (Optimization.TYPE) pData;
        }

        public void filterChecked(CheckBox pCB, bool pIsChecked)
        {
            this.displayEvents();
        }

        public override int getAlerts()
        {
            return 0;// return (int)SL.storage.getIntValue(Storage.STORAGE_UNREAD_EVENT, 0);
        }

        public DateTimeOffset? getLastVisit()
        {
            return lastVisit;
        }
        public async Task load()
        {
            try
            {                        
                this.optimizations = await Tuning.getOrFetch<Tuning>();
                if (this.optimizations.optimizations.Count() == 0)
                    this.showToast("No recommandations for the moment");
            } catch (Exception e)
            {
                Log.e(TAG, "Had error during fetch of events ("+e.Message+")", e);
                (this.Activity as MainActivity).showToast("Couldn't load data from the cloud", ViewUtils.ATTENTION_LEVEL.WARNING);
            }
        }

        private void calculateDisplayEvents()
        {

            items = new List<Optimization>();

            if (optimizations != null)
            {
                foreach (var item in this.optimizations.optimizations)
                    items.AddRange(item.Value);

                items = items.Where(x=>x.samples>0 && x.source==this.type).OrderBy(x => x.hour ?? 0d).ToList();
            }
        }

        private void displayEvents()
        {
            calculateDisplayEvents();

            lastVisit = SL.storage.GetDateTimeValue(Storage.STORAGE_LAST_TUNING_VISIT, DateTimeOffset.UtcNow);
            SL.storage.setDate(Storage.STORAGE_LAST_TUNING_VISIT, DateTimeOffset.UtcNow);
            
            deprecated = false;
            refreshList();
        }

        private void refreshList()
        {
            itemsAdapter.Clear();
            itemsAdapter.AddAll(items);
            itemsAdapter.NotifyDataSetChanged();

            this.controller.loadData(items);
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
            if (deprecated)
            {
                await this.load();
                this.displayEvents();
            }
            else
                refreshList();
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
            var view = inflater.Inflate(Resource.Layout.OptimizationFragment, null);
            var table = view.FindViewById<ListView>(Resource.Id.OptimizationView);

            itemsAdapter = new OptimizationAdapter(Context, this, new List<Optimization>());
            table.Adapter = itemsAdapter;

            table.ItemClick += async (s, e) =>
            {

///                await new EventDetailDialog(Activity, items[e.Position].normalize<Event>() as Event).Show();
            };


            return view;
        }


    }
}