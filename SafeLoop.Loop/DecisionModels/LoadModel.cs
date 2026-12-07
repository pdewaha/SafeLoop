using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class LoadModel : DecisionModel
    {

        public const string TAG = "LoadModel";

        public override bool run()
        {
            if (base.run() == false)
                return false;

            var shortTrendBG = this.metaData.shortTrendBG;
            var currentBG = this.metrics.BG.Value;
            var probableBG = this.metaData.probableBG;
            var safeBG = Math.Min(probableBG, currentBG);
            var carbImpact = this.metrics.carb.totalImpact;
            var isAggressive = this.isLoopStatusActive(LoopStatus.STATUS.AGGRESSIVE);
            var hadRecentCarbs = this.metaData.hadCarbsDuringWindow(this.features.iPeaktime * 0.75d);

            if (isBelowHigh(currentBG) && isAboveHigh(shortTrendBG) && isAboveHigh(carbImpact + currentBG))
                return this.addDecision(0, Decision.ACCOUNT.BASAL, Decision.Priority.LOW, Decision.CODES.LL_BURSTING_OUT_OF_LOW_ENSURE_BASAL_ACTIVE, "Current BG (" + currentBG.Text() + ") with carb impact (" + carbImpact.Text() + ") with trend (" + shortTrendBG.Text() + "), ensuring basal running");
            
            if (isBelowMedian(currentBG))
                return this.stopInsulin(Decision.CODES.LL_CURRENTBG_BELOW_MEDIAN_STOP_BASAL);

            if (isBelowMedian(shortTrendBG))
                return this.stopInsulin(Decision.CODES.LL_TRENDBG_STOP_BASAL);

            if (isAboveHigh(safeBG) && (isAggressive || hadRecentCarbs == false))
            {
                var dose = this.getInsulinRequirementTo(this.highTarget, safeBG);

                if (dose >= 0)
                {
                    return this.addDecision(dose, Decision.ACCOUNT.CORRECTION_BOLUS, Decision.Priority.MEDIUM, Decision.CODES.LL_SAFE_OVER_TARGET_ISSUE_CORRECTION, "Handling over target with delta (" + getDistanceToMedianTarget(safeBG) + ") and irq (" + dose + "),  having probable bg (" + probableBG.Text() + ") vs current (" + currentBG.Text() + ")");
                }
            }


            return this.addDecision(0, Decision.ACCOUNT.BASAL, Decision.Priority.MEDIUM, Decision.CODES.LL_ENSURING_BASAL_ACTIVE, "Current BG ("+currentBG.Text()+") qualifies for basal running");
        }



        public override bool qualify(Metrics pMetrics, Features pFeatures, MetaData pMetaData)
        {
            if (base.qualify(pMetrics, pFeatures, pMetaData) == false)
                return false;

            if (pMetaData.haveBGAssessment==false)
                return false;

            if (isSeriesValid(Series.TREND_BG_PREDICTION) == false || isSeriesValid(Series.SYNTHETIC_BG_PREDICTION) == false)
                return false;

            if (this.haveCarbLoad() == false)
                return false;

            return true;
        }

        public LoadModel(Loop pLoop) : base(pLoop)
        {

        }
    }
}
