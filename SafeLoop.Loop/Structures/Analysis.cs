using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Analysis
    {
        public double? probableBG { get; set; }
        public double? insulinRequirement { get; set; }
        public double? totalInsulinOnboard { get; set; }

        public double? prePeakInsulin { get; set; }
        public double? prePeakInsulinImpact { get; set; }

        public double? basalPlanModulation { get; set; }
        public double? basalPlanDeviation{ get; set; }

        
        public double? bgDeviation { get; set; }

        public double? latestCarbsAwaited { get; set; }
        public double? latestCarbsObserved { get; set; }
  //    public double? latestCarbsTimeSpan { get; set; }

        public IndicatorBalance today {get;set;}
        public IndicatorBalance yesterday {get;set;}
        public IndicatorBalance weeklyAverage{ get; set; }

    }
}
