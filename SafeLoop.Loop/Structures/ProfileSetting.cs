using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class ProfileSetting
    {
        public const string TAG = "ProfileSetting";

        public double carbsPerHour { get; set; }
        public double isf { get; set; }
        public double cif { get; set; }
        public double glycogenInflux { get; set; }
        public double highTarget { get; set; }
        public double lowTarget { get; set; }
        public double modulation { get; set; }
        public double pumpBasal { get; set; }

        // To Delete later on
        public double carbRatio
        {
            get
            {
                return this.isf / this.cif;
            }
        }

    }
}
