using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
 

namespace SafeLoop.Droid.Dialogs
{
    public class CorrectionDialog : InstructionsDialog
    {
        public new const string TAG = "CorrectionMealDialog";

        protected int? userBG;
        protected double userInsulinOffset = 0d;
        protected Event.SOURCE source;
        protected Status status;
        protected Android.Widget.EditText bg;

        public CorrectionDialog(MainActivity pActivity, Event.SOURCE pSource) : base(pActivity)
        {
            userBG = null;
            userInsulinOffset = 0;
            source = pSource;
            status = pActivity.getStatus();
        }

        protected override void createView(int pLayout = Resource.Layout.correctionDialog)
        {

            base.createView(pLayout == 0 ? Resource.Layout.correctionDialog : pLayout);


            bg = configureDoubleAdjust("Blood glucose", view, Resource.Id.adjustHeader1, (string pValue, int direction) =>
            {
                var val = pValue.Length == 0 || pValue.Equals("-") ? 0 : Convert.ToInt32(pValue);

                if (direction == 0)
                {
                    if (val == 0 && userBG.HasValue && userBG.Value != 0)
                    {
                        val = userBG.Value;
                    }
                    else
                    {
                        if (val != 0)
                        {
                            userBG = val;
                        }
                        else
                        {
                            userBG = null;
                            return "";
                        }
                    }
                }
                else
                {
                    val = val == 0 ? 100 : val + (5 * direction);
                }

                userBG = val;

                initRecalculation();

                return string.Format("{0:0}", (double)val);
            });

            configureDoubleAdjust("Insulin adjust", view, Resource.Id.adjustHeader2, (string pValue, int direction) =>
            {
                double val;

                if (double.TryParse(pValue, out val) == false)
                    return "";

                userInsulinOffset = val + (0.1d * direction);

                initRecalculation();

                return string.Format("{0:0.##}", userInsulinOffset);

            });

            if (bg != null && status.hasBG())
            {
                bg.Text = status.bg.Value.ToString();
            }
        }

        async protected void initRecalculation()
        {

            if (status.bg.HasValue == false && userBG.HasValue == false)
            {
                userBG = 100;
                bg.Text = "100";
            }

            /*
            var bg = (userBG.HasValue) ? userBG : status.bg;

            if (bg.HasValue == false || bg.Value == 0)
            {
                Log.d(TAG, "Have no BG, not calculating instructions");
                showOrHideFeedback("Can't calculate, no blood gucose available");
                return;
            }*/

            calculateInstructionsFor(userBG, userInsulinOffset);
        }

        public async override Task<bool> execute(Event pEvt)
        {
            return await base.execute(pEvt);
        }


        protected async virtual void calculateInstructionsFor(long? pBG, double pInsulinAdjustment)
        {

            var calculator = new CorrectionCalculator(getContext());

            var result = await calculator.Init(pBG, pInsulinAdjustment);

            if (result == false)
            {
                showOrHideFeedback(calculator.getMessage());
                return;
            }

            showOrHideFeedback(null);


            var evt = calculator.calculateInstructionsForCorrection(true);

            setConfirmEnabled(evt != null);

            if (evt == null)
            {
                showOrHideFeedback("No insulin recommendation");
            }
            else
            {
                setInstructions(evt);
                showOrHideFeedback(null);
            }

        }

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
        }

        public override Task<bool> Show()
        {
            var result = base.Show();
            initRecalculation();
            return result;
        }
    }
}