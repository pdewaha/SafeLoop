using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class CompactDataPoints
    {

        public int start { get; set; }
        public int stop { get; set; }

        public double?[] series;

        public CompactDataPoints()
        {

        }

        public CompactDataPoints(DataPoints pData)
        {
            start = (int) pData.Min(x=>x.Key);
            stop = (int) pData.Max(x => x.Key);
            series = new double?[(stop - start)+1];

            for (int i=start, j =0; i <= stop; i++,j++)
                series[j] = pData.ContainsKey(i) ? Utils.limitDecimal(pData[i].y) : (double?) null;
        }



        public DataPoints getAsDataPoints()
        {
            var result = new DataPoints();

            for (var i = 0; i < series.Count(); i++)
                result.Add(new DataPoint(start + i, series[i]));

            return result;
        }
    }
}
