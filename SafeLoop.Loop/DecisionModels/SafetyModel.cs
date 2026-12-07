using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class SafetyModel : DecisionModel
    {
        public const string TAG = "SafetyModel";


        public override bool run()
        {
            if (base.run() == false)
                return false;

            return (this.metrics.BG.HasValue) ? this.handleBG() : this.handleNoBG();
        }

        private bool handleBG()
        {

            if (isLoopStatusActive(LoopStatus.STATUS.SUSPEND_INSULIN))
                return this.stopInsulin(Decision.CODES.SM_INSULIN_SUSPENDED_DUE_TO_LOOPMODE);

            if (this.metrics.BG.Value < this.features.lowTarget)
                return this.stopInsulin(Decision.CODES.SM_INSULIN_SUSPENDED_DUE_TO_BELOW_MEDIAN_SECURITY);

            return true;
        }

        private bool handleNoBG()
        {
            if (this.metrics.BG.HasValue == false)
            {

                if (this.metaData.lastValidMetric != null & this.metaData.lastValidMetric.BG.Value < this.medianTarget)
                    return this.stopInsulin(Decision.CODES.SM_NOBG_UNDER_MEDIAN_STOP_BASAL);

                if (this.metaData.distanceToLastValid >= Safety.MAX_NULL_BG_BEFORE_SHUTDOWN)
                    return this.stopInsulin(Decision.CODES.SM_NOBG_TOO_LONG_STOP_BASAL);

            }

            return true;
        }

        public override bool qualify(Metrics pMetrics, Features pFeatures, MetaData pMetaData)
        {

            if (base.qualify(pMetrics, pFeatures, pMetaData) == false)
                return false;          

            if (this.isLoopStatusActive(LoopStatus.STATUS.AAPS) || this.isLoopStatusActive(LoopStatus.STATUS.OFFLINE))
                return false;

            return true;
        }

        public SafetyModel(Loop pLoop) : base(pLoop)
        {

        }
    }
}
