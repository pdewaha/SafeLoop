using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq;
using MathNet.Numerics.Statistics;

namespace SafeLoop.Loop
{

    public class DataPoints  : SortedList<long, DataPoint> {


        public DataPoints() : base()
        {
            
        }


        public DataPoints(List<double?> pList)
        {
            for (var i = 0; i < pList.Count; i++)
                this.Add(i, new DataPoint(i, pList[i]));
        }

        public DataPoints(Dictionary<long, double?> pDictionary) : base()
        {
            foreach (var item in pDictionary)
                this.Add(item.Key, new DataPoint(item.Key, item.Value));
        }
        public bool complete { get { return isComplete(); } }

        public double? variance { get {  return executeStatistics(Statistics.Variance); } }

        public double? deviation { get { return executeStatistics(Statistics.StandardDeviation); } }
        public double? trendSlope { get { return TrendSlope(); } }
        public double? mean { get { return executeStatistics(Statistics.Mean); } }
        public double? skewness { get { return executeStatistics(Statistics.Skewness); } }
        public double? kurtosis { get { return executeStatistics(Statistics.Kurtosis); } }
        public double? final { get { return this.Values.Last().y; } }
        public double? lowest { get { return executeStatistics(Statistics.Minimum); } }
        public double? highest { get { return executeStatistics(Statistics.Maximum); } }

        public double? ValueAt(int pPosition)
        {
            return pPosition<Count ? this.Values.ToArray()[pPosition].y : (double?) null;
        }

        public DataPoints Fill(double? pValue, int pLength= Configuration.PREDICTION_SERIES_LENGTH)
        {
            for (var i = 0; i < pLength; i++)
                this.Add(i, pValue);

            return this;
        }

        public bool isComplete()
        {

            var min = Keys.Min();

            for (var i = 0; i < Count; i++)
                if (ContainsKey(min + i) == false)
                    return false;

            return true;
        }

        public double weightedAverage()
        {
            var distance = this.Count;
            var weight = 0d;
            var accu = 0d;

            for (int i = 0, j = 1; i < distance; i++, j++) {

                accu += j * this.ElementAt(i).Value.y ?? 0d;
                weight += j;
            }

            return accu / weight;
        }

        public bool exceedsLowerMargin(double pLowerMargin)
        {
            foreach (var item in Values)
                if (item.y <= pLowerMargin)
                    return true;

            return false;
        }

        public DataPoints generateTrend(int pExtrapolation)
        {
            return generateFromSeries(Stats.weighedRegression(this, pExtrapolation, 2), this.Last().Key + 1);
        }

        public double getLast()
        {
            return this.Where(x => x.Value.y.HasValue).Last().Value.y.Value;
        }

        public double getMin()
        {
            return this.lowest.Value;
        }

        public double getMean()
        {
            return this.mean.Value;
        }
        public double getAverage()
        {
            return this.Where(x => x.Value.y.HasValue).Average(x => x.Value.y.Value);
        }

        public double getMax()
        {
            return this.highest.Value;
        }

        public bool isStable(double? pThreshold=0)
        {

            if (this.isComplete() ==false)
                return false;

            var deviation = this.executeStatistics(Statistics.StandardDeviation);

            return deviation.HasValue && deviation <= (pThreshold ?? Configuration.STABLE_DEVIATION_THRESHOLD);
            
        }

        public DataPoints replaceValue(double? pFrom, double? pTo)
        {
            var result = new DataPoints();

            foreach (var item in this)
                result.Add(item.Key, item.Value.y == pFrom ? pTo : item.Value.y);

            return result;
        }
        public void replaceValue(Func<DataPoint, double?> pCallback)
        {            
            foreach (var item in this)
                item.Value.y = pCallback(item.Value);                
        }

        public void Add(DataPoint pDP)
        {
            if (this.ContainsKey((long)pDP.x))
                this[(long)pDP.x] = pDP;
            else
                base.Add((long)pDP.x, pDP);
        }

        public void Add(double pIndex, double? pValue)
        {
            this.Add(new DataPoint(pIndex, pValue));
        }

        private double? executeStatistics(Func<IEnumerable<double>, double> pOperator)
        {
            var result = pOperator(this.Where(x=>x.Value.y.HasValue).Select(x => x.Value.y.Value));

            return double.IsNaN(result) ? (double?)null : result;
        }

        private double? TrendSlope()
        {
            if (this.Count < Safety.MINIMUM_SERIES_LENGTH_FOR_STATISTICAL_ASSESSMENT || isComplete()==false)
                return null;

            var series = Values.ToList();
            var end = series.Count;

            /*var x1 = (series[0].y + series[1].y) / 2d;*/
            var x1 = series.Where(x=>x.x < series[end-2].x).Select(x => x.y).Average();
            var x2 = (series[end - 1].y + series[end - 2].y) / 2d;
            
            var length = series[end-1].x - series[0].x;

            return length == 0 ? (double?) null : (x2 - x1) / series.Count;
        }


