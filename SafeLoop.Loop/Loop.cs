using Newtonsoft.Json.Converters;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class Loop : IEffectContainer
    {

        public enum ERROR
        {
            PUMP_COMMUNICATION_ERROR,
            SAFETY_LIMIT_BREACH,
            IO_ERROR,
            ASSESSMENT_MODEL_FAIL,
            DECISION_MODEL_FAIL,
            HISTORY_CORRECTION_FAILED,
            SETTINGS_APPLICATION_FAIL,
        }
        public const string TAG = "Loop";
        private static Func<DateTimeOffset> clock;

        // [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]

        protected Configuration configuration;

        protected DataSet history;
        protected ProfileConfiguration profile;
        private List<Model> models;
        private DecisionMaker decisionMaker;
        private List<EffectModel> effectModels;
        private iDB db;
        private Target target;
        public Series series;
        private LoopResult result;
        private DateTimeOffset chrono;
        private SafePump pump;


        public Loop()
        {

        }


        public bool init(Configuration pConfiguration, SafePump pPump, Target pTarget, ProfileConfiguration pProfile, iDB pDB, Func<DateTimeOffset> pClock, SafeLoop.Common.ifLog pLogger)
        {
            Log.logger = pLogger;
            db = pDB;
            clock = pClock;

            this.target = pTarget;
            this.pump = pPump;
            this.effectModels = new List<EffectModel>();
            this.series = new Series();
            this.configuration = pConfiguration;
            this.profile = pProfile;
            this.history = new DataSet(this);
            this.models = new List<Model>();
            this.decisionMaker = new DecisionMaker(this);


            if (this.configuration.profile.getName() == null)
                return false;



            this.populateAssessmentModels();

            foreach (var m in this.models)
            {
                if (m is AssessmentModel && m.init() == false)
                {
                    Log.e(TAG, "Couldn't run model (" + m.GetType().Name + ")");
                    return false;
                }
            }

            this.populateDecisionModels();

            foreach (var m in this.models)
            {
                if (m is DecisionModel && m.init() == false)
                {
                    Log.e(TAG, "Couldn't run model (" + m.GetType().Name + ")");
                    return false;
                }
            }

            return true;
        }

        public List<Metrics> loadRecent(DateTimeOffset pPivot, int pBackwardCount, int pForwardCount)
        {
            return this.db.loadRecent(pPivot, pBackwardCount, pForwardCount);
        }

        public bool save(Metrics pMetrics)
        {
            if (this.db.save(pMetrics) == false)
            {
                Log.e(TAG, "Error saving metrics (" + pMetrics.index + ")");
                return false;
            }

            return true;
        }

        public List<Decision> getDecisions()
        {
            return this.decisionMaker.getDecisions();
        }

        private void populateAssessmentModels()
        {
            this.models.Add(new ActivityModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new AdaptationModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new GlycogenModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new InsulinModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new BasalModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new CarbImpactModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new SimpleTrendModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new TrendPredictionModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new CorrelationModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new PredictionModel(this, AssessmentModel.RUN_MODE.PRE_RUN));
            this.models.Add(new StatisticsModel(this, AssessmentModel.RUN_MODE.POST_RUN));
            this.models.Add(new ExperimentModel(this, AssessmentModel.RUN_MODE.POST_RUN));
        }

        private void populateDecisionModels()
        {
            this.models.Add(new SafetyModel(this));
            this.models.Add(new LoadModel(this));
            this.models.Add(new FreeFloatModel(this));
#if UAT
            this.models.Add(new TestModel(this));
#endif

        }

        public T getModel<T>() where T : Model
        {
            foreach (var m in this.models)
                if (m.GetType().Equals(typeof(T)))
                    return m as T;

            throw new NullReferenceException("Couldn't find model (" + typeof(T).Name + ")");
        }

        public T getEffectModel<T>() where T : EffectModel
        {
            foreach (var m in this.effectModels)
                if (m is T)
                    return m as T;

            throw new NullReferenceException("Couldn't find model (" + typeof(T).Name + ")");
        }
        public void addModel(EffectModel pModel)
        {

            if (this.effectModels.Contains(pModel))
                return;

            this.effectModels.Add(pModel as EffectModel);
        }


        public void addSeries(string pLabel, DataPoints pSeries)
        {
            if (series.ContainsKey(pLabel))
                series[pLabel] = pSeries;
            else
                series.Add(pLabel, pSeries);
        }

        public DataPoints getSeries(string pLabel)
        {
            return series.ContainsKey(pLabel) ? series[pLabel] : null;
        }
        public ProfileSetting getProfileSettingFor(DateTimeOffset pTS, int? pForceModulation = null)
        {
            return this.profile.getSettingFor(pTS.ToLocalTime().Hour.ToString(), pForceModulation ?? this.configuration.profile.getModulation(pTS));
        }

        public Target getTemporaryTarget()
        {
            return this.target;
        }

        async public Task<Metrics> updateCurrent()
        {
            var result = this.loadRecent(DateTimeOffset.UtcNow, 1, 0);

            return result.Count > 0 ? await update(new Reading(null, result.First().datetime)) : null;
        }

        async public Task<Metrics> update(Reading pReading)
        {
            this.series.Clear();

            var metrics = this.history.prepare(pReading.ts, Configuration.ANALYSIS_ITEM_SIZE);

            if (metrics == null)
            {
                Log.e(TAG, "Couldn't prepare metic for TS (" + pReading.ts.ToString() + ")");
                return null;
            }

            if (pReading.value.HasValue)
                metrics.rawBG = pReading.value.Value;

            if (pReading.activity.HasValue)
                metrics.activity.current = pReading.activity.Value;

            return await update(metrics, pReading.getHistory()) ? metrics : null;
        }

        async private Task<bool> update(Metrics metric, Dictionary<DateTimeOffset, double> pHistory=null)
        {
            try
            {
                this.chrono = getTime();
                this.result = new LoopResult();

                if (this.configuration.status.isActive(LoopStatus.STATUS.OFFLINE))
                {
                    Log.d(TAG, "Loop is disabled");
                    result.result = LoopResult.RESULT.IGNORED_OFFLINE;
                }

                metric.features = Features.fromSettingsAndProfile(this.configuration, this.getProfileSettingFor(DateTime.UtcNow), this.target);

                if (metric.isSafe() == false)
                {
                    result.Add(ERROR.SAFETY_LIMIT_BREACH, "Factors not in range with safety limits");
                    return this.finalizeWithResult(metric, LoopResult.RESULT.TECHNICAL_FAIL);
                }

                if (metric.rawBG.HasValue)
                    metric.BG = metric.rawBG;

                if (correctHistory(metric, pHistory) == false)
                    return false;

                this.establishDeltaFor(metric);
                
                if (await this.runAnalysis(metric) == false)
                {
                    Log.e(TAG, "Analysis failed");
                    return this.finalizeWithResult(metric, LoopResult.RESULT.TECHNICAL_FAIL);
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during loop update (" + e.Message + ")", e);

                return this.finalizeWithResult(metric, LoopResult.RESULT.TECHNICAL_FAIL);
            }

            return this.finalizeWithResult(metric, LoopResult.RESULT.SUCCESS);
        }

        public LoopResult getResult()
        {
            return this.result;
        }

        private bool finalizeWithResult(Metrics pMetrics, LoopResult.RESULT pResult)
        {
            result.result = pResult;
            result.decisions = this.getDecisions().ToList();
            result.runtime = (getTime() - chrono).TotalSeconds;

            if (this.save(pMetrics) == false)
            {
                result.Add(Loop.ERROR.IO_ERROR, "Couldn't save metric with id (" + pMetrics.index + ")");
                result.result = LoopResult.RESULT.TECHNICAL_FAIL;
                return false;
            }

            return pResult.Equals(LoopResult.RESULT.SUCCESS);
        }


        async private Task<bool> runAnalysis(Metrics pMetrics)
        {
            try
            {
                this.effectModels.Clear();
                this.decisionMaker.reset();

                try
                {

                    Log.i(TAG, "Loop running assessment models in pre run");
                    if (this.runAssessmentModelsOn(pMetrics, AssessmentModel.RUN_MODE.PRE_RUN) == false)
                        return false;

                    Log.i(TAG, "Loop running decision models");
                    if (this.runDecisionModelsOn(pMetrics) == false)
                        return false;

                }
                catch (Exception e)
                {
                    Log.e(TAG, "Had error during decision model running (" + e.Message + ")", e);
                }

                Log.i(TAG, "Loop running securitymodel");

                var securityModel = this.getModel<SafetyModel>();

                if (securityModel.qualify(pMetrics, pMetrics.features, new MetaData(this, pMetrics)) && securityModel.run() && securityModel.hasDecisions())
                    decisionMaker.add(securityModel.getDecisions());

                if (await decisionMaker.run(pMetrics, configuration) == false)
                    result.Add(Loop.ERROR.PUMP_COMMUNICATION_ERROR, "Pump execution error");


                Log.d(TAG, "Applying temporary settings to metrics");

                if (this.history.applyTemporarySettings(pMetrics) == false)
                {
                    result.Add(Loop.ERROR.SETTINGS_APPLICATION_FAIL, "Error during applying new temporary settings");
                    return this.finalizeWithResult(pMetrics, LoopResult.RESULT.TECHNICAL_FAIL);
                }

                Log.i(TAG, "Loop running assessment models in post run");
                if (this.runAssessmentModelsOn(pMetrics, AssessmentModel.RUN_MODE.POST_RUN) == false)
                    return false;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during loop update (" + e.Message + ")", e);
                return false;
            }

            return true;
        }

        private bool establishDeltaFor(Metrics pMetrics)
        {
            if (pMetrics.rawBG.HasValue)
            {
                var previous = this.getHistory().getMetricByID(pMetrics.index - 1);
                pMetrics.delta = previous != null && previous.BG.HasValue ? pMetrics.BG.Value - previous.BG.Value : (double?)null;
            }

            return true;
        }

        private bool correctHistory(Metrics pMetrics, Dictionary<DateTimeOffset, double> pHistory)
        {
            try
            {
                var filter = new Filter(this);
            
                if (filter.run(pMetrics, pMetrics.features, pHistory) == false)
                {
                    Log.d(TAG, "Filter run failed");

                    result.Add(Loop.ERROR.HISTORY_CORRECTION_FAILED, "Couldn't run filter on history for (" + pMetrics.index + ")");

                    return false;
                }

                var workset = filter.getCorrectedMetrics();

                Log.i(TAG, "Running models on correction set with size (" + workset.Count() + ")");

                foreach (var item in workset)
                {
                    this.effectModels.Clear();
                    this.decisionMaker.reset();

                    if (this.runAssessmentModelsOn(item, AssessmentModel.RUN_MODE.PRE_RUN) == false)
                    {
                        Log.e(TAG, "Couldn't run correction with mode (" + item.GetType().Name + ")");
                        continue;
                    }

                    if (this.save(item) == false)
                    {
                        Log.e(TAG, "Couldn't save corrected Metric (" + item.index + ")");
                        continue;
                    }

                    Log.i(TAG, "Correction metric (" + item.index + ")");
                }

                if (pMetrics.BG.HasValue)
                    this.establishDeltaFor(pMetrics);
                
                return true;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error correcting history based on new metric (" + pMetrics.id + ")", e);
            }

            return false;
        }

        private bool runDecisionModelsOn(Metrics pMetrics)
        {
            var metaData = new MetaData(this, pMetrics);

            foreach (var m in this.models)
            {
                if (m is DecisionModel == false)
                    continue;

                if (m is SafetyModel)
                    continue;

                var model = m as DecisionModel;

                if (model.qualify(pMetrics, pMetrics.features, metaData) == false)
                {
                    Log.i("Loop", "Module (" + m.GetType().Name + ")  didn't qualify for decision");
                    continue;
                }

                if (model.run() == false)
                {
                    result.Add(Loop.ERROR.DECISION_MODEL_FAIL, "Couldn't run decision model (" + m.GetType().Name + ")");
                    return false;
                }

                if (model.hasDecisions())
                    decisionMaker.add(model.getDecisions());
            }

            return true;
        }

        private bool runAssessmentModelsOn(Metrics pMetrics, AssessmentModel.RUN_MODE pMode)
        {

            foreach (var m in this.models)
            {

                if (m is AssessmentModel == false || (m as AssessmentModel).getRunMode().Equals(pMode) == false)
                    continue;

                var model = m as AssessmentModel;

                var startDate = Loop.getTime();

                if (model.run(pMetrics, pMetrics.features) == false)
                {
                    result.Add(Loop.ERROR.ASSESSMENT_MODEL_FAIL, "Couldn't run assessment model (" + m.GetType().Name + ")");
                    return false;
                }

                var runtime = (Loop.getTime() - startDate).TotalSeconds;

                Log.d(TAG, "Module (" + m.GetType().Name + ") ran in (" + runtime.Text() + "s)");

            }

            return true;
        }

        public Series getSeries(Metrics pPivot, int pFrontCount = 36, int pBackCount = 36)
        {
            var series = new Series(this.series);

            var upperMargin = pPivot.index + Math.Abs(pFrontCount);
            var lowerMargin = pPivot.index - Math.Abs(pBackCount);

            var set = this.getHistory().getSubSet(lowerMargin, pFrontCount + pBackCount + 1);

            series.Add(Series.BOLUS_DRIFT, set.extract(x => x.insulin.bolus.drift));
            series.Add(Series.CARB_DRIFT, set.extract(x => x.carb.drift));
            series.Add(Series.DRIFT, set.extract(x => x.glycogen.activeDrift));
            series.Add(Series.BASAL, set.extract(x => x.getBasal()));
            series.Add(Series.EBOLUS, set.extract(x => x.insulin?.eBolus?.dose));
            series.Add(Series.BOLUS, set.extract(x => x.getBolus(true, false)));
            series.Add(Series.CARBS, set.extract(x => x.getCarbs()));
            series.Add(Series.GLYCOGEN, set.extract(x => x.glycogen.dose ?? x.glycogen.expected));
            series.Add(Series.BG, set.extract(x => x.BG));
            series.Add(Series.ACTIVITY, set.extract(x => x.activity.score));

            return series;
        }

        public CompactSeries getCompactSeries(Metrics pPivot, int pFrontCount = 36, int pBackCount = 36)
        {
            return new CompactSeries(this.getSeries(pPivot, pFrontCount, pBackCount));
        }


        public Configuration getConfiguration()
        {
            return this.configuration;
        }

        public DataSet getHistory()
        {
            return this.history;
        }

        public SafePump getPump()
        {
            return this.pump;
        }

        public DecisionMaker getDecisionMaker()
        {
            return decisionMaker;
        }


        public static DateTimeOffset getTime()
        {
            if (clock == null)
                return DateTimeOffset.UtcNow;

            return clock();
        }
    }
}
