using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    abstract public class InsulinCarbFitter
    {

        /*
        public const string TAG = "InsulinCarbFitter";
        public const int MAX_RESULTS = 20;

        double[] bgSeries;

        Dictionary<FitParameter.PARAMETER, FitParameter> parameters;

        List<Metrics> metrics;
        bool haveBolus;
        bool haveCarbs;

        Configuration configuration;
        Stack<FitParameter> stack;
        int analyzeDistance;
        SortedDictionary<double, FitResult> fitResult;
        double bg;
        DateTimeOffset datetime;

        public InsulinCarbFitter(List<Metrics> pMetrics, Configuration pConfiguration, int pAnalyzeDistance=12)
        {
            metrics = pMetrics;
            analyzeDistance = pAnalyzeDistance;
            configuration = pConfiguration;
            parameters = new Dictionary<FitParameter.PARAMETER, FitParameter>();
            stack = new Stack<FitParameter>();
            fitResult = new SortedDictionary<double, FitResult>();            
        }

        public bool fit()
        {
            if (metrics.Count() == 0 || metrics.Last().getSeries(IDS.SERIES.FILTERED_BG) == null || this.metrics.Last().BG.HasValue == false)
            {
                Log.i(TAG, "Fitter cannot be invoked, missing data");
                return false;
            }

            this.bgSeries = metrics.Select(x => x.BG.Value).ToArray();
            this.bg = this.metrics.First().BG.Value;
  

            if (this.metrics.Where(x => x.getBolus() > 0).Count() > 0)
                if (setupBolusFit() == false)
                    return false;

            if (this.metrics.Where(x => x.carbs > 0).Count() > 0)
                if (setupCarbsFit() == false)
                    return false;

            if (haveCarbs == false && haveBolus == false)
            {
                Log.d(TAG, "No bolus and carbs active, no reason to fit");
                return false;
            }

            if (startIterating() == false)
                return false;

          
            return true;
        }
      

        private bool startIterating()
        {
            try {
                this.datetime = DateTimeOffset.UtcNow;

                Log.d(TAG, "Starting fitting with (" + this.stack.ToList().Where(x => x.isEnabled()).Count() + ") free parameters");
            
                var holdStack = new Stack<FitParameter>();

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

            var runTime = DateTimeOffset.UtcNow - this.datetime;

            Log.d(TAG, "Fitting finished within (" + runTime.TotalSeconds + "s)");

            return true;
        }

        private double getParameter(FitParameter.PARAMETER pParameter, double pDefault)
        {
            if (this.parameters.ContainsKey(pParameter) && this.parameters[pParameter].isEnabled())
                return this.parameters[pParameter].getCurrent();

            return pDefault;
        }

        private bool evaluate()
        {

            var absorptionPerHour = 0;
            var carbPeaktime = getParameter(FitParameter.PARAMETER.CARB_PEAKTIME, this.configuration.carbAbsorptionPeaktime);
            var carbhalflife = getParameter(FitParameter.PARAMETER.CARB_HALFTIME, this.configuration.carbAbsorptionHalftime);
            var carbAdjustment = getParameter(FitParameter.PARAMETER.CARB_GLUCOSEFACTOR, 1d);

            var carbModel = haveCarbs ? new CarbEffectModel(absorptionPerHour, carbPeaktime, carbhalflife,  carbAdjustment) : null;

            var insulinPeaktime = getParameter(FitParameter.PARAMETER.INSULIN_PEAK, this.configuration.insulinEffectPeaktime);
            var insulinhalflife = getParameter(FitParameter.PARAMETER.INSULIN_HALFTIME, this.configuration.insulinEffectHalfLife);
            var insulinLead = getParameter(FitParameter.PARAMETER.INSULIN_LEAD, this.configuration.insulinLead);
            var insulinAdjustment = getParameter(FitParameter.PARAMETER.INSULIN_ISF_ADJUST_FACTOR, 1d);

            var insulinModel = haveBolus ? new BolusEffectModel(insulinLead, insulinPeaktime, insulinhalflife, insulinAdjustment) : null;

            var error = evaluateLeastSquareFit(insulinModel, carbModel, this.analyzeDistance);

            if (error.HasValue)
                addResult(error.Value);

          //  Log.d(TAG, "Fitting with error ("+error+") iLead ("+insulinLead+") iPeak ("+insulinPeaktime+") iHalf ("+insulinhalflife+") adj ("+insulinAdjustment+")");

            return true;
        }

        private void addResult(double pError)
        {

            if (this.fitResult.ContainsKey(pError)==false)
                this.fitResult.Add(pError, new FitResult(pError, this.stack.ToList()));

            if (this.fitResult.Count > MAX_RESULTS * 2d)
                this.fitResult = new SortedDictionary<double, FitResult>(this.fitResult.Take(100).ToDictionary(x => x.Key, x => x.Value));

        }


        private bool setupBolusFit()
        {
            haveBolus = true;

            this.addParameter(new FitParameter(FitParameter.PARAMETER.INSULIN_LEAD, this.configuration.insulinLead, 0.3));
            this.addParameter(new FitParameter(FitParameter.PARAMETER.INSULIN_PEAK, this.configuration.insulinEffectPeaktime, 0.3));
            this.addParameter(new FitParameter(FitParameter.PARAMETER.INSULIN_HALFTIME, this.configuration.insulinEffectHalfLife, 0.3));
            this.addParameter(new FitParameter(FitParameter.PARAMETER.INSULIN_ISF_ADJUST_FACTOR, 1, 0.3));

            return true;
        }

        private bool setupCarbsFit()
        {
            haveCarbs = true;

            this.addParameter(new FitParameter(FitParameter.PARAMETER.CARB_GLUCOSEFACTOR, 1, 0.3));


            return true;
        }

        protected void addParameter(FitParameter parameter)
        {
            this.parameters.Add(parameter.id, parameter);
            this.stack.Push(parameter);
        }

        private double? evaluateLeastSquareFit(InsulinEffectModel pInsulinModel, CarbEffectModel pCarbModel, int pDistance)
        {
            var insulinBGPrediction = new double[pDistance];

            if (pInsulinModel != null)
            {
                pInsulinModel.configure(this.loop, this.metrics,this.metrics[0].index); //bolus
                insulinBGPrediction = pInsulinModel.getSeries();
            }

            var carbBGPrediction = new double[pDistance];
            if (pCarbModel != null)
            {
                pCarbModel.configure(this.loop, this.metrics, this.metrics[0].index);
                carbBGPrediction = pCarbModel.getSeries();
            }

            var impactSeries = new double[Math.Min(this.metrics.Count, pDistance)];

            for (var i = 0; i < impactSeries.Count(); i++)
                impactSeries[i] = (insulinBGPrediction[i] + carbBGPrediction[i]);

            var bgPrediction = EffectModel.applyImpactTo(this.bg, impactSeries);

            var lastTopCandidate = this.fitResult.Count>0 ? this.fitResult.Last().Value.getError() : (double?) null;
            var error = 0d;
            for (var i = 0; i < bgPrediction.Count(); i++)
            {                        
                error += Math.Pow(bgSeries[i] - bgPrediction[i], 2);
                if (lastTopCandidate.HasValue && error > lastTopCandidate)
                    return null;                
            }

            return error;
        }
        */
       

    }
}
