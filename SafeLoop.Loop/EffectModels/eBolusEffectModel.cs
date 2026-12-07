using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class eBolusEffectModel : InsulinEffectModel
    {

        public eBolusEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        }

        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return pMetrics.insulin.eBolus.dose ?? 0d;
        }
        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return -1*this.features.isf *  this.features.iAdjustment;// pMetrics.isf;;// pMetrics.isf;
        }

    }
}
