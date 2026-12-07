using Newtonsoft.Json;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SafeLoop.Loop.ProfileConfiguration;
using Series = SafeLoop.Loop.Series;

namespace SafeLoop.Studio
{
    public partial class Main : Form
    {

        Log log;
        private LoopStatus.STATUS activeStatus;
        Metrics current;
        Metrics selectedMetric;
        System.Windows.Forms.Timer timer;
        bool simulationAllowed;
        int indicatorCounter;
        int exceptions;
        int calculations;
        private List<string> logQueue;
        private VizMainPlot controller;
        public Dictionary<long, long> logBoxIndex;
        private VizMainPlot.MODE mode;
        private bool fastIterationMode;
        private InteractiveScenario scenario;
        DateTimeOffset iterationTime;

        public Main()
        {
            InitializeComponent();
            Application.EnableVisualStyles();
            logBoxIndex = new Dictionary<long, long>();
            exceptions = 0;
            simulationAllowed = false;
            log = new Log(this);
            current = null;
            timer = new System.Windows.Forms.Timer()
            {
                Enabled = simulationAllowed,
            };
            logQueue = new List<string>();
            activeStatus = LoopStatus.STATUS.AGGRESSIVE;
            calculations = 0;
            scenario = new InteractiveScenario(this.log);
            setInterval();

            LogBox.TextChanged += logBoxChanged;
            decisionsBox.MouseClick += decisionBoxClick;

            PeakTime.KeyUp += EffectInput;
            Halflife.KeyUp += EffectInput;
            BolusText.KeyUp += BolusInput;
            CarbsText.KeyUp += CarbsInput;
            modulationText.KeyUp += ModulationChange;
            P_TARGET.KeyUp += EffectInput;
            L_CIF.KeyUp += EffectInput;
            L_ISF.KeyUp += EffectInput;

            CarbsAbsorptionPerHourInput.KeyUp += EffectInput;
            CarbsAbsorptionHalftimeInput.KeyUp += EffectInput;
            CarbsAbsorptionPeakInput.KeyUp += EffectInput;

            IP_Peak.KeyUp += ReSyncVirtualPerson;
            IP_Halftime.KeyUp += ReSyncVirtualPerson;
            IP_ISF.KeyUp += ReSyncVirtualPerson;
            C_CIF.KeyUp += ReSyncVirtualPerson;
            C_Halftime.KeyUp += ReSyncVirtualPerson;
            C_Peak.KeyUp += ReSyncVirtualPerson;

            I_BasalNeed.KeyDown += ReSyncVirtualPerson;
            I_PumpBasal.KeyDown += ReSyncVirtualPerson;
            I_PumpEbolus.KeyDown += (x, y) =>
            {
                double pumpEbolus = CommonUtils.parseIUString(I_PumpEbolus.Text);
                StretchedDose ebolus = null;

                if (pumpEbolus > 0)
                {
                    ebolus = new StretchedDose() { duration = 60, type = StretchedDose.TYPE.EBOLUS, datetime = Loop.Loop.getTime() };
                    ebolus.setAbsolute(pumpEbolus);
                }

                this.scenario.executeEBolus(ebolus);

            };

            setupEffectsChart();
            setupCharts();
            resetSimulation();


            timer.Tick += async (a, b) => { await iterationTick(null, null); };
        }

        private void ModulationChange(object sender, KeyEventArgs e)
        {        
            this.scenario.setModulation(parseModulation(modulationText.Text));
        }

        private double parseModulation(string pText)
        {
            double modulation = 1d;
            try
            {
                modulation = Convert.ToDouble(pText.Trim('%')) / 100d;
            }
            catch (Exception E)
            {
                this.log.error(TAG, "Couldn't parse modulation");
            }

            return modulation;
        }

        private void setupCharts()
        {

            controller = new VizMainPlot(3);
            controller.init(pointClick);

            plotView.Model = controller.getModel();
        /*    var customController = new PlotController();
            customController.UnbindMouseDown(OxyMouseButton.Left);
            customController.BindMouseEnter(PlotCommands.HoverSnapTrack);
            plotView.Controller = customController;*/
            plotView.Click += plotClick;

        }

        private void plotClick(object sender, EventArgs e)
        {
            if (mode.Equals(VizMainPlot.MODE.DRIFT))
                mode = VizMainPlot.MODE.NORMAL;
            else
             if (mode.Equals(VizMainPlot.MODE.DETAILS))
                mode = VizMainPlot.MODE.DRIFT;
            else
              if (mode.Equals(VizMainPlot.MODE.NORMAL))
                mode = VizMainPlot.MODE.DETAILS;

            this.controller.switchMode(mode);
        }

