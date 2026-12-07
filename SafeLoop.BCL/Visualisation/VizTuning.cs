using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Series = SafeLoop.Loop.Series;

namespace SafeLoop.BCL
{
    public class VizTuning : VizController
    {
        public const string VARIATION_ZERO_LINE = "zeroLine";

        public const string Y_ACTIVE = "yActive";
        public const string Y_OBSERVED = "yObserved";
        public const string Y_AREA = "yArea";


        public VizTuning(double pBasePointSize = 1) : base()
        {
            view = new VizView(this);
        }

      

        public PlotModel getModel()
        {
            return this.view.getModel();
        }

        public bool init(Action<long> pPointClick = null)
        {

      
            var basePointSize = 1.5;

            this.setAxisSetting(new VizSettings(VizView.TIME_AXIS) { axisPosition = AxisPosition.Bottom, size = basePointSize, isVisible = true });
            this.setAxisSetting(new VizSettings(VizView.VALUE_AXIS) { axisPosition = AxisPosition.Right, size = basePointSize, isVisible = false });

            this.setSetting(new VizSettings(Y_ACTIVE, new ScatterSeries()) { yAxis = VizView.VALUE_AXIS, title="Active", color = OxyColor.Parse("#FFFFFF"), minScaleAmplifier = 0, maxScaleAmplifier = 1.5, size = basePointSize + 1, markerType = MarkerType.Circle });
            this.setSetting(new VizSettings(Y_OBSERVED, new ScatterSeries()) { yAxis = VizView.VALUE_AXIS, title="Estimated", color = OxyColor.Parse("#FF0000"), minScaleAmplifier = 0, maxScaleAmplifier = 1.5, size = basePointSize, markerType = MarkerType.Diamond });
            //            this.setSetting(new VizSettings(Y_AREA, new ScatterSeries()) { yAxis = VizView.VALUE_AXIS, color = OxyColor.Parse("#555555"), minScaleAmplifier = 0.5, maxScaleAmplifier = 1.5, size = basePointSize + 1 });

            //CandleStickSeries t;
            //      t.Items.Add(new HighLowItem().close, OxyPen, HighLowItem low)

            if (base.init(-12, 11, Y_ACTIVE, null) == false)
                return false;

            return true;
        }

        public void loadData(List<Optimization> pData)
        {
            var activeSeries = new DataPoints();
            var observedSeries = new DataPoints();

            foreach (var item in pData)
            {
                activeSeries.Add(new Loop.DataPoint((double)item.hour, item.active));
                observedSeries.Add(new Loop.DataPoint((double)item.hour, item.observed));
            }



            updateTimeseries<ScatterSeries>(Y_ACTIVE, 0, activeSeries, true);
            updateTimeseries<ScatterSeries>(Y_OBSERVED, 0, observedSeries, true);

            setAxisMargins(VizView.TIME_AXIS, 23, 0);
            this.getModel().IsLegendVisible = true;
            this.getModel().LegendTextColor = OxyColor.Parse("#AAAAAA");
            //this.getModel().LegendTitle = "Legend";
            this.getModel().LegendPosition = LegendPosition.TopRight;
            this.getModel().LegendBackground = OxyColor.Parse("#66444444");
            this.getModel().InvalidatePlot(true);
        }

    }
}
