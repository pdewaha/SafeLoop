using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Safety
    {
        public const double LIMIT_MAX_GLYCOGEN_DRIFT = 1.8d;
        public const double LIMIT_MIN_GLYCOGEN_DRIFT = 0.2;

        public const double LIMIT_PROFILE_MODULATION = 5;
        public const double LIMIT_BASAL_PER_HOUR = 3;
        public const double LIMIT_EBOLUS_PER_HOUR = 3;
        public const double LIMIT_BOLUS = 4;
        public const double LIMIT_LOWER_TARGET = 70;
        public const double LIMIT_BOLUS_FREQUENCY = 2;  // every 2 minutes 
        public const double LIMIT_BOLUS_DOSE_OVER_10MINS = 4.5;
        
        public const int BASAL_DURATION_TIMEWINDOW = 60;


        public const double MAXIMUM_ADAPTATION_ALLOWED = 1.3;
        public const double MINIMUM_ADAPTATION_ALLOWED = 0.7;

        public const double MINIMUM_CARB_HALFTIME = 20;
        public const double MINIMUM_CARB_PEAKTIME = 20;

        public const double MINIMUM_INSULIN_HALFTIME = 20;
        public const double MINIMUM_INSULIN_PEAKTIME = 20;

        public const double MINIMUM_LOW_TARGET = 70;
        public const double MINIMUM_HIGH_TARGET = 90;

        public const double MAX_NULL_BG_BEFORE_SHUTDOWN = 3;

        public const double MAX_PLANNED_BASAL_EXECUTION_FACTOR = 3.0;
        public const double MAX_IOB_FOR_AUTOBOLUS = 4.0d;
        public const double MAX_AUTOBOLUS_PER_ITERATION = 0.3;

        public const int MAX_BASAL_DURATION = 120;

        public const int MINIMUM_SERIES_LENGTH_FOR_STATISTICAL_ASSESSMENT = 6;


        public const double MINIMUM_CARB_GLUCOSE_FACTOR = 0.1d;
        public const double MAXIMIUM_CARB_GLUCOSE_FACTOR = 100d;

        public const double MINIMUM_INSULIN_SENSITIVITY_FACTOR = 50d;
        public const double MAXIMIUM_INSULIN_SENSITIVITY_FACTOR = 300d;

        public const double MAX_CARBS_TO_PLANNIFY = 100;
        public const double MIN_GLYX_ALLOWED = 30;
        public const double MAX_GLYX_ALLOWED = 80;
    }
}
