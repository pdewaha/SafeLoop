using SafeLoop.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class CarbEffectModel : DistributedEffectModel
    {
        
        public CarbEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {
        
        }

        public override EffectDistribution getEffectDistribution(Metrics pMetrics, bool pForceCalculation)
        {
            if (pForceCalculation)
                return Distributions.generateCarbEffect(pMetrics.carb.dose.Value, pMetrics.carb.glyIndex, this.features.cPeaktime, this.features.cHalftime, this.features.cAbsorptionPerHour);

            return new EffectDistribution(pMetrics.carb.dose, pMetrics.carb.glyIndex, this.features.cPeaktime, this.features.cHalftime, this.features.cAbsorptionPerHour);
        }

        public override double getSlotImpactAmplifier(Metrics pMetrics)
        {
            return this.features.cif * this.features.cAdjustment;
        }

        public override double getSlotEffectAmplifier(Metrics pMetrics)
        {
            return 1;// pMetrics.carbs;
        }
    }
}