        private void pointClick(long pIndex)
        {

            if (this.simulationAllowed)
                toggleSimulation();

            log.debug("Application", "[EVENT] You clicked (" + pIndex + ")");

            selectedMetric = this.scenario.getMetricsByID(pIndex);

            if (selectedMetric != null)
                populateIndictators(selectedMetric);
        }

        private void resetSimulation()
        {
            this.scenario = new InteractiveScenario(this.log);
            this.scenario.init();


            this.resyncParameter();

            setupCharts();
            
            //updateEffectChart();

            LogBox.Text = "";
        }

        private void executeOnMain(Action pCommand)
        {
            this.BeginInvoke(new MethodInvoker(delegate
            {
                pCommand();
            }));
        }

        private async Task iterationTick(object sender, EventArgs e)
        {

            if (scenario==null)
                return;

            int iteration = 0;
            do
            {
                if (iteration++ % 5 == 0)
                    Thread.Sleep(100);

                try
                {
                    timer.Stop();

                    iterationTime = DateTimeOffset.UtcNow;

                    //   this.simulator.iterate();
                    calculations++;

                    this.scenario.iterate();


                    //await Task.Run(()=>t.Join());
                    //   t.Join();

                    //  this.simulator.iterate();

                    //await Task.Run(()=>this.simulator.iterate());


                }
                catch (Exception ex)
                {
                    this.log.error("Application", "Error during iterationTick (" + ex.Message + ")\n" + ex.StackTrace, ex);
                    stopSimulation();
                    this.log.error("Application", "Halted simulation");

                }
                finally
                {
                    timer.Enabled = simulationAllowed && fastIterationMode == false;
                }
                try
                {

                    visualiseIteration();
                    this.commitLog();
                    Process currentProcess = Process.GetCurrentProcess();

                    long usedMemory = (long)Math.Round(currentProcess.PrivateMemorySize64 / (1024d * 1024d));

                    var span = DateTimeOffset.UtcNow - iterationTime;

                    var itemsCount = this.scenario.getHistorySize();
                    toolStripStatusLabel1.Text = "Calculation ("+calculations+"), newest index (" + (this.current != null ? this.current.index.ToString() : "N/A") + ") treated in (" + span.Milliseconds + "ms), total of (" + itemsCount + ") datapoints, using (" + usedMemory + "MB), with (" + exceptions.ToString() + ") exceptions";

                    Status.Refresh();

                }
                catch (Exception ex)
                {
                    var halt = true;
                }
            } while (fastIterationMode && simulationAllowed);


        }

        private void visualiseIteration()
        {
            this.current = this.scenario.getCurrent();

            try {

                if (current != null)
                {

                    var series = this.scenario.getSeries();

                    foreach (var item in series)
                        controller.updateTimeseries<OxyPlot.Series.ScatterSeries>(item.Key, this.current.index, item.Value, isSeriesVisible(item.Key));
                    
                    controller.setCursor(this.current.index);
                    controller.syncAnnotations(Series.BG, series);
                    plotView.InvalidatePlot(true);

                    updateCurrent(this.current);

                    trimMemory();


                //Plot.Update(true, true);
            }


            } catch (Exception e) {
                var halt = true;
            }
        }

        private bool isSeriesVisible(string pID) {

            switch (pID)
            {
                case Series.GLYCO_BG_PREDICTION:
                    return glycoPredictionCB.Checked;

                case Series.INSULIN_BG_PREDICTION:
                    return insulinPredictionCB.Checked;

                case Series.CARB_BG_PREDICTION:
                    return carbPredictionCB.Checked;

                case Series.SYNTHETIC_BG_PREDICTION:
                    return SynthPredictionCB.Checked;

                case Series.SYNTHETIC_ZERO_BASAL_BG_PREDICTION:
                    return SynthZeroPredictionCB.Checked;

                case Series.TREND_BG_PREDICTION:
                    return TrendPredictionCB.Checked;

                case Series.BASAL_BG_PREDICTION:
                    return basalPredictionCB.Checked;

                case Series.BASAL_ZERO_BG_PREDICTION:
                    return zeroBasalPredictionCB.Checked;

                case Series.CARB_DRIFT:
                case Series.DRIFT:
                case Series.ACTIVITY:    
                    return driftCheckbox.Checked;
                    
            }

            return true;
        }



        private void stopSimulation()
        {
            if (simulationAllowed)
                toggleSimulation();
        }

