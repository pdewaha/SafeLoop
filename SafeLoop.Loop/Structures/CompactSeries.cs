using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class CompactSeries : Dictionary<string, CompactDataPoints>
    {
        public CompactSeries()
        {

        }

        public CompactSeries(Series pSeries)
        {
            foreach (var item in pSeries)
                this.Add(item.Key, new CompactDataPoints(item.Value));
        }
    }
}
