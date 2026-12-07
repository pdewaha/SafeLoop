using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class DataPoint
    {
        public DataPoint(double pX, double? pY)
        {
            x = pX;
            y = pY;
        }

        public double x {get;set; }
        public double? y { get; set; }
    }
}
