using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Settings 
    {
   //     public string profileName { get; set; }
        public double? modulation { get; set; }
        public double? glycogenInflux { get; set; }

        public double? isf { get; set; }
        public double? cif { get; set; }

        public double? carbAbsorption { get; set; }

        public long? targetLow { get; set; }
        public long? targetHigh { get; set; }

    }
}
