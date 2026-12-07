using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using SafeLoop.Common;

namespace SafeLoop.Loop
{
    public class DataSet : SortedDictionary<long, Metrics>
    {
        public const string TAG = "History";
        public const int ITEM_DEPTH = 12 * 24 * 8;

        Loop loop;

        int expectedBackCount;
        int expectedForwardCount;
        long? pivotIndex;

        public DataSet(Loop pLoop, Dictionary<long, Metrics> pDictionnary)
        {
            foreach (var item in pDictionnary)
                this.Add(item.Key, item.Value);

        }

        public DataSet(Loop pLoop, long? pPivotIndex=null) : base()
        {
            loop = pLoop;
            pivotIndex = pPivotIndex;
        }


        public Metrics prepare(DateTimeOffset pPivotTS, int pBackwardCount = Configuration.PREDICTION_SERIES_LENGTH, int pForwardCount = Configuration.PREDICTION_SERIES_LENGTH)
        {
            var savePastOnly = true;

            this.expectedBackCount = Configuration.ANALYSIS_ITEM_SIZE;
            this.expectedForwardCount = pForwardCount;

            var result = this.loop.loadRecent(pPivotTS, ITEM_DEPTH, pForwardCount).ToDictionary(x => x.index, x => x);

            if (result == null)
            {
                Log.e(TAG, "Couldn't load store");
                return null;
            }

            Metrics pivot = null;
           
            try
            {

                if (result.Where(x => x.Value.datetime < pPivotTS).Count() == 0)
                {
                    pivot = spawnForDate(Utils.generateTimeIndex(pPivotTS), pPivotTS);                 
                }
                else
                {
                    var closest = result.Where(x => x.Value.datetime < pPivotTS).OrderBy(x => Math.Abs((x.Value.datetime - pPivotTS).TotalSeconds)).First().Value;
                    var factor = Math.Round((pPivotTS - closest.datetime).TotalSeconds / Configuration.READING_INTERVAL);
                    var index =  (long)(closest.index + factor);

                    pivot = (result.ContainsKey(index)) ? result[index] : spawnForDate(index, pPivotTS);
                }

                result[pivot.index] =  pivot;

                pivotIndex = pivot.index;

                if (this.loop.save(pivot) == false)
                    return null;
                
                var creations = 0L;
                var startdate = pivot.datetime.AddSeconds(-1 * Configuration.READING_INTERVAL * this.expectedBackCount);
                var startindex = pivot.index - this.expectedBackCount;

                for (long index = startindex, j = 0; j <= this.expectedForwardCount+this.expectedBackCount; index++, j++)
                {
                    if (result.ContainsKey(index) == false)
                    {
                        var item = spawnForDate(index, startdate.AddSeconds(Configuration.READING_INTERVAL*j));

                        if ((savePastOnly==false || pivot.datetime >= item.datetime) && this.loop.save(item) == false)
                        {
                            Log.e(TAG, "Couldn't save spawned metric");
                            return null;
                        }

                        result.Add(index, item);
                        creations++;
                    }
                }

                Log.i(TAG, "Created (" + creations + ") metrics");

                this.Clear();
                foreach (var item in result)
                  //  if (item.Key >= startindex && item.Key <= startindex + this.expectedBackCount + this.expectedForwardCount)                        
                        this.Add(item.Key, item.Value);

            } catch (Exception e)
            {
                Log.e(TAG, "Error during metrics recovery", e);
                return null;
            }

            return pivot;
        }

        public Metrics findClosest(DateTimeOffset pTS)
        {

            var metrics = this.Values.Where(x => x.rawBG.HasValue==false && Math.Abs((x.datetime - pTS).TotalMinutes) < 2 * Configuration.DATAPOINT_INTERVAL).OrderBy(x => Math.Abs((x.datetime - pTS).TotalSeconds)).FirstOrDefault();

            if (metrics != null && Math.Abs((metrics.datetime - pTS).TotalSeconds) < Configuration.READING_INTERVAL / 2d)
                return metrics;

            return null;
        }

        public DataPoints extract(Func<Metrics, double?> pSelector)
        {
            return new DataPoints(this.Values.ToDictionary(x => x.index, x => pSelector(x)));
        }

        public bool validateHistory(long pPivotIndex, int pMinLookbackDistance)
        {
            if (this.Where(x=>x.Value.index <= pPivotIndex).Count() < pMinLookbackDistance)
            {
                Log.i(TAG, "History not big enough for adaption analysis");
                return false;
            }

            for (var i = pPivotIndex; i > pPivotIndex - pMinLookbackDistance; i--)
                if (this.ContainsKey(i) == false || this[i].BG.HasValue == false)
                {
                    Log.i(TAG, "History isn't valid, couldn't find complete series or not complete with bg values");
                    return false;
                }


            return true;
        }

