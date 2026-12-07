using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearRegression;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class AdaptationModel : AssessmentModel
    {
        public const string TAG = "AdaptationModel";

        public const int EXTRAPOLATE = 3;
        public const int INPUT_LENGTH = 12;

        public DataPoints bgSeries;
        private DataSet history;
        private double? anticipatedBGOffset;
        private double? adaptation;


        public AdaptationModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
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

            return true;
            /*
            if (pMetrics.BG.HasValue == false)
            {
                Log.i(TAG, "No BG data, not running adaptation");
                return true;
            }

            if (this.loadData(pMetrics, pFeatures) == false)
            {
                Log.i(TAG, "No data loaded, stopping adapdationModell");
                return true;
            }

            if (evaluatePredictionForCurrent(pMetrics, pFeatures) == false)
            {
                Log.d(TAG, "Couldn't evaluate current prediction for actual BG");
                return true;
            }
          
            if (evaluateWeightedAverage(pMetrics, pFeatures)==false)
            {
                Log.d(TAG, "Couldn't evaluate adaptations");
                return true;
            }

            pMetrics.adaptation.anticipatedBGOffset = this.anticipatedBGOffset;

            if (anticipatedBGOffset.HasValue == false)
            {
                Log.d(TAG, "No deviation available for calculating deviation");
                return true;
            }

            if (predictEvolution(pMetrics, pFeatures) == false)
            {
                Log.d(TAG, "Couldn't predict evolution");
                return true;
            }

            pMetrics.adaptation.adaptation = calculateAdaptation(pMetrics, pFeatures, this.anticipatedBGOffset.Value);

            Log.i(TAG, "Adaptation model evaluated to (" + pMetrics.adaptation.adaptation.Text() + ")");

          //  pFeatures.isf = pFeatures.isf / pMetrics.adaptation.Value;

            pMetrics.adaptation.anticipatedBGOffset = this.anticipatedBGOffset;

            return true;*/
        }

        // bad approach, need to find something else
        private double calculateAdaptation(Metrics pMetrics, Features pFeatures, double pDeviation)
        {
            // Maybe use fitter logic, to fit the right isf modulation?

            var ratio = ((pFeatures.expectedGlycogenInflux*12d) + pDeviation) / (pFeatures.expectedGlycogenInflux*12d);

            return Math.Min(Math.Max(Safety.MINIMUM_ADAPTATION_ALLOWED, ratio), Safety.MAXIMUM_ADAPTATION_ALLOWED);
        }


        private bool predictEvolution(Metrics pMetrics, Features pFeatures)
        {

            var deltas = this.history.getSubSet(pMetrics.index - INPUT_LENGTH, INPUT_LENGTH+1).extract(x => x.adaptation.anticipatedBGOffset ?? 0);

            if (deltas.Select(x=>x.Value.y).Contains(0))
            {
                Log.d(TAG, "No proper deviation series, not extrapolating");
                return false;
            }

            var extrapolation = deltas.generateTrend(EXTRAPOLATE).Last().Value.y;

            Log.d(TAG, "Current deviation ("+pMetrics.adaptation.anticipatedBGOffset+") vs extrapolated ("+extrapolation+")");

            if (this.anticipatedBGOffset.Value > 0 && extrapolation > 0 && extrapolation < this.anticipatedBGOffset.Value )
            {
                Log.d(TAG, "Using extrapolation, it is in favor of safety");
                this.anticipatedBGOffset = extrapolation;
            }

            return true;

        }
        private bool evaluateWeightedAverage(Metrics pMetrics, Features pFeatures)
        {

            var filteredBG      = this.loop.getSeries(Series.FILTERED_BG);
            var anticipatedBGs = DataPoints.generateFromSeries(this.history.Where(x=>x.Value.adaptation.anticipatedBG.HasValue && x.Key <=pMetrics.index).ToDictionary(x => x.Key, x => x.Value.adaptation.anticipatedBG.Value)); //(x => x.Value.anticipatedBG.HasValue).Select(x => x.Value.anticipatedBG.Value).ToArray(), this.history.Keys.Min()); // ;  ;
            var deltas = new DataPoints();

            for (var i = pMetrics.index; i > pMetrics.index-Configuration.SENSITIVITY_ANALYSIS_TIME_WINDOW; i--)
            {
                var bg = filteredBG.getByID((int)i);

                if (bg!= null && anticipatedBGs.ContainsKey(i))
                    deltas.Add(i, bg.y - anticipatedBGs[i].y);

            }

            if (deltas.Count > 0)
            {
                this.anticipatedBGOffset = deltas.weightedAverage();
                Log.i(TAG, "AdaptationModel found deviation of (" + pMetrics.adaptation.anticipatedBGOffset + ") with samples (" + deltas.Count + ")");
            }


            return true;
        }

        private bool loadData(Metrics pMetrics, Features pFeatures)
        {
            this.history = this.loop.getHistory().getSubSet(pMetrics.index- Configuration.LOOKBACK_ADAPTATION_DISTANCE, Configuration.PREDICTION_SERIES_LENGTH);

            if (this.history==null || this.history.validateHistory(pMetrics.index, Configuration.LOOKBACK_ADAPTATION_DISTANCE) == false)
            {
                Log.i(TAG, "Couldn't get full history");
                return false;
            }
           
            if (isAppropriate() == false)
            {
                Log.i(TAG, "Adaptation model couldn't run, history doesn't fullfill conditions");
                return false;
            }

            return true;
        }
        private bool evaluatePredictionForCurrent(Metrics pMetrics, Features pFeatures)
        {
            var pivotIndex = pMetrics.index - Configuration.LOOKBACK_ADAPTATION_DISTANCE;

            var pivot = this.history[pivotIndex];

            var prediction = new Predictions(this.loop);

            if (prediction.run(this.history, pivot.features, pivot) == false)
            {
                Log.e(TAG, "Error during predictions calculation during lookback, stopping analysis");
                return true;
            }

            var series = prediction.getSeries(Series.SYNTHETIC_BG_PREDICTION);

            if (series == null)
            {
                Log.e(TAG, "Adaptation model couldn't find synthetic prediction");
                return false;
            }
          
            if (series.ContainsKey(pMetrics.index)==false)
            {
                Log.e(TAG, "Error during prediction evaluation, prediction series too short");
                return false;
            }

            var anticipated = series[pMetrics.index]; // (Configuration.LOOKBACK_ADAPTATION_DISTANCE);

            pMetrics.adaptation.anticipatedBG = anticipated.y;

            Log.d(TAG, "Adaptation model evaluated anticipated BG to (" + pMetrics.adaptation.anticipatedBG + ") vs current (" + pMetrics.BG.ToString() ?? "N/A" + ")");

            return true;
        }

        // check for carbs and manual boluses.. we don't support these
        private bool isAppropriate()
        {
            return this.history.getBolus() < 0.1 && this.history.getCarbs() < 1; 
            
        }
    }
}