        private void trimMemory()
        {
                   
            if (this.logBoxIndex.Count() < 6 * 12)
                return;
            
            if (this.scenario.getCurrent() != null)
            {
                var minIndex = this.scenario.getSimulator().getHistory().getMetrics().Select(x => x.index).Min();

                long cleanIndex = -1;
                var keys = this.logBoxIndex.Keys.ToArray();
                foreach (var k in keys)
                    if (k < minIndex)
                    {
                        cleanIndex = Math.Max(cleanIndex, this.logBoxIndex[(long)k]);
                        this.logBoxIndex.Remove(k);
                    }

                if (cleanIndex != -1)
                {
                    LogBox.Text = LogBox.Text.Substring((int)cleanIndex);

                    foreach (var item in this.logBoxIndex.Keys.ToArray())
                        this.logBoxIndex[item] -= cleanIndex;
                }

            }
        }

        private void updateCurrent(Metrics pMetrics)
        {
            if (current == null)
                return;

             populateIndictators(pMetrics);

        }

        private void populateIndictators(Metrics pM)
        {

       
            if (this.logBoxIndex.ContainsKey(pM.index))
            {
                this.LogBox.SelectionStart = (int)this.logBoxIndex[pM.index];
                this.LogBox.ScrollToCaret();
            }

            Indicators.FullRowSelect = true;

            //Indicators.Items.Clear();

            indicatorCounter = 0;

            addIndicator("Bloodglucose", pM.BG, 0);
            addIndicator("Delta", pM.delta, 0);            
            addIndicator("IRQ", pM.analysis.insulinRequirement, 0, "iu");
            addIndicator("Final BG", pM.analysis.probableBG, 0, "iu");
            addIndicator("Activity", pM.activity.current, 0, "");
            addIndicator("Activity Score", pM.activity.score, 0, "");

            addIndicator("ID", pM.index, 0);
            addIndicator("Timestamp", pM.datetime.ToString(), 0);
            addIndicator("Target High", pM.features.highTarget, 0);
            addIndicator("Target Low", pM.features.lowTarget, 0);


            addIndicator("Total Bolus", pM.getBolus(), 2, "iu");
            addIndicator("UserBolus", pM.insulin.user.dose, 2, "iu");
            addIndicator("Correction Bolus", pM.insulin.correction.dose, 2, "iu");
            addIndicator("Bolus Drift", pM.insulin.bolus.drift, 2, "iu");
            addIndicator("ISF", pM.features.isf, 2, "");
            addIndicator("Insulin on board", pM.getInsulinOnBoard(false), 2, "iu");
            addIndicator("Correction on board", pM.insulin.correction.onboard, 2, "iu");
            addIndicator("Insulin Impact", pM.insulin.bolus.impact, 2, "mg/dl");
            addIndicator("Total Insulin Impact", pM.insulin.bolus.totalImpact, 2, "mg/dl");


            addIndicator("Carbs", pM.carb.dose, 3, "g");
            addIndicator("Carbs drift", pM.carb.drift, 3, "iu");
            addIndicator("CarbBolus", pM.insulin.carbs.dose, 2, "iu");
            addIndicator("Carb factor", pM.features.cif, 3, "");
            addIndicator("GlyxIndex", pM.carb.glyIndex, 3, "");
            addIndicator("Slot observed", pM.carb.observed / pM.features.cif, 3, "g");
            addIndicator("Observed", pM.carb.totalObserved / pM.features.cif, 3, "g");
            addIndicator("Awaited", pM.carb.totalAwaited / pM.features.cif, 3, "g");


            addIndicator("Latest observed", pM.analysis.latestCarbsObserved, 3, "g");
            addIndicator("Latest expected", pM.analysis.latestCarbsAwaited, 3, "g");
            addIndicator("On board", pM.carb.onboard, 3, "g");
            addIndicator("Impact", pM.carb.impact, 3, "mg/dl");
            addIndicator("Total impact", pM.carb.totalImpact, 3, "mg/dl");
            

            addIndicator("Basal", pM.insulin.basal.dose, 4, "iu");
            addIndicator("Basal drift", pM.insulin.basal.drift, 4, "x");
            addIndicator("Basal on board", pM.insulin.basal.onboard, 4, "iu");
            addIndicator("Basal impact", pM.insulin.basal.impact, 4, "mg/dl");
            addIndicator("Total basal impact", pM.insulin.basal.totalImpact, 4, "mg/dl");
            addIndicator("BasalModulation", pM.analysis?.basalPlanModulation, 4, "");

            addIndicator("Planned", pM.insulin.basal.planned.dose, 4, "iu");
            addIndicator("Planned on board", pM.insulin.basal.planned.onboard, 4, "iu");
            addIndicator("Planned impact", pM.insulin.basal.planned.impact, 4, "mg/dl");
            addIndicator("Planned total impact", pM.insulin.basal.planned.totalImpact, 4, "mg/dl");



            addIndicator("Slot Influx", pM.glycogen.dose, 5, "mg/dl");
            addIndicator("Active drift", pM.glycogen.activeDrift, 5, "");
            addIndicator("Drift", pM.glycogen.measuredGlycogenDrift, 5, "");
            addIndicator("Fleeting drift", pM.glycogen.measuredFleetingGlycogenDrift, 5, "");
            addIndicator("Expected Slot Influx ", pM.glycogen.expected, 5, "mg/dl");
            addIndicator("Expected overall", pM.glycogen.expectedOverall, 5, "mg/dl");

            /*        addIndicator("Anticipated BG", pM.adaptation.anticipatedBG, 6, "mg/dl");
                    addIndicator("Deviation", pM.adaptation.anticipatedBGOffset, 6, "mg/dl");
                    addIndicator("Adaptation", pM.adaptation.adaptation, 6, "");
                    addIndicator("BasalDeviation", pM.analysis?.basalPlanDeviation, 6, "");
                    addIndicator("BG Deviation", pM.analysis?.bgDeviation, 6, "");*/

            

             var series = this.scenario.getSeries();

            if (series.ContainsKey(Series.SYNTHETIC_BG_PREDICTION)) {
                addIndicator("BG Variance", series[Series.SYNTHETIC_BG_PREDICTION]?.variance, 6);
                addIndicator("BG Deviation", series[Series.SYNTHETIC_BG_PREDICTION]?.deviation, 6);
                addIndicator("BG Kurtosis ", series[Series.SYNTHETIC_BG_PREDICTION]?.kurtosis, 6);
                addIndicator("BG Skewness", series[Series.SYNTHETIC_BG_PREDICTION]?.skewness, 6);
                addIndicator("BG Trendslop", series[Series.SYNTHETIC_BG_PREDICTION]?.trendSlope, 6);

                if (pM.BG.HasValue)
                {
                    addIndicator("Probable BG", (int?)series[Series.SYNTHETIC_BG_PREDICTION]?.final, 6, "mg/dl");
                    addIndicator("Proable LBG", (int?)series[Series.SYNTHETIC_BG_PREDICTION]?.lowest, 6, "mg/dl");
                    addIndicator("Probable HBG", (int?)series[Series.SYNTHETIC_BG_PREDICTION]?.highest, 6, "mg/dl");
                }
            }

            


            decisionsBox.Text = String.Join("\n", this.scenario.getSimulator().getDecisionsFor(pM.index));
            var executedDecision = this.scenario.getSimulator().getChosenDecisionFor(pM.index);
            if (executedDecision != null)
                lastDecisionBox.Text = executedDecision.ToString();// +(executedDecision.executionSuccess ? "SUCCESS: " : "FAILED: ")+executedDecision.executionResult;

            setVirtualPump(pM);
        }

