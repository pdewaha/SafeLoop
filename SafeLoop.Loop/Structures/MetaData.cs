using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class MetaData
    {
        private Loop loop;
        private Metrics pivot;

        public MetaData(Loop pLoop, Metrics pPivot)
        {
            loop = pLoop;
            pivot = pPivot;
        }


        public bool hadCarbsDuringWindow(double pTimeFrame)
        {

            var latestCarbAdministration = (long?) loop.getHistory().OrderByDescending(x => x.Key).Where(x => (x.Value.carb.dose ?? 0d) > 0).Select(x => x.Key).FirstOrDefault();

            var interval = latestCarbAdministration != 0 ? (this.pivot.index - latestCarbAdministration) * Configuration.READING_INTERVAL / 60d : (double?)null;

            return interval.HasValue && interval.Value < pTimeFrame;            
        }

        
        public Metrics lastValidMetric
        {
            get
            {
                var series = loop.getHistory().getMetrics().Where(x => x.BG.HasValue);
                if (series == null)
                    return null;

                return series.OrderByDescending(x => x.index).FirstOrDefault();
            }
        }
        public Metrics currentMetric
        {
            get
            {
                return pivot;
            }
        }

        public double highTarget
        {
            get
            {
                return pivot.features.highTarget;
            }
        }
        public double lowTarget
        {
            get
            {
                return pivot.features.lowTarget;
            }
        }

        public double medianTarget
        {
            get
            {
                return (highTarget+lowTarget)/2d;
            }
        }

        public bool haveBGAssessment
        {
            get
            {
                return currentMetric != null && currentMetric.BG.HasValue;
            }
        }

        public double distanceToLastValid
        {
            get
            {
                return lastValidMetric == null || currentMetric == null ? 99999999 : Math.Abs(currentMetric.index - lastValidMetric.index);
            }
        }

         
        public double probableBG
        {
            get
            {
                if (this.loop.getSeries(Series.SYNTHETIC_BG_PREDICTION) == null)
                    throw new Exception("Brobable BG requested, but not prediction available");

                return this.loop.getSeries(Series.SYNTHETIC_BG_PREDICTION).final.Value;
            }
        }

        public double shortTrendBG
        {
            get
            {
                var series = this.loop.getSeries(Series.TREND_BG_PREDICTION);

                if (series == null)
                    throw new Exception("Short Trend prediction unavailable");

                return series[series.Keys[(int)Math.Min(3, series.Count - 1)]].y ?? 0d;
            }
        }
        public double minProbableBG
        {
            get
            {
                if (this.loop.getSeries(Series.SYNTHETIC_BG_PREDICTION) == null)
                    throw new Exception("Minimum probable BG requested, but not prediction available");

                return this.loop.getSeries(Series.SYNTHETIC_BG_PREDICTION).getMin();
            }
        }
    }
}
