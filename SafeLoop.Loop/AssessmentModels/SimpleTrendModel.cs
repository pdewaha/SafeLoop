using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class SimpleTrendModel : AssessmentModel
    {
        public const string TAG = "SimpleTrendModel";

        public const int EXTRAPOLATE = 30;
        public const int INPUT_LENGTH = 6;

        double[] trendPrediction;

        public SimpleTrendModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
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

            if (pMetrics.BG.HasValue == false)
                return true;
     /*
            var dataset = this.loop.getHistory().getDatapoints().Where(x => x.BG.HasValue);
            var bgSeries = dataset.transform(x => x.BG.Value).getEnding(INPUT_LENGTH);
            */

            var bgSeries =  this.loop.getSeries(Series.FILTERED_BG).getEnding(INPUT_LENGTH);

            var trend = bgSeries.generateTrend(EXTRAPOLATE);

            this.loop.addSeries(Series.TREND_BG_PREDICTION, trend);

            return true;
        }

    
    }
}
