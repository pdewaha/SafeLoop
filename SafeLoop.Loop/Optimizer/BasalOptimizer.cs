using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class BasalOptimizer : OptimizationModel
    {
        public const string TAG = "BasalOptimizer";

        protected Dictionary<int, Optimization> glycogen;

        public override bool run()
        {
            if (base.run() == false)
                return false;

            this.glycogen = this.optimizer.getOptimizationsFor(Optimization.TYPE.GLYCOGEN).ToDictionary(x=>x.hour??0, x=>x);

            for (var i = 0; i < 24; i++)
            {
                var reco = analyzeHour(i);
                if (reco == null)
                    continue;

                reco.explanation = "Based on glycogen observations ("+reco.samples.Text()+") samples";

                this.addRecommendation(reco);
            }

            return true;
        }

        private Optimization analyzeHour(int pHour)
        {
            var result = new Optimization(Optimization.TYPE.BASAL);
            var index = (pHour + 1) % 24;

            if (this.glycogen.ContainsKey(index) == false)
                return null;

            var glyco = this.glycogen[index];
            
            result.hour = pHour;
            result.active = this.getProfileSetting(pHour).pumpBasal;
            result.observed = (glyco.observed / this.getProfileSetting(pHour).isf)*12d;
            result.deviation = glyco.deviation;
            result.samples = glyco.samples;

            return result;
        }

        public override bool init(DataSet pData)
        {
            if (base.init(pData) == false)
                return false;

            return true;
        }

        public BasalOptimizer(Optimizer pOptimizer) : base(pOptimizer)
        {

        }
    }
}
