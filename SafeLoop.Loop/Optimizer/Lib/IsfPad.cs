using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class IsfPad : ScratchPad
    {
        public IsfPad()
        {

        }
        public IsfPad(long pIndex, int pHour) : base()
        {
            index = pIndex;
            hour = pHour;
            data = new List<double>();
        }
        
        public double dose;
        public List<double> data;
        public Metrics metric;

        public double? fitPrecision;
        public double? iHalftime;
        public double? iPeaktime;

        public double observedIsf { get; set; }
        
    }
}
