using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using System;
using SafeLoop.Droid.Background;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.Droid
{
    public class ProfileController : viewController
    {
        public const string TAG = "ProfileController";

     
        Profile profile;

        TextView profileBox;
        TextView errorBox;

        Action updateTimerCB;
        Alerts.LEVEL level;
        TextView stopBox;
        string errorMessages;

        public ProfileController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            stopBox = view.FindViewById<TextView>(Resource.Id.stopAllInsulinText);
            addClickHandler(stopBox.Id, loopStatusDialog);

            errorBox = view.FindViewById<TextView>(Resource.Id.errorInfo);
            addClickHandler(errorBox.Id, errorDialog);
            errorBox.setVisible(true);

            profileBox = view.FindViewById<TextView>(Resource.Id.profileInfo);
            addClickHandler(profileBox.Id, profileDialog);


        }

        public override void timerUpdate()
        {
            if (updateTimerCB != null)
                updateTimerCB();
        }

        public async void errorDialog()
        {
            await this.showDialog(new ConfirmationDialog(this.Activity, errorBox.Text, errorMessages)); 
        }

        public async void loopStatusDialog()
        {
            await this.showDialog(new LoopSetDialog(this.Activity, this.getStatus().status));
        }

        public async void profileDialog()
        {

            if (this.profile.getDuration()==0)
                await this.showDialog(new profileDialog(Activity));
            else
            {
                var evt = this.getContext().spawnEvent<EventCancelTemporaryProfile>().createNew(Event.SOURCE.HUMAN);
                await this.showDialog(new InstructionsDialog(Activity, evt));
            }
        }

        public async override void dataUpdate(Status pStatus)
        {
            try
            {
  
                this.profile = pStatus.profile;

                if (pStatus.conclusion.errors != null && pStatus.conclusion.errors.Count() > 0)
                {
                    errorBox.updateAttentionLevel(ViewUtils.ATTENTION_LEVEL.ALERT);
                    errorBox.setVisible(true);
                    errorBox.Text = String.Format("({0}) Errors", pStatus.conclusion.errors.Count());

                    errorMessages = String.Join('\n', pStatus.conclusion.errors.Values);
                }
                else
                    errorBox.setVisible(false);

                calculate();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }

        public async void calculate()
        {
            updateTimerCB = null;

            //     if (isOnStop()) {
            updateTimerCB = () =>
            {
                var status = this.getStatus().status.ToString();
                var indication = ViewUtils.ATTENTION_LEVEL.OK;

                if (this.getStatus().status.isActive(LoopStatus.STATUS.OFFLINE))
                    indication = ViewUtils.ATTENTION_LEVEL.WARNING;

                if (this.getStatus().status.isActive(LoopStatus.STATUS.SUSPEND_INSULIN))
                    indication = ViewUtils.ATTENTION_LEVEL.WARNING;

                //var remaining = remainingTempStatus(this.getStatus().status).Value;

                string message = null;

                if (this.getStatus().status.getDuration() > 0)
                    status = string.Format("{0}, <b>{1:0}</b>", status, CommonUtils.TimeSpanToLiteral(new TimeSpan(0, (int)this.getStatus().status.getDuration(), 0), false, true));

                if (status != null)
                    this.renderText(status, indication);

                this.renderText(status, indication);
            };

            updateTimerCB();


            this.profileBox.setHTMLWithFading(this.profile.ToFormatted(), this.profile.getModulation()==1 ? ViewUtils.ATTENTION_LEVEL.NEUTRAL : ViewUtils.ATTENTION_LEVEL.WARNING);
            this.profileBox.setVisible(true);
        }

        private void renderText(string pText, ViewUtils.ATTENTION_LEVEL? pAttention = null)
        {
            this.stopBox.setHTMLWithFading(pText, pAttention);
            //this.setComplexValue(this.stopBox.Id, pText, pAttention ?? ViewUtils.ATTENTION_LEVEL.NEUTRAL);
        }
    }
}