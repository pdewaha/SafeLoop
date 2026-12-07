using Android.OS;
//using Android.Support.V4.Widget;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class EventFragment : SLFragment
    {

        public new static string TAG = nameof(EventFragment);

        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Protocol";
        }

        bool deprecated;
        private CheckBox logFilterHuman;
        private CheckBox logFilterAPS;

        private ArrayAdapter<Event> itemsAdapter;

        private Dictionary<string, Event> events;

        private List<Event> items;

        DateTimeOffset? lastVisit;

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

            this.setupSwipeRefresh(Resource.Id.protocolSwipeRefresh, async () => {
                await this.loadEvents();
                this.displayEvents();
            });
        }

        public void filterChecked(CheckBox pCB, bool pIsChecked)
        {
            this.displayEvents();
        }

        public override int getAlerts()
        {
            return (int)SL.storage.getIntValue(Storage.STORAGE_UNREAD_EVENT, 0);
        }

        public DateTimeOffset? getLastVisit()
        {
            return lastVisit;
        }

        public async Task loadEvents()
        {
            try
            {
                ICloudQuerySnapshot evts = null;

                if (this.events == null)
                    this.events = new Dictionary<string, Event>();

                var temp = await CloudSettings.fetch<CloudSettings>(null, false);

                if (this.events == null || this.events.Count == 0)
                    evts = await SL.fs.store.GetCollection("Events").GetDocument(SL.session.getSessionID()).GetCollection("history").OrderBy("datetime", true).LimitTo(30).GetDocumentsAsync(CloudSource.Server);
                else
                {
                    var datetime = this.events.Where(x => x.Value.hasTransaction() == false || x.Value.isFinished()).Max(x => x.Value.getDate()).AddMinutes(-10);
                    evts = await SL.fs.store.GetCollection("Events").GetDocument(SL.session.getSessionID()).GetCollection("history").WhereGreaterThan("datetime", datetime).OrderBy("datetime", true).LimitTo(30).GetDocumentsAsync(CloudSource.Server);
                }

                if (evts == null)
                    return;

                foreach (var e in Event.normalizeEvents(evts.ToEntities<Event>()))
                    if (this.events.ContainsKey(e.id) == false)
                        this.events.Add(e.id, e);
                    else
                        this.events[e.id] = e;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during fetch of events (" + e.Message + ")", e);
                (this.Activity as MainActivity).showToast("Couldn't load data from the cloud", ViewUtils.ATTENTION_LEVEL.WARNING);
                this.events = new Dictionary<string, Event>();
            }
        }

        private void calculateDisplayEvents()
        {
            if (events != null)
                items = this.events.Values.Where(x => x.source != ((logFilterAPS.Checked == false) ? Event.SOURCE.APS : 0) && x.source != ((logFilterHuman.Checked == false) ? Event.SOURCE.HUMAN : 0)).OrderByDescending(x => x.datetime).ToList();
            else
                items = new List<Event>();
        }

        private void displayEvents()
        {
            calculateDisplayEvents();

            lastVisit = SL.storage.GetDateTimeValue(Storage.STORAGE_LAST_EVENT_VISIT, DateTimeOffset.Now);
            SL.storage.setDate(Storage.STORAGE_LAST_EVENT_VISIT, DateTimeOffset.Now);
            SL.storage.setIntValue(Storage.STORAGE_UNREAD_EVENT, 0);
            deprecated = false;
            refreshList();
        }

        private void refreshList()
        {
            itemsAdapter.Clear();
            itemsAdapter.AddAll(items);
            itemsAdapter.NotifyDataSetChanged();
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
                await this.loadEvents();
                this.displayEvents();
            }
            else
                refreshList();
        }

        public override void receiveUpdate(Update pUpdate)
        {
            if (pUpdate is EventUpdate && (pUpdate as EventUpdate).get() is Event)
                deprecated = true;
        }

        public async override void OnStart()
        {
            base.OnStart();
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {

            var ignored = base.OnCreateView(inflater, container, savedInstanceState);
            var view = inflater.Inflate(Resource.Layout.EventFragment, null);
            var table = view.FindViewById<ListView>(Resource.Id.EventView);

            itemsAdapter = new EventAdapter(Context, this, new List<Event>());
            table.Adapter = itemsAdapter;

            table.ItemClick += async (s, e) =>
            {

                await new EventDetailDialog(Activity, items[e.Position].normalize<Event>() as Event).Show();
            };


            return view;
        }


    }
}