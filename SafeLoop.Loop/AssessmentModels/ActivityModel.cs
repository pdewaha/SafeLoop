using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class ActivityModel : AssessmentModel
    {
        public const string TAG = "ActivityModel";

        private DataPoints history;

        public ActivityModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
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

            this.history = this.loop.getHistory().extract(x => x.activity.current ?? 0d);

            pMetrics.activity.mean = this.history.mean;
            pMetrics.activity.deviation = this.history.deviation;
            pMetrics.activity.min = this.history.lowest;
            pMetrics.activity.max = this.history.highest;
            pMetrics.activity.samples = this.history.Count();

            pMetrics.activity.score = this.establishScore(pMetrics.activity);

            Log.i(TAG, "Established activity score to ("+pMetrics.activity.score.Text()+") with current value ("+pMetrics.activity.current.Text()+")");

            //pMetrics.insulin.basal.drift = pMetrics.glycogen.activeDrift;
            /*
            if (adjustFuturGlycogen(pMetrics, pMetrics.glycogen.activeDrift.Value) == false)
            {
                Log.e(TAG, "Error evaluating basal");
                return false;
            }*/

            return true;
        }

        private double? establishScore(Activity pActivity)
        {
            if (pActivity.mean.HasValue==false || pActivity.mean.Value == 0 || pActivity.current.HasValue==false)
                return 1d;

            if (pActivity.samples < Configuration.MINIMUM_ACTIVITY_SAMPLES)
                return 1d;

            return Math.Max(1, pActivity.current.Value/pActivity.mean.Value);
        }
            
        /*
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

        */
    }
}
