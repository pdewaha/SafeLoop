//using Android.Support.Design.Widget;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System;
using System.Collections.Generic;
 
using SafeLoop.Common;
using Google.Android.Material.TextField;

namespace SafeLoop.Droid
{
    public class loopController : viewController
    {

        private bool switchListenerEnabled;

        public loopController() : base()
        {
            switchListenerEnabled = true;
        }

        public override void OnCreate()
        {
            base.OnCreate();

            addSwitchHandler(Resource.Id.TLoopSwitch, invokeInstructionLoopSwitched);
            addButtonHandler(Resource.Id.TLoopSuspendButton, invokeLoopSuspension);

            addTextInputHandler(Resource.Id.TLoopSuspendTextinput, (sender, args) =>
            {
                enableButtons(CommonUtils.validateIU((sender as EditText).Text), Resource.Id.TLoopSuspendButton);
            });
        }

        public override void dataUpdate(Status pStatus)
        {
            /*
            var status = (DataPoint.LOOP)pstatus.OAPSstatus;
            var enabled = !(status.Equals(DataPoint.LOOP.DISABLED) || status.Equals(DataPoint.LOOP.SUSPENDED) || status.Equals(DataPoint.LOOP.WARNING));

            setSwitch(enabled);

            string callout = null;

            if (status.Equals(DataPoint.LOOP.WARNING))
            {
                callout = "Loop is out of date";
            }
            else
            if (status.Equals(DataPoint.LOOP.SUSPENDED))
            {
                callout = "Loop is suspended";
            }

            setCallout(callout, ViewUtils.ATTENTION_LEVEL.WARNING);

            var view = this.view.FindViewById<LinearLayout>(Resource.Id.TLoopSuspend);

            view.Visibility = !enabled ? ViewStates.Gone : ViewStates.Visible;
            */
        }

        private void setSwitch(bool pEnable)
        {
            switchListenerEnabled = false;

            try
            {
                var sw = view.FindViewById<Switch>(Resource.Id.TLoopSwitch);
                sw.Checked = pEnable;

            }
            catch (Exception)
            {

            }
            switchListenerEnabled = true;

        }

        async private void invokeInstructionLoopSwitched(object sender, CompoundButton.CheckedChangeEventArgs e)
        {

            if (switchListenerEnabled == false)
            {
                return;
            }

            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }
            // -------------------------------------------

            Event evt = new EventSetLoop().createNew(Event.SOURCE.HUMAN, this.getStatus().status.getStatus(), this.getStatus().status.getDuration());/* : new EventStopLoop().createNew(Event.SOURCE.HUMAN);*/

            var result = await this.showDialog(new InstructionsDialog(Activity, evt));

            // user declined, rollback switch
            if (result == false)
            {
                setSwitch(!e.IsChecked);
            }
            else
            {
                setCallout(null);
            }
        }


        async private void invokeLoopSuspension(object sender, EventArgs args)
        {

            var input = view.FindViewById<EditText>(Resource.Id.TLoopSuspendTextinput);
            hideKeyboard();
            input.ClearFocus();

            if (isInstructionSystemAvailable(true) == false)
            {
                return;
            }

            // -------------------------------------------
            /*
            var duration = CommonUtils.Text2Duration(getTextInputFor(Resource.Id.TLoopSuspendTextinput));

            var evt = new EventSuspendLoop().createNew(Event.SOURCE.HUMAN, duration);
            
            var result = await this.showDialog(new InstructionsDialog(fragment.Activity, evt));
            input.Text = "";

            if (result == true)
            {
                setCallout(null);
            }*/


            // -------------------------------------------

        }
    }
}