using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Series : Dictionary<string, DataPoints>
    {
   
        public const string INSULIN_EFFECT = "insulinEffect";
        public const string INSULIN_BG_PREDICTION = "insulinBGPrediction";
        public const string INSULIN_IMPACT = "insulinImpact";
        public const string CARB_BG_PREDICTION = "carbBGPrediction";
        public const string CARB_IMPACT = "carbImpact";
        public const string RAW_BASAL_IMPACT = "rawBasalImpact";
        public const string BASAL_GLYCOGEN_IMPACT = "basalGlycogenImpact";
        public const string ZERO_BASAL_IMPACT = "zeroBasalImpact";
        public const string BASAL_BG_PREDICTION = "basalBGPrediction";
        public const string BASAL_ZERO_BG_PREDICTION = "basalZeroBGPrediction";
        public const string TREND_BG_PREDICTION = "trendBGPrediction";
        public const string SYNTHETIC_BG_PREDICTION = "syntheticBGPrediction";
        public const string FILTERED_BG = "filteredBG";
        public const string SYNTHETIC_ZERO_BASAL_BG_PREDICTION = "syntheticZeroBasalBGPrediction";
        public const string GLYCOGEN_IMPACT = "glycogenImpact";
        public const string GLYCO_BG_PREDICTION = "glycogenBGPrediction";
        public const string PREPEAK_INSULIN_IMPACT = "prepeakInsulinImpact";


        public const string ACTIVITY = "activity";
        public const string DRIFT = "drift";
        public const string BOLUS_DRIFT = "bolusDrift";
        public const string CARB_DRIFT = "carbDrift";
        public const string GLYCOGEN = "glycogen";
        public const string BASAL = "basal";
        public const string BG = "bg";
        public const string BOLUS = "bolus";
        public const string CARBS = "carbs";
        public const string EBOLUS = "ebolus";
   

        public Series()
        {
        }

        public Series(Series pSeries)
        {
            foreach (var item in pSeries)
                this.Add(item.Key, item.Value);
        }
    }
}
