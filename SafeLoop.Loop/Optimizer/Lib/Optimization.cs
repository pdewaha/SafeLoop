using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Optimization     {

        public enum TYPE
        {
            BASAL = 0,
            GLYCOGEN = 1,
            INSULIN_SENSITIVITY = 2,
            INSULIN_PEAKTIME = 3,
            INSULIN_HALFTIME = 4
        };
        
        public Optimization()
        {

        }

        public Optimization (TYPE pSource)
        {
            this.source = pSource;
        }

        public int? hour { get; set; }
        public double active { get; set; }
        public double observed { get; set; }
        public double deviation { get; set; }

        public double min { get; set; }
        public double max { get; set; }
        public double samples { get; set; }
        public string explanation { get; set; }

        public TYPE source { get; set; }

        public double? getPercentageOff() {

            return active != 0 ? 100*Math.Abs(observed-active)/active : (double?)null;
        }

        public string ToString()
        {
            return "For (" + source + ") and hour (" + ((double?)hour).Text() + ") have current (" + active.Text() + ") with recommended (" + observed.Text() + ") based on (" + samples.Text() + ") for reason ("+this.explanation+")";
        }
    }
}
