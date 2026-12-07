using Newtonsoft.Json.Converters;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Decision
    {
        ///[FirestoreData(ConverterType = typeof(FirestoreEnumNameConverter<SerializedByName>))]
        ///[Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
             
        public enum CODES
        {
            FF_BG_BELOW_LOW_STOPPING_BASAL = 0,
            FF_MINIMUM_BG_BELOW_LOW_STOPPING_BASAL = 1,
            FF_PROBABLE_BELOW_LOW_STOPPING_BASAL = 2,
            FF_BG_BELOW_MEDIAN_STOPPING_BASAL = 3,
            FF_PROBABLE_BELOW_MEDIAN_DECELERATING = 4,
            FF_BG_BELOW_HIGH_DECELERATING = 5,
            FF_PROBABLE_BELOW_HIGH_DECELERATING = 6,
            FF_OVER_TARGET_ISSUE_CORRECTION =7,
            FF_ENSURE_BASAL_RUNNING = 8,
            FF_TRENDBG_BELOW_LOW_STOPPING_BASAL = 9,
            SM_INSULIN_SUSPENDED_DUE_TO_LOOPMODE=10,
            SM_INSULIN_SUSPENDED_DUE_TO_BELOW_MEDIAN_SECURITY=11,
            SM_NOBG_UNDER_MEDIAN_STOP_BASAL=12,
            SM_NOBG_TOO_LONG_STOP_BASAL=13,
            FF_TRENDBG_BELOW_MEDIAN_DECELERATING=14,
            LL_CURRENTBG_BELOW_MEDIAN_STOP_BASAL=15,
            LL_TRENDBG_STOP_BASAL=16,
            LL_ENSURING_BASAL_ACTIVE=17,
            FF_DRIFT_BASAL_CORRECTION= 18,
            FF_BELOW_HIGH_WITH_SUB_DRIFT_CORRECT = 19,
            FF_ABOVE_HIGH_WITH_SUPER_DRIFT_CORRECT = 20,
            FF_BELOW_HIGH_WITH_SUPER_DRIFT_CORRECT = 21,
            LL_SAFE_OVER_TARGET_ISSUE_CORRECTION = 22,
            LL_BURSTING_OUT_OF_LOW_ENSURE_BASAL_ACTIVE = 23,
            FF_TRENDING_OUT_OF_LOW_ENSURE_BASAL_ACTIVE = 24
        }
        public enum ACCOUNT
        {
            BASAL = 1,
            USER_BOLUS = 3,
            CARB_BOLUS = 4,            
            CORRECTION_BOLUS = 5,
            EBOLUS = 6
        };


        public enum Priority
        {
            LOW,
            MEDIUM,
            IMPORTANT,
            URGENT,
        };
      

        private DateTimeOffset ts { get; set; }
        private Metrics metric { get; set; }
        public Priority priority { get; set; }
        public CODES code { get; set; }
        public ACCOUNT account { get; set; }
        public double insulinRq { get; set; }
        public string decisionModel { get; set; }
        public bool chosen { get; set;  }        
        public bool executed {get; set; }
        public bool executionSuccess { get; set; }
        public string executionResult { get; set; }
        public double? duration { get; set; }
        public string explanation { get; set; }
        public Decision()
        {

        }

        public override string ToString()
        {
            var result = (executed ? "EXECUTED: " : "RETAINED: ");
            result += this.code.ToString() + " with insulin IRQ " + insulinRq.Text() + (this.duration.HasValue ? " over duration ("+this.duration.Value.Text()+")":"")+" executed through " + this.account.ToString() + " by " + decisionModel;

            if (this.executed)
                result += (executionSuccess ? ", with SUCCESS: " : ", but FAILED: ") + executionResult;

            return result;
        }

        public Decision(DecisionModel pModel, Metrics pMetrics, double pInsulinRequirement, CODES pDecisionCode, ACCOUNT pAccount, Priority pPriority, string pExplanation=null, double? pDuration=null)
        {
            ts = Loop.getTime();
            metric = pMetrics;
            account = pAccount;
            priority = pPriority;
            code = pDecisionCode;
            insulinRq = pInsulinRequirement;
            decisionModel = pModel.GetType().Name.ToString();
            executed = false;
            chosen = false;
            duration = pDuration;
            explanation = pExplanation;
        }

        public void setResult(Result pResult)
        {
            executed = true;
            executionSuccess = pResult.isSuccess();
            executionResult = pResult.getMessage();
        }

        public bool isExecuted()
        {
            return executed;
        }

        public void setChosen(bool pIsChosen=true)
        {
            chosen = pIsChosen;
        }

        public bool isChosen()
        {
            return this.chosen;
        }

        public Metrics getMetrics()
        {
            return metric;
        }

        
        public CODES getCode()
        {
            return this.code;
        }

        public Priority getPriority()
        {
            return this.priority;
        }
        public ACCOUNT getAccount()
        {
            return account;
        }

        public double getInsulinRQ()
        {
            return this.insulinRq;
        }

        public double? getDuration()
        {
            return this.duration;
        }

        /*
        public bool hasBolus()
        {
            return bolusCommitCB != null;
        }

        public bool hasBasal()
        {
            return basalCommitCB != null;
        }

        public bool hasCancelTemporary()
        {
            return cancelTemporaryCommitCB != null;
        }

        public Action<Metrics> getBolusCallback()
        {
            return bolusCommitCB;
        }

        public Action<Metrics> getBasalCallback()
        {
            return basalCommitCB;
        }
        

        public Action<Metrics> getCancelTemporaryCallback()
        {
            return cancelTemporaryCommitCB;
        }

        public double getBolusDose()
        {
            if (bolusDose.HasValue == false)
                throw new Exception("Bolus value requested but null");

            return bolusDose.Value;
        }

        public double getBasalDose()
        {
            if (basalTotalDose.HasValue == false)
                throw new Exception("Basal value requested but null");

            return basalTotalDose.Value;
        }

        public int getBasalDuration()
        {
            if (basalDuration.HasValue == false)
                throw new Exception("Basal duration value requested but null");

            return (int) basalDuration.Value;
        }*/
    }
}
