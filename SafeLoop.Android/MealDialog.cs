using Android.Widget;
using SafeLoop.BCL;

namespace SafeLoop.Droid.Dialogs
{
    public class MealDialog : CorrectionDialog
    {
        private int carbs;

        public MealDialog(MainActivity pActivity, int pCarbs) : base(pActivity, Event.SOURCE.HUMAN)
        {
            carbs = pCarbs;
        }

        protected override void createView(int pLayout = Resource.Layout.mealDialog)
        {
            base.createView(Resource.Layout.mealDialog);

            var radio = view.FindViewById<RadioGroup>(Resource.Id.CarbAbsorptionGroup);
            if (radio != null)
            {
                radio.CheckedChange += absorptionChanged;
            }
        }


        protected void hideAdditionnalContent()
        {
            view.FindViewById(Resource.Id.DialogContentDetails).setVisible(false);
        }

        protected void hideAbsorptionRate()
        {
            view.FindViewById(Resource.Id.absorptionSpeedbox).setVisible(false);
        }

        protected void hideInsulinAdjustment()
        {
            view.FindViewById(Resource.Id.adjustHeader2).setVisible(false);
        }

        private void absorptionChanged(object sender, RadioGroup.CheckedChangeEventArgs e)
        {
            initRecalculation();
        }

        protected virtual EventFood.ABSORBTIONRATE getSelectedAbsorption()
        {
            var radioGroup = view.FindViewById<RadioGroup>(Resource.Id.CarbAbsorptionGroup);

            if (radioGroup != null)
            {
                switch (radioGroup.CheckedRadioButtonId)
                {

                    case Resource.Id.CarbAbsorptionFast:
                        return EventFood.ABSORBTIONRATE.FAST;

                    case Resource.Id.CarbAbsorptionSlow:
                        return EventFood.ABSORBTIONRATE.SLOW;

                    case Resource.Id.CarbAbsorptionVerySlow:
                        return EventFood.ABSORBTIONRATE.VERY_SLOW;
                }
            }

            return EventFood.ABSORBTIONRATE.NORMAL;
        }


        protected async override void calculateInstructionsFor(long? pBG, double pInsulinAdjustment)
        {

            var calculator = new MealCalculator(status);

            var result = await calculator.Init(pBG, pInsulinAdjustment, carbs, getSelectedAbsorption());

            if (result == false)
            {
                showOrHideFeedback(calculator.getMessage());
                return;
            }

            setInstructions(calculator.calculateInstructionsForCarbs());
        }
    }
}