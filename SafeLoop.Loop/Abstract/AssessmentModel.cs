using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class AssessmentModel : Model
    {
        public enum RUN_MODE {
            PRE_RUN,
            POST_RUN
        };

        public const string TAG = "Model";
        private RUN_MODE runMode;
        protected Metrics previous;

        public AssessmentModel(Loop pLoop,  RUN_MODE pMode) : base (pLoop)
        {
            runMode = pMode;
        }

        public RUN_MODE getRunMode() {
            return this.runMode;
        }

        public override bool init()
        {
            if (base.init() == false)
                return false;

            return true;
        }

        protected bool haveInsulinLoad(bool pIncludeCorrections=false)
        {
            return previous != null && previous.getInsulinOnBoard(false, pIncludeCorrections) > Configuration.HAVE_BOLUS_THRESHOLD;
        }

        protected bool haveCarbLoad()
        {            
            return previous != null && previous.carb.onboard > Configuration.HAVE_CARB_THRESHOLD;
        }

        public virtual bool run(Metrics pMetrics, Features pFeatures)
        {
            current = pMetrics;
            previous = this.history.getMetricByID(current.index - 1); 

            return true;
        }
    }
}
