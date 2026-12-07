using Android.App;
using Android.Text;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid;

namespace SafeLoop.Droid.Dialogs
{
    public class InstructionsDialog : SafeLoop.Droid.Dialogs.Dialog<bool>
    {

        public const string TAG = "InstructionDialog";

        protected Event evt;

        public InstructionsDialog(Activity pActivity, Event pE = null, string pTitle = "Insulin Treatment") : base(pActivity, pTitle)
        {

            evt = pE;

            alert.SetPositiveButton("Confirm", async (senderAlert, args) =>
            {
                setResult(true);

                if (evt != null)
                {
                    var executing = SL.eventMng.execute(evt);

                    //giveFeedBackBasedOn(executing, "Executing in background", "Execution seems to have failed");
                }

            });

            alert.SetNegativeButton("Cancel", (senderAlert, args) =>
            {
                setResult(false);
            });
        }

        protected void giveFeedBackBasedOn(bool pSuccess, string pPositive, string pNegative)
        {

            if (pSuccess)
            {
                (activity as MainActivity).showToast(pPositive, ViewUtils.ATTENTION_LEVEL.OK);
            }
            else
            {
                (activity as MainActivity).showToast(pNegative, ViewUtils.ATTENTION_LEVEL.ALERT);
            }
        }

        public void setInstructions(Event pE)
        {

            evt = pE;
            evt.setSilenceMode(this.getSilenceTicked());


            if (pE.hasTransaction())
            {
                showOrHideFeedback(null);

                prepareDetailsView();
                prepareSMSCommandView();

                var actions = view.FindViewById<TextView>(Resource.Id.iDialogActions);
                if (actions != null)
                {
                    actions.updateAttentionLevel(ViewUtils.ATTENTION_LEVEL.NEUTRAL);
                    actions.TextFormatted = Html.FromHtml(pE.getDescription(), FromHtmlOptions.ModeLegacy);
                }
            }
            else
            {
                showOrHideFeedback(pE.getDescription());
                setConfirmEnabled(true);
            }

        }

        protected virtual string getDetails()
        {
            var description = "";
            foreach (var item in evt.getTransaction().getJobDescriptions())
            {
                description += string.Format("• {0}\n", item);
            }

            return description;
        }

        protected override void createView(int pLayout = Resource.Layout.instructionDialog)
        {
            view = setCustomView(pLayout == 0 ? Resource.Layout.instructionDialog : pLayout);

            prepareSilentButton();
            showSilentExecution(true);
            
            configureFlipBox(view, Resource.Id.iDialogDetails, "Additonal");
            configureFlipBox(view, Resource.Id.iDialogSMSCommands, "SMS Commands");

            var actions = view.FindViewById<TextView>(Resource.Id.iDialogActions);


        }

        public override void OnStart()
        {
            base.OnStart();

            if (evt != null)
            {
                setInstructions(evt);
            }
        }

        protected virtual void prepareDetailsView()
        {
            setFlipBoxContent(view, Resource.Id.iDialogDetails, "Additonal", getDetails());
        }

        protected virtual void prepareSMSCommandView()
        {

            if (evt == null)
            {
                return;
            }

            var description = "";
            foreach (var item in evt.getTransaction().getJobCommands())
            {
                description += string.Format("• {0}\n", item);
            }

            setFlipBoxContent(view, Resource.Id.iDialogSMSCommands, "SMS Commands", description);

        }

        private bool getSilenceTicked()
        {
            var checkbox = view.FindViewById<CheckBox>(Resource.Id.dialogExecuteSilently);
            return checkbox != null ? checkbox.Checked : false;
        }

        private void prepareSilentButton()
        {
            var v = view.FindViewById<CheckBox>(Resource.Id.dialogExecuteSilently);
            if (v == null)
                return;


            v.CheckedChange += (object sender, CompoundButton.CheckedChangeEventArgs e) =>
            {
                if (evt != null)
                    evt.setSilenceMode(e.IsChecked);
            };

            var t = view.FindViewById<TextView>(Resource.Id.dialogExecuteSilentlyText);
            if (v == null)
                return;


            t.Click += (object sender, System.EventArgs e) =>
            {
                if (v!=null)
                    v.Checked = v.Checked == false;
            };


            

        }


        protected void showSilentExecution(bool pEnable)
        {
            var v = view.FindViewById<LinearLayout>(Resource.Id.dialogExecuteSilentlyContainer); //.Visibility = ViewStates.Gone;
            if (v!=null)
                v.setVisible(pEnable);
        }
    }
}