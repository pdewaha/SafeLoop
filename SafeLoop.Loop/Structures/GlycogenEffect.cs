using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class GlycogenEffect : Effect
    {
        public double expected { get; set; }
        public double expectedOverall { get; set; }

        public double? measuredGlycogenDrift { get; set; }
        public double? glycogenDrift { get; set; }

        public double? activeDrift { get; set; }

        public double? measuredFleetingGlycogenDrift { get; set; }
        public double? fleetingGlycogenDrift { get; set; }

      

    }
}
