using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class VizSettings
    {
        public VizSettings(string pID, XYAxisSeries pObject=null)
        {
            id = pID;
            Object = pObject;
        }

        public string id;
        public string title;
        public string yAxis = VizView.VALUE_AXIS;
        public string xAxis = VizView.TIME_AXIS;
        public OxyColor color = OxyColor.Parse("#888888");
        public double? maxScale = null;
        public double? minScale = null;
        public double? maxScaleAmplifier =null;
        public double? minScaleAmplifier =null;
        public MarkerType markerType = MarkerType.Square;
        public OxyColor markerFill = OxyColors.Undefined;
        public OxyColor markerStroke = OxyColors.Undefined;
        public double markerStrokeThickness = 0d;
        public double size =  1.5d;
        public double strokeThickness = 2.0d;
        public LineJoin lineJoin = LineJoin.Round;
        public bool isVisible = true;
        public AxisPosition axisPosition = AxisPosition.None;
        public XYAxisSeries Object;
        public LineStyle lineStyle;
    }
}
