using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class FreeFloatModel : DecisionModel
    {
        public const string TAG = "FreeFloatModel";
        public const int SOFT_IN_RANGE = 3;



        public override bool run()
        {
            if (base.run() == false)
                return false;

            var probableBG = this.metaData.probableBG;
            var minimumBG = this.metaData.minProbableBG;
            var currentBG = this.metrics.BG.Value;
            var shortTrendBG = this.metaData.shortTrendBG;
            var isAggressive = this.isLoopStatusActive(LoopStatus.STATUS.AGGRESSIVE);


            Log.d(TAG, "Freefloat model evaluating situation with probable BG (" + probableBG.Text() + ") vs current bg ("+currentBG.Text()+")");


            if (isAboveLow(currentBG) && isBelowHigh(currentBG) && isAboveHigh(shortTrendBG))
                return this.addDecision(0, Decision.ACCOUNT.BASAL, Decision.Priority.LOW, Decision.CODES.FF_TRENDING_OUT_OF_LOW_ENSURE_BASAL_ACTIVE, "Current BG (" + currentBG.Text() + ") with trend ("+ shortTrendBG.Text()+ "), ensuring basal running");

            if (isBelowLow(currentBG))
                return this.stopInsulin(Decision.CODES.FF_BG_BELOW_LOW_STOPPING_BASAL);

            if (isBelowLow(shortTrendBG))
                return this.stopInsulin(Decision.CODES.FF_TRENDBG_BELOW_LOW_STOPPING_BASAL, "Shorttrend bg ("+shortTrendBG.Text()+") below low");

            if (isBelowLow(minimumBG) && isAggressive==false)
                return this.stopInsulin(Decision.CODES.FF_MINIMUM_BG_BELOW_LOW_STOPPING_BASAL);

            if (isBelowLow(probableBG) && isAggressive==false)
                return this.stopInsulin(Decision.CODES.FF_PROBABLE_BELOW_LOW_STOPPING_BASAL);

            // Median 
/*            if (isBelowMedian(currentBG))
                return this.stopInsulin(Decision.CODES.FF_BG_BELOW_MEDIAN_STOPPING_BASAL);*/

            if (isBelowMedian(probableBG) && isAggressive == false)
                return this.stopInsulin(Decision.CODES.FF_PROBABLE_BELOW_MEDIAN_DECELERATING, "Probable BG ("+probableBG.Text()+") below median", this.getInsulinRequirementTo(this.medianTarget, probableBG));

            if (isBelowMedian(shortTrendBG) && isAggressive == false)
                return this.stopInsulin(Decision.CODES.FF_TRENDBG_BELOW_MEDIAN_DECELERATING, "Shorttredn BG ("+shortTrendBG.Text()+") below median", this.getInsulinRequirementTo(this.medianTarget, shortTrendBG));

            if (isBelowHigh(currentBG) && basalDrift < 1d && Math.Abs(basalDriftInsulinNeed) > 0.05)
                this.modulateBasal(Decision.CODES.FF_BELOW_HIGH_WITH_SUB_DRIFT_CORRECT, basalDriftInsulinNeed);

            if (isAboveMedian(currentBG) && isAggressive && basalDrift > 1 && Math.Abs(basalDriftInsulinNeed) > 0.05)
                this.modulateBasal(Decision.CODES.FF_BELOW_HIGH_WITH_SUPER_DRIFT_CORRECT, basalDriftInsulinNeed);

            if (basalDrift > 1)
                Log.i(TAG, "Basal drift found to be (" + basalDrift.Text() + ") with insulin Needed (" + basalDriftInsulinNeed.Text() + ")");
            /*
            // High
            if (isBelowHigh(currentBG) && isAggressive == false)
                return this.stopInsulin(Decision.CODES.FF_BG_BELOW_HIGH_DECELERATING, this.getInsulinRequirementTo(this.highTarget, currentBG));

            if (isBelowHigh(probableBG) && isAggressive == false)
                return this.stopInsulin(Decision.CODES.FF_PROBABLE_BELOW_HIGH_DECELERATING, this.getInsulinRequirementTo(this.highTarget, probableBG));            
*/

            if (isAboveHigh(probableBG))
            {                               
                var dose = this.getInsulinRequirementTo(this.highTarget, probableBG);

                if (dose >= 0)
                {
                    return this.addDecision(dose, Decision.ACCOUNT.BASAL, Decision.Priority.MEDIUM, Decision.CODES.FF_OVER_TARGET_ISSUE_CORRECTION, "Handling over target with delta (" + getDistanceToMedianTarget() + ") and irq (" + dose + ") starting from predicted bg (" + probableBG.Text() + ") vs current (" + currentBG.Text() + ")");
                }
            }

            return this.addDecision(0d,  Decision.ACCOUNT.BASAL, Decision.Priority.MEDIUM, Decision.CODES.FF_ENSURE_BASAL_RUNNING, "Current BG (" + currentBG.Text() + ") qualifies for basal running");
        }


        public FreeFloatModel(Loop pLoop) : base(pLoop)
        {

        }

        public override bool init()
        {
            if (base.init() == false)
                return false;

            return true;
        }

        public override bool qualify(Metrics pMetrics, Features pFeatures, MetaData pMetaData)
        {
       
            if (base.qualify(pMetrics, pFeatures, pMetaData) == false)
                return false;

            if (pMetaData.haveBGAssessment==false)
                return false;

            if (this.haveCarbLoad())
            {
                Log.i("Loop", "FreeFloat not qualifying (" + pMetrics.insulin.bolus.onboard + ") insulinOnBoard");
                return false;
            }

            if (isSeriesValid(Series.TREND_BG_PREDICTION) == false || isSeriesValid(Series.SYNTHETIC_BG_PREDICTION) == false)
            {
                Log.w("Loop", "FreeFloat not qualifying, Trend series unvalid");
                return false;
            }

            return true;
        }
    }
}
