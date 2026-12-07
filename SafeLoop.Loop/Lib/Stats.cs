using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MathNet.Numerics;
using SafeLoop.Common;

namespace SafeLoop.Loop
{
    public static class Stats
    {
        /*
        public static EffectDistribution generateGlycogeneImpact()
        {
            var effectDistribution = new EffectDistribution();

            var effect = new double[Configuration.PREDICTION_SERIES_LENGTH];
            effect[0] = 1;
            effectDistribution.addEffectSeries(effect);

            return effectDistribution;
        }
        */

        public static double linearInterpolate(double pY1, double pY2, double pDistance, double pX)
        {

            return pY1 + (((pY2 - pY1) / pDistance) * Math.Max(Math.Min(pDistance, pX), 0));
        }

        public static double?[] averageFilter(double?[] pValues, int pWindowSize)
        {
            var result = pValues.ToArray();

            if (pWindowSize % 2 == 0)
                return null;

            int sideLen = (int) Math.Floor(pWindowSize / 2d);

            for (int i = sideLen; i < result.Count() - sideLen; i++)
                result[i] = pValues.surrounding<double>(i, pWindowSize).Average();


            return result;
        }

        public static List<double> normalizeDistribution(double[] pDistribution)
        {

            var distribution = new List<double>(pDistribution);
            var result = new List<double>();

            // normalization to 1
            var total = distribution.Sum();

            for (var i = 0; i < distribution.Count; i++)
                distribution[i] = total == 0 ? distribution[i] : distribution[i] / total;

            for (var i = 0; i < distribution.Count / 5; i++)
            {
                result.Add(0);

                for (var j = 0; j < 5 && (i * 5) + j < distribution.Count; j++)
                    result[i] += distribution[(i * 5) + j];

                if (result[i] < 0.000001)
                    result[i] = 0;
            }

            return result;
        }
        /*
        public static double LinearCorelationCoefficient(DataPoints pSignal1, DataPoints pSignal2)
        {
            double SumX = 0.00, SumY = 0.00, SumXSquare = 0.00, SumYSquare = 0.00, SumXY = 0.00, r = 0.00;

            var signal1 = pSignal1.ToList();
            var signal2 = pSignal2.ToList();

            var length = 1+Math.Max(signal2.Select(x => x.x).Max(), signal1.Select(x => x.x).Max())-Math.Min(signal2.Select(x => x.x).Min(), signal1.Select(x => x.x).Min());

            var pairs = new Dictionary<int, DataPoint>();

            foreach (var item in signal1)
            {
                if (pairs.ContainsKey((int)item.x))
                    pairs.Add((int)item.x, new DataPoint() { x = item.y });
                else
                    pairs[(int)item.x].x = item.y;
            }

            foreach (var item in signal2)
            {
                if (pairs.ContainsKey((int)item.x))
                    pairs.Add((int)item.x, new DataPoint() { y = item.y });
                else
                    pairs[(int)item.x].y = item.y;
            }

            foreach (var sp in pairs.Values)
            {
                SumX += sp.x;
                SumY += sp.y;
                SumXSquare += (sp.x * sp.x);
                SumYSquare += (sp.y * sp.y);
                SumXY += (sp.x * sp.y);
            }

            double NTimesSumXY = pairs.Count * SumXY;
            double SumXTimesSumY = SumX * SumY;

            double SquareRoot1 = pairs.Count * SumXSquare - Math.Pow(SumX, 2);
            double SquareRoot2 = pairs.Count * SumYSquare - Math.Pow(SumY, 2);

            return (NTimesSumXY - SumXTimesSumY) / (Math.Sqrt(SquareRoot1) * Math.Sqrt(SquareRoot2));
        }
        */


        public static double[] cubicInterpolator(double[] pRYs)
        {
            var xs = new double[pRYs.Length];

            for (var i = 0; i < xs.Length; i++)
                xs[i] = i;

            return cubicInterpolator(xs, pRYs);
        }

        

