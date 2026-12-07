using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class DataSeries
    {

        public string seriesId { get; set; }
        public double?[] datapoints { get; set; }

        public long firstIndex { get; set; }
        public long lastIndex { get; set; }

        public bool accurate { get; set; }
        public bool complete { get; set; }

        public double? variance { get; set; }
        public double? deviation { get; set; }
        public double? trendSlope { get; set; }
        public double? skewness { get; set; }
        public double? kurtosis { get; set; }
        public double? final { get; set; }
        public double? lowest { get; set; }
        public double? highest { get; set; }

        public DataPoints getAsDataPoints()
        {
            var result = new DataPoints();

            var id = firstIndex;

            foreach (var item in datapoints)
            {
                result.Add(new DataPoint(id++, item));
            }

            return result;
        }
    }
}
