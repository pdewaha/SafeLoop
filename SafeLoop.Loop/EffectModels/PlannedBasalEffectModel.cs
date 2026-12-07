using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class PlannedBasalEffectModel : BasalEffectModel
    {
        public PlannedBasalEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        }

        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return pMetrics.insulin.basal.planned.dose ?? 0d;
        }
        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return -1 * this.features.isf * this.features.iAdjustment;
        }
    }
}
