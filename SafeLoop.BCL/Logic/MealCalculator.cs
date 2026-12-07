using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static SafeLoop.BCL.EventMeal;

namespace SafeLoop.BCL
{
    public class MealCalculator
    {

        protected Dictionary<string, string> data;
        protected ABSORBTIONRATE absorbtionRate;
        protected double carbs;
        protected double glyx;
        protected double? mealInsulin;
        protected double? totalDose;
        protected Metrics metrics;
        protected DataPoints bgPrediction;
        protected ifContext context;
        protected double? userBG;
        public MealCalculator(ifContext pContext, Metrics pMetrics, DataPoints pBGPrediction)
        {
            context = pContext;
            metrics = pMetrics;
            bgPrediction = pBGPrediction;
        }

        public async Task<Common.Result> execute(double pUserInsulinOffset, int pCarbs = 0, ABSORBTIONRATE pFastActingFoodIndex = ABSORBTIONRATE.NORMAL, double? pUserBG=null)
        {
            this.carbs = pCarbs;
            this.userBG = pUserBG;
            this.absorbtionRate = pFastActingFoodIndex;
            this.data = new Dictionary<string, string>();
            this.glyx = this.calculateGlyx(this.absorbtionRate);

            
            if (this.userBG.HasValue == false && this.bgPrediction == null)
                return new Common.Result(false, "Have no BG data to base calculations on");


            if (this.bgPrediction == null)
                this.bgPrediction = new DataPoints().Fill(this.userBG);


            var features = this.metrics.features;
            var fitter = new MealFitter(this.metrics, this.bgPrediction);

            var result = fitter.plannifyMeal(this.carbs, this.glyx, pUserInsulinOffset, pUserBG);
            if (result.isSuccess() == false)
                return new Common.Result(false, "Couldn't find suitable dose");

            mealInsulin = Math.Max((fitter.getDose(true) ?? 0d), 0d);
            totalDose = Math.Max(fitter.getRawDose() ?? 0d, 0);

            /// ###################################################################
            
            data["Meal Carbs"] = String.Format("{0:0}g", carbs);
            data["Meal Glyx"] = String.Format("{0:0}", glyx);
            data["Calculated dose"] = String.Format("{0:0.##}iu", mealInsulin);

            data["Meal insulin"] = String.Format("{0:0.##}iu", totalDose);

            data["Carb impact"] = String.Format("{0:##0}", fitter.getCarbImpact());
            data["BG Prediction"] = String.Format("{0:##0}", fitter.getFinalBG(true));
            data["User offset"] = String.Format("{0:##0.##}", pUserInsulinOffset);

            data["Carb impact factor"] = String.Format("{0:0}", features.cif);
            data["Insulin sensitivity"] = String.Format("{0:0}", features.isf);
            data["User provided bg"] = pUserBG.Text();

            /// ###################################################################

            return new Common.Result(true);
        }

        public double? getDose()
        {
            return this.mealInsulin;
        }

        public Event getEvent()
        {

            var evt = this.context.spawnEvent<EventMeal>().createNew(Event.SOURCE.HUMAN, this.carbs, calculateGlyx(absorbtionRate), mealInsulin.Value);
            evt.mergeAdditional(this.data);

            return evt;
        }

        private double calculateGlyx(ABSORBTIONRATE pIndex)
        {
            switch (pIndex)
            {

                case ABSORBTIONRATE.VERY_SLOW:
                    return 38;

                case ABSORBTIONRATE.SLOW:
                    return 50;

                case ABSORBTIONRATE.NORMAL:
                    return 62;

                case ABSORBTIONRATE.FAST:
                    return 74;

                case ABSORBTIONRATE.VERY_FAST:
                    return 86;

            }
            return 62;
        }
    }
}