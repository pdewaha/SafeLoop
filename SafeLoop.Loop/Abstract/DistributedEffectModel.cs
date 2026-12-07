using SafeLoop.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class DistributedEffectModel : EffectModel
    {

        protected Dictionary<string, EffectDistribution> effectDistributions;        
        private bool pivotSlideMode;

        public DistributedEffectModel(Features pFeatures, IEffectContainer pEContainer) : base(pFeatures, pEContainer)
        {
            effectDistributions = new Dictionary<string, EffectDistribution>();
            pivotSlideMode = false;
            latency = Configuration.LATENCY;
        }

        public void setPivotSlideMode(bool pEnabled)
        {
            pivotSlideMode = pEnabled;
        }

        public virtual bool configure(List<Metrics> pWorkingSet, Metrics pPivot = null)
        {
            if (base.configure(pWorkingSet, pPivot) == false)
                return false;

            return true;
        }

        public override double evaluateAt(int pIndex)
        {

            if (pIndex < 0)
                throw new IndexOutOfRangeException("EvaluateAt called with out of bounds index");

            var key = allocate(pIndex);

            if (this.effectSeries[key].y.HasValue)
                return this.effectSeries[key].y.Value;

            this.effectSeries[key].y = (pivotSlideMode) ? this.evaluateSliding(pIndex) : this.evaluateFuture(pIndex);

            return this.effectSeries[key].y ?? 0d;

         
        }

        private double evaluateFuture(int pIndex)
        {
            var result = 0d;
            var end = (int)Math.Min(pivotIndex, this.workingSet.Count - 1);

            for (int i = end, j = 0; i >= 0; i--, j++)
            {
                var metric = this.workingSet[i];

                if (this.getSlotEffectAmplifier(metric) != 0 && this.getSlotImpactAmplifier(metric) != 0)
                    result += calculateImpact(metric, (j + pIndex - this.latency), evaluateEffectDistribution(metric));
            }

            return result;
        }

        private double evaluateSliding(int pIndex)
        {
            var result = 0d;
            var end = (int)Math.Min(pivotIndex + pIndex, this.workingSet.Count - 1);

            for (int i = end, j = 0; i >= 0; i--, j++)
            {
                var metric = this.workingSet[i];

                if (this.getSlotEffectAmplifier(metric) != 0 && this.getSlotImpactAmplifier(metric) != 0)
                    result += calculateImpact(metric, j - this.latency, evaluateEffectDistribution(metric));
            }


            return result;
        }

        private double[] evaluateEffectDistribution(Metrics pMetrics)
        {
            var effectDistribution = this.getEffectDistribution(pMetrics, false);

            if (this.effectDistributions.ContainsKey(effectDistribution.ID) == false)
            {
                effectDistribution = this.getEffectDistribution(pMetrics, true);
                this.effectDistributions.Add(effectDistribution.ID, effectDistribution);
            }
            else
                effectDistribution = this.effectDistributions[effectDistribution.ID];

            return effectDistribution.getEffectSeries();
        }

        public abstract double getSlotImpactAmplifier(Metrics pMetrics);
        public abstract double getSlotEffectAmplifier(Metrics pMetrics);

        public abstract EffectDistribution getEffectDistribution(Metrics pMetrics, bool pForceCalculation);

        protected double calculateImpact(Metrics pMetrics, long pOffsetInMinutes, double[] pEffectDistribution)
        {
            if (pOffsetInMinutes >= pEffectDistribution.Length || pOffsetInMinutes < 0)
                return 0;

            var compound = this.getSlotEffectAmplifier(pMetrics) * pEffectDistribution[(int)pOffsetInMinutes];

            onboard += pOffsetInMinutes >= latency && pMetrics.index<=this.workingSet[(int)this.pivotIndex].index? Math.Abs(compound) : 0;

            return compound * this.getSlotImpactAmplifier(pMetrics);
        }
    }
}
