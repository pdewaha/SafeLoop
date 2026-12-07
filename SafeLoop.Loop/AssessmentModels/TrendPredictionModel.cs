using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class TrendPredictionModel : AssessmentModel
    {
        public const string TAG = "TrendPredictionModel";

        public TrendPredictionModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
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

            if (pMetrics.BG.HasValue == false)
                return true;

            return true;
        }

    }
}
