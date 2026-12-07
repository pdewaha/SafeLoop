using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{

    public class Configuration
    {
        public const double NORMAL_GLYX = 63;
        public const bool USE_SMS_SERVICE = false;
        public const int MINIMUM_ACTIVITY_SAMPLES = 12 * 6;
        public const int LOOP_LOCK_TIMEOUT = 15; //mins
        public const int CONTEXT_EXECUTION_TIMEOUT_IN_S = 180;
        public const int PUMP_EXECUTION_TIMEOUT = 160;
        public const int GLYCO_DRIFT_SETTLE_TIMES = 36;  // 1h
        public const int BACKLOG_SIZE = 12 * 24 * 8;
        public const long MINIMUM_BG_IMPACT_IRQ = 10;
        public const int READING_INTERVAL = 300;
        public const long TIMEOUT_CHECK_GAP = 90;
        public const double STABLE_DEVIATION_THRESHOLD = 2d;
        public const int PREDICTION_SERIES_LENGTH = 45;
        public const int LATENCY = 3;
        public const int IN_RANGE_UPPER_LIMIT = 170;
        public const int IN_RANGE_LOWER_LIMIT = 70;
        public const int DIGEST_ANALYSIS_DEPTH = 12 * 4;
        public const int BG_READING_FILTER_AGE = 8;
        public const double HAVE_BOLUS_THRESHOLD = 0.1;
        public const double HAVE_CARB_THRESHOLD = 1;
        public const int ANALYSIS_ITEM_SIZE = 6 * 12;
        public const int LOOKBACK_ADAPTATION_DISTANCE = 24;
        public const int SENSITIVITY_ANALYSIS_TIME_WINDOW = 24;
        public const int DATAPOINT_INTERVAL = 5;

        public LoopStatus status { get; set; }
        public Profile profile { get; set; }
        
        public int insulinLead{ get; set; }
        public int insulinEffectPeaktime { get; set; }
        public int insulinEffectHalfLife { get; set; }

        public int carbAbsorptionHalftime { get; set; }
        public int carbAbsorptionPerHour { get; set; }
        public int carbAbsorptionPeaktime { get; set; }


        public static Configuration getDefault()
        {
            return new Configuration()
            {

                status = new LoopStatus(LoopStatus.STATUS.MODERATE),
                profile = new Profile(),

                insulinLead = 5,
                insulinEffectHalfLife = 35,
                insulinEffectPeaktime = 50,

                carbAbsorptionHalftime = 25,
                carbAbsorptionPerHour = 25,
                carbAbsorptionPeaktime = 35

            };
        }
    }
}
