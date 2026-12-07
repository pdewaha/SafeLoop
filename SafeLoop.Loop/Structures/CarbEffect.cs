using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class CarbEffect : Effect
    {
        public double glyIndex { get; set; }

        public double observed { get; set; }

        public double totalObserved { get; set; }
        public double totalAwaited { get; set; }
        public double totalExpected { get; set; }
        public double? drift { get; set; }
    }
}
