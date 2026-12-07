using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static SafeLoop.Loop.ProfileConfiguration;

namespace SafeLoop.Loop
{
    public class ReactModel
    {

        public const string TAG = "ReactModel";
        public const double START_BG = 115;

        private float bumpLevel;
        private float bumpIterations;
        private float bumpIterationsCounter;
        private float bumpValueLast;

        private Queue<double?> latencyQueue;

        private List<Metrics> history;
        private Metrics current;
        private Configuration configuration;
        private Dictionary<long, double> basalImpact;
        private Dictionary<long, double> insulinImpact;
        private Dictionary<long, double> carbImpact;
        private ProfileSetting profileSetting;
        private bool dropNextBG;
        private int muteBGtime;
        private bool outlierNextBG;
        private bool inited;
        private Queue<double> activityQueue;
        private double activeActivity;

        public ReactModel()
        {          
            this.insulinImpact = new Dictionary<long, double>();
            this.carbImpact = new Dictionary<long, double>();
            this.basalImpact = new Dictionary<long, double>();
            this.dropNextBG = false;
            this.outlierNextBG = false;
            this.muteBGtime = 0;
            this.latencyQueue = new Queue<double?>();
            this.activityQueue = new Queue<double>();
            this.activeActivity = 0;
        }

        public void init(Metrics pMetrics)
        {

            if (inited)
                return;

            inited = true;

            for (var i = 0; i < Configuration.LATENCY; i++)
                this.latencyQueue.Enqueue(START_BG);

            // Apply historic basal
            for (var i = -12 * 3; i < 0; i++)
                calculateInsulinImpact(pMetrics.insulin.basal.planned.dose.Value, basalImpact, (int)pMetrics.index + i);
            
        }

        public void setConfiguration(Configuration pConfig, ProfileSetting pProfileSetting)
        {

            this.configuration = pConfig;
            this.profileSetting = pProfileSetting;
        }

        public void outlierBG()
        {
            outlierNextBG = true;
        }

        public void dropBG()
        {
            dropNextBG = true;
        }

        public void muteBG(int pMuteDuration)
        {
            muteBGtime = pMuteDuration;
        }

        public void bumpActivity(int pLevel, int pIterations)
        {

            for (var i = 0; i < pIterations; i++)
            {
                if (i < activityQueue.Count)
                    activityQueue.ToList()[i] += pLevel;
                else
                    activityQueue.Enqueue(pLevel);
            }            
        }

        public void bumpBG(int pLevel, int pIterations)
        {
            this.bumpLevel = pLevel;
            this.bumpIterations = pIterations;
            this.bumpIterationsCounter = 0;
            this.bumpValueLast = 0;
        }

        public double? react(Metrics pMetric, List<Metrics> pHistory)
        {
            init(pMetric);

            current = pMetric;
            history = pHistory;

            activeActivity = this.activityQueue.Count() > 0 ? this.activityQueue.Dequeue() : 0d;

            var bg = evaluateBase();

            bg += this.profileSetting.glycogenInflux/12d;            
            bg -= basalImpact.ContainsKey(current.index) ? basalImpact[current.index] : 0;
            bg -= insulinImpact.ContainsKey(current.index) ? insulinImpact[current.index] : 0;
            bg += carbImpact.ContainsKey(current.index) ? carbImpact[current.index] : 0;

            bg = executeBumps(bg);
           

            latencyQueue.Enqueue(bg);

            return executeMuting(latencyQueue.Dequeue());
        }

        public double getActivity()
        {
            return this.activeActivity > 0 ? this.activeActivity : 5;
        }

        
        public bool postLoopReact(Metrics pMetric, List<Metrics> pHistory)
        {
            current = pMetric;
            history = pHistory;

            recalculateInsulin();
            recalculateCarbs();
            recalculateBasal();

        
            cleanHistory();

            return true;
        }

        private double? executeMuting(double? pBG)
        {


            if (muteBGtime > 0)
            {
                muteBGtime--;
                return null;
            }

            if (dropNextBG)
            {
                dropNextBG = false;
                return null;
            }

            if (outlierNextBG)
            {
                outlierNextBG = false;
                return pBG + new Random().Next(15, 40) * -1;
            }

            return pBG;
        }


        private void recalculateBasal()
        {
            calculateInsulinImpact(current.insulin.basal.dose.Value, basalImpact);
        }

        private void recalculateInsulin()
        {
            calculateInsulinImpact(current.getBolus(true, true), insulinImpact);
        }

        private void calculateInsulinImpact(double pInsulin, Dictionary<long, double> pSeries, int? pIndex=null)
        {
            if (pInsulin == 0)
                return;

            var effect = Distributions.generateInsulinEffect(configuration.insulinLead, configuration.insulinEffectPeaktime, configuration.insulinEffectHalfLife).getEffectSeries();

            for (var i = 0; i < effect.Length; i++)
            {
                if (pSeries.ContainsKey((pIndex ?? current.index) + i) == false)
                    pSeries.Add((pIndex ?? current.index) + i, 0);

                pSeries[(pIndex ?? current.index) + i] += profileSetting.isf * pInsulin * effect[i];
            }

            return;
        }
            
        private void recalculateCarbs()
        {
            var carbs = current.carb.dose;

            if (carbs > 0)
            {
                var effect = Distributions.generateCarbEffect((int)carbs, (int)current.carb?.glyIndex, configuration.carbAbsorptionPeaktime, configuration.carbAbsorptionHalftime, configuration.carbAbsorptionPerHour).getEffectSeries();

                for (var i = 0; i < effect.Length; i++)
                {
                    if (carbImpact.ContainsKey(current.index + i) == false)
                        carbImpact.Add(current.index + i, 0);

                    carbImpact[current.index + i] += profileSetting.cif * effect[i];
                }
            }
        }

        private double evaluateBase()
        {
            double bg = START_BG;

            if (latencyQueue.Count() > 0 || history.Count()>0)
            {
                double? lastBG = null;

                lastBG = latencyQueue.ToList().Last();

                //if (lastBG.HasValue==false)
                    //lastBG = history.Where(x=>x.BG.HasValue).Select(x=>x.BG.Value).First();

                bg = lastBG == null ? START_BG : lastBG.Value;
            }
        
            return bg;
        }

        private double executeBumps(double pBG)
        {
            if (bumpIterations > 0 && bumpIterationsCounter < bumpIterations)
            {
                var bump = this.bumpLevel * (Math.Sin((Math.PI / 2f) * (bumpIterationsCounter / bumpIterations)));
                var bg = pBG + (bump - bumpValueLast);
                bumpValueLast = (float)bump;
                bumpIterationsCounter++;
                return bg;
            }

            return pBG;
        }

        private void cleanHistory()
        {
            carbImpact = cleanSeries(carbImpact);
            insulinImpact = cleanSeries(insulinImpact);
            basalImpact = cleanSeries(basalImpact);
        }

        private Dictionary<long, double> cleanSeries(Dictionary<long, double>  pSeries)
        {
            return pSeries.Where(x => x.Key >= (current.index - 12 * 5)).ToDictionary(x=>x.Key, x=>x.Value);                        
        }
    }
}
