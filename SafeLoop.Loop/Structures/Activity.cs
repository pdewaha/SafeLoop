using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Activity
    {
        public double? average { get; set; }
        public double? current  { get; set; }
        public double? score { get; set; }

        public double? mean { get; set; }
        public double? max { get; set; }
        public double? min { get; set; }
        public double? deviation { get; set; }

        public double samples { get; set; }
    }
}