        public static double[] weighedRegression(DataPoints pData, int pExtrapolate = 0, int pPolynomOrder = 2)
        {
            double[] pXs = pData.Keys.Select(x => (double)x).ToArray();
            double[] pYs = pData.Values.Select(x => x.y ??0d).ToArray();

            var result = new double[pExtrapolate];

            var count = pYs.Count();

            if (pXs.Length < 2)
            {
                result.Fill(pXs.Length == 0 ? 0 : pYs[0]);
                return result;
            }

            if (pXs.Length < 4)
            {
                var slope = (pYs[count - 1] - pYs[count - 2]) / (pXs[count - 1] - pXs[count - 2]);

                for (double i = 0; i < pExtrapolate; i++)
                    result[(int)i] = pYs[count - 1] + slope * (i + 1);

                return result;
            }

            var weights = new double[pXs.Length];
            for (var i = 0; i < weights.Length; i++)
                weights[i] = i;

            //var result = new double[3 + pExtrapolate];
            try
            {
                var coeficients = Fit.Polynomial(pXs, pYs,  pPolynomOrder);

                for (double i = 0, j = pXs.Last() + 1; i < pExtrapolate; i++, j++)
                    result[(int)i] = calcPolynom(j, coeficients);

                /*01-11 15:03:29.565 E/Loop    ( 2966): Had exception during loop update (Matrix must be positive definite.)
01-11 15:03:29.565 E/Loop    ( 2966):   at MathNet.Numerics.Providers.LinearAlgebra.Managed.ManagedLinearAlgebraProvider.CholeskyFactor (System.Double[] a, System.Int32 order) [0x0007e] in <58bda69f778c4eb0961c9a26efebd942>:0 
01-11 15:03:29.565 E/Loop    ( 2966):   at MathNet.Numerics.LinearAlgebra.Double.Factorization.DenseCholesky.Create (MathNet.Numerics.LinearAlgebra.Double.DenseMatrix matrix) [0x00036] in <58bda69f778c4eb0961c9a26efebd942>:0 
01-11 15:03:29.565 E/Loop    ( 2966):   at MathNet.Numerics.LinearAlgebra.Double.DenseMatrix.Cholesky () [0x00000] in <58bda69f778c4eb0961c9a26efebd942>:0 
01-11 15:03:29.565 E/Loop    ( 2966):   at MathNet.Numerics.LinearRegression.WeightedRegression.Weighted[T] (MathNet.Numerics.LinearAlgebra.Matrix`1[T] x, MathNet.Numerics.LinearAlgebra.Vector`1[T] y, MathNet.Numerics.LinearAlgebra.Matrix`1[T] w) [0x0000d] in <58bda69f778c4eb0961c9a26efebd942>:0 
01-11 15:03:29.565 E/Loop    ( 2966):   at MathNet.Numerics.Fit.PolynomialWeighted (System.Double[] x, System.Double[] y, System.Double[] w, System.Int32 order) [0x00044] in <58bda69f778c4eb0961c9a26efebd942>:0 
01-11 15:03:29.565 E/Loop    ( 2966):   at SafeLoop.Loop.Stats.weighedRegression (SafeLoop.Loop.DataPoints pData, System.Int32 pExtrapolate, System.Int32 pPolynomOrder) [0x00113] in C:\Users\Alpha Byte\Source\Repos\pdewaha\insulinBot\SafeLoop.Loop\Lib\Stats.cs:141 
01-11 15:03:29.565 E/Loop    ( 2966):   at SafeLoop.Loop.SimpleTrendModel.run (SafeLoop.Loop.Metrics pMetrics, SafeLoop.Loop.Features pFeatures) [0x00024] in C:\Users\Alpha Byte\Source\Repos\pdewaha\insulinBot\SafeLoop.Loop\AssessmentModels\SimpleTrendModel.cs:43 
01-11 15:03:29.565 E/Loop    ( 2966):   at SafeLoop.Loop.Loop.runAnalysis (SafeLoop.Loop.Metrics pMetrics) [0x00093] in C:\Users\Alpha Byte\Source\Repos\pdewaha\insulinBot\SafeLoop.Loop\Loop.cs:284 
Thread finished: <Thread Pool> #10*/

            } catch (Exception e)
            {
                throw new Exception("Couldn't caclculate weighted regression");
            }
            return result;
        }

