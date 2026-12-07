using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SafeLoop.Common;

namespace SafeLoop.Loop
{
    class LagrangeInterpolate
    {
        private List<double> allX = new List<double>();
        private List<double> allY = new List<double>();

        public void Add(double x, double y)
        {
            allX.Add(x);
            allY.Add(y);
        }

        public double[] execute(double[] pXs, double[] pYs, int pExtrapolate=0)
        {
            var result = new double[pXs.Length + pExtrapolate];

            if (pXs.Length < 2)
            {
                result.Fill(pXs.Length == 0 ? 0 : pXs[0]);
                return result;
            }

            allX = new List<double>(pXs);
            allY = new List<double>(pYs);

            for (int i=0,j= (int)pXs.Min();i<result.Length;i++,j++)
                result[i] = InterpolateX(j);

            return result;
        }

        private double InterpolateX(double x)
        {
            double answer = 0;
            for (int i = 0; i <= allX.Count - 1; i++)
            {
                double numerator = 1;
                double denominator = 1;
                for (int c = 0; c <= allX.Count - 1; c++)
                {
                    if (c != i)
                    {
                        numerator *= (x - allX[c]);
                        denominator *= (allX[i] - allX[c]);

                    }
                }
                answer += allY[i] * (numerator / denominator);
            }
            return answer;
        }

    }
}