using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Heap<T> : Dictionary<int, List<T>>  where T : ScratchPad, new()
    {
        List<Metrics> data;

        public Heap(DataSet pDataSet, Func<Metrics, bool> pFilter)
        {
            this.data = pDataSet.Values.Where(x => pFilter(x)).ToList();

            for (var i = 0; i < 24; i++)
                this.Add(i, new List<T>());

            foreach (var item in this.data)
                this[item.datetime.LocalDateTime.Hour].Add(new T()
                {
                    index = item.index,
                    bg = item.BG.Value,
                    hour = item.datetime.Hour,
                    expected = item.glycogen.expected / (item.features.modulation == 0 ? 1 : item.features.modulation),
                    observed = item.glycogen.dose.Value,
                });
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
