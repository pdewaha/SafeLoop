using System;
using System.Threading.Tasks;
using SafeLoop.BCL;

namespace SafeLoop.Droid.Dialogs
{
    abstract public class deferredTreatmentDialog : InstructionsDialog
    {

        public new const string TAG = "deferredTreatmentDialog";

        protected double duration;
        protected double units;
        private bool hadValidEntries;

        public deferredTreatmentDialog(MainActivity pActivity, string pTitle, double? pIU, double? pDuration) : base(pActivity, null, pTitle)
        {
            duration = pDuration.HasValue ? pDuration.Value : 30;
            units = pIU.HasValue ? pIU.Value : 0;
            hadValidEntries = false;
        }

        protected override void createView(int pLayout = Resource.Layout.eBolusDialog)
        {

            base.createView(Resource.Layout.eBolusDialog);

            var unitInput = configureDoubleAdjust("Dose [iu]", view, Resource.Id.adjustHeader1, (pS, pI) =>
            {

                if (pI == 0)
                {
                    try
                    {
                        units = Convert.ToDouble(pS);
                    }
                    catch (Exception)
                    {
                        units = 0;
                    }
                }
                else
                {
                    units += pI < 0 ? -0.1 : 0.1;
                }

                units = Math.Max(0, units);


                DataChanged();

                return units.ToString();
            });

            unitInput.Text = units.ToString();
            unitInput.InputType = Android.Text.InputTypes.ClassNumber | Android.Text.InputTypes.NumberFlagDecimal;
            

            var durationInput = configureDoubleAdjust("Duration [mins]", view, Resource.Id.adjustHeader2, (pS, pI) =>
            {


                if (pI == 0)
                {
                    try
                    {
                        duration = Math.Max((double)Loop.Safety.BASAL_DURATION_TIMEWINDOW, Math.Round(Convert.ToInt32(pS)/ (double)Loop.Safety.BASAL_DURATION_TIMEWINDOW) * (double)Loop.Safety.BASAL_DURATION_TIMEWINDOW);
                    }
                    catch (Exception)
                    { }
                }
                else
                {
                    duration += pI < 0 ? - Loop.Safety.BASAL_DURATION_TIMEWINDOW : Loop.Safety.BASAL_DURATION_TIMEWINDOW;
                }

                duration = Math.Max(0, duration);

                DataChanged();

                return duration.ToString();
            });


            durationInput.Text = duration.ToString();
            durationInput.InputType = Android.Text.InputTypes.ClassNumber;
        }

        public override Task<bool> Show()
        {
            var result = base.Show();
            showOrHideFeedback("Please select eBolus duration and dosage", ViewUtils.ATTENTION_LEVEL.NEUTRAL);
            return result;
        }

        private void DataChanged()
        {
            calculateInstructionsFor(units, duration);
        }

        protected bool verifyInput(double pUnits, double pDuration)
        {
            duration = pDuration;
            units = pUnits;

            hadValidEntries = hadValidEntries || duration > 0 && units >= 0;

            if (duration == 0)
            {
                if (hadValidEntries)
                {
                    showOrHideFeedback("Duration must be greater than zero", ViewUtils.ATTENTION_LEVEL.ALERT);
                }

                return false; 
            }

            return true;
        }

        abstract protected  Event calculateInstructionsFor(double pUnits, double pDuration);
      
    }
}