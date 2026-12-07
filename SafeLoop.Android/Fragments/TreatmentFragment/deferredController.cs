using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
 
using SafeLoop.Common;
using SafeLoop.Loop;
using Android.Widget;

namespace SafeLoop.Droid
{
    public class deferredController : viewController
    {
        public deferredController() : base()
        {

        }

        StretchedDose eBolus;
        StretchedDose basal;

        public override void OnCreate()
        {
            base.OnCreate();

         //   addButtonHandler(Resource.Id.TTempBasalButton, invokeInstructionBasal);
            addButtonHandler(Resource.Id.TEBolusButton, invokeInstructionEBolus);


            EventHandler<Android.Text.AfterTextChangedEventArgs> deferredValidation = (sender, args) =>
            {

                var input1 = view.FindViewById<EditText>(Resource.Id.TDeferredDuration);
                var input2 = view.FindViewById<EditText>(Resource.Id.TDeferredIU);

                var isValid = CommonUtils.validateDuration(input1.Text) && CommonUtils.validateIU(input2.Text);

                enableButtons(isValid, /*Resource.Id.TTempBasalButton,*/ Resource.Id.TEBolusButton);
            };

            addTextInputHandler(Resource.Id.TDeferredDuration, deferredValidation);
            addTextInputHandler(Resource.Id.TDeferredIU, deferredValidation);
        }

        public override void dataUpdate(Status pStatus) {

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

        async private void invokeInstructionEBolus(object sender, EventArgs args)
        {
            var input1 = view.FindViewById<EditText>(Resource.Id.TDeferredDuration);
            var input2 = view.FindViewById<EditText>(Resource.Id.TDeferredIU);
            hideKeyboard();
            if (input1.HasFocus)
            {
                input2.ClearFocus();
            }

            if (input2.HasFocus)
            {
                input2.ClearFocus();
            }

            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }
            // -------------------------------------------

            var iu = CommonUtils.Text2IU(getTextInputFor(Resource.Id.TDeferredIU));
            var duration = CommonUtils.Text2Duration(getTextInputFor(Resource.Id.TDeferredDuration));

            await this.showDialog(new eBolusDialog(this.Activity, iu, duration));

            // -------------------------------------------

            input1.Text = "";
            input2.Text = "";
        }


        async private void invokeInstructionBasal(object sender, EventArgs args)
        {
            hideKeyboard();

            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }

            // -------------------------------------------

            var iu = CommonUtils.Text2IU(getTextInputFor(Resource.Id.TDeferredIU));
            var duration = CommonUtils.Text2Duration(getTextInputFor(Resource.Id.TDeferredDuration));
            var timespan = new TimeSpan(0, duration, 0);
            var description = string.Format("Setting basal {0:0.##}iu/h for {1}{2}", iu, CommonUtils.TimeSpanToStringValue(timespan), CommonUtils.TimeSpanToStringUnit(timespan));

            var evt = this.getContext().spawnEvent<EventTemporaryBasal>().createNew(Event.SOURCE.HUMAN, iu, duration);

            await this.showDialog(new InstructionsDialog(Activity, evt));

            // -------------------------------------------

        }


    }
}