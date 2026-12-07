using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class GlycogenModel : AssessmentModel
    {
        public const string TAG = "GlycogenModel";

        private const double ESTIMATION_THRESHOLD = 0.1d;
        private const double CORRECTION_DEPTH = 12;
        private const int MIN_GLYCOGENDRIFT_SAMPLES = 12;

        private DataSet history;


        public GlycogenModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
        {

        }

        public override bool init()
        {
            if (base.init() == false)
                return false;

            this.history = this.loop.getHistory();

            return true;
        }

        public override bool run(Metrics pMetrics, Features pFeatures)
        {
            if (base.run(pMetrics, pFeatures) == false)
                return false;

            pMetrics.glycogen.expected = this.getExpectedGlycogenInflux(pMetrics, previous);
            pMetrics.glycogen.expectedOverall = this.getExpectedGlycogenInflux(pMetrics, previous)+previous.getCarbImpacts();


            pMetrics.glycogen.dose = pMetrics.delta.HasValue ? (double?) adjustByNaiveApproach(pMetrics, previous) : pMetrics.glycogen.expected;

            if (pMetrics.glycogen.dose.HasValue == false)
                return true;

            pMetrics.glycogen.measuredGlycogenDrift = evaluateGlycogenDrift(pMetrics, pFeatures, 12);
            pMetrics.glycogen.glycogenDrift = constrainDrift(pMetrics.glycogen.measuredGlycogenDrift);

            pMetrics.glycogen.measuredFleetingGlycogenDrift = evaluateGlycogenDrift(pMetrics, pFeatures, 3);
            pMetrics.glycogen.fleetingGlycogenDrift = constrainDrift(pMetrics.glycogen.measuredFleetingGlycogenDrift);

            pMetrics.glycogen.activeDrift = this.determineDriftStrategy(pMetrics, pFeatures)  ?? 1d;

            return true;
        }


        private double? determineDriftStrategy(Metrics pMetrics, Features pFeatures)
        {
            var delta = pMetrics.delta;
            var fleetingDrift = pMetrics.glycogen.measuredFleetingGlycogenDrift;
            var drift = pMetrics.glycogen.measuredGlycogenDrift;         

            if (pMetrics.isFallingFast()  || (previous != null && previous.isFallingFast() && pMetrics.isFalling()))
            {
                Log.i(TAG, "Found significant fall with fleetingDrift (" + fleetingDrift + ") vs drift (" + drift + ")");

                return pMetrics.glycogen.fleetingGlycogenDrift;
            }

            return pMetrics.glycogen.glycogenDrift;
        }

      
        private double constrainDrift(double? pDrift)
        {
            return pDrift.HasValue ? Math.Max(Math.Min(pDrift.Value, Safety.LIMIT_MAX_GLYCOGEN_DRIFT), Safety.LIMIT_MIN_GLYCOGEN_DRIFT) : 1d;
        }

        private double? evaluateGlycogenDrift(Metrics pMetrics, Features pFeatures, int pObservatinoWindow)
        {
            var set = this.history.getSubSet(pMetrics.datetime.AddSeconds(-Configuration.READING_INTERVAL * pObservatinoWindow), pMetrics.datetime);

            if (set == null || set.Where(x => x.Value.BG.HasValue == false || x.Value.glycogen.expected == 0).Count() > 0 || set.Count() < pObservatinoWindow)
                return null;


            var observed = set.Sum(x => x.Value.glycogen.dose);
            var expected = set.Sum(x => x.Value.glycogen.expectedOverall);

            var drift = expected != 0 ? observed / expected : null;

            Log.d(TAG, "Evaluated glycogendrift to (" + (drift ?? double.PositiveInfinity) + ") on observation window ("+pObservatinoWindow+")");

            return drift;
        }

        private double adjustByNaiveApproach(Metrics pMetrics, Metrics pPreviousMetrics)
        {          
            return pMetrics.delta.Value + Math.Abs(this.getExpectedInsulinImpact(pMetrics, pPreviousMetrics)); /* + this.getExpectedGlycogenInflux(pMetrics, pPreviousMetrics);*/
        }

        // glycoInflux = Delta BG + |TotalImpact|
        private double getExpectedGlycogenInflux(Metrics pMetrics, Metrics pPrevious)
        {
            return pPrevious.features.expectedGlycogenInflux; /*+ pPrevious.getCarbImpacts();*/
        }

        private double getExpectedInsulinImpact(Metrics pMetrics, Metrics pPrevious)
        {
            return pPrevious.getInsulinImpact(true, true);
        }
    }
}