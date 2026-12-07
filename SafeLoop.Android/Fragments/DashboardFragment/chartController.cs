using Android.Widget;
using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.Xamarin.Android;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
 
using SafeLoop.Droid.Messages;
using Newtonsoft.Json;
using SafeLoop.Droid.Dialogs;
using SafeLoop.Loop;
using Android.Views;
using Series = SafeLoop.Loop.Series;

namespace SafeLoop.Droid
{
    public class chartController : viewController
    {


        public const string TAG = "chartController";

        private PlotView plotView;
        private TextView chartModeChip;
        private VizMainPlot main;
        private VizMainPlot.MODE mode;

        private Dictionary<string, CompactDataPoints> data;

        private long latestSGVID;
        public chartController() : base()
        {
            mode = VizMainPlot.MODE.NORMAL;
        }

        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);

            try
            {
                if (pUpdate is CloudSettingsUpdate && this.main != null)
                    renderAlerts((pUpdate as CloudSettingsUpdate).get());

                if (pUpdate is StatusUpdate)
                    _ = renderChart((pUpdate as StatusUpdate).get());

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during chart update (" + e.Message + ")", e);
            }
        }

        private void renderAlerts(CloudSettings pSettings, bool pForceHide=false)
        {
            if (this.main == null || pSettings==null)
                return;

            var show = pForceHide == false;
            this.main.setTargetBand(pSettings.bgLowWarning, pSettings.bgHighWarning, show);
            this.main.setAlarmAlert("lowAlert", pSettings.bgLowAlert, Alerts.isAlarmTypeAllowed(Alerts.LEVEL.LOW_ALERT) && show);
            this.main.setAlarmWarning("lowWarn", pSettings.bgLowWarning, Alerts.isAlarmTypeAllowed(Alerts.LEVEL.LOW_WARNING) && show);
            this.main.setAlarmWarning("highWarn", pSettings.bgHighWarning, Alerts.isAlarmTypeAllowed(Alerts.LEVEL.HIGH_WARNING) && show);
            this.main.setAlarmAlert("highAlert", pSettings.bgHighAlert, Alerts.isAlarmTypeAllowed(Alerts.LEVEL.HIGH_ALERT) && show);
        }

        public override void OnResume()
        {
            base.OnResume();

            _ = renderChart();
        }

        public override void timerUpdate()
        {

            if (this.getStatus() != null)
            {                
                if (latestSGVID != getStatus().index + (long)Math.Round((DateTimeOffset.UtcNow - getStatus().datetime).TotalMinutes / 5d))
                    _ = renderChart();

            }
        }

        private async Task renderChart(Status pStatus=null)
        {
            try
            {
                mode = VizMainPlot.MODE.NORMAL;

                var allowedSeries = new List<string>()
                {
                    Series.SYNTHETIC_BG_PREDICTION,
                    Series.INSULIN_BG_PREDICTION,
                    Series.CARB_BG_PREDICTION,
                    Series.BG,
                    Series.BASAL,
                    Series.EBOLUS,
                    Series.DRIFT,
                    Series.CARB_DRIFT,
                    Series.GLYCOGEN,
                    Series.BASAL_BG_PREDICTION,
                    Series.TREND_BG_PREDICTION,
                    Series.ACTIVITY
                };

                var status = pStatus ?? this.getStatus();

                if (status != null)
                    data = status.series;

                if (data==null ||data.Count() == 0)
                    return;

                var gap = (DateTimeOffset.UtcNow - status.datetime).TotalMinutes;

                latestSGVID =  status.index + (long)Math.Round(gap/5d);

                if (this.main != null)
                {
                    foreach (var item in data)
                    {
                        if (allowedSeries.Contains(item.Key) == false)
                            continue;

                        var datapoints = this.data[item.Key].getAsDataPoints();

                        if (item.Key.Equals(Series.EBOLUS) && datapoints.isStable())
                            datapoints = datapoints.replaceValue(0, null);

                        if (item.Key.Equals(Series.DRIFT) || item.Key.Equals(Series.CARB_DRIFT))
                            datapoints.replaceValue(x=>x.y.HasValue ? x.y-1d : null);

                        var visible = item.Key.Equals(Series.SYNTHETIC_BG_PREDICTION) || item.Key.Equals(Series.BG) || item.Key.Equals(Series.EBOLUS) || item.Key.Equals(Series.BASAL);
                        visible = visible || (datapoints.isStable() == false && (item.Key.Equals(Series.CARB_BG_PREDICTION) || (item.Key.Equals(Series.INSULIN_BG_PREDICTION))));

                        this.main.updateTimeseries<ScatterSeries>(item.Key, latestSGVID, datapoints, visible);
                    }

                    this.main.setCursor(latestSGVID);
                    this.main.syncAnnotations(Series.BG, data.ToDictionary(x=>x.Key, x=>x.Value.getAsDataPoints()));
                    this.main.setTarget(status.target != null ? (status.target.high + status.target.low) / 2d : (double?)null);

                    renderAlerts(this.getCloudSettings());
                }
                this.main.switchMode(mode);
                updateModeChip();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during chart drawing (" + e.Message + ")", e);
            }

        }


        public override void OnCreate()
        {
            base.OnCreate();

            if (SL.session.haveSession() == false)
                return;

            try
            {

                plotView = view.FindViewById<PlotView>(Resource.Id.oxyplot);
                chartModeChip = view.FindViewById<TextView>(Resource.Id.chartModeChip);

                _ = createChart();

                //    addClickHandler(plotView.Id, () => { showChartData(); });*/

                if (this.getStatus() != null)
                    this.data = this.getStatus().series; 

            } catch (Exception e)
            {
                Log.e(TAG, "Had error during chartController (" + e.Message + ")", e);
            }
        }

        private async Task createChart()
        {
            try
            {            
                this.Activity.RunOnUiThread(() =>
                {
                    this.main = new VizMainPlot(1);
                    this.main.init(null);
                    this.main.setVisible(VizView.TIME_AXIS, false);


                    plotView.Controller = new PlotController();
                    
                    plotView.Model = this.main!=null ? this.main.getModel() : null;
                    updateModeChip();
                /*      var customController = new PlotController();
                    //    customController.UnbindMouseDown(OxyMouseButton.Left);
    //customController.BindMouseEnter(PlotCommands.HoverSnapTrack);
                    plotView.Controller = customController;*/
              /*      var t = plotView.IsInTouchMode;
                    plotView.Model.TouchStarted += (sender, e) =>
                    {
                        IViewParent start = plotView.Parent;
                        while (start != null)
                        {
                            start.RequestDisallowInterceptTouchEvent(true);
                            start = start.Parent;
                        }
                    };

                    plotView.Model.TouchCompleted += (sender, e) =>
                    {
                        IViewParent start = plotView.Parent;
                        while (start != null)
                        {
                            start.RequestDisallowInterceptTouchEvent(false);
                            start = start.Parent;
                        }
                    };*/
                    plotView.Click += plotViewClick;
                });
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error (" + e.Message + ") during renderChart", e);
            }
        }

        private void plotViewClick(object sender, EventArgs e)
        {
            Log.d(TAG, "Switch graph mode");

            if (mode.Equals(VizMainPlot.MODE.DRIFT))
                mode = VizMainPlot.MODE.NORMAL;
            else
            if (mode.Equals(VizMainPlot.MODE.DETAILS))
                mode = VizMainPlot.MODE.DRIFT;
            else
            if (mode.Equals(VizMainPlot.MODE.NORMAL))
                mode = VizMainPlot.MODE.DETAILS;

            var status = this.getStatus();
            if (mode.Equals(VizMainPlot.MODE.NORMAL) && status?.target != null)
                this.main?.setTarget((status.target.high + status.target.low) / 2d);

            renderAlerts(this.getCloudSettings(), mode.Equals(VizMainPlot.MODE.NORMAL) == false);
            this.main?.switchMode(mode);
            updateModeChip();
        }

        private void updateModeChip()
        {
            if (chartModeChip == null || this.Activity == null)
                return;

            var label = mode switch
            {
                VizMainPlot.MODE.DETAILS => "Details",
                VizMainPlot.MODE.DRIFT => "Drift",
                _ => "Overview"
            };

            this.Activity.RunOnUiThread(() =>
            {
                if (chartModeChip != null)
                    chartModeChip.Text = label;
            });
        }
    }
}