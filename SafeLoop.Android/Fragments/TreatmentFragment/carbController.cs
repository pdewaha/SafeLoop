using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System;
 
using SafeLoop.Common;
using Android.Widget;

namespace SafeLoop.Droid
{
    public class carbController : viewController
    {
        public const string TAG = "carbController";

        public carbController() : base()
        {

        }
        public override void OnCreate()
        {
            base.OnCreate();

            addButtonHandler(Resource.Id.TCarbsButton, invokeInstructionCarbs);

            addTextInputHandler(Resource.Id.TCarbsTextinput, (sender, args) =>
            {
                enableButtons(CommonUtils.validateIU((sender as EditText).Text), Resource.Id.TCarbsButton);
            });

        }

        public override void dataUpdate(Status pStatus)
        {
            var lastCarb = pStatus.lastCarb;
            setCallout((lastCarb != null) ? lastCarb.ToFormatted() : null);

        }


        public async override void eventUpdate(Event pEvent)
        {
            if (pEvent is ifCarbsEvent)
            {
                var lastCarb = (pEvent as ifCarbsEvent).getAsCarbs();

                setCallout((lastCarb != null) ? lastCarb.ToFormatted() : null);
            }
        }


        protected async void invokeInstructionCarbs(object sender, EventArgs args)
        {

            var input = view.FindViewById<EditText>(Resource.Id.TCarbsTextinput);
            //hideKeyboard();
            input.ClearFocus();



            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }
            // -------------------------------------------

            var carbs = getTextInputFor(Resource.Id.TCarbsTextinput);

            if (isDialogLocked() == false)
            {

                lockDialog();

                try
                {
                    var result = await (SL.settings.inTeacherMode() ? this.showDialog(new TeacherMealDialog(Activity, Convert.ToInt32(carbs))) : this.showDialog(new MealDialog(Activity, Convert.ToInt32(carbs))));

                    if (result == true)
                    {
                        setCallout(null);
                        input.Text = "";
                    }
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Exception during bolusController dialog (" + e.Message + ")", e);
                }
                finally
                {
                    this.unlockDialog();
                }
            }
        }
    }
}
