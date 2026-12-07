using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class CarbImpactModel : AssessmentModel
    {
        public const string TAG = "CarbImpactModel";

        public CarbImpactModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
        {
            
        }

        public override bool init()
        {
            if (base.init() == false)
                return false;

            return true;
        }
    
        public override bool run(Metrics pMetrics, Features pFeatures)
        {
            if (base.run(pMetrics, pFeatures) == false)
                return false;

            if (haveCarbLoad() == false || pMetrics.glycogen.activeDrift.HasValue==false)
            {
                Log.i(TAG, "Skipping analysis, no carb load or glycogen measurement");
                return true;
            }

            pMetrics.carb.observed = evaluateObservedCarbs(pMetrics);
            pMetrics.carb.totalObserved = evaluateTotalObservedCarbs(pMetrics);
            pMetrics.carb.totalAwaited = evaluateTotalAwaitedCarbsUntilNow(pMetrics);
            pMetrics.carb.totalExpected = evaluateTotalAwaitedCarbs(pMetrics);
            pMetrics.carb.drift = evaluateDrift(pMetrics);

            return true;
        }

        private double? evaluateDrift(Metrics pMetrics)
        {
            return pMetrics.carb.totalAwaited == 0 ? (double?) null : pMetrics.carb.totalObserved/pMetrics.carb.totalAwaited;
        }
        private double evaluateTotalAwaitedCarbsUntilNow(Metrics pMetrics)
        {
            var current = pMetrics;

            double awaitedCarbs = 0d;

            while ((current = this.loop.getHistory().getMetricByID(current.index - 1)) != null && hasMetricsCarbs(current))
                awaitedCarbs += current.carb.impact;

            return awaitedCarbs;
        }

        private double evaluateTotalAwaitedCarbs(Metrics pMetrics)
        {
            var current = pMetrics; 

            double awaitedCarbs = 0d;

            while ((current = this.loop.getHistory().getMetricByID(current.index - 1)) != null && hasMetricsCarbs(current))
                awaitedCarbs += current.carb.dose ?? 0d;

            return awaitedCarbs;
        }

        private double evaluateTotalObservedCarbs(Metrics pMetrics)
        {
            var current = pMetrics;

            double carbsObserved = 0d;

            do
            {
           //     while ((current = this.loop.getHistory().getMetricByID(current.index - 1)) != null && hasMetricsCarbs(current));
                carbsObserved += current.carb.observed;
            } while ((current = this.loop.getHistory().getMetricByID(current.index - 1)) != null && hasMetricsCarbs(current));


            return carbsObserved;
        }

        private bool hasMetricsCarbs(Metrics pMetrics)
        {
            return (pMetrics.carb.onboard >= 0.1 || pMetrics.carb.observed >= 0.01);
        }

        private double evaluateObservedCarbs(Metrics pMetrics)
        {
            return pMetrics.glycogen.dose.Value-pMetrics.glycogen.expected;
        }
    }
}
