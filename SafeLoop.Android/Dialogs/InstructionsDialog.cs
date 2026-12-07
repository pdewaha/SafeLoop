using Android.App;
//using Android.Support.Design.Widget;
using Android.Text;
using Android.Widget;
using Google.Android.Material.TextField;
using SafeLoop.BCL;
using SafeLoop.Droid;
using SafeLoop.Droid.Background;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Dialogs
{
    public class InstructionsDialog : SafeLoop.Droid.Dialogs.Dialog<bool>
    {

        public const string TAG = "InstructionDialog";

        protected Event evt;

        public InstructionsDialog(Activity pActivity, Event pE = null, string pTitle = "Insulin Treatment") : base(pActivity, pTitle)
        {

            evt = pE;
            /*
            alert.SetNeutralButton("Options", async (senderAlert, args) =>
            {
                if (this.view != null)
                {
                    var v = this.view.FindViewById(Resource.Id.instructionOptions);
                    showSilentExecution(v.Visibility == Android.Views.ViewStates.Gone);
                }

            });
            */
            alert.SetPositiveButton("Confirm", async (senderAlert, args) =>
            {
                if (evt != null) {

                    /*if (this.activity.getCloudSettings().advancedAAPSConnection == false && PermissionRequestDialog.needRequestSMSPermission(this.activity) == false)
                        await new PermissionRequestDialog(this.activity).Show();
                    else*/
                        setResult(await this.execute(evt)) ;

                } else
                    setResult(false);

            });

            alert.SetNegativeButton("Cancel", (senderAlert, args) =>
            {
                setResult(false);
            });
        }

        public override Task<bool> Show()
        {
            return base.Show();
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


            if (pE is ExecutionEvent)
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
            return evt.transaction.message;

            /*
            var description = "";
            foreach (var item in evt.transaction.message)
            {
                description += string.Format("• {0}\n", item);
            }

            return description;*/
        }

        protected override void createView(int pLayout = Resource.Layout.instructionDialog)
        {
            view = setCustomView(pLayout == 0 ? Resource.Layout.instructionDialog : pLayout);

            prepareSilentButton();
            showSilentExecution(true);
            
            configureFlipBox(view, Resource.Id.iDialogDetails, "Additonal");
            configureFlipBox(view, Resource.Id.iDialogSMSCommands, "SMS Commands");

        //    var actions = view.FindViewById<TextView>(Resource.Id.iDialogActions);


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
            setFlipBoxContent(view, Resource.Id.iDialogDetails, "Additonal", evt.shouldShowDetail() ? getDetails() : null); 
        }

        protected virtual void prepareSMSCommandView()
        {

          /*  if (evt == null)
            {
                return;
            }

            var description = "";
            foreach (var item in evt.getTransaction().getJobCommands())
            {
                description += string.Format("• {0}\n", item);
            }

            setFlipBoxContent(view, Resource.Id.iDialogSMSCommands, "SMS Commands", null);*/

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

            var smsC = view.FindViewById<LinearLayout>(Resource.Id.dialogExecuteBySMSContainer);

            if (smsC == null)
                return;

            smsC.setVisible((this.getContext().inMasterMode() == false && SL.settings.haveSMS()));

            var sms = view.FindViewById<CheckBox>(Resource.Id.dialogExecuteBySMS);
            if (sms == null)
                return;

            sms.CheckedChange += (object sender, CompoundButton.CheckedChangeEventArgs e) =>
            {
                if (evt != null)
                {
                    evt.deliveryMethod = Coordinator.get().getDeliveryMethod(e.IsChecked);
                }
            };

            var s = view.FindViewById<TextView>(Resource.Id.dialogExecuteBySMSContainerText);
            if (s == null)
                return;

            s.Click += (object sender, System.EventArgs e) =>
            {
                if (sms!= null)
                    sms.Checked = sms.Checked == false;
            };

        }


        protected void showSilentExecution(bool pEnable)
        {
            var v = view.FindViewById<LinearLayout>(Resource.Id.instructionOptions); //.Visibility = ViewStates.Gone;
            if (v!=null)
                v.setVisible(pEnable);
        }

        protected long duration = 0;

        public EditText addDurationButton(int pPlace, long pDefault, long pMinimum=0)
        {

            duration = pDefault;

            var result = configureDoubleAdjust("Duration", view, pPlace, (string pValue, int direction) =>
            {
                var val = pValue.Length == 0 ? duration : Convert.ToInt64(pValue);

                if (direction > 0)
                    val += 30;

                if (direction < 0)
                    val -= 30;

                if (val < pMinimum)
                    val = pMinimum;

                duration = val;

                ReInit();


                return string.Format("{0:0}", val);
            });

            result.Text = duration.ToString();
            return result;
        }

        protected long modulation;
        public EditText addPercentButton(int pPlace, long pDefault)
        {

            modulation = pDefault;

            var result= configureDoubleAdjust("Percent", view, pPlace, (string pValue, int direction) =>
            {
                var val = pValue.Length == 0 ? modulation : Convert.ToInt64(pValue);

                if (direction > 0)
                    val += 5;

                if (direction < 0)
                    val -= 5;

                if (val < 0)
                    val = 0;

                modulation = val;

                ReInit();

                return string.Format("{0:0}", val);
            });

            result.Text = modulation.ToString();
            return result;
        }

        protected virtual void ReInit()
        {

        }
        
    }
}