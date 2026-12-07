using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SafeLoop.BCL;

namespace SafeLoop.Droid.Dialogs
{
    public class targetDialog : InstructionsDialog
    {

        public new const string TAG = "targetDialog";
        private long target;
        private long duration;

        public targetDialog(MainActivity pActivity) : base(pActivity)
        {
        }

        protected override void createView(int pLayout = Resource.Layout.correctionDialog)
        {
            base.createView(Resource.Layout.eBolusDialog);

            var tmp = (this.activity as MainActivity).getStatus().getTarget();
            target = tmp.HasValue ? tmp.Value : 120;
            duration = 60;

            var t = configureDoubleAdjust("Target", view, Resource.Id.adjustHeader1, (string pValue, int direction) =>
            {
                var val = pValue.Length == 0 ? target : Convert.ToInt64(pValue);

                if (direction > 0)
                    val += 10;

                if (direction < 0)
                    val -= 10;

                if (val < Settings.SAFETY_MINIMUM_CALCULATOR_TARGET)
                    val = Settings.SAFETY_MINIMUM_CALCULATOR_TARGET;


                target = val;
                ReInit();

                return string.Format("{0:0}", (double)val);
            });

            t.Text = (this.activity as MainActivity).getStatus().getTarget().Value.ToString();


            var d = configureDoubleAdjust("Duration", view, Resource.Id.adjustHeader2, (string pValue, int direction) =>
            {
                var val = pValue.Length == 0 ? duration : Convert.ToInt64(pValue);

                if (direction > 0)
                    val += 30;

                if (direction < 0)
                    val -= 30;

                if (val < 30)
                    val = Settings.MINIMUM_TARGET_DURATION;

                duration = val;

                ReInit();
                

                return string.Format("{0:0}", val);
            });

            d.Text = Settings.MINIMUM_TARGET_DURATION.ToString();
        }

        private void ReInit()
        {
            if (target == (this.activity as MainActivity).getStatus().getTarget().Value)
            {
                showOrHideFeedback("Target is the same as active Target", ViewUtils.ATTENTION_LEVEL.WARNING);
                setConfirmEnabled(false);
                evt = null;
                return;
            }

            if (target>=Settings.SAFETY_MINIMUM_CALCULATOR_TARGET && duration>=30)
            {
                showOrHideFeedback(null);
                setConfirmEnabled(true);
                setInstructions(calculateInstructionsFor(target, duration));
                return;
            }

            evt = null;
            setConfirmEnabled(false);
            showOrHideFeedback("Please select target and duration", ViewUtils.ATTENTION_LEVEL.NEUTRAL);
        }

        public override Task<bool> Show()
        {
            var result = base.Show();

            showOrHideFeedback("Please select target and duration", ViewUtils.ATTENTION_LEVEL.NEUTRAL);

            return result;
        }

        protected Event calculateInstructionsFor(long pTarget, long pDuration)
        {       
            var evt = new EventTemporaryTarget().createNew(Event.SOURCE.HUMAN, pTarget, pTarget, pDuration);// base.calculateInstructionsFor(pUnits, pDuration);

            setInstructions(evt);
            showOrHideFeedback(null);

            return evt;

        }

    }
}