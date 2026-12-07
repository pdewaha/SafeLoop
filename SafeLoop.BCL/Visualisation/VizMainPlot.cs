using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Text;
using Series = SafeLoop.Loop.Series;

namespace SafeLoop.BCL
{
    public class VizMainPlot : VizController
    {
        public const string VARIATION_ZERO_LINE = "zeroLine";

        double basePointSize;
        public enum MODE
        {
            NORMAL,
            DETAILS,
            DRIFT
        }

        public VizMainPlot(double pBasePointSize = 1) : base()
        {
            basePointSize = pBasePointSize;
        }

        public void setZeroVariationLine(bool pShow)
        {
            setHorizontal(VARIATION_ZERO_LINE, 0, VizView.VARIATION_AXIS, pShow);
        }

        public bool init(Action<long> pPointClick = null)
        {

            this.setAxisSetting(new VizSettings(VizView.TIME_AXIS) { axisPosition = AxisPosition.Bottom, size = basePointSize, isVisible = false });
            this.setAxisSetting(new VizSettings(VizView.VARIATION_AXIS) { axisPosition = AxisPosition.Left, color = OxyColor.Parse("#94A3B8"), size = basePointSize, minScale = -3, maxScale = 3, isVisible = false });
            this.setAxisSetting(new VizSettings(VizView.VALUE_AXIS) { axisPosition = AxisPosition.Right, color = OxyColor.Parse("#94A3B8"), size = basePointSize, isVisible = false });
            this.setAxisSetting(new VizSettings(VizView.STATIC_AXIS) { axisPosition = AxisPosition.Bottom, size = basePointSize, isVisible = false });
            this.setAxisSetting(new VizSettings(VizView.BASAL_AXIS) { axisPosition = AxisPosition.Left, size = basePointSize, isVisible = false });
            this.setAxisSetting(new VizSettings(VizView.GLYCO_AXIS) { axisPosition = AxisPosition.Left, size = basePointSize, isVisible = false });

            this.setSetting(new VizSettings(Series.BG, new LineSeries())
            {
                color = OxyColor.FromArgb(185, 248, 250, 252),
                minScaleAmplifier = 0.5,
                maxScaleAmplifier = 1.4,
                strokeThickness = 1.6,
                size = basePointSize + 1.4,
                markerType = MarkerType.Circle,
                markerFill = OxyColor.Parse("#FFFFFF"),
                markerStroke = OxyColor.Parse("#0F172A"),
                markerStrokeThickness = 0.8
            });

            this.setSetting(new VizSettings(Series.SYNTHETIC_BG_PREDICTION, new LineSeries()) { title = "Prediction", color = OxyColor.Parse("#38BDF8"), strokeThickness = 2.4, markerType = MarkerType.None, lineStyle = LineStyle.Dash });
            this.setSetting(new VizSettings(Series.TREND_BG_PREDICTION, new ScatterSeries()) { title = "Trend", color = OxyColor.Parse("#94A3B8"), size = basePointSize + 1.5, markerType = MarkerType.Circle });
            this.setSetting(new VizSettings(Series.BASAL_BG_PREDICTION, new LineSeries()) { title = "Basal", color = OxyColor.Parse("#818CF8"), strokeThickness = 1.6, markerType = MarkerType.None, lineStyle = LineStyle.DashDot });

            this.setSetting(new VizSettings(Series.SYNTHETIC_ZERO_BASAL_BG_PREDICTION, new LineSeries()) { color = OxyColor.Parse("#818CF8"), strokeThickness = 1.5, markerType = MarkerType.None });
            this.setSetting(new VizSettings(Series.BASAL_ZERO_BG_PREDICTION, new LineSeries()) { color = OxyColor.Parse("#818CF8"), strokeThickness = 1.5, markerType = MarkerType.None });

            this.setSetting(new VizSettings(Series.GLYCO_BG_PREDICTION, new LineSeries()) { title = "Glyco", color = OxyColor.Parse("#C084FC"), strokeThickness = 1.6, markerType = MarkerType.None, lineStyle = LineStyle.Dot });
            this.setSetting(new VizSettings(Series.DRIFT, new LineSeries()) { title = "Drift", yAxis = VizView.VARIATION_AXIS, color = OxyColor.Parse("#A78BFA"), strokeThickness = 2.0, markerType = MarkerType.None });
            this.setSetting(new VizSettings(Series.ACTIVITY, new LineSeries()) { title = "Activity", yAxis = VizView.VARIATION_AXIS, color = OxyColor.Parse("#FBBF24"), strokeThickness = 2.0, markerType = MarkerType.None });
            this.setSetting(new VizSettings(Series.CARB_DRIFT, new LineSeries()) { title = "Carb Drift", yAxis = VizView.VARIATION_AXIS, color = OxyColor.Parse("#38BDF8"), strokeThickness = 2.0, markerType = MarkerType.None });

            this.setSetting(new VizSettings(Series.CARB_BG_PREDICTION, new LineSeries()) { title = "Carbs", color = OxyColor.Parse("#34D399"), strokeThickness = 1.8, markerType = MarkerType.None, lineStyle = LineStyle.Dot });
            this.setSetting(new VizSettings(Series.INSULIN_BG_PREDICTION, new LineSeries()) { title = "Insulin", color = OxyColor.Parse("#FB7185"), strokeThickness = 1.8, markerType = MarkerType.None, lineStyle = LineStyle.Dot });

            this.setSetting(new VizSettings(Series.GLYCOGEN, new StairStepSeries()) { title = "Glyco", yAxis = VizView.GLYCO_AXIS, minScaleAmplifier = 0, maxScaleAmplifier = 6, color = OxyColor.Parse("#E879F9"), strokeThickness = 1.6, markerType = MarkerType.None });
            this.setSetting(new VizSettings(Series.BASAL, new StairStepSeries()) { yAxis = VizView.BASAL_AXIS, minScaleAmplifier = 0, maxScaleAmplifier = 6, color = OxyColor.FromArgb(165, 56, 189, 248), strokeThickness = 1.6, markerType = MarkerType.None });
            this.setSetting(new VizSettings(Series.EBOLUS, new StairStepSeries()) { yAxis = VizView.BASAL_AXIS, color = OxyColor.Parse("#FBBF24"), strokeThickness = 1.8, markerType = MarkerType.None });


            if (base.init(36, 36, Series.BG, pPointClick) == false)
                return false;

            setAxisMargins(VizView.STATIC_AXIS, 36, -36);

            addAnnotationListener(Series.BOLUS, "iu");
            addAnnotationListener(Series.CARBS, "g");

            addTimeGrid();
            setCursor(0);

            return true;
        }


