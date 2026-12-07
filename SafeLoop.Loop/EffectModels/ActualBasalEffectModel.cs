using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class ActualBasalEffectModel : BasalEffectModel
    {
        public ActualBasalEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        }

        // Considers temp basal in future.
        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return pMetrics.getBasal();
        }
        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return -1 * this.features.isf * this.features.iAdjustment;
        }
    }
}
