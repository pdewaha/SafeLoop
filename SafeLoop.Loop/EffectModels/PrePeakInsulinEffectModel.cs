using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class PrePeakInsulinEffectModel : InsulinEffectModel
    {

        private int limit;

        public PrePeakInsulinEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {            
        }

        public override bool configure(List<Metrics> pWorkingSet, Metrics pPivot, int pEffectDelay = 1)
        {
            if (base.configure(pWorkingSet, pPivot, pEffectDelay) == false)
                return false;

            this.limit = (int)this.pivot.index - (int)Math.Round(this.features.iPeaktime / 5d);

            return true;
        }

        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return pMetrics.index >= this.limit && pMetrics.index <= this.pivot.index ? pMetrics.getBolus(true, true) : 0d;
        }
        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return -this.features.isf * this.features.iAdjustment;
        }
    }
}
