using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System;
using System.Collections.Generic;
 
using SafeLoop.Common;
using SafeLoop.Loop;
using Android.Widget;

namespace SafeLoop.Droid
{
    public class stopController : viewController
    {
        public stopController() : base()
        {

        }

        StretchedDose eBolus;
        StretchedDose basal;

        public override void OnCreate()
        {
            base.OnCreate();

            addButtonHandler(Resource.Id.TStopInsulinButton, invokeInstructionStopInsulin);

            addTextInputHandler(Resource.Id.TStopInsulinInput, (sender, args) =>
            {
                enableButtons(CommonUtils.validateDuration((sender as EditText).Text), Resource.Id.TStopInsulinButton);
            });

        }
        public override void dataUpdate(Status pStatus)
        {

            eBolus = pStatus.eBolus;
            basal = pStatus.basal;

            showUpdate();
        }

        private void showUpdate()
        {

            string result = null;

            if (basal != null && basal.isActive())
                result = basal.ToFormatted();

            if (eBolus != null && eBolus.isActive())
                result = (result != null ? result + "<br>" : "") + eBolus.ToFormatted();

            setCallout(result);
        }

        async private void invokeInstructionStopInsulin(object sender, EventArgs args)
        {
            var input = view.FindViewById<EditText>(Resource.Id.TStopInsulinInput);
            hideKeyboard();
            input.ClearFocus();


            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }
            // -------------------------------------------

            var duration = CommonUtils.Text2Duration(getTextInputFor(Resource.Id.TStopInsulinInput));

            var evt = new EventStopAllInsulin().createNew(Event.SOURCE.HUMAN, duration);

            var result = await this.showDialog(new InstructionsDialog(Activity, evt));

            // -------------------------------------------         
            input.Text = "";


        }



    }
}