using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class GlycogenOptimizer : OptimizationModel
    {
        public const string TAG = "GlycogenOptimizer";

        protected Heap<GlycogenPad> heap;

        public override bool run()
        {
            if (base.run() == false)
                return false;

            for (var i = 0; i < 24; i++)
            {
                var reco = analyzeHour(i);
                if (reco == null)
                    continue;

                reco.explanation = "Significant deviation of of observed glycogen over ("+reco.samples.Text()+") samples";

                this.addRecommendation(reco);
            }

            return true;
        }

        private Optimization analyzeHour(int pHour)
        {
            var result = new Optimization(Optimization.TYPE.GLYCOGEN);

            var observedSet = this.heap.extract(pHour, x => x.observed);
            var expectedSet = this.heap.extract(pHour, x => x.expected);

            if (observedSet.Count() == 0 || expectedSet.Count() == 0)
                return null;

            result.hour = pHour;
            result.active = expectedSet.Average(x => x.Value.y).GetValueOrDefault();
            result.observed = observedSet.getMean();
            result.deviation = observedSet.deviation.GetValueOrDefault();
            result.max = observedSet.getMax();
            result.min = observedSet.getMin();
            result.samples = observedSet.Count();                

            return result;
        }

       

        public override bool init(DataSet pData)
        {
            if (base.init(pData) == false)
                return false;

            this.heap = new Heap<GlycogenPad>(pData, x => x.BG.HasValue && x.glycogen.dose.HasValue && x.carb.onboard < Configuration.HAVE_CARB_THRESHOLD && x.getInsulinOnBoard(false, false) < Configuration.HAVE_BOLUS_THRESHOLD);

            return true;
        }

        public GlycogenOptimizer(Optimizer pOptimizer) : base(pOptimizer)
        {

        }
    }
}
