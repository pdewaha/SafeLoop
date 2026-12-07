using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class BasalModel : AssessmentModel
    {
        public const string TAG = "BasalModel";


        public BasalModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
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

            pMetrics.insulin.basal.drift = 1d;

            if (haveCarbLoad() /*|| haveInsulinLoad(false)*/)
            {
                Log.d(TAG, "Not adjusting basal glycogen, due to load");
                return true;
            }

            if (pMetrics.glycogen.activeDrift.HasValue == false)
            {
                Log.d(TAG, "No active drfit, skipping basal analysis");
                return true;
            }

            pMetrics.insulin.basal.drift = pMetrics.glycogen.activeDrift;

            if (adjustFuturGlycogen(pMetrics, pMetrics.glycogen.activeDrift.Value) == false)
            {
                Log.e(TAG, "Error evaluating basal");
                return false;
            }

            return true;
        }

        private bool adjustFuturGlycogen(Metrics pMetrics, double pDrift)
        {
            try
            {
                var set = this.history.getSubSet(pMetrics.index + 1, Configuration.GLYCO_DRIFT_SETTLE_TIMES).getMetrics();

                for (var i = 0; i < set.Count(); i++)
                    set[i].glycogen.dose = Stats.linearInterpolate(pMetrics.glycogen.expected * pDrift, set[i].glycogen.expected, Configuration.GLYCO_DRIFT_SETTLE_TIMES, i + 1);

                Log.i(TAG, "Modulated futur glycogen dose according to current drift feature (" + pDrift + ")");

            } catch (Exception e)
            {
                Log.e(TAG, "Error during futur glycogen adjust", e);
            }
            return true;
        }
    }
}
