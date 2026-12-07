using MathNet.Numerics.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class StatisticsModel : AssessmentModel
    {
        public const string TAG = "StatisticsModel";
        public const int RECENT_DEPTH = 12 * 3;
        public const int LONG_DEPTH = 12 * 24 * 7;


        DataSet week;
        DataSet recent;

        DataPoints insulinImpact;
        DataPoints bgPrediction;

        public override bool run(Metrics pMetrics, Features pFeatures)
        {
            if (base.run(pMetrics, pFeatures) == false)
                return false;

            if (loadData(pMetrics, pFeatures) == false)
                return false;

            if (establishBalanceSheets(pMetrics, pFeatures) == false)
                return false;

            if (establishGeneralStatistics(pMetrics, pFeatures) == false)
                return false;

            if (runRecentTimeSeriesAnalysis(pMetrics, pFeatures) == false)
                return false;

            if (pMetrics.BG.HasValue == false)
                return true;

            if (runBGBound(pMetrics, pFeatures) == false)
                return false;

            if (analyzeCarbAbsorption(pMetrics, pMetrics.features)==false)
                return false;

            return true;
        }

        private bool analyzeCarbAbsorption(Metrics pMetrics, Features pFeatures)
        {
            pMetrics.analysis.latestCarbsObserved = (double?) this.recent.OrderByDescending(x => x.Key).Where(x => x.Value.carb.totalObserved != 0).Select(x=>x.Value.carb.totalObserved).FirstOrDefault()/pFeatures.cif;
            pMetrics.analysis.latestCarbsAwaited = (double?)this.recent.OrderByDescending(x => x.Key).Where(x => x.Value.carb.totalExpected != 0).Select(x => x.Value.carb.totalExpected).FirstOrDefault();

            return true;
        }

        private bool establishGeneralStatistics(Metrics pMetrics, Features pFeatures)
        {
            pMetrics.analysis.totalInsulinOnboard = pMetrics.getInsulinOnBoard(false);
            pMetrics.analysis.basalPlanModulation = /*pMetrics.getBasal()+pMetrics.getCorrection()/*/ pMetrics.insulin.basal.planned.dose;
            return true;
        }


        // https://diabetesknow.com/health-tools/a1c-calculator/
        private double? evaluateA1C(double pAverageBG)
        {
            var result = new Dictionary<float, float>();

            var data = new float[]
            {
                68f,71f,74f,77f,80f,82f,85f,88f,91f,94f,
                97f,100f,103f,105f,108f,111f,114f,117f,120f,123f,
                125f,128f,131f,134f,137f,140f,143f,146f,148f,151f,
                154f,157f,160f,163f,166f,169f,171f,174f,177f,180f,
                183f,186f,189f,192f,194f,197f,200f,203f,206f,209f,
                212f,214f,217f,220f,223f,226f,229f,232f,235f,237f,
                240f,243f,246f,249f,252f,255f,258f,260f,263f,266f,
                269f,272f,275f,278f,280f,283f,286f,289f,292f,295f,
                298f,301f,303f,306f,309f,312f,315f,318f,321f,324f,
                326f,329f,332f,335f,338f,341f,344f,346f,349f,352f };

            var a1c = 4.0f;
            for (int j = 0; j<data.Count();a1c+=0.1f,j++)
                result.Add(data[j], a1c);

            var spline = new CubicSpline().FitAndEval(result.Keys.ToArray(), result.Values.ToArray(), new float[] { (float) pAverageBG });

            return spline.Count()!=1 ? null : (double?) spline[0];
        }

        private bool runRecentTimeSeriesAnalysis(Metrics pMetrics, Features pFeatures)
        {

            if (this.recent.validateHistory(pMetrics.index, RECENT_DEPTH) == false)
            {
                Log.i(TAG, "History not valid for statistical analysis, ignoring");
                return true;
            }

            if (this.recent.Where(x => x.Value.analysis.basalPlanModulation.HasValue == false).Count() == 0)
                pMetrics.analysis.basalPlanDeviation = this.recent.extract(x => x.analysis.basalPlanModulation.Value).deviation;


            return true;
        }

        

        private bool runBGBound(Metrics pMetrics, Features pFeatures)
        {

            this.bgPrediction = this.loop.getSeries(Series.SYNTHETIC_BG_PREDICTION);

            var bgSeries = this.loop.getSeries(Series.FILTERED_BG).getEnding(12);

            if (bgSeries == null)
            {
                Log.e(TAG, "No Filtered BG series found");
                return false;
            }

            pMetrics.analysis.probableBG = bgPrediction!=null ? bgPrediction.getLast() : (double?)null;

            pMetrics.analysis.insulinRequirement = evalInsulinRequirement((pFeatures.highTarget + pFeatures.lowTarget) / 2d, pMetrics.analysis.probableBG.Value, pFeatures.isf);
            pMetrics.analysis.bgDeviation = this.loop.getSeries(Series.FILTERED_BG).deviation;

            return true;
        }

        private bool establishBalanceSheets(Metrics pMetrics, Features pFeatures)
        {

            var date = pMetrics.datetime.ToLocalTime().Date;

            pMetrics.analysis.today = establishBalanceSheets(date, date.AddDays(1));
            pMetrics.analysis.yesterday = establishBalanceSheets(date.AddDays(-1), date);
            pMetrics.analysis.weeklyAverage = establishBalanceSheets(DateTimeOffset.Now.Date.AddDays(-7), DateTimeOffset.Now.Date);

            return true;
        }


        private double evalInsulinRequirement(double Target, double pFinalBG, double pISF )
        {
            return (pFinalBG - Target) / pISF;
        }


        private IndicatorBalance establishBalanceSheets(DateTimeOffset pIndexStart, DateTimeOffset pIndexStop, double pDivider=1)
        {
            var result = new IndicatorBalance();

            var subset = this.week.Values.Where(x => x.datetime >= pIndexStart && x.datetime < pIndexStop);

            var distinctDays = subset.Select(x => x.datetime.Date).Distinct().Count();

            result.avgBG = subset.Select(x => x.BG).Where(x => x.HasValue).Average() ?? 0;
            result.a1c = result.avgBG != 0 ? evaluateA1C(result.avgBG) : null;
            result.basal = subset.Sum(x => x.getBasal()) / Math.Max(1, distinctDays);
            result.bolus = subset.Sum(x => x.getBolus()) / Math.Max(1, distinctDays);
            result.carbs = subset.Sum(x => x.getCarbs()) / Math.Max(1, distinctDays);

            var upperLimit = Configuration.IN_RANGE_UPPER_LIMIT;
            var lowerLimit = Configuration.IN_RANGE_LOWER_LIMIT;

            var above = subset.Select(x => x.BG).Where(x => x.HasValue &&x.Value>upperLimit).Count();
            var inRange = subset.Select(x => x.BG).Where(x => x.HasValue && x.Value > lowerLimit && x.Value < upperLimit).Count();
            var below = subset.Select(x => x.BG).Where(x => x.HasValue && x.Value < lowerLimit).Count();

            var total = above + inRange + below;

            result.aboveUpper = total==0 ? 0 : above / total;
            result.inRange = total == 0 ? 0 : inRange / total;
            result.belowLower = total == 0 ? 0 : inRange / total;

            return result;
        }


        private bool loadData(Metrics pMetrics, Features pFeatures)
        {
            this.week = this.loop.getHistory().getSubSet(pMetrics.datetime.AddDays(-8), pMetrics.datetime);
            this.recent = this.loop.getHistory().getSubSet(pMetrics.datetime.AddHours(-3), pMetrics.datetime);
            this.insulinImpact = this.loop.getSeries(Series.INSULIN_IMPACT);
        

            if (insulinImpact == null ||  week == null || recent==null)
            {
                Log.e(TAG, "Couldn't load data & predictions");
                return false;
            }

            return true;
        }

        public StatisticsModel(Loop pLoop, RUN_MODE pMode) : base(pLoop, pMode)
        {
        }

        public override bool init()
        {
            if (base.init() == false)
                return false;

            return true;
        }
    }
}