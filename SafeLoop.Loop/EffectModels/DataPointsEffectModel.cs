using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class DataPointsEffectModel : EffectModel
    {

        DataPoints series;

        public DataPointsEffectModel(Features pFeatures, IEffectContainer pEffectContainer) : base(pFeatures, pEffectContainer)
        {

        }

        public bool configure(DataPoints pSeries, Metrics pPivot, int pEffectDelay=1)
        {
            return base.configure(null, pPivot, pEffectDelay);
        }
        //return base.configure(this.loop.getHistory().getSubSet(pPivot.index, Configuration.PREDICTION_SERIES_LENGTH), pPivot, pEffectDelay);


        public override double evaluateAt(int pIndex)
        {
            var key = allocate(pIndex);

            foreach (var item in this.series)
                if (item.Key == key)
                    return item.Value.y ?? 0d;

            return 0;
        }
    }
}
