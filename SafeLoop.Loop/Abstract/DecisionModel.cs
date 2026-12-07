using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class DecisionModel : Model
    {
        public const string TAG = "DecisionModel";

        protected double highTarget;
        protected double lowTarget;
        protected double medianTarget;

        protected List<Decision> decisions;
        protected Metrics metrics;
        protected Features features;
        protected DataPoints trend;
        protected bool isEnabled;
        protected MetaData metaData;

        protected double basalDriftInsulinNeed;
        protected double basalDriftInsulinCapacity;
        protected double basalDrift;

        public DecisionModel(Loop pLoop) : base(pLoop)
        {
            isEnabled = true;
        }

        public override bool init()
        {
            if (base.init() == false)
                return false;

            decisions = new List<Decision>();

            return true;
        }

        public bool isLoopStatusActive(LoopStatus.STATUS pStatus)
        {
            return this.loop.getConfiguration().status.isActive(pStatus);
        }

        public void setEnabled(bool pEnabled)
        {
            Log.i("Loop", "Decision model ("+this.GetType().Name+") has been ("+(pEnabled ? "Enabled": "Disabled")+")");
            isEnabled = pEnabled;
        }

        public virtual bool qualify(Metrics pMetrics, Features pFeatures, MetaData pMetaData)
        {
            if (isEnabled == false)
                return false;       

            metrics = pMetrics;
            features = pFeatures;
            metaData = pMetaData;

            this.highTarget = (double)features?.highTarget;
            this.lowTarget = (double)features?.lowTarget;
            this.medianTarget = (this.highTarget + this.lowTarget) / 2d;

            this.basalDrift = this.metrics.insulin.basal.drift ?? 1d;
            this.basalDriftInsulinNeed = this.metrics.insulin.basal.planned.dose * (this.basalDrift - 1)*12d ?? 0d;          

            return true;
        }

        public virtual bool run()
        {          
            decisions.Clear();

            return true;
        }
    
        public double getInsulinRequirementTo(double pTarget, double? pFrom = null)
        {
            var from = pFrom ?? this.metrics.BG.Value;

            return (from - pTarget) / this.features.isf;
        }

        protected double calculateInsulinRequirementForDelta(double pDelta)
        {
            return pDelta / this.metrics.features.isf;
        }

        protected bool isSeriesValid(string pSeries)
        {
            return this.loop.getSeries(pSeries) != null && this.loop.getSeries(pSeries).isEmpty() == false;            
        }

        public DataPoints getSeries(string pSeries)
        {
            return this.loop.getSeries(pSeries);
        }

        public bool isSeriesStable(string pSeries, long pLookoutDistance, double pAcceptableRange)
        {
            return true;
        }
        
        public bool isBelowLow(double? pReferenceBG = null)
        {
            return this.lowTarget > (pReferenceBG ?? metrics.BG.Value);
        }
        public bool isBelowMedian(double? pReferenceBG = null)
        {
            return this.medianTarget > (pReferenceBG ?? metrics.BG.Value);
        }
        public bool isBelowHigh(double? pReferenceBG = null)
        {
            return this.highTarget > (pReferenceBG ?? metrics.BG.Value);
        }
        public bool isAboveLow(double? pReferenceBG = null) {
            return isBelowLow(pReferenceBG) == false;
        }
        public bool isAboveMedian(double? pReferenceBG = null)
        {
            return isBelowMedian(pReferenceBG) == false;
        }
        public bool isAboveHigh(double? pReferenceBG = null)
        {
            return isBelowHigh(pReferenceBG) == false;
        }

        public double getDistanceToHighTarget(double? pReferenceBG = null)
        {
            return this.highTarget - (pReferenceBG ?? metrics.BG.Value);
        }

        public double getDistanceToMedianTarget(double? pReferenceBG=null)
        {
            return this.medianTarget - (pReferenceBG ?? metrics.BG.Value);
        }
        public double getDistanceToLowTarget(double? pReferenceBG = null)
        {
            return this.lowTarget - (pReferenceBG ?? metrics.BG.Value);
        }
     
        public bool hasDecisions()
        {
            return decisions.Count>0;
        }

        public bool haveBolusLoad()
        {
            return this.metrics.getInsulinOnBoard(false, false) >= Configuration.HAVE_BOLUS_THRESHOLD;
        }
        public bool haveCarbLoad()
        {
            return this.metrics.carb.onboard >= Configuration.HAVE_CARB_THRESHOLD;
        }

        public bool modulateBasal(Decision.CODES pCode, double? pIRQ = 1d, string pExplanation =null)
        {
            if (pIRQ.HasValue)
                return this.addDecision(pIRQ.Value, Decision.ACCOUNT.BASAL, Decision.Priority.MEDIUM, pCode, pExplanation, 60);

            return true;
        }

        public bool stopInsulin(Decision.CODES pCode, string pExplanation=null, double pIRQ = Double.NegativeInfinity)
        {
            if (pIRQ >= 0)
                return false;

            if (this.addDecision(pIRQ, Decision.ACCOUNT.BASAL, Decision.Priority.URGENT, pCode, pExplanation, Safety.BASAL_DURATION_TIMEWINDOW) == false)
                return false;

            return true;
        }

        public bool addDecision(double pInsulinRQ, Decision.ACCOUNT pAccount, Decision.Priority pPriority, Decision.CODES pCode, string pExplanation=null, double? pDuration=null)
        {
            Log.i("Loop", "Recorded decision (" + pInsulinRQ.Text() + "iu) rq for account (" + pAccount.ToString() + ") with priority (" + pPriority.ToString() + ") by code (" + pCode.ToString() + ") with duration ("+(pDuration.HasValue ? pDuration.Value.ToString() : "<NONE>")+") with explanation ("+(pExplanation??"NONE")+")");            

            var decision = new Decision(this, this.metrics, pInsulinRQ, pCode, pAccount, pPriority, pExplanation, pDuration);

            this.decisions.Add(decision);
            return true;
        }

        public List<Decision> getDecisions()
        {
            return this.decisions;
        }

    }
}
