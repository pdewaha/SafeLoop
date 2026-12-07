using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class EffectDistribution
    {
        public string ID;
        private double[] _series;
        private Func<double[]> generator;

        public double[] series
        {
            get
            {
              /*  if (_series == null) {
                    _series = generator();
                }*/

                return _series;
            }
        }

        public EffectDistribution(params object[] args)
        {
            ID = "";

            foreach (var a in args)
                if (a != null)
                    this.ID += a.ToString()+"#";            
        }

        public void addGenerator(Func<double[]> pGenerator)
        {
            generator = pGenerator;
        }

        public void addEffectSeries(double[] pSeries)
        {
            _series = pSeries;
        }

        public double[] getEffectSeries()
        {
            return series;
        }
    }
}
