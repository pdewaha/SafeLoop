using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class MealModel 
    {
        public const string TAG = "MealModel";

        public const double EXPLORATION_RESOLUTION = 0.05;

        private EffectDistribution insulinEffect;
        private Dictionary<string, DataPoints> series;
        private Dictionary<double, DataPoints> solutions;
        private double target;
        private Features features;
        private Metrics current;
        private double resultingDose;
        private double carbs;
        private double glyx;
        private double insulinOffset;

        public MealModel(Metrics pCurrent, Features pFeatures)
        {
            current = pCurrent;
            features = pFeatures;            
        }   

        public Result fit(double pCarbs, double pGlyx, DataPoints pBGPrediction, double pInsulinOffset)
        {
            series = new Dictionary<string, DataPoints>();
            solutions = new Dictionary<double, DataPoints>();
            carbs = pCarbs;
            glyx = pGlyx;
            insulinOffset = pInsulinOffset;

            var startDose = this.getRawDose();

            if (pBGPrediction==null)
            {
                this.resultingDose = startDose;
                return new Result(true, "Attention, no BG values, estimating insuling need to ("+startDose.Text()+")");
            }

            this.insulinEffect = Distributions.generateInsulinEffect(this.features.iLeadtime, this.features.iPeaktime, this.features.iHalftime);
            this.target = this.features.highTarget;

            series["bg"] = pBGPrediction;

            if (this.populateCarbs(pCarbs, pGlyx) == false)
                return new Result(false, "Couldn't build carbseffect");

            var carbsSeries = this.series["carbs"];

         //   Log.i(TAG, "Meal fit invoked for carbs (" + pCarbs + ") glyx (" + pGlyx + ") with impact ("+carbsSeries.final.Value+")");

            var dose = startDose;

            do
            {
                dose += EXPLORATION_RESOLUTION;
                probe(dose);

            } while (dose*1.5d < startDose);

            dose = startDose;

            do 
            {
                dose -= EXPLORATION_RESOLUTION;
                probe(dose);

            } while (dose > 0);

            dose = Math.Max(dose, 0d);

            if (this.solutions.Count == 0)
            {
                resultingDose = 0;
                return new Result(true, "Unable to find a fitting dose for ("+pCarbs+"), recommending including offset (0iu)");
            }

            this.resultingDose = this.solutions.OrderBy(x => x.Value.final - this.target).ThenBy(x => x.Key).First().Key;

            return new Result(true, "Found optimal initial dose ("+this.resultingDose.Text()+") for (" + pCarbs + ") carbs with glyx (" + pGlyx + ")");
        }
        
        private bool probe(double pDose)
        {
            var dose = Math.Max(pDose, 0d);

            this.populateInsulin(dose);

            var essay = this.combine();
            
            if (dose > 0 && judgementQualifies(essay) == false)
                return false;

            this.solutions.Add(dose, essay);

        //    Log.d(TAG, "Probe (" + dose + ") validated with final delta (" + ((this.solutions[dose].final - this.target)).Text() + ")");

            return true;
        }

        public double? getCarbImpact()
        {
            return this.series["carbs"].final;
        }

        public double? getFinalBG(bool pIncludeOffset=false)
        {
            this.populateInsulin(getDose(pIncludeOffset));
            var essay = this.combine();

            return essay.final;
        }

        public double getDose(bool pIncludeOffset=false)
        {
            return resultingDose + (pIncludeOffset ? this.insulinOffset : 0d);
        }

        private bool judgementQualifies(DataPoints pSeries) 
        {
            var lowest = pSeries.lowest;
            var best = this.getBest();

            return lowest >= this.series["bg"].lowest && pSeries.final.HasValue && pSeries.final.Value > this.target && (best.HasValue==false || (pSeries.final - this.target) <= best);
        }

        private double? getBest()
        {
            double? best = null;

            foreach (var item in this.solutions)
            {
                var delta = item.Value.final - this.target;
                if (best.HasValue == false || delta < best)
                    best = delta;
            }
            
            return best;
        }


        public double getRawDose()
        {
            return this.carbs * this.features.cif / this.features.isf;
        }

        private DataPoints combine()
        {
            var result = this.series["bg"].getCopy();

            foreach (var item in this.series)
                if (item.Key!="bg")
                    result = result.Merge(item.Value, false);

            return result;
        }


        private bool populateCarbs(double pCarbs, double pGlyx)
        {
            var carbSeries = Distributions.generateCarbEffect(pCarbs, pGlyx, this.features.cPeaktime, this.features.cHalftime, this.features.cAbsorptionPerHour);
            var dps = new DataPoints();

            var previous = 0d;
            for (var i = 0; i < carbSeries.series.Length; i++)
            {                
                var value = previous + (carbSeries.series[i] * this.features.cif * this.features.cAdjustment);
                dps.Add(this.current.index + i +1, value);
                previous = value;
            }

            this.series["carbs"] = dps;

            return true;
        }

        private bool populateInsulin(double pDose)
        {
            var dps = new DataPoints();

            var previous = 0d;
            for (var i = 0; i < insulinEffect.series.Length; i++)
            {
                var value = previous + (-1 * insulinEffect.series[i] * pDose * this.features.isf * this.features.iAdjustment);
                dps.Add(this.current.index + i +1, value);
                previous = value;
            }

            this.series["insulin"] = dps;

            return true;
        }
    }
}
