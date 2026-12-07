using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SafeLoop.Common;

namespace SafeLoop.Loop
{
    public class InsulinModel : AssessmentModel
    {
        public const string TAG = "InsulinModel";

        public InsulinModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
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

            if (haveInsulinLoad() == false || pMetrics.glycogen.activeDrift.HasValue == false)
            {
                Log.i(TAG, "Skipping analysis, no carb load or glycogen assessment");
                return true;
            }

            pMetrics.insulin.bolus.drift = pMetrics.glycogen.activeDrift;

            return true;
        }  
    }
}
