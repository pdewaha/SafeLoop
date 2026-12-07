using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class IndicatorBalance
    {
        public double? a1c { get; set; }
        public double bolus { get; set; }
        public double basal{ get; set; }        
        public double insulin { get; set; }
        public double carbs { get; set; }
        public double avgBG { get; set; }
        public double aboveUpper { get; set; }
        public double inRange { get; set; }
        public double belowLower { get; set; }
    }
}
