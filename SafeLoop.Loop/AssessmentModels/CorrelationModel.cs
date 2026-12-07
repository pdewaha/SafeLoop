using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class CorrelationModel : AssessmentModel
    {

        public const string TAG = "CorrelationModel";

        public CorrelationModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
        {

        }

        public override bool init()
        {

            return true;
        }


        public override bool run(Metrics pMetrics, Features pFeatures)
        {
            if (base.run(pMetrics, pFeatures) == false)
                return false;

            Log.i("TrendPrediction", "Correlation (" + 1 + ")");


            return true;
        }    
    }
}
