using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Fitter
    {
        public const string TAG = "Fitter";
        public const int MAX_RESULTS = 20;

        double[] bgSeries;

        List<Metrics> metrics;
        bool haveBolus;
        bool haveCarbs;
        Configuration configuration;
        Stack<DriftFeature> stack;
        int analyzeDistance;
        SortedDictionary<double, FitResult> fitResult;
        double bg;
        DateTimeOffset datetime;
        protected Loop loop;
        protected Features features;

        public Fitter(Loop pLoop, List<Metrics> pMetrics, Configuration pConfiguration, int pAnalyzeDistance=12)
        {
            loop = pLoop;
            metrics = pMetrics;
            analyzeDistance = pAnalyzeDistance;
            configuration = pConfiguration;
            stack = new Stack<DriftFeature>();
            fitResult = new SortedDictionary<double, FitResult>();            

        }

        public bool fit()
        {
            if (metrics.Count() == 0 || this.loop.getSeries(Series.FILTERED_BG) == null || this.metrics.Last().BG.HasValue == false)
            {
                Log.i(TAG, "Fitter cannot be invoked, missing data");
                return false;
            }

            cleanSet();

            this.bgSeries = metrics.Select(x => x.BG.Value).ToArray();
            this.bg = this.metrics.First().BG.Value;
            this.datetime = DateTimeOffset.UtcNow;


            setupFeatures();

            haveBolus = this.metrics.Where(x => x.getBolus() > 0).Count() > 0;
            haveCarbs = this.metrics.Where(x => x.carb.dose > 0).Count() > 0;

            if (haveCarbs == false && haveBolus == false)
            {
                Log.d(TAG, "No bolus and carbs active, no reason to fit");
                return false;
            }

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

                Log.d(TAG, "Starting fitting with (" + this.stack.ToList().Where(x => x.isEnabled()).Count() + ") free parameters");
            
                var holdStack = new Stack<DriftFeature>();

                while (stack.Count > 0) {

                    if (evaluate() == false)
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
                Log.d(TAG, "Finished Fitting, having ("+this.fitResult.Count()+") results");

                foreach (var result in this.fitResult)
                    Log.d(TAG, result.ToString());

            } catch(Exception e)
            {
                Log.e(TAG, "Error during iterating fit (" + e.Message + ")", e);
                return false;
            }

            return true;
        }


        private bool evaluate()
        {/*
            var metaModel = new MetaEffectModel(this.loop, this.features, this);
            metaModel.configure(this.metrics);

            if (haveCarbs)
                metaModel.addModel(new CarbEffectModel(loop, this.features, this));

            if (haveBolus)
                metaModel.addModel(new BolusEffectModel(loop, this.features, this));

            if (metaModel.getModelCount() == 0)
            {
                Log.i(TAG, "Have nothing to analyse, no models queued");
                return false;
            }

            var error = evaluateLeastSquareFit(metaModel, this.analyzeDistance);

            if (error.HasValue)
                addResult(error.Value);

//            Log.d(TAG, "Fitting with error ("+error+") iLead ("+insulinLead+") iPeak ("+insulinPeaktime+") iHalf ("+insulinhalflife+") adj ("+insulinAdjustment+")");
            */
            return true;
        }
        /*
        private void addResult(double pError)
        {

            if (this.fitResult.ContainsKey(pError)==false)
                this.fitResult.Add(pError, new FitResult(pError, this.stack.ToList()));

            if (this.fitResult.Count > MAX_RESULTS * 2d)
                this.fitResult = new SortedDictionary<double, FitResult>(this.fitResult.Take(100).ToDictionary(x => x.Key, x => x.Value));

        }
        */
        private bool setupFeatures()
        {
            /*
            this.features = ModelFeatures.generate(this.configuration, null);

            foreach (var item in features.getList<Feature>()) 
                this.stack.Push(new DriftFeature(item));
            */
                
            return true;
        }

        private double? evaluateLeastSquareFit(MetaEffectModel pModel, int pDistance)
        {

            pModel.Reset();

            var bgValue = this.metrics[0].BG.Value;
            var length = Math.Min(this.metrics.Count, pDistance);
            var lastTopCandidate = this.fitResult.Count > 0 ? this.fitResult.Last().Value.getError() : (double?)null;
            var bg = new double[length];


            var error = 0d;
            for (var i = 0; i < length; i++)
            {                        
                error += Math.Pow(bgSeries[i] - pModel.evaluateCompoundAt(i, bgValue), 2);
                if (lastTopCandidate.HasValue && error > lastTopCandidate)
                    return null;                
            }

            return error;
        }

        private void cleanSet()
        {
            var i = 0;
            for (; i < metrics.Count; i++)
                if (metrics[i].getBolus() > 0)
                    break;

            if (i > 0)
                metrics.RemoveRange(0, i - 1);
        }

    }
}
