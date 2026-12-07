using Android.Text;
using Android.Widget;
using SafeLoop.BCL;
 
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SafeLoop.Droid.Dialogs
{
    public class LoopSetDialog : SafeLoop.Droid.Dialogs.Dialog<bool>
    {
        public const string TAG = "LoopSetDialog";

        ArrayAdapter<string> modeAdapter;
        ArrayAdapter<string> durationAdapter;

        private TextView header;
        private Spinner modeSpinner;
        private Spinner durationSpinner;

        private Dictionary<int, string> durationList;
        private Dictionary<int, string> modeList;

        private Dictionary<int, int> durationLookup;

        LoopStatus.STATUS mode;
        int duration;

        LoopStatus status;

        public LoopSetDialog(MainActivity pActivity, LoopStatus pLoopStatus) : base(pActivity, "Set loop mode")
        {

            status = pLoopStatus;

            alert.SetPositiveButton("Confirm", (senderAlert, args) =>
            {
                setResult(true);

                execute();

            });

            alert.SetNegativeButton("Cancel", (senderAlert, args) =>
            {
                setResult(false);
            });
        }

        protected override void createView(int pLayout = Resource.Layout.instructionDialog)
        {
            view = setCustomView(Resource.Layout.LoopSetDialogForm);

            //configureFlipBox(view, Resource.Id.iDialogDetails, "Additonal");

            // actions = view.FindViewById<TextView>(Resource.Id.iDialogActions);

            modeSpinner = view.FindViewById<Spinner>(Resource.Id.loopSetMode);
            durationSpinner = view.FindViewById<Spinner>(Resource.Id.loopSetDuration);

            header = view.FindViewById<TextView>(Resource.Id.loopSetItem);

            modeSpinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(modeSelect);
            durationSpinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(durationSelect);

            
            if (this.status.getDuration()>0)
                header.TextFormatted = Html.FromHtml(string.Format("<b>{0}</b> for <i><b>{1}</b></i>", status.ToString(), CommonUtils.TimeSpanToLiteral(new TimeSpan(0, (int)status.getDuration(), 0), false)), FromHtmlOptions.ModeLegacy);
            else
                header.TextFormatted = Html.FromHtml(string.Format("<b>{0}</b> indefinetly", status.ToString()), FromHtmlOptions.ModeLegacy);

            
            modeList = createModeList();

            modeAdapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleSpinnerItem, new List<string>(modeList.Values));
            modeAdapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);

            modeSpinner.Prompt = "Select mode";
            modeSpinner.Adapter = modeAdapter;

            durationList = createDurationList();
            
            durationAdapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleSpinnerItem, new List<string>(durationList.Values));
            durationAdapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);

            durationSpinner.Prompt = "Select duration";
            durationSpinner.Adapter = durationAdapter;
        }

        public override void OnStart()
        {
            //showOrHideFeedback(createExplanation((LoopStatus.STATUS)this.modeList.Keys.First(), 0));
            setConfirmEnabled(true);
        }

        private void execute()
        {
            var evt = this.getContext().spawnEvent<EventSetLoop>().createNew(Event.SOURCE.HUMAN, mode, duration);

            SL.eventMng.execute(evt);
        }

        private Dictionary<int, string> createDurationList()
        {
            durationLookup = new Dictionary<int, int>();
            durationLookup.Add(0, 0);
            durationLookup.Add(1, 1*60);
            durationLookup.Add(2, 2*60);
            durationLookup.Add(3, 4*60);
            durationLookup.Add(4, 6*60);
            durationLookup.Add(5, 8*60);
            durationLookup.Add(6, 12*60);
            durationLookup.Add(7, 24*60);


            var result = new Dictionary<int, string>();

            result.Add(0, "Indefinitely");
            result.Add(1*60, "1 hour");
            result.Add(2 * 60, "2 hours");
            result.Add(4 * 60, "4 hours");
            result.Add(6 * 60, "6 hours");
            result.Add(8 * 60, "8 hours");
            result.Add(12 * 60, "12 hours");
            result.Add(24 * 60, "24 hours");

            return result;
        }

        private Dictionary<int, string> createModeList()
        {
            var result = new Dictionary<int, string>();

            result.Add((int)LoopStatus.STATUS.OFFLINE, "Offline");
            result.Add((int)LoopStatus.STATUS.AAPS, "AAPS");
            result.Add((int)LoopStatus.STATUS.SUSPEND_INSULIN, "Suspend Insulin");
            result.Add((int)LoopStatus.STATUS.LOW_BG_SUSPEND, "Low Suspend");
            result.Add((int)LoopStatus.STATUS.MODERATE, "Moderate");
            result.Add((int)LoopStatus.STATUS.AGGRESSIVE, "Aggresssive");
            


            return result;
        }

        private string createExplanation(LoopStatus.STATUS pStatus, int pDuration)
        {
            if (pStatus.Equals(this.status.Equals(pStatus)) &&  this.status.getDuration().Equals(pDuration))
            {
                return "Mode already active";
                setConfirmEnabled(false);
            }   else
                setConfirmEnabled(true);

            if (pDuration==0)
                return String.Format("<b>{0}</b> mode indefinitely", LoopStatus.ToString(pStatus));

            return String.Format("In <b>{0}</b> mode for <b>{1}</b>", LoopStatus.ToString(pStatus),CommonUtils.TimeSpanToLiteral(new TimeSpan(0, pDuration, 0), false));
        }

        private void modeSelect(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            mode = (LoopStatus.STATUS)modeList.Keys.ToList()[e.Position];

            showOrHideFeedback(createExplanation(mode, duration));
            setConfirmEnabled(true);
        }

        private void durationSelect(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            duration = durationLookup[e.Position];

            showOrHideFeedback(createExplanation(mode, duration));
            setConfirmEnabled(true);
        }
    }
}