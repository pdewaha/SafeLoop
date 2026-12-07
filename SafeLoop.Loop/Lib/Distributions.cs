using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Distributions
    {


        public static EffectDistribution generateCarbEffect(double pCarbs, double pGlyIndex, double pPeaktime = 75, double pHalftime = 30, double pCarbsPerHour = 25)
        {

            var approxSize = Configuration.PREDICTION_SERIES_LENGTH * 5;
            var effectDistribution = new EffectDistribution(pCarbs, pGlyIndex, pPeaktime, pHalftime, pCarbsPerHour);

            if (pCarbs == 0 || (pGlyIndex > 100 || pGlyIndex < 30))
            {
                effectDistribution.addEffectSeries(new double[approxSize]);

                return effectDistribution;
            }


            if (pHalftime < Safety.MINIMUM_CARB_HALFTIME || pCarbsPerHour < 5 || pPeaktime < Safety.MINIMUM_CARB_PEAKTIME)
                throw new Exception("Carb features are unrealistic");

            // 63 is medium glyc index
            var peaktimeModulation = (63f / pGlyIndex);
            var peaktime = (int)pPeaktime * peaktimeModulation;
            var halftime = pHalftime * peaktimeModulation * Math.Min(1f, ((float)pCarbs / (float)pCarbsPerHour));

            List<double> rXs = new List<double>(new double[] { 0, peaktime });
            List<double> rYs = new List<double>(new double[] { 0, 1 });

            if (halftime == 0)
                throw new Exception("Halftime is zero, can't compute");

            double i = peaktime;

            while (i < approxSize)
            {
                i += halftime;

                rXs.Add((int)i);

                if (i < approxSize)
                    rYs.Add(rYs.Last() / 2f);
                else
                    rYs.Add(0);
            }


            var result = Stats.cubicInterpolator(rXs.ToArray(), rYs.ToArray()).ToList();


            var output = result.GetRange(0, Math.Min(approxSize, result.Count)).ToArray();
            output = Stats.normalizeDistribution(output).ToArray();

            for (var j = 0; j < output.Length; j++)
                output[j] *= pCarbs;

            effectDistribution.addEffectSeries(output);

            return effectDistribution;
        }

        public static EffectDistribution generateInsulinEffect(double pLeadTime = 5, double pPeakTime = 55, double pHalfTime = 50)
        {
            var approxSize = Configuration.PREDICTION_SERIES_LENGTH * 5;
            var effectDistribution = new EffectDistribution(pLeadTime, pPeakTime, pHalfTime);

            List<double> rXs = new List<double>(new double[] { 0, pLeadTime == 0 ? 1 : pLeadTime, pPeakTime });
            List<double> rYs = new List<double>(new double[] { 0, 0, 1 });

            double i = pPeakTime;

            if (pHalfTime < Safety.MINIMUM_INSULIN_HALFTIME || pLeadTime<0 || pPeakTime < Safety.MINIMUM_INSULIN_PEAKTIME)
                throw new Exception("Insulin features are unrealistic");

            while (i + pHalfTime < approxSize)
            {
                i += pHalfTime;

                rXs.Add(i);
                rYs.Add(rYs.Last() / 2f);
            }

            rXs.Add(300);
            rYs.Add(0);


            var tmp = Stats.normalizeDistribution(Stats.cubicInterpolator(rXs.ToArray(), rYs.ToArray())).ToArray();

            effectDistribution.addEffectSeries(tmp);

            return effectDistribution;
        }
    }
}
