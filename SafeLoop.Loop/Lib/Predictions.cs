using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.Loop
{
    public class Predictions : IEffectContainer
    {
        public const string TAG = "Predictions";

        private List<Metrics> metrics;

        private Features features;
        private Loop loop;

        private EffectModel prePeakInsulin;
        private EffectModel zeroBasal;
        private EffectModel carbs;
        private EffectModel bolus;
        private EffectModel userBolus;
        private EffectModel carbBolus;
        private EffectModel correctionBolus;
        private EffectModel synthetic;
        private EffectModel syntheticZeroBasal;
//        private EffectModel syntheticBolus;

        private InsulinEffectModel ebolus;
        private EffectModel anticipatedBasalGlycogen;
        private EffectModel basal;
        private EffectModel plannedBasal;
        private GlycogenEffectModel glycogen;
        private InsulinEffectModel anticipatedBasalModel;
        private Dictionary<string, DataPoints> series;

        private List<EffectModel> models;
        private Metrics pivot;

        public Predictions(Loop pLoop)
        {
            this.loop = pLoop;
            this.series = new Dictionary<string, DataPoints>();
            this.models = new List<EffectModel>();
        }

        public bool run (DataSet pHistory, Features pFeatures, Metrics pPivot)
        {
            try
            {
                this.pivot = pPivot;
                this.metrics = pHistory.getSubSet(pPivot.datetime.AddHours(-4), pPivot.datetime.AddHours(5)).getMetrics();
                this.features = pFeatures;

                if (pPivot == null)
                {
                    Log.e(TAG, "No pivot metrics found during predictions");
                    return false;
                }

                if (this.eval() == false)
                    return false;

                if (this.calculateImpactSeries() == false)
                    return false;


                if (pPivot.BG.HasValue)
                {
                    if (this.predictBGSeries(pPivot.BG.Value) == false)
                        return false;
                }

            } catch (Exception e)
            {
                Log.e(TAG, "Error during run on predictions ("+e.Message+")", e);
                return false;
            }
            return true;
        }


        private bool eval()
        {

            // ---------------------------------------------
            this.glycogen = new GlycogenEffectModel(this.features, this);
            this.glycogen.configure(this.metrics, this.pivot);

            // -------------------------------------------
            this.carbs = new CarbEffectModel(this.features, this);
            this.carbs.configure(this.metrics, this.pivot);
            
        
            // -------------------------------------------
            this.userBolus = new UserBolusEffectModel(this.features, this);
            this.userBolus.configure(this.metrics, this.pivot);

            // -------------------------------------------
            this.carbBolus = new CarbBolusEffectModel(this.features, this);
            this.carbBolus.configure(this.metrics, this.pivot);

            // -------------------------------------------
            this.correctionBolus = new CorrectionBolusEffectModel(this.features, this);
            this.correctionBolus.configure(this.metrics, this.pivot);

            // ---------------------------------------------
            this.basal = new ActualBasalEffectModel(this.features, this);
            this.basal.configure(this.metrics, this.pivot);

            this.plannedBasal = new PlannedBasalEffectModel(this.features, this);
            this.plannedBasal.configure(this.metrics, this.pivot);
            
            // -------------------------------------------
            this.zeroBasal = new ZeroBasalEffectModel(this.features, this);
            this.zeroBasal.configure(this.metrics, this.pivot);

            // -------------------------------------------
            this.anticipatedBasalModel = new AnticipatedBasalEffectModel(this.features, this); // or planned?
            this.anticipatedBasalModel.configure(this.metrics, this.pivot);
            this.anticipatedBasalModel.setPivotSlideMode(true);

            // -------------------------------------------
            this.ebolus = new eBolusEffectModel(this.features, this);
            this.ebolus.configure(this.metrics, this.pivot);
            this.ebolus.setPivotSlideMode(true);

            // -------------------------------------------
            this.bolus = new BolusEffectModel(this.features, this);
            this.bolus.configure(this.metrics, this.pivot);

            // -------------------------------------------
            this.anticipatedBasalGlycogen = new AnticipatedBasalGlycogenModel(this.features, this); 
            this.anticipatedBasalGlycogen.configure(this.metrics, this.pivot); // lower then above basically zero basal

            // ---------------------------------------------
            
       //     this.syntheticBolus = new SyntheticBolusEffectModel(this.features, this);
            //this.syntheticBolus.configure(this.metrics, this.pivot);

            // ---------------------------------------------

            this.synthetic = new SyntheticEffectModel(this.features, this);
            this.synthetic.configure(this.metrics, this.pivot);

            this.syntheticZeroBasal = new SyntheticZeroBasalEffectModel(this.features, this);
            this.syntheticZeroBasal.configure(this.metrics, this.pivot);

            // ---------------------------------------------

            this.prePeakInsulin = new PrePeakInsulinEffectModel(this.features, this);
            this.prePeakInsulin.configure(this.metrics, this.pivot);

            
            return true;
        }

        public DataPoints getSeries(string pSeries)
        {
            return this.series.ContainsKey(pSeries) ? this.series[pSeries] : null;
        }

        private bool calculateImpactSeries()
        {
            this.series[Series.GLYCOGEN_IMPACT] = glycogen.getSeries();
            this.series[Series.RAW_BASAL_IMPACT] = anticipatedBasalModel.getSeries();
            this.series[Series.BASAL_GLYCOGEN_IMPACT]= anticipatedBasalGlycogen.getSeries(); //glycogen & anticipated basal (+sliding)
            this.series[Series.ZERO_BASAL_IMPACT] = zeroBasal.getSeries();
            this.series[Series.CARB_IMPACT] = carbs.getSeries();
            this.series[Series.INSULIN_IMPACT] = bolus.getSeries();
            this.series[Series.PREPEAK_INSULIN_IMPACT] = prePeakInsulin.getSeries();
            
            return true;
        }

        private bool predictBGSeries(double pStartBG)
        {
            this.series[Series.GLYCO_BG_PREDICTION] = glycogen.getCompoundSeries(pStartBG);
            this.series[Series.BASAL_ZERO_BG_PREDICTION] = zeroBasal.getCompoundSeries(pStartBG);
            this.series[Series.CARB_BG_PREDICTION] = carbs.getCompoundSeries(pStartBG);
            this.series[Series.INSULIN_BG_PREDICTION] = bolus.getCompoundSeries(pStartBG);
            this.series[Series.SYNTHETIC_ZERO_BASAL_BG_PREDICTION] = syntheticZeroBasal.getCompoundSeries(pStartBG);
            this.series[Series.SYNTHETIC_BG_PREDICTION] = synthetic.getCompoundSeries(pStartBG);
            this.series[Series.BASAL_BG_PREDICTION] = anticipatedBasalGlycogen.getCompoundSeries(pStartBG);
            
            return true;
        }

        public T getEffectModel<T>() where T : EffectModel
        {
            foreach (var m in this.models)
                if (m is T)
                    return m as T;

            return null;
        }

        public void addModel(EffectModel pModel)
        {
            this.models.Add(pModel);
        }


        public bool registerIndicators(Metrics pMetrics)
        {
            try
            {
                pMetrics.insulin.bolus.updateFrom(bolus);
                pMetrics.insulin.user.updateFrom(userBolus);
                pMetrics.insulin.basal.updateFrom(basal);
                pMetrics.insulin.eBolus.updateFrom(ebolus);
                pMetrics.insulin.basal.planned.updateFrom(plannedBasal);
                pMetrics.insulin.correction.updateFrom(correctionBolus);
                pMetrics.insulin.carbs.updateFrom(carbBolus);

                pMetrics.carb.updateFrom(carbs);
                pMetrics.glycogen.updateFrom(glycogen);

                pMetrics.analysis.prePeakInsulin = this.prePeakInsulin.getOnBoard();
                pMetrics.analysis.prePeakInsulinImpact = this.prePeakInsulin.getTotalImpact();

                foreach (var item in this.series)
                    this.loop.addSeries(item.Key, item.Value);

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during registration of indicators (" + e.Message + ")");
                return false;
            }
            return true;
        }
    }
}
