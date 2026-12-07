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
    public class lastTreatmentController : viewController
    {
        public const string TAG = "lastTreatmentController";


        Carb lastCarbs;
        Bolus lastBolus;

        public lastTreatmentController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            addClickHandler(Resource.Id.LastCarbsInfo, lastCarbsDialog);
            addClickHandler(Resource.Id.LastBolusInfo, lastBolusDialog);

            addLongClickHandler(Resource.Id.LastBolusInfo, quickBolus);

            this.setComplexTitle(Resource.Id.LastCarbsInfo, "Carbs");
            this.setComplexTitle(Resource.Id.LastBolusInfo, "Bolus");
        }


        private void quickBolus()
        {
            if (this.getCloudSettings() == null)
                return;

            if (this.getCloudSettings().quickBolusDose == 0)
            {
                this.showToast("No quickbolus defined in settings", ViewUtils.ATTENTION_LEVEL.WARNING);
                return;
            }


            if (this.getCloudSettings().safetyPromptOnHighBolus <= this.getCloudSettings().quickBolusDose)
                this.showToast(string.Format("Quick bolus {0:0.##}iu over safety limit", this.getCloudSettings().quickBolusDose), ViewUtils.ATTENTION_LEVEL.WARNING);
            else
                SL.eventMng.execute(this.getContext().spawnEvent<EventCorrection>().createNew(Event.SOURCE.HUMAN, this.getCloudSettings().quickBolusDose));


        }



        public async void lastBolusDialog()
        {

            await this.showDialog(new bolusDialog(Activity, Event.SOURCE.HUMAN));
            /*

            if (lastBolus == null || lastBolus.id == null)
                return;

            var evt = await SL.fs.get<Event>(this.lastBolus.id);

            if (evt != null)
            {
                if (evt.tag.Equals(EventCorrection.TAG) || evt.tag.Equals(EventFood.TAG))
                {
                    await new EventDetailDialog(Activity, evt).Show();
                    return;
                }
            }

            await new ConfirmationDialog(Activity, "Protocol entry not found", "Couldn't find a protocol entry, probably issued through AAPS or by sms directly").Show();*/
        }


        public async void lastCarbsDialog()
        {

            await this.showDialog(new MealDialog(Activity, null));
            /*
            if (lastCarbs == null || lastCarbs.id == null)
                return;

            var evt = await SL.fs.get<Event>(this.lastCarbs.id);

            if (evt != null)
            {
                await new EventDetailDialog(Activity, evt).Show();
                return;
            }

            await new ConfirmationDialog(Activity, "Protocol entry not found", "Couldn't find a protocol entry, probably issued through AAPS or by sms directly").Show();*/
        }

        public async override void dataUpdate(Status pStatus)
        {
            try
            {

                lastBolus = pStatus.lastBolus;
                lastCarbs = pStatus.lastCarb;

                calculateLastActivity();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }


        public void calculateLastActivity()
        {

            
            this.setComplexValue(Resource.Id.LastBolusInfo, lastBolus!=null ? lastBolus.ToFormatted(true) : "N/A", null);
            this.setComplexValue(Resource.Id.LastCarbsInfo, lastCarbs!=null ?  lastCarbs.ToFormatted(true) : "N/A", null);

        }
    }
}