using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Snippets
    {
        List<List<Metrics>> data;

        public Snippets(DataSet pDataSet, Func<int, Metrics, bool> pQualifier, int pMinSnippetLength)
        {            
            this.data = new List<List<Metrics>>();

            var set = pDataSet.Values.ToList();

            var index = 0;
            var start = 0;

            do
            {              
                if ((index==0 || set[start+index-1].index+1==set[start+index].index) && pQualifier(index, set[start + index]))
                {
                    index++;
                    continue;
                }

                if (index == 0)
                    start++;
                else
                {
                    if (index >= pMinSnippetLength)
                        this.addSnippet(set.GetRange(start, index));

                    start += index;
                    index = 0;
                }
                        
            } while (start+index<set.Count());
        }
        public List<List<Metrics>> getSnippets()
        {
            return this.data;
        }

        private void addSnippet(List<Metrics> pSnippet)
        {
            this.data.Add(pSnippet);
        }
        /*
        public DataPoints extract(int pHour, Func<T, double> pSelector)
        {
            var result = new DataPoints();

            foreach (var item in this[pHour])
                result.Add(item.index, pSelector(item));

            return result;
        }*/
    }
}
