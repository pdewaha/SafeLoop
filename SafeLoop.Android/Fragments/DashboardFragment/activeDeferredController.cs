using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System;
using SafeLoop.Loop;

namespace SafeLoop.Droid
{
    public class activeDeferredController : viewController
    {
        public const string TAG = "ActiveDefferedController";

        /*
        TextView eBolusBox;
        TextView basalBox;
        */
        StretchedDose eBolus;
        StretchedDose basal;

        bool percentageView; 

        
        public activeDeferredController() : base()
        {
            percentageView = true;
        }

        public override void OnCreate()
        {
            base.OnCreate();

           // eBolusBox = view.FindViewById<TextView>(Resource.Id.eBolusInfo);
            //basalBox = view.FindViewById<TextView>(Resource.Id.basalInfo);
      
            addClickHandler(Resource.Id.eBolusInfo, eBolusDialog);
            addClickHandler(Resource.Id.basalInfo, basalSwitch);

            addLongClickHandler(Resource.Id.eBolusInfo, eBolusLongClick);

            this.setComplexTitle(Resource.Id.basalInfo, "Basal");
            this.setComplexTitle(Resource.Id.eBolusInfo, "eBolus");

        }

        private void eBolusLongClick()
        {

            if (eBolus==null || eBolus.isActive() == false)
                return;

            SL.eventMng.execute(new EventCancelEBolus().createNew(Event.SOURCE.HUMAN, eBolus));            
        }    


        public async void eBolusDialog()
        {

            if (eBolus == null)
            {
                await this.showDialog(new eBolusDialog(Activity, 0, 0));
            }
            else
            {
                var evt = this.getContext().spawnEvent<EventCancelEBolus>().createNew(Event.SOURCE.HUMAN, eBolus);

                await this.showDialog(new InstructionsDialog(Activity, evt));
            }
        }

        public async void basalSwitch()
        {
            /*
            if (basal.isTemporaryBasal())
            {
                var evt = this.getContext().spawnEvent<EventCancelTemporaryBasal>().createNew(Event.SOURCE.HUMAN, basal);
                await this.showDialog(new InstructionsDialog(Activity, evt));
                return;
            }

            await this.showDialog(new basalDialog(Activity, 0, 0));*/

            percentageView = !percentageView;
            calculateDeferred();
        }


      

        public async override void dataUpdate(Status pStatus)
        {
            try
            {
                eBolus = pStatus.eBolus;
                basal = pStatus.basal;

                calculateDeferred();
     
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }


        public async void calculateDeferred()
        {
            if (eBolus != null && eBolus.isActive())
            {
                this.setComplexValue(Resource.Id.eBolusInfo, eBolus.ToFormatted(true), ViewUtils.ATTENTION_LEVEL.WARNING);
            }
            else
            {
                this.setComplexValue(Resource.Id.eBolusInfo, "<b>Not</b> active", ViewUtils.ATTENTION_LEVEL.NEUTRAL);
            }

            if (basal != null && basal.isActive())
            {
                var reference = this.getStatus().isActualStatus() ? this.getStatus().metrics.insulin.basal.planned.dose.Value*12d : (double?) null;
                this.setComplexValue(Resource.Id.basalInfo, basal.ToFormatted(true, percentageView ? reference : (double?) null), basal.isSuspended() ? ViewUtils.ATTENTION_LEVEL.WARNING : ViewUtils.ATTENTION_LEVEL.NEUTRAL);
            }

        }
    }
}