        private void setVirtualPump(Metrics pMetrics)
        {

            if (pMetrics.insulin.basal.dose.HasValue && pMetrics.insulin.basal.dose == 0)
                setVPIndicator(basalIndicator, "Stopped", Color.Red);
            else if (pMetrics.insulin.basal.dose.HasValue)
                setVPIndicator(basalIndicator, pMetrics.insulin.basal.dose.Text(), pMetrics.insulin.basal.dose.Value != pMetrics.insulin.basal.planned.dose ? Color.Orange : Color.Green);
            else
                setVPIndicator(basalIndicator, "N/A", Color.Gray);


            if (pMetrics.insulin.correction.dose > 0)
                setVPIndicator(correctionBolusIndicator, pMetrics.insulin.correction.dose.Text(), Color.Orange);
            else
                setVPIndicator(correctionBolusIndicator, "0", Color.Gray);

            if (pMetrics.insulin.user.dose > 0)
                setVPIndicator(userBolusIndicator, pMetrics.insulin.user.dose.Text(), Color.Orange);
            else
                setVPIndicator(userBolusIndicator, "0", Color.Gray);


            if (pMetrics.insulin.carbs.dose > 0)
                setVPIndicator(carbBolusIndicator, pMetrics.insulin.carbs.dose.Text(), Color.Orange);
            else
                setVPIndicator(carbBolusIndicator, "0", Color.Gray);

        }