        public DataPoints getCopy()
        {
            var result = new DataPoints();

            for (var i = 0; i < this.Count(); i++)
                result.Add(new DataPoint(this.Values[i].x, this.Values[i].y));

            return result;
        }

        public DataPoints Merge(DataPoints pSecond, bool pExactMerge=true)
        {
            var result = new DataPoints();

            for (var i = 0; i < this.Count(); i++)
                if (pExactMerge==false || this.Values[i].x == pSecond.Values[i].x)
                    result.Add(this.Values[i].x, this.Values[i].y + pSecond.Values[i].y);

            return result;
        }
        public bool isEmpty()
        {
            return Count == 0;
        }
        /*
        public DataPoints<Target> transform<Target>(Func<T, Target> pMapper, Func<T, bool> pSelector=null) {

            var datapoints = new DataPoints<Target>();

            foreach (var item in series.Values)
            {
                if (pSelector != null && pSelector(item.y) == false)
                    continue;

                datapoints.Add((long)item.x, pMapper(item.y));
            }

            return datapoints;
        }
        */

        public DataPoints getEnding(int pElements)
        {
            return getSubSet(Math.Max(0, Count - pElements), pElements);
        }

        public DataPoints getBeginning(int pElements)
        {
            return getSubSet(0, Math.Min(pElements, Count));
        }


        /*public double correlate(DataPoints pData)
        {
            if (this is DataPoints)
                return Stats.LinearCorelationCoefficient(this as DataPoints, pData);

            throw new Exception("Type mismatch during corelation");
        }*/

        public DataPoints getSubSet(long pOffset, long? pDistance =null)
        {
            var result = new DataPoints();

            for (var i = pOffset; i < Math.Min((pDistance.HasValue ? pDistance.Value : this.Count)+pOffset, this.Count); i++)              
                result.Add(this.Keys.ElementAt((int)i), this[this.Keys.ElementAt((int)i)]);

            return result;
        }

        public static DataPoints generateFromSeries(Dictionary<long, double> pSource)
        {
            var result = new DataPoints();

            foreach (var item in pSource)
                result.Add(item.Key, new DataPoint(item.Key, item.Value));

            return result;
        }

        public static DataPoints generateFromSeries(double[] pList, double pStartIndex)
        {
            var result = new DataPoints();

            for (long i = (long)pStartIndex, j = 0; j < pList.Length; i++, j++)
                result.Add(i, new DataPoint(i, pList[j]));

            return result;
        }

      
        public DataPoint getByID(int pID)
        {
            return this.ContainsKey(pID) ? this[pID] : null;
        }

        public List<DataPoint> getList(Func<DataPoint, bool> pPredicate = null)
        {
            var tmp = this.Values.ToList();

            if (pPredicate != null)
                tmp = tmp.Where(pPredicate).ToList();

            return tmp;
        }

     
        public double[] ToArray()
        {
            return this.Values.Select(x => x.y ?? 0d).ToArray();
        }
        /*
        public double getLatest(Func<DataPoint, bool> pPredicate=null)
        {

            var tmp = getList(pPredicate);

            if (tmp.Count() == 0)
                return default(T;

            return this[(long) tmp.Select(x=>x.x).Max()].y;
        }

        public T getTop(Func<DataPoint<T>, double> pSelector, Func<DataPoint<T>, bool> pFilter = null)
        {
            var tmp = getList(pFilter);

            if (tmp.Count() == 0)
                return default(T);


            return tmp.OrderByDescending(pSelector).First().y;
        }
        */

        public DataSeries ToDataSeries(string pID, bool pStrip=true)
        {
            var result =  new DataSeries()
            {
                seriesId = pID,
                kurtosis = this.kurtosis,
                skewness = this.skewness,
                deviation = this.deviation,
                highest = this.highest,
                lowest = this.lowest,
                variance = this.variance,
                trendSlope = this.trendSlope,
                complete = this.isComplete(),
                final = this.final,
                firstIndex = (long)this.Keys.First(),
                lastIndex = (long)this.Keys.Last()
            };


            result.datapoints = new double?[(result.lastIndex-result.firstIndex)+1];

            foreach (var item in this.Values)
                result.datapoints[(int)item.x] =  pStrip ? item.y.Round() : item.y;

            return result;
        }

        public CompactDataPoints ToCompact()
        {
            var result = new CompactDataPoints();



            return result;
        }
    }
}
