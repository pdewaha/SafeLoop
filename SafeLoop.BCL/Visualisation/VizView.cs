using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.BCL
{
    public class VizView
    {
        public const string TIME_AXIS = "Main";
        public const string VALUE_AXIS = "yAxis";
        public const string BASAL_AXIS = "bAxis";
        public const string STATIC_AXIS = "sAxis";
        public const string VARIATION_AXIS = "vAxis";
        public const string GLYCO_AXIS = "gAxis";

        private PlotModel model;
        private VizController controller;
        private int maxSize;
        private Dictionary<string, VizSettings> settings;
        //private Dictionary<string, string> annotationListeners;

        public VizView(VizController pController)
        {
            settings = new Dictionary<string, VizSettings>();

            model = new PlotModel()
            {
                PlotAreaBorderColor = OxyColors.Transparent,
                Background = OxyColors.Transparent,
                PlotAreaBackground = OxyColors.Transparent,
                DefaultFont = "sans-serif",
                DefaultFontSize = 10.5,
                TextColor = OxyColor.Parse("#94A3B8"),
                Padding = new OxyThickness(4, 8, 8, 6)
            };

            this.controller = pController;
        }

        public bool init(int pMaxSize)
        {
            maxSize = pMaxSize;
            //this.annotationListeners = new Dictionary<string, string>();

          


            return true;
        }

        public void setVisible(string pID, bool pEnabled)
        {
            foreach (var item in this.model.Series)
            {
                if (item.Tag != null && item.Tag is string && item.Tag.ToString().Equals(pID))
                    item.IsVisible = pEnabled;        
            }

            foreach (var item in this.model.Axes)
            {
                if (item.Tag != null && item.Tag is string && item.Tag.ToString().Equals(pID))
                    item.IsAxisVisible = pEnabled;
            }
        }


        public void setSetting(string pID, VizSettings pSettings)
        {
            this.settings[pID] = pSettings;
        }

        public void setSetting(VizSettings pSettings)
        {
            this.settings[pSettings.id] = pSettings;
        }

        private LinearAxis generateAxis(string pID)
        {

            var setting = getSettings(pID);
            if (setting == null)
                return null;

            var showHorizontalGrid = pID.Equals(VALUE_AXIS) || pID.Equals(VARIATION_AXIS);
            var axis = new LinearAxis()
            {
                Position = setting.axisPosition,
                IsAxisVisible = setting.isVisible,
                Tag = pID,
                Key = pID,
                TextColor = setting.color,
                FontSize = 10.5,
                AxislineStyle = LineStyle.None,
                TickStyle = TickStyle.None,
                AxisTickToLabelDistance = 6,
                MajorGridlineStyle = showHorizontalGrid ? LineStyle.Solid : LineStyle.None,
                MajorGridlineColor = OxyColor.FromArgb(28, 148, 163, 184),
                MajorGridlineThickness = 1,
                MinorGridlineStyle = LineStyle.None,
                IsZoomEnabled = false,
                IsPanEnabled = true,
                MajorStep = pID.Equals(VALUE_AXIS) ? 50 : double.NaN
            };
            
            if (getSettings(pID).maxScale.HasValue)
                axis.Maximum = getSettings(pID).maxScale.Value;

            if (getSettings(pID).minScale.HasValue)
                axis.Minimum = getSettings(pID).minScale.Value;
            
            this.model.Axes.Add(axis);

            return axis as LinearAxis;
        }
        public void clear(string pSeriesID)
        {
            var series = this.getSeries(pSeriesID);
            if (series == null)
                return;

            if (series is ScatterSeries)
            {
                (series as ScatterSeries).Points.Clear();
            }

            if (series is StairStepSeries)
            {
                (series as StairStepSeries).Points.Clear();
            }

            if (series is LineSeries)
            {
                (series as LineSeries).Points.Clear();
            }


        }
        public bool addPoint(string pSeriesID, int pX, double pY)
        {
            var series = this.getSeries(pSeriesID);
            if (series == null)
                return false;

            if (series is ScatterSeries)
            {
                var points = (series as ScatterSeries).Points;
                points.Add(new ScatterPoint(pX, pY) { Value = pY });
                if (points.Count > maxSize)
                    points.RemoveAt(0);
            }

            if (series is LineSeries)
            {
                var points = (series as LineSeries).Points;
                points.Add(new OxyPlot.DataPoint(pX, pY));
                if (points.Count > maxSize)
                    points.RemoveAt(0);
            }

            return true;
        }

        public XYAxisSeries getSeries(string pID)
        {
            XYAxisSeries series = null;
            foreach (var item in model.Series)
                if (item.Tag != null && (item.Tag as string) == pID)
                    series = item as XYAxisSeries;

            if (series == null)
                series = this.generateSeries(pID);

            var axis = this.getAxis(series.YAxisKey);
            if (axis == null)
                return null;

            return series;
        }
        public bool setTextAnnotation(string pXAxis, string pYAxis, long pX, double pY, string pText)
        {

            var annotation = new TextAnnotation()
            {
                YAxisKey = pYAxis,
                XAxisKey = pXAxis,
                TextPosition = new OxyPlot.DataPoint(pX, pY),
                Text = pText,
                TextColor = OxyColor.Parse("#F8FAFC"),
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Background = OxyColor.FromArgb(230, 30, 41, 59),
                Stroke = OxyColor.Parse("#38BDF8"),
                StrokeThickness = 1,
                Padding = new OxyThickness(5, 2, 5, 2),
                Layer = AnnotationLayer.AboveSeries,
                Tag = pX.ToString()

            };

            foreach (var a in model.Annotations)
            {
                if (a is TextAnnotation existing && existing.TextPosition.X == pX)
                {
                    existing.Text = pText;
                    existing.TextPosition = new OxyPlot.DataPoint(pX, pY);
                    return true;
                }
            }

            model.Annotations.Add(annotation);

            /*
            foreach (var item in killList)
                model.Annotations.Remove(item);
            */

            return true;
        }
        /*
        private double findYPointForAxis(string pID)
        {
            var series = this.getSeries(pID);
            if (series == null)
                return 0;


        }*/

        public VizSettings getYAxisSettingsFor(string pID)
        {
            var settings = getSettings(pID);

            return settings != null ? getSettings(settings.yAxis) : null;
        }

        public VizSettings getSettings(string pID)
        {
            if (this.settings.ContainsKey(pID))
                return settings[pID];

            return new VizSettings(pID, new ScatterSeries()) { color = OxyColor.Parse("#AABBDD"), markerType = MarkerType.Cross };
        }
        public List<VizSettings> getSettings()
        {
            return this.settings.Values.ToList();
        }


        /*       
          */
        public XYAxisSeries generateSeries(string pID)
        {
            var setting = getSettings(pID);
            var xySeries = setting.Object;
            xySeries.Tag = pID;
            xySeries.YAxisKey = setting.yAxis;
            xySeries.XAxisKey = setting.xAxis;
            xySeries.IsVisible = setting.isVisible;

            if (xySeries is LineSeries lineSeries)
            {
                lineSeries.Color = setting.color;
                lineSeries.StrokeThickness = setting.strokeThickness;
                lineSeries.LineJoin = setting.lineJoin;
                lineSeries.MarkerType = setting.markerType;
                lineSeries.MarkerFill = setting.markerFill.IsVisible() ? setting.markerFill : setting.color;
                lineSeries.MarkerStroke = setting.markerStroke;
                lineSeries.MarkerStrokeThickness = setting.markerStrokeThickness;
                lineSeries.MarkerSize = setting.size;
                lineSeries.LineStyle = setting.lineStyle;
                lineSeries.Title = setting.title;
            }

            if (xySeries is ScatterSeries scatterSeries)
            {
                scatterSeries.MarkerFill = setting.color;
                scatterSeries.MarkerStroke = setting.markerStroke;
                scatterSeries.MarkerStrokeThickness = setting.markerStrokeThickness;
                scatterSeries.MarkerType = setting.markerType;
                scatterSeries.MarkerSize = setting.size;
                scatterSeries.Title = setting.title;
            }

            if (xySeries is StairStepSeries stairSeries)
            {
                stairSeries.Color = setting.color;
                stairSeries.StrokeThickness = setting.strokeThickness;
                stairSeries.LineJoin = setting.lineJoin;
                stairSeries.LineStyle = setting.lineStyle;
                stairSeries.MarkerType = setting.markerType;
                stairSeries.MarkerFill = setting.color;
                stairSeries.MarkerSize = setting.size;
                stairSeries.Title = setting.title;
            }


            this.model.Series.Add(xySeries);

            return xySeries;
        }
        public int getMaxSize()
        {
            return this.maxSize;
        }

        public PlotModel getModel()
        {
            return this.model;
        }

        public List<XYAxisSeries> getSeriesUsingAxis(string pAxisID)
        {
            var result = new List<XYAxisSeries>();

            foreach (var item in model.Series)
                if (item != null && item is XYAxisSeries && (item as XYAxisSeries).YAxisKey == pAxisID)
                    result.Add(item as XYAxisSeries);

            return result;
        }

        public LinearAxis getAxis(string pTag)
        {
            foreach (var item in model.Axes)
                if (item.Tag != null && (item.Tag as string) == pTag)
                    return item as LinearAxis;

            return this.generateAxis(pTag) as LinearAxis;
        }

        public void addHorizontal(string pID, double pY, OxyColor pColor, string pYAxis, string pLabel="", bool pVisible=true)
        {

            Annotation annotation = null;

            foreach (var item in model.Annotations)
                if (item.Tag != null && item.Tag is string && item.Tag.ToString() == pID)
                {
                    annotation = item;
                    break;
                }

            if (annotation != null)
            {
                if (pVisible == false)
                {
                    model.Annotations.Remove(annotation);
                    return;
                }

                if (annotation is LineAnnotation existingLine)
                {
                    existingLine.Y = pY;
                    existingLine.Color = pColor;
                    existingLine.Text = pLabel;
                    existingLine.TextColor = pColor;
                }
                return;
            }

            if (pVisible == false)
                return;

            var Line = new LineAnnotation()
            {
                StrokeThickness = 1,
                LineStyle = LineStyle.Dash,
                Color = pColor,
                Type = LineAnnotationType.Horizontal,
                Text = pLabel,
                TextColor = pColor,
                FontSize = 10,
                TextLinePosition = 0.99,
                TextHorizontalAlignment = HorizontalAlignment.Right,
                TextVerticalAlignment = VerticalAlignment.Bottom,
                TextMargin = 6,
                X = 0,
                Y = pY,
                Layer = AnnotationLayer.BelowSeries,
                YAxisKey = pYAxis,
                Tag = pID
            };

            model.Annotations.Add(Line);
        }

        public void setHorizontalBand(string pID, double pMinY, double pMaxY, OxyColor pFill, string pYAxis, bool pVisible = true)
        {
            Annotation annotation = null;

            foreach (var item in model.Annotations)
            {
                if (item.Tag != null && item.Tag is string && item.Tag.ToString() == pID)
                {
                    annotation = item;
                    break;
                }
            }

            if (annotation != null)
            {
                if (pVisible == false)
                {
                    model.Annotations.Remove(annotation);
                    return;
                }

                if (annotation is RectangleAnnotation existingRect)
                {
                    existingRect.MinimumY = pMinY;
                    existingRect.MaximumY = pMaxY;
                    existingRect.Fill = pFill;
                }
                return;
            }

            if (pVisible == false)
                return;

            var band = new RectangleAnnotation()
            {
                MinimumY = pMinY,
                MaximumY = pMaxY,
                Fill = pFill,
                Stroke = OxyColors.Transparent,
                StrokeThickness = 0,
                Layer = AnnotationLayer.BelowSeries,
                YAxisKey = pYAxis,
                Tag = pID
            };

            model.Annotations.Add(band);
        }


        public bool addVertical(long pIndex, string pLabel, OxyColor pColor, string pXAxis, LineStyle pLineStyle = LineStyle.Dash, double pStrokeThickness = 1, bool pBoldLabel = false, OxyColor? pTextColor = null)
        {
            if (this.getAxis(pXAxis) == null)
                return false;

            var Line = new LineAnnotation()
            {
                StrokeThickness = pStrokeThickness,
                LineStyle = pLineStyle,
                Color = pColor,
                Type = LineAnnotationType.Vertical,
                Text = pLabel,
                TextColor = pTextColor ?? pColor,
                TextOrientation = AnnotationTextOrientation.Horizontal,
                TextLinePosition = 0.97,
                TextHorizontalAlignment = HorizontalAlignment.Right,
                TextVerticalAlignment = VerticalAlignment.Bottom,
                TextMargin = 4,
                FontSize = 10,
                FontWeight = pBoldLabel ? FontWeights.Bold : FontWeights.Normal,
                X = pIndex,
                Y = 0,
                Layer = AnnotationLayer.BelowSeries,
                XAxisKey = pXAxis,

            };

            model.Annotations.Add(Line);

            return true;
        }
    }
}
