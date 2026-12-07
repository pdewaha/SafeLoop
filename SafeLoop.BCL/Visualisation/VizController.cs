using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Series = SafeLoop.Loop.Series;

namespace SafeLoop.BCL
{
    public class VizController
    {



        public const string BG_SERIES = Series.BG;
        public const string EBOLUS_SERIES = Series.EBOLUS;
        public const string BASAL_SERIES = Series.BASAL;

        public const string CARB_PREDICTION = Series.CARB_BG_PREDICTION;
        public const string INSULIN_PREDICTION = Series.INSULIN_BG_PREDICTION;
        public const string SYNTH_PREDICTION = Series.SYNTHETIC_BG_PREDICTION;

        protected VizView view;
        private int backSize;
        private int forwardSize;
        private Dictionary<string, string> annotationListeners;


        public VizController()
        {
            view = new VizView(this);
            annotationListeners = new Dictionary<string, string>();
        }

        protected virtual bool init(int pBackSize, int pForwardSize, string pMainSeriesReference, Action<long> pClickAction)
        {
            backSize = Math.Abs(pBackSize);
            forwardSize = Math.Abs(pForwardSize);

            view.init(this.backSize + this.forwardSize + 1);           
  
            var main = this.view.getSeries(pMainSeriesReference);

            if (pClickAction != null && main!=null)
            {
                main.MouseDown += (s, e) =>
                {
                    if (pClickAction != null)
                        pClickAction((long)Math.Round((s as XYAxisSeries).InverseTransform(e.Position).X));
                };
            }

            //setAxisMargins(VizView.STATIC_AXIS, this.forwardSize, -this.backSize);            setAxisMargins(VizView.STATIC_AXIS, this.forwardSize, -this.backSize);

            return true;
        }


        public bool addAnnotationListener(string pID, string pUnit)
        {
            this.annotationListeners[pID] = pUnit;

            return true;
        }

        public bool syncAnnotations(string pReferenceSeries, Dictionary<string, DataPoints> pSeries)
        {

            var elements = new List<double>();

            foreach (var item in pSeries.Where(x => this.annotationListeners.Keys.Contains(x.Key)))
                foreach (var point in item.Value)
                    if (point.Value.y.HasValue && point.Value.y.Value>0)
                        elements.Add(point.Value.x);


            foreach (var item in elements.Distinct().ToArray())
                syncAnnotation(pReferenceSeries, pSeries, (long) item);

            return true;
        }

        public void setTarget(double? pY)
        {
            this.view.addHorizontal("TARGET", pY ?? 0d, OxyColor.FromArgb(120, 148, 163, 184), VizView.VALUE_AXIS, "target", pY.HasValue);
        }
        public void setHorizontal(string pID, double pY, string pYAxis, bool pVisible)
        {
            this.view.addHorizontal(pID, pY, OxyColor.FromArgb(120, 148, 163, 184), pYAxis, "", pVisible);
        }

        public void setAlarmAlert(string pID, double pY, bool pVisible)
        {
            this.view.addHorizontal(pID, pY, OxyColor.FromArgb(165, 248, 113, 113), VizView.VALUE_AXIS, pY.Text(), pVisible);
        }

        public void setAlarmWarning(string pID, double pY, bool pVisible)
        {
            this.view.addHorizontal(pID, pY, OxyColor.FromArgb(150, 251, 191, 36), VizView.VALUE_AXIS, pY.Text(), pVisible);
        }

        public void setTargetBand(double pLow, double pHigh, bool pVisible)
        {
            this.view.setHorizontalBand("targetBand", pLow, pHigh, OxyColor.FromArgb(20, 34, 197, 94), VizView.VALUE_AXIS, pVisible && pHigh > pLow);
        }

        private bool syncAnnotation(string pReferenceSeries, Dictionary<string, DataPoints> pSeries, long pX)
        {

            var workset = new List<string>();

            foreach (var item in this.annotationListeners) {

                if (pSeries.ContainsKey(item.Key) == false || pSeries[item.Key].ContainsKey(pX)==false || pSeries[item.Key][pX].y.HasValue==false || pSeries[item.Key][pX].y==0)
                    continue;

                workset.Add(pSeries[item.Key][pX].y.Value.Text() + item.Value);
                
            }

            var series = pSeries.Where(x => x.Key.Equals(pReferenceSeries)).Select(x=>x.Value).FirstOrDefault();
            if (series == null)
                return false;

            var viewSeries = this.view.getSeries(pReferenceSeries);
            if (viewSeries == null)
                return false;


            if (workset.Count() > 0)
                return this.view.setTextAnnotation(viewSeries.XAxisKey, viewSeries.YAxisKey, pX, (series[pX].y??0d)+15, String.Join(", ", workset));

            return true;
        }

        

