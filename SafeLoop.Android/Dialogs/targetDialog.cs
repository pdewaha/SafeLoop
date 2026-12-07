using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SafeLoop.BCL;
using SafeLoop.Droid.Background;

namespace SafeLoop.Droid.Dialogs
{
    public class targetDialog : InstructionsDialog
    {

        public new const string TAG = "targetDialog";
        private long target;
        private bool advancedMode;
        private List<string> softTargets;

        public targetDialog(MainActivity pActivity) : base(pActivity, null, "Change target")
        {
            this.softTargets = new List<string>() { EventTemporaryTarget.SOFT_TARGET.MEAL.ToString(), EventTemporaryTarget.SOFT_TARGET.ACTIVITY.ToString(), EventTemporaryTarget.SOFT_TARGET.HYPO.ToString() };
        }

        protected override void createView(int pLayout = Resource.Layout.correctionDialog)
        {
            base.createView(Resource.Layout.eBolusDialog);

            advancedMode = true;

            target = (this.activity as MainActivity).getStatus().getTarget();


            var t = configureDoubleAdjust("Target", view, Resource.Id.adjustHeader1, (string pValue, int direction) =>
            {
                if (advancedMode)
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
                }
                else
                {
                    target += direction;

                    if (this.softTargets.Count <= target)
                        target = this.softTargets.Count - 1;

                    if (target < 0)
                        target = 0;

                    ReInit();

                    return this.softTargets[(int)target];
                }

               

                
            });

            t.Text = advancedMode ? (this.activity as MainActivity).getStatus().getTarget().ToString() : this.softTargets[0];


            var d = this.addDurationButton(Resource.Id.adjustHeader2, Settings.MINIMUM_TARGET_DURATION, 30);

            view.FindViewById(Resource.Id.adjustHeaderTitle).setVisible(advancedMode);
            view.FindViewById(Resource.Id.adjustHeader2).setVisible(advancedMode);
            //d.setVisible(advancedMode);
        }

        protected override void ReInit()
        {
            if (advancedMode==false)
            {
                setConfirmEnabled(true);
                setInstructions(calculateInstructionsFor(target, duration));
                return;
            }

            if (target == (this.activity as MainActivity).getStatus().getTarget())
            {
                showOrHideFeedback("Target is the same as active Target", ViewUtils.ATTENTION_LEVEL.WARNING);
                setConfirmEnabled(false);
                evt = null;
                return;
            }

            if (target >= Settings.SAFETY_MINIMUM_CALCULATOR_TARGET && duration >= 30)
            {
                showOrHideFeedback(null);
                setConfirmEnabled(true);
                setInstructions(calculateInstructionsFor(target, duration));
                return;
            }
            

            evt = null;
            setConfirmEnabled(false);

            
            showOrHideFeedback(advancedMode ? "Please select target and duration" :"Please select target", ViewUtils.ATTENTION_LEVEL.NEUTRAL);
        }

        public override Task<bool> Show()
        {
            var result = base.Show();

            showOrHideFeedback(advancedMode ? "Please select target and duration" : "Please select target", ViewUtils.ATTENTION_LEVEL.NEUTRAL);

            return result;
        }

        protected Event calculateInstructionsFor(long pTarget, long pDuration)
        {
            Event evt = null;
            if (advancedMode)
                evt = this.getContext().spawnEvent<EventTemporaryTarget>().createNew(Event.SOURCE.HUMAN, pTarget+10, pTarget-10, pDuration);// base.calculateInstructionsFor(pUnits, pDuration);
            else
                evt = this.getContext().spawnEvent<EventTemporaryTarget>().createNew(Event.SOURCE.HUMAN, (EventTemporaryTarget.SOFT_TARGET) pTarget);// base.calculateInstructionsFor(pUnits, pDuration);

            setInstructions(evt);
            showOrHideFeedback(null);

            return evt;

        }

    }
}