        public static double[] polyRegression(DataPoints pData, int pExtrapolate = 0, int pPolynomOrder=2)
        {
            double[] pXs = pData.Keys.Select(x => (double)x).ToArray();
            double[] pYs = pData.Values.Select(x=>x.y ?? 0d).ToArray();

            var result = new double[pExtrapolate];

            var count = pYs.Count();

            if (pXs.Length < 2)
            {
                result.Fill(pXs.Length == 0 ? 0 : pYs[0]);
                return result;
            }

            if (pXs.Length < 4)
            {
                var slope = (pYs[count-1] - pYs[count-2]) / (pXs[count-1] - pXs[count-2]);

                for (double i = 0; i < pExtrapolate; i++)
                    result[(int)i] = pYs[count - 1] + slope*(i+1);

                return result;
            }

            //var result = new double[3 + pExtrapolate];

            var coeficients = Fit.Polynomial(pXs, pYs, pPolynomOrder);

            for (double i = 0, j=pXs.Last()+1; i < pExtrapolate; i++, j++)
                result[(int)i] = calcPolynom(j, coeficients);

            return result;
        }

        private static double calcPolynom(double pX, double[] pCoeficients)
        {
            double result = 0;
            for (var i = 0; i < pCoeficients.Count(); i++)
                result += pCoeficients[i] * Math.Pow(pX, i);

            return result;
        }

        public static double[] shortInterpolator(double[] pXs, double[] pYs, int pExtrapolate = 0)
        {
            var result = new double[3+pExtrapolate];

            if (pXs.Length < 2)
            {
                result.Fill(pXs.Length == 0 ? 0 : pYs[0]);
                return new List<double>(result).GetRange(3, pExtrapolate).ToArray();
            }

            if (pXs.Length == 2)
            {
                var slope = (pYs[1] - pYs[0]) / (pXs[1]- pXs[0]);

                result[0] = pYs[0];

                for (var i = 1; i < result.Length; i++)
                    result[i] = result[i - 1] + slope;

                return new List<double>(result).GetRange(2, pExtrapolate).ToArray();
            }

            Array.Copy(pYs, result, 3);

            for (var i = 3; i <  result.Length; i++)
            {
                var delta1 = (result[i-2] - result[i-3]);
                var delta2 = (result[i-1] - result[i-2]);

                var moment = delta2 - delta1;

                result[i] = result[i-1] + ((delta1+delta2)/2) + (moment);
            }

            return new List<double>(result).GetRange(3,pExtrapolate).ToArray();
        }

        public static double[] lagrangeInterpolator(double[] pRXs, double[] pRYs, int pExtrapolate = 0)
        {
            return new LagrangeInterpolate().execute(pRXs, pRYs, pExtrapolate);
        }

        public static double[] cubicInterpolator(double[] pRXs, double[] pRYs, int pExtrapolate=0)
        {
            var min = pRXs.Min();
            var max = pRXs.Max();
            var xs = new float[(int)(max -min + pExtrapolate + 1)];

            for (int i = (int)min, j=0; i <= max+pExtrapolate; i++, j++)
                xs[j] = i;

            if (pRXs.Length < 2)
            {
                var result = new double[xs.Length];
                for (var i = 0; i < xs.Length; i++)
                    result[i] = pRXs.Length == 0 ? 0 : pRXs[0];

                return result;
            }

            return new CubicSpline().FitAndEval(pRXs.ToFloat(), pRYs.ToFloat(), xs).ToDouble();
        }


        public static double[] cosineInterpolate(double[] rXs, double[] rYs, int pSize) {

            var result = new double[pSize];

            if (rXs.Length < 2)
            {
                result.Fill(rXs.Length==0 ? 0 : rXs[0]);
                return result;
            }

            for (var i = 0; i < result.Length;i++)
            {
                int j=0;

                while (i > rXs[j + 1] || j + 1 >= rXs.Length) { j++; }

                if (j >= rXs.Length-1)
                {
                    result[i] = 0;
                    continue;
                }

                var x1 = rXs[j];
                var x2 = rXs[j + 1];
                var y1 = rYs[j];
                var y2 = rYs[j + 1];


                double distance = x2 - x1;
                double offset = i - x1;

                double muLinear = (double)offset / distance;
                double muCos = (1 - Math.Cos(muLinear * Math.PI)) / 2;

                double mu = muCos;
                result[(int)(x1 + offset)] = (float) (y1 * (1 - mu) + y2 * mu);

            }

            return result;
        }
    }
}
