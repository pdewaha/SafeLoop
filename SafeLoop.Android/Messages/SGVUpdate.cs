using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using SafeLoop.BCL;
using SafeLoop.Loop;

namespace SafeLoop.Droid.Messages
{
    public class SGVUpdate : DataSourceUpdate<Metrics>
    {

        //        public Series series;

        public SGVUpdate(Metrics pData) : base(pData)
        {
            //series = pSeries;    
        }

        /*      public Series getSeries()
              {
                  return series;
              }
              */
    }
}