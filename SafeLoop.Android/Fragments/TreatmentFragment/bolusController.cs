using Android.Widget;
using SafeLoop.BCL;
 
using SafeLoop.Common;
using SafeLoop.Droid.Dialogs;
using System;
using System.Collections.Generic;

namespace SafeLoop.Droid
{
    public class bolusController : viewController
    {

        public const string TAG = "bolusController";

        public bolusController() : base()
        {

        }
        public override void OnCreate()
        {
            base.OnCreate();


            addButtonHandler(Resource.Id.TBolusButton, invokeInstructionBolus);

            addTextInputHandler(Resource.Id.TBolusTextinput, (sender, args) =>
            {
                enableButtons(CommonUtils.validateIU((sender as EditText).Text), Resource.Id.TBolusButton);
            });

        }


        public override void dataUpdate(Status pStatus)
        {
            var lastBolus = pStatus.lastBolus;
            setCallout(lastBolus != null ? lastBolus.ToFormatted() : null);
        }

        public async override void eventUpdate(Event pEvent)
        {
            if (pEvent is ifBolusEvent)
            {
                var lastBolus = (pEvent as ifBolusEvent).getAsBolus();
                setCallout((lastBolus != null) ? lastBolus.ToFormatted() : null);
            }            
        }


        async private void invokeInstructionBolus(object sender, EventArgs args)
        {

            var input = view.FindViewById<EditText>(Resource.Id.TBolusTextinput);
            hideKeyboard();
            input.ClearFocus();

            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }

            // -------------------------------------------

            var iu = CommonUtils.Text2IU(getTextInputFor(Resource.Id.TBolusTextinput));

            var evt = this.getContext().spawnEvent<EventCorrection>().createNew(Event.SOURCE.HUMAN, iu);

            if (isDialogLocked() == false)
            {

                lockDialog();
                try
                {
                    var result = await this.showDialog(new InstructionsDialog(fragment.Activity, evt));

                    if (result == true)
                    {
                        setCallout(null);
                        input.Text = "";
                    }
                } catch (Exception e)
                {
                    Log.e(TAG, "Exception during bolusController dialog ("+e.Message+")", e);
                }
                finally
                {
                    this.unlockDialog();
                }

                
            }
           
            // -------------------------------------------
        }
    }
}