        public void setAxisSetting(VizSettings pSettings)
        {
            this.view.setSetting(pSettings.id, pSettings);
            this.view.getAxis(pSettings.id);
        }

        public void setSetting(VizSettings pSettings)
        {
            this.view.setSetting(pSettings.id, pSettings);
        }


        public PlotModel getModel()
        {
            return this.view.getModel();
        }

        public virtual bool setCursor(long pIndex)
        {
            setAxisMargins(VizView.TIME_AXIS, pIndex + this.forwardSize, pIndex - this.backSize);
            //setAxisMargins(VizView.STATIC_AXIS, pIndex + this.forwardSize, pIndex - this.backSize);

            return true;
        }

        protected bool setAxisMargins(string pID, double pMaximum, double pMinimum)
        {
            var series = this.view.getAxis(pID);
            if (series == null)
                return false;

            if (pID.Equals(VizView.TIME_AXIS) || pID.Equals(VizView.STATIC_AXIS))
            {
                series.Maximum = pMaximum;
                series.Minimum = pMinimum;
            }
            else
            {
                series.Maximum = pMaximum;
                series.Minimum = pMinimum;
            }
            /*
            series.AbsoluteMinimum = pMinimum;
            series.AbsoluteMaximum = pMaximum;
            */
            return true;            
        }

        public bool setVisible(string pID, bool pVisible)
        {
            this.view.setVisible(pID, pVisible);

            return true;
        }


        public virtual bool updateTimeseries<T>(string pID, long pPivotIndex, DataPoints pData, bool? pVisible=null) where T: XYAxisSeries, new()
        {

            if (pData == null)
                return false;

            double max = 0, min = 9999999;

            XYAxisSeries series = this.view.getSeries(pID);

            if (pVisible.HasValue)
                series.IsVisible = pVisible.Value;

            this.view.clear(pID);

            foreach (var item in pData)
                if (item.Value.y.HasValue)
                    this.view.addPoint(pID, (int)item.Value.x, item.Value.y.Value);

            if (pData.Where(x=>x.Value.y.HasValue).Count()>0 && this.view.getSettings(pID).maxScaleAmplifier.HasValue && this.view.getSettings(pID).minScaleAmplifier.HasValue)
                setAxisMargins(series.YAxisKey, this.view.getSettings(pID).maxScaleAmplifier.Value * pData.Where(x=>x.Value.y.HasValue).Max(x => x.Value.y ?? 0d), this.view.getSettings(pID).minScaleAmplifier.Value * pData.Where(x => x.Value.y.HasValue).Min(x => x.Value.y ?? 0d));
           
            return true;
        }

        public bool addTimeGrid()
        {
            var gridColor = OxyColor.FromArgb(44, 148, 163, 184);
            var gridLabelColor = OxyColor.FromArgb(145, 148, 163, 184);
            var nowColor = OxyColor.FromArgb(145, 56, 189, 248);
            var nowLabelColor = OxyColor.FromArgb(220, 56, 189, 248);

            view.addVertical(-24, "-2h", gridColor, VizView.STATIC_AXIS, LineStyle.Dash, 1, false, gridLabelColor);
            view.addVertical(-12, "-1h", gridColor, VizView.STATIC_AXIS, LineStyle.Dash, 1, false, gridLabelColor);
            view.addVertical(0, "now", nowColor, VizView.STATIC_AXIS, LineStyle.Solid, 1.25, true, nowLabelColor);
            view.addVertical(12, "+1h", gridColor, VizView.STATIC_AXIS, LineStyle.Dash, 1, false, gridLabelColor);
            view.addVertical(24, "+2h", gridColor, VizView.STATIC_AXIS, LineStyle.Dash, 1, false, gridLabelColor);

            return true;
        }
    }
}
