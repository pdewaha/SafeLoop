using SafeLoop.BCL;

namespace SafeLoop.Droid.Dialogs
{
    public class TeacherMealDialog : MealDialog
    {

        public TeacherMealDialog(MainActivity pActivity, int pCarbs) : base(pActivity, pCarbs)
        {

        }


        protected override void createView(int pLayout = 0)
        {
            base.createView(pLayout);

            hideAbsorptionRate();
            hideInsulinAdjustment();
            hideAdditionnalContent();
        }



        protected override EventMeal.ABSORBTIONRATE getSelectedAbsorption()
        {
            return EventMeal.ABSORBTIONRATE.VERY_SLOW;
        }

    }
}