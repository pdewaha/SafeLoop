
using SafeLoop.BCL;
using System;
using System.Threading.Tasks;
 

namespace SafeLoop.Droid
{
    class analyticsTreatmentController : viewController
    {

        public override void OnResume()
        {
            base.OnResume();
            updateSummary(this.getStatus());
        }

        public override void dataUpdate(Status pStatus)
        {
            updateSummary(pStatus);
        }

        private void updateSummary(Status pStatus)
        {
            try
            {
                var analysis = pStatus?.metrics?.analysis;
                var today = analysis?.today;
                var yesterday = analysis?.yesterday;

                if (yesterday != null)
                {
                    updateText(Resource.Id.dbTDDYBolus, string.Format("{0:0.##}", yesterday.bolus));
                    updateText(Resource.Id.dbTDDYBasal, string.Format("{0:0.##}", yesterday.basal));
                    updateText(Resource.Id.dbTDDYTotal, string.Format("{0:0.##}", yesterday.bolus + yesterday.basal));
                    updateText(Resource.Id.dbTDDYCarbs, string.Format("{0:0}", yesterday.carbs));
                    updateText(Resource.Id.dbYBG, string.Format("{0:0}", yesterday.avgBG));
                    updateText(Resource.Id.dbYA1C, string.Format("{0:0.0}", yesterday.a1c));
                }

                if (today != null)
                {
                    updateText(Resource.Id.dbTDDTBolus, string.Format("{0:0.##}", today.bolus));
                    updateText(Resource.Id.dbTDDTBasal, string.Format("{0:0.##}", today.basal));
                    updateText(Resource.Id.dbTDDTTotal, string.Format("{0:0.##}", today.basal + today.bolus));
                    updateText(Resource.Id.dbTDDTCarbs, string.Format("{0:0}", today.carbs));
                    updateText(Resource.Id.dbTBG, string.Format("{0:0}", today.avgBG));
                    updateText(Resource.Id.dbTA1C, string.Format("{0:0.0}", today.a1c));
                }
            }
            catch (Exception)
            {
            }
        }


    }
}