        public DataSet getSubSet(DateTimeOffset pStartTS, DateTimeOffset pStopTS)
        {
            var result = new DataSet(this.loop, pivotIndex) { expectedBackCount = this.expectedBackCount, expectedForwardCount = this.expectedForwardCount };

            foreach (var item in this)
                if (item.Value.datetime >= pStartTS && item.Value.datetime<= pStopTS)
                    result.Add(item.Key, item.Value);

            return result;
        }

        public DataSet getSubSet(long pStartIndex, int pCount)
        {
            var result = new DataSet(this.loop, pivotIndex) { expectedBackCount = this.expectedBackCount, expectedForwardCount = this.expectedForwardCount };

            foreach (var item in this)
                if (item.Key >= pStartIndex &&  result.Count < pCount)
                    result.Add(item.Key, item.Value);

            return result;
        }

        public List<Metrics> getMetrics()
        {
            return this.Values.Where(x=>x.index >= this.pivotIndex.Value-this.expectedBackCount && x.index <= this.pivotIndex+this.expectedForwardCount).ToList();
        }

        public Metrics getMetricByID(long pID)
        {
            return this.ContainsKey(pID) ? this[pID] : null;
        }

        public bool contains(Metrics pMetrics)
        {
            return this.ContainsKey(pMetrics.index);
        }

        public CompactDataPoints getAsCompact(Func<Metrics, double?> pSelector)
        {
            var start = (int)this.Min(x => x.Key);
            var stop = (int)this.Max(x => x.Key);

            var result = new CompactDataPoints()
            {
                start = start,
                stop = stop,
                series = new double?[(stop-start)+1]
            };

            for (int i = result.start, j = 0; i <= result.stop; i++, j++)
                result.series[j] = pSelector(this.getMetricByID(i));

            return result;
        }           

        private Metrics spawnForDate(long pIndex, DateTimeOffset pDateTime,  double pAccuracy = 0.1d)
        {
            var result = new Metrics()
            {
                id = pIndex.ToString(),
                index = pIndex,
                datetime = pDateTime,

                glycogen = new GlycogenEffect() {
                    expected = 0,
                    dose = null
                },

                insulin = new InsulinEffect()
                {
                    basal = new BasalEffect()
                    {
                        dose = null,
                        planned = new BasalEffect { dose = null }
                    },             
                },

                adaptation = new Adaptation(),
                accuracy = pAccuracy
                
            };

            return applyTemporarySettingsTo(result);
        }

        public bool applyTemporarySettings(Metrics pPivot)
        {
            foreach (var item in this.Values)
                if (item.index > pPivot.index)
                    applyTemporarySettingsTo(item);

            return true;
        }

        private Metrics applyTemporarySettingsTo(Metrics pMetric)
        {
            var settings = this.loop.getProfileSettingFor(pMetric.datetime);
            var ebolus = this.loop.getPump().getEBolus();
            var basal = this.loop.getPump().getTemporaryBasal();
            var target = new Target() { high = settings.highTarget, low = settings.lowTarget };

            if (this.loop.getTemporaryTarget() != null && this.loop.getTemporaryTarget().isActive(pMetric.datetime))
                target = this.loop.getTemporaryTarget();

            pMetric.features = Features.fromSettingsAndProfile(this.loop.getConfiguration(), settings, target);
            pMetric.glycogen.expected = settings.glycogenInflux / 12d;

            if (pMetric.glycogen.dose.HasValue==false)
                pMetric.glycogen.dose = settings.glycogenInflux / 12d;

            pMetric.insulin.basal.planned = new BasalEffect { dose = settings.pumpBasal / 12d };
            pMetric.insulin.basal.dose = basal != null && basal.isActive(pMetric.datetime) ? basal.getEnactedIn(5) : settings.pumpBasal / 12d;            
            pMetric.insulin.eBolus.dose = ebolus != null && ebolus.isActive(pMetric.datetime) ? ebolus.getEnactedIn(5) : 0d;

            return pMetric;
        }

        public double getBolus()
        {
            return this.Sum(x => x.Value.getBolus());
        }

        public double getEBolus()
        {
            return this.Sum(x => x.Value.getEbolus());
        }

        public double getCarbs()
        {
            return this.Sum(x => x.Value.getCarbs());
        }
    }
}
