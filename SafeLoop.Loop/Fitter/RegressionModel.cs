using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class RegressionModel
    {

        public RegressionModel()
        {

        }



        public bool insulinRegression(List<Metrics> pMetrics)
        {
            if (pMetrics.First().getBolus() == 0)
                return false;



            return true;
        }
    }
}