        public override bool setCursor(long pPivotIndex)
        {


            base.setCursor(pPivotIndex);
            /*
            var series = this.view.getAxis(VizView.TIME_AXIS);
            series.MajorStep = 12;
            //series.MinorStep = 12;
            
            series.LabelFormatter = x =>
            {
                return "";
                if (x == pPivotIndex)
                    return "now";

                return "";//  return (pPivotIndex - x) % 12 == 0 ? Math.Round((x - pPivotIndex) / 12d) + "h" : "";
            };
            */
            return true;
        }


        public void switchMode(MODE pMode)
        {
            var isNormal = pMode.Equals(MODE.NORMAL);
            var isDetails = pMode.Equals(MODE.DETAILS);
            var isDrift = pMode.Equals(MODE.DRIFT);

            this.setVisible(Series.DRIFT, isDrift);
            this.setVisible(Series.ACTIVITY, isDrift);
            this.setVisible(Series.CARB_DRIFT, isDrift);
            this.setVisible(VizView.VARIATION_AXIS, isDrift);
            this.setZeroVariationLine(isDrift);

            this.setVisible(VizView.VALUE_AXIS, !isDrift);
            this.setVisible(VizView.BASAL_AXIS, false);
            this.setVisible(Series.BASAL, isNormal || isDrift);
            this.setVisible(Series.EBOLUS, isNormal);

            this.setVisible(VizView.GLYCO_AXIS, false);
            this.setVisible(Series.TREND_BG_PREDICTION, isDetails);
            this.setVisible(Series.BASAL_BG_PREDICTION, isDetails);
            this.setVisible(Series.GLYCOGEN, isDrift);

            if (isDrift)
                this.setTarget(null);

            var model = this.getModel();
            model.IsLegendVisible = !isNormal;
            model.LegendTextColor = OxyColor.Parse("#E2E8F0");
            model.LegendFontSize = 10;
            model.LegendPosition = LegendPosition.LeftBottom;
            model.LegendBackground = OxyColor.FromArgb(210, 15, 23, 42);
            model.LegendBorder = OxyColor.FromArgb(140, 71, 85, 105);
            model.LegendBorderThickness = 1;
            model.InvalidatePlot(true);
        }

    }
}