        private void setVPIndicator(Label pLabel, string pContent, Color pColor)
        {
            pLabel.Text = pContent;
            pLabel.BackColor = pColor;
        }




        private void updateEffectChart()
        {
            /*
            var leadTime = this.simulator.getLoop().getConfiguration().insulinLead;
            var peakTime = this.simulator.getLoop().getConfiguration().insulinEffectPeaktime;
            var halfTime = this.simulator.getLoop().getConfiguration().insulinEffectHalfLife;

            var iSeries = Distributions.generateInsulinEffect(leadTime, peakTime, halfTime).getEffectSeries();

            var labels = new List<string>();

            for (int i = 0; i < iSeries.Length; i++)
                labels.Add((i * 5).Text());


            CarbPlot.AxisX.Clear();
            CarbPlot.AxisX.Add(new Axis()
            {
                Title = "",
                Labels = labels
            });

            InsulinEffectPlot.AxisX.Clear();
            InsulinEffectPlot.AxisX.Add(new Axis()
            {
                Title = "",
                Labels = labels
            });

            insulinEffectSeries.Clear();
            for (var i = 0; i < iSeries.Length; i++)
                insulinEffectSeries.Add(new ObservablePoint(i, iSeries[i]));

            var cAbsPerHour = this.simulator.getLoop().getConfiguration().carbAbsorptionPerHour;
            var cPeakTime = this.simulator.getLoop().getConfiguration().carbAbsorptionPeaktime;
            var cHalfTime = this.simulator.getLoop().getConfiguration().carbAbsorptionHalftime;

            var cSeries = Distributions.generateCarbEffect(50, 80, cPeakTime, cHalfTime, cAbsPerHour).getEffectSeries();

            carbEffectSeriesHGHC.Clear();
            for (var i = 0; i < cSeries.Length; i++)
                carbEffectSeriesHGHC.Add(new ObservablePoint(i, cSeries[i]));

            log.info("Carbs", "Total carbs impact HGHC (" + cSeries.Sum() + ")");

            cSeries = cSeries = Distributions.generateCarbEffect(10, 80, cPeakTime, cHalfTime, cAbsPerHour).getEffectSeries();

            carbEffectSeriesHGLC.Clear();
            for (var i = 0; i < cSeries.Length; i++)
                carbEffectSeriesHGLC.Add(new ObservablePoint(i, cSeries[i]));

            log.info("Carbs", "Total carbs impact HGLC (" + cSeries.Sum() + ")");

            cSeries = Distributions.generateCarbEffect(10, 30, cPeakTime, cHalfTime, cAbsPerHour).getEffectSeries();


            carbEffectSeriesLGLC.Clear();
            for (var i = 0; i < cSeries.Length; i++)
                carbEffectSeriesLGLC.Add(new ObservablePoint(i, cSeries[i]));

            log.info("Carbs", "Total carbs impact LGLC (" + cSeries.Sum() + ")");

            cSeries = Distributions.generateCarbEffect(50, 30, cPeakTime, cHalfTime, cAbsPerHour).getEffectSeries();

            carbEffectSeriesLGHC.Clear();
            for (var i = 0; i < cSeries.Length; i++)
                carbEffectSeriesLGHC.Add(new ObservablePoint(i, cSeries[i]));

            log.info("Carbs", "Total carbs impact LGHC (" + cSeries.Sum() + ")");

            //InsulinEffectPlot.Refresh();
            */
        }


        private void addIndicator(string pLabel, int? pValue, int pGroup)
        {
            addIndicator(pLabel, pValue.HasValue ? pValue.Value.ToString() : "-", pGroup);
        }

        private void addIndicator(string pLabel, double? pValue, int pGroup, string pSuffix = "")
        {
            addIndicator(pLabel, pValue.HasValue ? pValue.Text() + " " + pSuffix : "-", pGroup);
        }

        private void addIndicator(string pLabel, string pText, int pGroup)
        {

            if (Indicators.Items.Count < indicatorCounter + 1)
            {
                Indicators.Items.Add(new ListViewItem(new string[2] { pLabel, pText }));
                Indicators.Items[Indicators.Items.Count - 1].Group = Indicators.Groups[pGroup];
            }
            else
            {
                if (Indicators.Items[indicatorCounter].SubItems[1].Text != pText)
                    Indicators.Items[indicatorCounter].SubItems[1].Text = pText;
            }

            indicatorCounter++;
        }

        public void addLog(string pType, string pContent)
        {
            this.logQueue.Add("\n" + pType + ">  " + pContent);
        }

