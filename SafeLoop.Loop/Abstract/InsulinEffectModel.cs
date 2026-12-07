using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class InsulinEffectModel : DistributedEffectModel
    {

        public InsulinEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        }

        public override EffectDistribution getEffectDistribution(Metrics pMetrics, bool pForceCalculation)
        {
            if (pForceCalculation)
                return Distributions.generateInsulinEffect(this.features.iLeadtime, this.features.iPeaktime, this.features.iHalftime);

            return new EffectDistribution(this.features.iLeadtime, this.features.iPeaktime, this.features.iHalftime);
        }
        
        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return pMetrics.features.isf * pMetrics.features.iAdjustment;
        }
    }
}
