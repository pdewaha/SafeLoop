using SafeLoop.Common;
using SafeLoop.Loop;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class PredictionSeries
    {

        public PredictionSeries()
        {
        }

        public long startIndex { get; set; }

        public int[] overall;
        public int[] carbPrediction;
        public int[] insulinPrediction;
    }
}
