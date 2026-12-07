using Android.Text;
using Android.Widget;
using SafeLoop.BCL;
 
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SafeLoop.Droid.Dialogs
{
    public class SilenceDialog : SafeLoop.Droid.Dialogs.Dialog<bool>
    {

        public const string TAG = "SilenceDialog";

        private long duration; //mins
        private Alerts.LEVEL level;
        private Spinner spinner;
        private ArrayAdapter<string> adapter;
        private Dictionary<double, string> itemList;

        private bool activateSilenceMode;

        public SilenceDialog(MainActivity pActivity, bool pIsSilenceActivated, Alerts.LEVEL pLevel) : base(pActivity, "Alarm silence")
        {

            level = pLevel;
            

            alert.SetNeutralButton("Settings", (senderAlert, args) =>
            {
                dialog.Dismiss();
                new AlarmSettingsDialog(pActivity).Show();
            });

            alert.SetPositiveButton("Confirm", (senderAlert, args) =>
            {
                setResult(true);

                execute();

            });

            alert.SetNegativeButton("Cancel", (senderAlert, args) =>
            {
                setResult(false);
            });

            activateSilenceMode = pIsSilenceActivated == false;
        }

        protected override void createView(int pLayout = Resource.Layout.instructionDialog)
        {
            view = setCustomView(Resource.Layout.SilenceDialogForm);
            spinner = view.FindViewById<Spinner>(Resource.Id.silenceDialogSpinner);
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(itemSelected);
            spinner.setVisible(activateSilenceMode);

            itemList = createItemList();
            adapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleSpinnerItem, new List<string>(itemList.Values));
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);

            spinner.Prompt = "Select silence duration";
            spinner.Adapter = adapter;
        }

        public override void OnStart()
        {
            if (activateSilenceMode)
            {
                showOrHideFeedback(null);
                setConfirmEnabled(false);
            }
            else
            {
                showOrHideFeedback("Cancel silencing");
                setConfirmEnabled(true);
            }
        }

        private void execute()
        {
            var settings = (this.activity as MainActivity).getCloudSettings();

            if (Alerts.isLow())
                settings.lowSilenced = this.activateSilenceMode ? (DateTimeOffset?)DateTimeOffset.UtcNow.AddMinutes(this.duration) : null;

            if (Alerts.isHigh())
                settings.highSilenced = this.activateSilenceMode ? (DateTimeOffset?)DateTimeOffset.UtcNow.AddMinutes(this.duration) : null;

            if (settings.saveAs<CloudSettings>(true))
                (this.activity as MainActivity).showToast("Silenced", ViewUtils.ATTENTION_LEVEL.OK);

        }

        private Dictionary<double, string> createItemList()
        {
            var result = new Dictionary<double, string>();

            result.Add(0, "Choose silence duration");
            result.Add(30, "30 mins");
            result.Add(60, "1 hour");
            result.Add(90, "1h 30mins");
            result.Add(2 * 60, "2 hours");
            result.Add(3 * 60, "3 hours");
            result.Add(4 * 60, "4 hours");
            result.Add(5 * 60, "5 hours");
            result.Add(6 * 60, "6 hours");
            result.Add(7 * 60, "7 hours");
            result.Add(8 * 60, "8 hours");

            return result;
        }

        private string createExplanation(double pDuration)
        {
            var ts = new TimeSpan(0, (int)pDuration, 0);

            return String.Format("Silencing for <b>{0}</b><i>{1}</i>", CommonUtils.TimeSpanToStringValue(ts, false, true), CommonUtils.TimeSpanToStringUnit(ts, true, false));
        }


        private void itemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {
            var position = e.Position;
            if (position == 0)
            {
                showOrHideFeedback(null);
                setConfirmEnabled(false);
                return;
            }

            duration = (long)itemList.Keys.ToList()[position];

            showOrHideFeedback(createExplanation(duration));
            setConfirmEnabled(true);
        }
    }
}