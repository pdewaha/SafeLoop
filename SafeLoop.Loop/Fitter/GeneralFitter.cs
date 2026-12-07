using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class GeneralFitter
    {
        public const string TAG = "GeneralFitter";
        public const int MAX_RESULTS = 20;

        protected List<double> series;
        protected Stack<DriftFeature> stack;
        SortedDictionary<double, FitResult> fitResult;
        DateTimeOffset datetime;
        protected Features features;
        protected int iterationCount;

        public GeneralFitter(List<double> pSeries, Features pFeatures, int? pAnalyzeDistance=null)
        {
            features = pFeatures;
            stack = new Stack<DriftFeature>();
            fitResult = new SortedDictionary<double, FitResult>();
            series = Stats.normalizeDistribution(pAnalyzeDistance.HasValue && pSeries.Count > pAnalyzeDistance ? pSeries.GetRange(0, pAnalyzeDistance.Value).ToArray(): pSeries.ToArray()).ToList();
        }

        public bool fit()
        {        
            this.datetime = DateTimeOffset.UtcNow;


            setupFeatures();

            if (start() == false)
                return false;

            var runTime = DateTimeOffset.UtcNow - this.datetime;

            Log.d(TAG, "Fitting finished within (" + runTime.TotalSeconds + "s)");

            var result = fitResult.Values.First();
            
            Log.i(TAG, "Best fit with parms: "+result.ToString());

            return true;
        }
      

        private bool start()
        {
            try {
                iterationCount = 0;

                Log.d(TAG, "Starting fitting with (" + this.stack.ToList().Where(x => x.isEnabled()).Count() + ") free parameters");
            
                var holdStack = new Stack<DriftFeature>();

                while (stack.Count > 0) {

                    iterationCount++;

                    if (evaluate(new Features(this.stack.ToList())) == false)
                        break;

                    while (stack.Count > 0 && stack.Peek().isComplete())
                    {
                        holdStack.Push(stack.Pop());                        
                    }

                    if (stack.Count > 0)
                    {
                        stack.Peek().iterate();
                        while (holdStack.Count > 0)
                        {
                            var item = holdStack.Pop();
                            item.reset();
                            stack.Push(item);
                        }
                    }
                }

                Log.d(TAG, "Finished Fitting, having ("+this.fitResult.Count()+") results through ("+iterationCount+") iterations");

                foreach (var result in this.fitResult)
                    Log.d(TAG, result.ToString());

            } catch(Exception e)
            {
                Log.e(TAG, "Error during iterating fit (" + e.Message + ")", e);
                return false;
            }

            return true;
        }


        protected abstract bool evaluate(Features pFeatures);

        protected void addResult(double pError, Features pFeatures)
        {

            if (this.fitResult.ContainsKey(pError)==false)
                this.fitResult.Add(pError, new FitResult(pError, pFeatures));

            if (this.fitResult.Count > MAX_RESULTS * 2d)
                this.fitResult = new SortedDictionary<double, FitResult>(this.fitResult.Take(100).ToDictionary(x => x.Key, x => x.Value));

        }

        public SortedDictionary<double, FitResult> getFits()
        {
            return this.fitResult;
        }

        protected virtual bool setupFeatures()
        {
            
            foreach (var item in features.getList<Feature>())
                this.stack.Push(new DriftFeature(item, item.id == Feature.FEATURE.I_LEADTIME || item.id == Feature.FEATURE.I_HALFTIME || item.id == Feature.FEATURE.I_PEAKTIME));

            return true;
        }

        protected double? evaluateLeastSquareFit(List<double> pProbeSeries)
        {
            var lastTopCandidate = this.fitResult.Count > 0 ? this.fitResult.Last().Value.getError() : (double?)null;

            var error = 0d;
            for (var i = 0; i < Math.Min(this.series.Count, pProbeSeries.Count); i++)
            {                        
                error += Math.Pow(series[i] - pProbeSeries[i], 2);
                if (lastTopCandidate.HasValue && error > lastTopCandidate)
                    return null;                
            }

            return error;
        }
    }
}
