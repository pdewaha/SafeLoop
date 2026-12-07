using MathNet.Numerics.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Filter 
    {
        public const string TAG = "FilterModel";

        public const int EXTRAPOLATE = 12;
        public const int INPUT_LENGTH = 12;
        public const int MAX_LOOK_BACK_FILTER = 12 * 3;
        public const int CORRECTION_THRESHOLD = 2;
        
        private List<Metrics> correctedMetrics;
        private DataPoints filteredSeries;
        private Loop loop;

        public Filter(Loop pLoop) 
        {
            this.loop = pLoop;
            this.correctedMetrics = new List<Metrics>();
        }

        
        public bool run(Metrics pMetrics, Features pFeatures, Dictionary<DateTimeOffset, double> pHistory)
        {

            this.correctedMetrics.Clear();

            var maxLookback = pMetrics.index - MAX_LOOK_BACK_FILTER;

            List<Metrics> dataset;

            if (pHistory != null && pHistory.Count > 2)
            {
                var history = this.loop.getHistory().getSubSet(pHistory.Keys.Min().AddMinutes(Configuration.DATAPOINT_INTERVAL), pHistory.Keys.Max().AddMinutes(Configuration.DATAPOINT_INTERVAL));

                foreach (var item in pHistory)
                {
                    var metric = history.findClosest(item.Key);
                    if (metric != null)
                    {
                        metric.rawBG = item.Value;

                        if (this.correctedMetrics.Contains(metric) == false)
                            this.correctedMetrics.Add(metric);
                    }
                }
            }   
               
            dataset = this.loop.getHistory().Where(x => x.Value.index <= pMetrics.index && x.Value.index>=maxLookback).Select(x=>x.Value).ToList();

            //filteredSeries = avgFilter(dataset);
            filteredSeries = filterCurve(dataset);

            if (filteredSeries == null)
            {
                Log.w(TAG, "Couldn't calculate filtered BG series");
                return false;
            }

            this.loop.addSeries(Series.FILTERED_BG, filteredSeries);

            return correctHistory(dataset, filteredSeries);
        }


        private bool correctHistory(List<Metrics> pDataSet, DataPoints pFiltered)
        {

            for (var i = 1; i < pDataSet.Count; i++)
            {
                var setItem = pDataSet[i];
                var changeSpotted = pFiltered.ContainsKey(setItem.index) && (setItem.BG.HasValue == false || Math.Abs(setItem.BG.Value - pFiltered[setItem.index].y.Value) > CORRECTION_THRESHOLD);

                if (changeSpotted == false)
                    continue;
                
                setItem.BG = pFiltered[setItem.index].y;

                if (pDataSet[i - 1].BG.HasValue)
                    setItem.delta = setItem.BG - pDataSet[i - 1].BG;

                if (this.correctedMetrics.Contains(setItem)==false)
                    this.correctedMetrics.Add(setItem);

                if (this.loop.save(setItem))
                    Log.i(TAG, "Corrected index (" + setItem.index + ") with rawBG (" + (setItem.rawBG ?? -1) + ") and new bg (" + setItem.BG ?? -1 + ") with new delta ("+(setItem.delta??-1)+")");
                else
                    Log.w(TAG, "Couldn't BG correct index ("+setItem.index+")");
                
            }

            return true;
        }

        private DataPoints avgFilter(List<Metrics> pMetrics, int pMaxSize = Configuration.PREDICTION_SERIES_LENGTH)
        {
            if (pMetrics.Count == 0)
                return new DataPoints();

            var limitID = pMetrics.Max(x => x.index);
            var metrics = pMetrics.Where(x => x.rawBG.HasValue && x.index >= limitID - Configuration.PREDICTION_SERIES_LENGTH).ToDictionary(x => x.index, x => x);

            if (metrics.Count == 0)
            {
                return new DataPoints();
            }

            if (metrics.Count == 1)
            {
                return new DataPoints() { { metrics.Last().Key, metrics.Last().Value.rawBG.Value } };
            }

            var result = new SortedDictionary<long, double?>();
            var data = Stats.averageFilter(pMetrics.Select(x => x.rawBG).ToArray(), 5);
            for (var i = 0; i < pMetrics.Count; i++)
                result[pMetrics[i].index] = data[i];

            return cubicFilter(result);
        }


        private DataPoints filterCurve(List<Metrics> pMetrics, int pMaxSize = Configuration.PREDICTION_SERIES_LENGTH)
        {

            if (pMetrics.Count == 0)
                return new DataPoints();

            var limitID = pMetrics.Max(x => x.index);
            var metrics = pMetrics.Where(x => x.rawBG.HasValue && x.index >= limitID - Configuration.PREDICTION_SERIES_LENGTH).ToDictionary(x => x.index, x => x);

            if (metrics.Count == 0)
            {
                return new DataPoints();
            }

            if (metrics.Count == 1)
            {
                return new DataPoints() { { metrics.Last().Key, metrics.Last().Value.rawBG.Value } };
            }


            var set = new SortedDictionary<long, double?>(pMetrics.ToDictionary(x => x.index, x => x.rawBG));

            var keys = set.Keys.ToArray();
            foreach (var k in keys)
            {
                if (set.ContainsKey(k - 1) == false || set.ContainsKey(k + 1) == false)
                    continue;

                var y1 = set[k - 1];
                var y2 = set[k];
                var y3 = set[k + 1];

                var delta1 = y2 - y1;
                var delta2 = y3 - y2;

                if (delta1 < -5 && delta2 > 5)
                    set[k] = null;
            }

            return cubicFilter(set);
        }

        public DataPoints cubicFilter(SortedDictionary<long, double?> pSet) {

            //            var curve = Stats.cubicInterpolator(Array.ConvertAll<long, double>(pSet.Keys.ToArray(), k => (double)k), Array.ConvertAll<double?, double>(set.Values.ToArray(), v => (double)v.Value), 0);

            var keys = pSet.Where(x => x.Value.HasValue).Select(x => (double)x.Key).ToArray();
            var values = pSet.Where(x => x.Value.HasValue).Select(x => x.Value.Value).ToArray();

            var curve = Stats.cubicInterpolator(keys, values, 0);

            var result = new DataPoints();
            for (int i = (int)keys.Min(),j=0; i <= keys.Max(); i++,j++)
                result.Add(new DataPoint(i, curve[j]));

            return result;
        }


        public List<Metrics> getCorrectedMetrics()
        {
            return correctedMetrics;
        }
    }
}
