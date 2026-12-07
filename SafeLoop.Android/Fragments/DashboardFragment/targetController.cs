using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using System;
using SafeLoop.Droid.Messages;
using SafeLoop.Common;
using SafeLoop.Loop;

namespace SafeLoop.Droid
{
    public class targetController : viewController
    {
        public const string TAG = "targetController";

        LinearLayout warningBox;



        Target target;
        LinearLayout targetBox;

        public targetController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();


            targetBox = view.FindViewById<LinearLayout>(Resource.Id.targetInfo);
            addClickHandler(targetBox.Id, targetDialog);
            

            this.setComplexTitle(targetBox.Id, "Target");

        }


        public async void targetDialog()
        {
            if (this.target.getDuration() == 0)
            {
                await this.showDialog(new targetDialog(Activity));
            }
            else
            {
                var evt = this.getContext().spawnEvent<EventCancelTemporaryTarget>().createNew(Event.SOURCE.HUMAN);
                await this.showDialog(new InstructionsDialog(Activity, evt));
            }
        }

        public override void OnResume()
        {
            base.OnResume();

            //     renderWarningAlert(Alerts.getActualLevel());
        }

       

        public override void dataUpdate(Status pMng)
        {
            base.dataUpdate(pMng);
            renderStatus(pMng);

        }

        private void renderStatus(Status pStatus)
        {

            this.target = pStatus.target;

            if (pStatus.target == null)
            {
                Log.e(TAG, "Received null target in dataUpdate, in profileController");
                return;
            }


            this.setComplexValue(this.targetBox.Id, target.ToFormatted(true), this.target.isTemporary() == false ? ViewUtils.ATTENTION_LEVEL.NEUTRAL : ViewUtils.ATTENTION_LEVEL.WARNING);
            
            //this.targetBox.setHTMLWithFading();
            //this.targetBox.setVisible(true);
        }

       
    }
}