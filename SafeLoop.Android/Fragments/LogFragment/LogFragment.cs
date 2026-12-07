using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using Java.Interop;
using SafeLoop.BCL;
using SafeLoop.Droid.Fragments.LogFragment;
using SafeLoop.Droid.Messages;
using System.Collections.Generic;
using System.Linq;

namespace SafeLoop.Droid
{
    public class LogFragment : SLFragment
    {

        public new static string TAG = nameof(LogFragment);
        public override string getTag() { return TAG; }
        public override string getTitle()
        {
            return "Logs";
        }

        private CheckBox logFilterCom;
        private CheckBox logFilterError;
        private CheckBox logFilterWarn;
        private CheckBox logFilterInfo;
        private CheckBox logFilterTrace;
        private CheckBox logFilterDebug;

        private ArrayAdapter<ListEntry> itemsAdapter;
        List<ListEntry> items;

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            logFilterCom = addCheckBoxHandler(Resource.Id.logFilterCommunication, filterChecked);
            logFilterError = addCheckBoxHandler(Resource.Id.logFilterErrors, filterChecked);
            logFilterWarn = addCheckBoxHandler(Resource.Id.logFilterWarnings, filterChecked);
            logFilterInfo = addCheckBoxHandler(Resource.Id.logFilterInfo, filterChecked);
            logFilterTrace = addCheckBoxHandler(Resource.Id.logFilterTrace, filterChecked);
            logFilterDebug = addCheckBoxHandler(Resource.Id.logFilterDebug, filterChecked);

            setupSwipeRefresh(Resource.Id.errorLogRefresh, () =>
            {
                load();
            });
        }


        public void filterChecked(CheckBox pCB, bool pIsChecked)
        {
            load();
        }

        private void load()
        {
            items.Clear();
            loadLogFile();

            items = items.OrderByDescending(x => x.datetime).ToList();

            itemsAdapter.Clear();
            itemsAdapter.AddAll(items);
            itemsAdapter.NotifyDataSetChanged();
        }


        public void loadLogFile()
        {
            var errorLiteral = logFilterError.Checked ? Log.LEVEL.error.ToString() : "";
            var warnLiteral = logFilterWarn.Checked ? Log.LEVEL.warn.ToString() : "";
            var infoLiteral = logFilterInfo.Checked ? Log.LEVEL.info.ToString() : "";
            var debugLiteral = logFilterDebug.Checked ? Log.LEVEL.debug.ToString() : "";
            var traceLiteral = logFilterTrace.Checked ? Log.LEVEL.trace.ToString() : "";
            var comLiteral = this.logFilterCom.Checked ? Log.LEVEL.com.ToString() : "";

            var data = SL.log.getDBConnection().Query<LogEntry>("SELECT * FROM LogEntry where level in (?,?,?,?,?,?) order by ts desc LIMIT 100", errorLiteral, warnLiteral, infoLiteral, traceLiteral, debugLiteral, comLiteral).ToList();

            foreach (var item in data)
            {

                var entry = new ListEntry() { id = item.id, datetime = item.ts, message = item.message, type = ListEntry.TYPE.LOGENTRY, tag = item.level, entry = item };

                if (item.tag.ToLower().Equals(Log.LEVEL.error.ToString()))
                    entry.attention = ViewUtils.ATTENTION_LEVEL.ALERT;


                if (entry.tag.ToLower().Equals(Log.LEVEL.warn.ToString()))
                    entry.attention = ViewUtils.ATTENTION_LEVEL.WARNING;


                if (entry.tag.ToLower().Equals(Log.LEVEL.info.ToString()))
                    entry.attention = ViewUtils.ATTENTION_LEVEL.NEUTRAL;


                if (entry.tag.ToLower().Equals(Log.LEVEL.debug.ToString()))
                    entry.attention = ViewUtils.ATTENTION_LEVEL.NEUTRAL;


                items.Add(entry);
            }

        }

        public override void onReAppear()
        {
            load();
        }


        public override void OnResume()
        {
            base.OnResume();
        }

        public override void OnStart()
        {
            base.OnStart();

        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            var ignored = base.OnCreateView(inflater, container, savedInstanceState);
            var view = inflater.Inflate(Resource.Layout.LogFragment, null);
            var table = view.FindViewById<ListView>(Resource.Id.LogView);

            items = new List<ListEntry>();
            itemsAdapter = new LogAdapter(Context, items);
            table.Adapter = itemsAdapter;

            table.ItemClick += (s, e) =>
            {
                var t = items[e.Position];

                AlertDialog.Builder alert = new AlertDialog.Builder(Activity);

         
                var item = t.entry as LogEntry;

                alert.SetTitle(t.tag + ": " + t.tag.ToString());

                alert.SetMessage(t.datetime.ToLocalTime().ToString() + "\n\n" + (item.additional != null && item.additional.Length > 0 ? item.additional : t.message));

                alert.SetPositiveButton("Close", (senderAlert, args) =>
                {
                });
            

                Dialog dialog = alert.Create();
                dialog.Show();
            };

            return view;
        }

    }
}