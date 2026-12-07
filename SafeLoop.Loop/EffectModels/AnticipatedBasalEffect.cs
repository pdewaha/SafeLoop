using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class AnticipatedBasalEffectModel : InsulinEffectModel
    {

        public AnticipatedBasalEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        }

        // actual basal in past, planned basal in future (no temp basal consideration)
        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return pMetrics.index <=this.pivot.index ? (pMetrics.insulin.basal.dose ?? 0d) : (pMetrics.insulin.basal.planned.dose ?? 0d);
        }

        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return -1*this.features.isf *  this.features.iAdjustment;// pMetrics.isf;;// pMetrics.isf;
        }

    }
}
