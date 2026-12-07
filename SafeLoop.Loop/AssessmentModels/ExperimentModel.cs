using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class ExperimentModel : AssessmentModel
    {
     
        public const string TAG = "ExperimentModel";


        protected DataSet store;

        public override bool run(Metrics pMetrics, Features pFeatures)
        {
            if (base.run(pMetrics, pFeatures) == false)
                return false;

            return true;
        }

        public ExperimentModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
        {

        }

        public override bool init()
        {
            return true;
        }


    }
}