        public void commitLog()
        {

            foreach (var content in this.logQueue)
            {


                var current = this.scenario.getCurrent();

                if (content.ToLower().StartsWith("error"))
                {
                    exceptions++;
                }

                if (current != null && this.logBoxIndex.ContainsKey(current.index) == false)
                {
                    this.logBoxIndex.Add(current.index, LogBox.TextLength);

                    LogBox.SelectionStart = LogBox.TextLength;
                    LogBox.SelectionLength = 0;

                    LogBox.SelectionColor = Color.DarkBlue;
                    LogBox.AppendText("\n###### NEW READING (" + (current.index + 1).ToString() + ") ##### (" + (current.BG.HasValue ? current.BG.Text() : "<EMPTY>") + "mg/dl) ############################################################################");
                    LogBox.SelectionColor = LogBox.ForeColor;
                }




                var color = Color.Black;

                if (content.ToUpper().StartsWith("DEBUG"))
                    color = Color.Gray;

                if (content.ToUpper().StartsWith("WARNING"))
                    color = Color.Yellow;

                if (content.ToUpper().StartsWith("ERROR"))
                    color = Color.Red;

                LogBox.SelectionStart = LogBox.TextLength;
                LogBox.SelectionLength = 0;

                LogBox.SelectionColor = color;
                LogBox.AppendText(content);
                LogBox.SelectionColor = LogBox.ForeColor;
            }

            this.logQueue.Clear();
        }

        public void setupEffectsChart()
        {
            /*
            insulinEffectSeries = new ChartValues<ObservablePoint> { };


            InsulinEffectPlot.Series = new SeriesCollection
            {

                new LineSeries
                {
                    Title = "Insulin effect",
                    Name = "Insulin",
                    Values = insulinEffectSeries,
                    ScalesYAt =0,

                },
            };

            carbEffectSeriesHGHC = new ChartValues<ObservablePoint> { };
            carbEffectSeriesLGHC = new ChartValues<ObservablePoint> { };
            carbEffectSeriesLGLC = new ChartValues<ObservablePoint> { };
            carbEffectSeriesHGLC = new ChartValues<ObservablePoint> { };

            CarbPlot.Series = new SeriesCollection
            {

                new LineSeries
                {
                    Title = "H G H C",
                    Name = "Carbs",
                    Values = carbEffectSeriesHGHC,
                    ScalesYAt =0
                },
                new LineSeries
                {
                    Title = "L G H C",
                    Name = "Carbs",
                    Values = carbEffectSeriesLGHC,
                    ScalesYAt =0
                },
                new LineSeries
                {
                    Title = "L G L C",
                    Name = "Carbs",
                    Values = carbEffectSeriesLGLC,
                    ScalesYAt =0
                },
                new LineSeries
                {
                    Title = "H G L C",
                    Name = "Carbs",
                    Values = carbEffectSeriesHGLC,
                    ScalesYAt =0
                },
            };
            */

        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            toggleSimulation();
        }

        private async void toggleSimulation()
        {
            if (simulationAllowed)
            {
                CalculateButton.Text = "Continue";
                simulationAllowed = false;
                resetButton.Enabled = true;
                refreshButton.Enabled = true;
                timeoutButton.Enabled = true;
                log.info("Application", "Simulation paused");
                timer.Stop();

            }
            else
            {
                CalculateButton.Text = "Pause";
                iterateOnceButton.Enabled = true;
                simulationAllowed = true;
                resetButton.Enabled = false;
                refreshButton.Enabled = false;
                timeoutButton.Enabled = false;
                log.info("Application", "Simulation starts");
                timer.Enabled = fastIterationMode == false;

                if (fastIterationMode)
                    await this.iterationTick(null, null);

            }
        }



        private void renderInsulinImpact(Metrics metric)
        {
            if (metric.getBolus() > 0)
            
            {/*
                insulinImpact.Clear();

                var iImpact = this.simulator.getLoop().getSeries(IDS.SERIES.INSULIN_BG_PREDICTION);

                for (var i = 0; i < iImpact.Count; i++)
                {
                    var point = getPoint(insulinImpact, metric.index + i, iImpact.Values[i].y);
                }
                */
            }
        }

  

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            changeStatus(sender, e);
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            changeStatus(sender, e);
        }


        private void ZigZagStimuli_CheckedChanged(object sender, EventArgs e)
        {
            changeStatus(sender, e);
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            LogBox.Text = "";
            this.logBoxIndex.Clear();
        }

        private void ControlButton_Click(object sender, EventArgs e)
        {


        }

