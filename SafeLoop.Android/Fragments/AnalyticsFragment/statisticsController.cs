using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
 
using System.Collections.Generic;
using System;

namespace SafeLoop.Droid
{
    class statisticsController : viewController
    {
        public const string TAG = "statisticsController";

        Dictionary<string, string> data;

        public override void OnCreate()
        {
            base.OnCreate();

            data = null;                
        }

     

        public async override void dataUpdate(Status pStatus)
        {
            try
            {
                var metrics = pStatus?.metrics;
                var features = metrics?.features;

                updateText(Resource.Id.dbPPI, metrics?.analysis?.prePeakInsulin);

                updateText(Resource.Id.dbIUDeficit, metrics?.analysis?.insulinRequirement);
                updateText(Resource.Id.dbIOB, metrics?.getInsulinOnBoard(false));
                updateText(Resource.Id.dbBIOB, metrics?.insulin?.basal?.onboard);
                updateText(Resource.Id.dbCOB, metrics?.carb?.onboard);
                updateText(Resource.Id.dbBGPrediction, metrics?.analysis?.probableBG);
                updateText(Resource.Id.dbSensitivity, features?.isf);
                updateText(Resource.Id.dbCarbPerIU, (features != null && features.cif != 0) ? (features.isf / features.cif) : (double?)null);

                updateText(Resource.Id.dbCarbExpected, metrics?.carb?.totalExpected);
                updateText(Resource.Id.dbCarbObserved, metrics?.carb?.totalObserved);
                updateText(Resource.Id.dbCarbDrift, metrics?.carb?.drift);

                updateText(Resource.Id.dbGlycoDrift, metrics?.glycogen?.activeDrift);
                updateText(Resource.Id.dbIOBPred, (pStatus?.bg.HasValue == true && metrics?.BG.HasValue == true && metrics?.insulin?.bolus != null) ? metrics.BG.Value + metrics.insulin.bolus.totalImpact : (double?)null);
                updateText(Resource.Id.dbSteps, metrics?.activity?.current);
                updateText(Resource.Id.dbStepsScore, metrics?.activity?.score);
            }
            catch (Exception)
            {
            }
        }
    }
}