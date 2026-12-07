using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class PredictionModel : AssessmentModel
    {
        public const string TAG = "PredictionModel";

        private Predictions predictions;

        public PredictionModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
        {

        }

        public override bool init()
        {
            if (base.init() == false)
                return false;


            return true;
        }

        public override bool run(Metrics pMetrics, Features pFeatures)
        {
            if (base.run(pMetrics, pFeatures) == false)
                return false;

            predictions = new Predictions(this.loop);

            if (predictions.run(this.history, pFeatures, pMetrics) == false)
            {
                Log.e(TAG, "Predictions could not be run");
                return false;
            }

            predictions.registerIndicators(pMetrics);
           
            return true;
        }
    }
}