        private void Plot_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            setInterval();
        }

        private async void setInterval()
        {
            if (UpdateInterval.Value.Equals(1))
            {
                fastIterationMode = true;
                timer.Enabled = fastIterationMode == false;
                await iterationTick(null, null);
            }
            else
            {
                fastIterationMode = false;
                timer.Enabled = fastIterationMode == false;
                timer.Interval = (int)(50f + (UpdateInterval.Value / 400f) * 2000);
            }


        }
        private void ReSyncVirtualPerson(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                resyncParameter();
            }
        }

        private void EffectInput(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                resyncParameter();
                updateEffectChart();
            }
        }




        async private void BolusInput(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                try
                {
                    var bolus = CommonUtils.parseIUString(BolusText.Text);

                    if (this.scenario.getCurrent() != null)
                    {
                        await this.scenario.executeBolus(bolus);
                        visualiseIteration();
                    }

                }
                catch (Exception ex)
                {
                    log.error("Application", "Couldn't parse Bolus (" + BolusText.Text + ")");
                }

            }
        }

        private void resyncParameter()
        {

            int peaktime, haltime, carbHalftime, carbPerHour, carbPeak, ptarget;
            double l_cif, l_isf, glycogenInflux, pumpBasal, modulation;

            try
            {

                modulation = parseModulation(modulationText.Text);
                peaktime = (int)CommonUtils.parseDurationString(PeakTime.Text);
                haltime = (int)CommonUtils.parseDurationString(Halflife.Text);
                carbHalftime = (int)CommonUtils.parseDurationString(CarbsAbsorptionHalftimeInput.Text);
                carbPerHour = (int)CommonUtils.parseDurationString(CarbsAbsorptionPerHourInput.Text);
                carbPeak = (int)CommonUtils.parseDurationString(CarbsAbsorptionPeakInput.Text);
                ptarget = (int)CommonUtils.parseDurationString(P_TARGET.Text);
                l_cif = CommonUtils.parseIUString(L_CIF.Text);
                l_isf = CommonUtils.parseIUString(L_ISF.Text);                
                pumpBasal = CommonUtils.parseIUString(I_PumpBasal.Text);
                glycogenInflux = pumpBasal * l_isf;


                this.scenario.setLoopConfiguration(new LoopStatus(this.activeStatus), haltime, peaktime, carbHalftime, carbPeak, carbPerHour, ptarget, l_cif, l_isf, glycogenInflux, pumpBasal, modulation);

                // React

                peaktime = (int)CommonUtils.parseDurationString(IP_Peak.Text);
                haltime = (int)CommonUtils.parseDurationString(IP_Halftime.Text);
                carbHalftime = (int)CommonUtils.parseDurationString(C_Halftime.Text);
                carbPeak = (int)CommonUtils.parseDurationString(C_Peak.Text);
                l_cif = CommonUtils.parseIUString(C_CIF.Text);
                l_isf = CommonUtils.parseIUString(IP_ISF.Text);
                glycogenInflux = CommonUtils.parseIUString(I_BasalNeed.Text);
                pumpBasal = 0;

                this.scenario.setVirtualPersonSettings(new LoopStatus(this.activeStatus), haltime, peaktime, carbHalftime, carbPeak, carbPerHour, ptarget, l_cif, l_isf, glycogenInflux, pumpBasal);

                visualiseIteration();

            }
            catch (Exception e)
            {
                
                log.error("Application", "Error parsing (" + Halflife.Text + ") halftime");
                return;
            }


        }

        private async void CarbsInput(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                try
                {
                    var carbs = CommonUtils.parseIUString(CarbsText.Text);
                    var gly = CommonUtils.parseIUString(GlyIndexInput.Text);

                    if (current != null)
                    {


                        var calculator = new MealCalculator(null, this.scenario.getCurrent(), this.scenario.getSeries()[Series.SYNTHETIC_BG_PREDICTION]);
                        var result = await calculator.execute(0, (int)carbs, EventMeal.ABSORBTIONRATE.NORMAL);
                        if (result.isSuccess())
                        {
                            this.current.carb.dose += carbs;
                            this.current.carb.glyIndex = gly;
                            this.current.insulin.carbs.dose = calculator.getDose();

                            var dose = this.current.insulin.carbs.dose;

                            this.log.info(TAG, "Fitting executed for carbs (" + carbs + ") and glyx (" + gly + ") with result (" + (dose != null ? dose.ToString() : "NONE") + ")");
                        }

                        this.scenario.getSimulator().updateCurrent();
                        visualiseIteration();
                    }


                }
                catch (Exception ex)
                {
                    log.error("Application", "Couldn't parse carbs (" + CarbsText.Text + ")");
                }

            }
        }


        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void InsulinEffectPlot_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CarbsAbsorptionHalftimeInput_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void changeStatus(object sender, EventArgs e)
        {
            if ((sender as RadioButton).Checked)
            {
                this.activeStatus = (LoopStatus.STATUS)Convert.ToInt32((sender as RadioButton).Tag);
                resyncParameter();
            }
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            changeStatus(sender, e);
        }

        private void BGBumpButton_Click(object sender, EventArgs e)
        {
            scenario.bumpBG(50, 12);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            scenario.bumpBG(-50, 24);
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void IP_Peak_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void IP_Halftime_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void IP_ISF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void C_Peak_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void C_Halftime_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void C_CIF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            scenario.dropBGs(1);
        }

        private void MuteBGButton_Click(object sender, EventArgs e)
        {
            scenario.dropBGs(7);
        }

        private void OutlierBGButton_Click(object sender, EventArgs e)
        {
            scenario.createOutlierBG();

        }

        private void logBoxChanged(object sender, EventArgs e)
        {
            // set the current caret position to the end
            //LogBox.SelectionStart = LogBox.Text.Length;
            // scroll it automatically
            //LogBox.ScrollToCaret();
        }

        private void radioButton1_CheckedChanged_2(object sender, EventArgs e)
        {
            changeStatus(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            scenario.setModelEnabled<LoadModel>(loadModelButton.Checked);
        }

        private void freeFloatModelButton_CheckedChanged(object sender, EventArgs e)
        {
            scenario.setModelEnabled<FreeFloatModel>(freeFloatModelButton.Checked);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void securityModelButton_CheckedChanged(object sender, EventArgs e)
        {
            //this.simulator.getLoop().getModel<SecurityModel>().setEnabled(freeFloatModelButton.Checked);
        }

        private void button4_Click(object sender, EventArgs e)
        {

            resetSimulation();
            CalculateButton.Text = "Start";
        }

        private void Results_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.iterationTick(sender, e);
        }

        private void BolusText_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            scenario.failNextExecution();
        }

        private void LogBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            scenario.bumpBG(-10, 5);
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            scenario.bumpBG(10, 5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            

         //   new Fitter(this.simulator.getLoop(), this.simulator.getHistory().getMetrics(), this.simulator.getLoop().getConfiguration()).fit();
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void SynthPredictionCB_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

            //this.simulator.getLoop().getSeries()

            var isless = Double.NegativeInfinity < -10;

            /*
            var model = new InsulinEffectModel(5, 60, 45, 1);
            model.evaluateAt(0);
            */
            /*
            var model = new CarbEffectModel(this.simulator.getLoop(), 25, 60, 45, 1);
            model.configure(this.simulator.getHistory().getMetrics());
            model.evaluateAt(0);*/
        }


        private void I_BasalNeed_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

            if (this.selectedMetric != null)
            {
                addLog("Application", "Updating Metric (" + this.selectedMetric.index.ToString() + ")");
                this.scenario.getSimulator().getRunner().updateExisting(this.selectedMetric);
            }
        }

        private void timeoutButton_Click(object sender, EventArgs e)
        {
            addLog("Application", "Invoking timeout update on loop engine (" + this.current.index.ToString() + ")");
            this.scenario.iterate(false);
            visualiseIteration();
            //this.simulator.getRunner().updateByTimeout(this.simulator.getTime());
            //visualiseIteration();
        }

        private void I_PumpBasal_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }
        private void richTextBox1_MouseClick(object sender, MouseEventArgs e)

        {
        }

        private void decisionBoxClick(object sender, MouseEventArgs e)

        {

            int firstcharindex = decisionsBox.GetFirstCharIndexOfCurrentLine();

            int currentline = decisionsBox.GetLineFromCharIndex(firstcharindex);

            if (decisionsBox.Lines.Count() > currentline)
            {
                //         string currentlinetext = decisionsBox.Lines[currentline];

                /*decisionsBox.Select(firstcharindex, currentlinetext.Length);
                decisionsBox.posi = firstcharindex;
                decisionsBox.ScrollToCaret();*/
            }

        }

        async private void optimizerButton_Click(object sender, EventArgs e)
        {
            var result = await this.scenario.getSimulator().runOptimizer();

            foreach (var item in result)
                addLog("OPTIMIZATION", item.ToString());

            commitLog();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            scenario.bumpActivity(300, 3);
        }
    }
}
