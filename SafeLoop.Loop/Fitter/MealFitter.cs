using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class MealFitter
    {
        public const string TAG = "MealModel";

        private Metrics current;
        private MealModel model;
        private DataPoints bgPrediction;
        private double insulinOffset;

        public MealFitter(Metrics pCurrent, DataPoints pBGPrediction)
        {
            current = pCurrent;
            bgPrediction = pBGPrediction;
            model = new MealModel(this.current, pCurrent.features);
        }

        public double? getCarbImpact() {
            return this.model.getCarbImpact();
        }

        public double? getDose(bool pIncludeOffset=false)
        {
            return this.model.getDose(pIncludeOffset);
        }
        public double? getRawDose()
        {
            return this.model.getRawDose();
        }

        public double? getFinalBG(bool pIncludeOffset=false)
        {
            return this.model.getFinalBG(pIncludeOffset);
        }
        
        public Result plannifyMeal(double pCarbs, double pGlyx, double pInsulinOffset=0, double? pUserBG=null)
        {
            if (pCarbs > Safety.MAX_CARBS_TO_PLANNIFY)
            {
                Log.w(TAG, "Planification of ("+pCarbs.Text()+") carbs cannot be done, it exceeds saftey limits");
                return new Result(false);
            }

            if (pGlyx < Safety.MIN_GLYX_ALLOWED || pGlyx > Safety.MAX_GLYX_ALLOWED)
            {
                Log.w(TAG, "Planification of (" + pCarbs.Text() + ") with Glyx ("+ pGlyx.Text()+ ")  cannot be done, glyx it exceeds saftey limits");
                return new Result(false);
            }

            if (pUserBG.HasValue == false)
            {
                var isRecent = this.current.datetime > Loop.getTime().AddMinutes(-10);

                if (isRecent == false)
                {
                    Log.w(TAG, "Unable to plan meal, as data not recent");
                    return new Result(false);
                }
            }

            return this.model.fit(pCarbs, pGlyx, this.bgPrediction, pInsulinOffset);
        }
    }
}
