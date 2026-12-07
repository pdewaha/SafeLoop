using Android.Widget;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
 
//using Android.Support.Design.Widget;

namespace SafeLoop.Droid.Dialogs
{
    public class bolusDialog : InstructionsDialog
    {
        public new const string TAG = "bolusDialog";

        protected Event.SOURCE source;
        protected Status status;
        protected double bolus;
        //protected double safetyLimit;
        protected EditText input;

        public bolusDialog(MainActivity pActivity, Event.SOURCE pSource) : base(pActivity)
        {

            source = pSource;
            status = pActivity.getStatus();
        }

        protected override void createView(int pLayout = Resource.Layout.bolusDialog)
        {

            base.createView(pLayout == 0 ? Resource.Layout.bolusDialog : pLayout);

            input = configureDoubleAdjust("Bolus amount", view, Resource.Id.adjustHeader1, (string pValue, int direction) =>
            {
                double val;

                if (double.TryParse(pValue, out val) == false)
                    return "";

                bolus = val + (0.1d * direction);

                initRecalculation();

                return string.Format("{0:0.##}", bolus);

            });

            input.InputType = Android.Text.InputTypes.ClassNumber | Android.Text.InputTypes.NumberFlagDecimal;
            

        }

        protected void initRecalculation()
        {
           

            calculateInstructionsFor(bolus);
        }

        public async override Task<bool> execute(Event pEvt)
        {
            var safetyLimit = this.getContext().getCloudSettings().safetyPromptOnHighBolus;

            if (pEvt is ifBolusEvent &&  safetyLimit <= (pEvt as ifBolusEvent).getAsBolus().absolute)
            {
                var demand = (pEvt as ifBolusEvent).getAsBolus().absolute;
                var cd = new ConfirmationDialog(this.activity, "Warning", string.Format("Bolus of {0:0.0}iu is higher than defined bolus safety limit of {1:0.0}iu in settings, do you want to proceed?", demand, safetyLimit));
                cd.addNegativeButton();

                cd.addNeutralButton("Settings", () =>
                {
                    (this.activity as MainActivity).loadFragment(SettingsFragment.TAG, true);
                });

                if (await cd.Show())
                    return await base.execute(pEvt);
                
                (this.activity as MainActivity).showToast("Execution cancelled", ViewUtils.ATTENTION_LEVEL.NEUTRAL);

                return false;
            }
            
            return await base.execute(pEvt);
        }


        protected async virtual void calculateInstructionsFor(double pBolus)
        {

            if (pBolus == 0)
            {

                showOrHideFeedback("Please enter bolus amount");
                setConfirmEnabled(false);
                return;
            }

            var evt = this.getContext().spawnEvent<EventCorrection>().createNew(this.source, this.bolus);

            setConfirmEnabled(evt != null);

            setInstructions(evt);
            showOrHideFeedback(null);

        }
        /*
        protected override string getDetails()
        {
            var info = evt.getAdditionnalInformation();
            if (info == null)
            {
                return "No further details";
            }

            var description = "";
            foreach (KeyValuePair<string, string> kvp in info)
            {

                description += string.Format("• {0}: {1}\n", kvp.Key, kvp.Value);
            }

            return description;
        }*/

        public override Task<bool> Show()
        {
            var result = base.Show();
            initRecalculation();
            return result;
        }
    }
}