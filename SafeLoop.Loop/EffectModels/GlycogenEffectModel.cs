using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class GlycogenEffectModel : EffectModel
    {
        
        public GlycogenEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {

        }

        public override bool configure(List<Metrics> pWorkingSet, Metrics pPivot, int pEffectDelay = 1/*0*/)
        {

            var subset = pWorkingSet.Where(x => x.index >= pPivot.index).OrderBy(x => x.index).Take(Configuration.PREDICTION_SERIES_LENGTH+1).ToList();

            return base.configure(subset, pPivot, pEffectDelay);
        }
        //return base.configure(this.loop.getHistory().getSubSet(pPivot.index, Configuration.PREDICTION_SERIES_LENGTH), pPivot, pEffectDelay);


        public override double evaluateAt(int pIndex)
        {
            var key = allocate(pIndex);

            if (effectSeries[key].y.HasValue)
                return effectSeries[key].y.Value;

            effectSeries[key].y = 0d;


            var metric = this.workingSet[pIndex+1];

            if (metric.glycogen.dose.HasValue==false)
                throw new Exception("Bug: glycogen.dose has no value?");


            var value = metric.glycogen.dose.Value;

            effectSeries[key].y += value;

            return value;
        }
    }
}
