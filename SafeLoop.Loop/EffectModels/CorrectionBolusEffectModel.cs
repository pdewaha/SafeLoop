using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class CorrectionBolusEffectModel : InsulinEffectModel
    {
        public CorrectionBolusEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        }


        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return pMetrics.insulin?.correction?.dose ?? 0d;
        }
        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return -this.features.isf * this.features.iAdjustment;
        }
    }
}
