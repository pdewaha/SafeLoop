using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Dispatcher<T> : Dictionary<int, List<T>>  where T : ScratchPad, new()
    {
        public Dispatcher(List<T> pDataSet)
        {
            for (var i = 0; i < 24; i++)
                this.Add(i, new List<T>());

            foreach (var item in pDataSet)
                this[item.hour].Add(item);
        }

        public DataPoints extract(int pHour, Func<T, double> pSelector)
        {
            var result = new DataPoints();

            foreach (var item in this[pHour])
                result.Add(item.index, pSelector(item));

            return result;
        }
    }
}
