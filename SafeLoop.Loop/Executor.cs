using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class Executor
    {
        public const string TAG = "Executor";

        private Loop loop;
        private SafePump pump;
        private Metrics metrics;

        private Action<Metrics> reverseAccountCB;

        public Executor(Loop pLoop, Metrics pMetrics)
        {
            loop = pLoop;
            this.pump = pLoop.getPump();
            this.metrics = pMetrics;
            this.reverseAccountCB = null;            
        }

        async public Task<Result> ensureBasalRunning()
        {
            if (this.pump.getTemporaryBasal() != null && this.pump.getTemporaryBasal().absolute==0)
            {
                if (doBasalAccounting(this.metrics.insulin.basal.planned.dose.Value).isSuccess() == false)
                    return new Result(false, "Couldn't do accounting for cancel temporary basal");

                if ((await pump.executeCancelTemporaryBasal()).isSuccess() == false)
                {
                    reverseAccounting();
                    return new Result(false, "Couldn't cancel temporary basal");
                }
            }

            return new Result(true, "No action needed, basal already running");
        }
        /*
        async public Task<Result> returnToBasalPlan()
        {
            if (this.pump.getTemporaryBasal()==null)
                return new Result(true, "No action needed, pump already on planned basal");

            Log.i(TAG, "Returning to basal plan");


            if (doBasalAccounting(this.metrics.insulin.basal.planned.dose.Value).isSuccess() == false)
                return new Result(false, "Couldn't do accounting for cancel temporary basal");

            if ((await pump.executeCancelTemporaryBasal()).isSuccess() == false)
            {
                reverseAccounting();
                return new Result(false, "Couldn't cancel temporary basal");
            }

            return new Result(true, "Successfully, returned to basal plan");
        }
        */

        async public Task<Result> setBolus(double pDose, Decision.ACCOUNT pAccount)
        {
            var isAllowed = pump.isCorrectionAllowed(pDose);
            if (isAllowed.isSuccess() == false)
                return isAllowed;

            var result = doBolusAccounting(pDose, pAccount);
            if (result.isSuccess() == false)
                return result;

            result = await pump.executeCorrection(pDose);
            if (result.isSuccess() == false)
            {
                reverseAccounting();
                return new Result(false, "Error executing bolus (" + pDose.Text() + "iu)");
            }

            return new Result(true, "Executed bolus (" + pDose.Text() + "iu)");
        }


        
        async public Task<Result> setTemporaryBasal(double pDosePerHour, int pDuration)
        {
            var basal = this.pump.getTemporaryBasal();
            var maxDosePerHour = (metrics.insulin.basal.planned.dose.Value * 12d * Safety.MAX_PLANNED_BASAL_EXECUTION_FACTOR);
            var dosePerHour = pDosePerHour;
            var duration = pDuration;

            if (dosePerHour > maxDosePerHour)
            {
                dosePerHour = maxDosePerHour;
                Log.i(TAG, "Limited request basal dose from (" + pDosePerHour + "/h) to (" + dosePerHour + "/h)");
            }

            dosePerHour = this.alignBasalDoseToPump(dosePerHour);

            Log.d(TAG, "Mapping basal dosePerHour (" + dosePerHour.Text() + "iu/h)  to pump friendly (" + this.alignBasalDoseToPump(dosePerHour) + ")");

        
            if (duration > Safety.MAX_BASAL_DURATION)
            {
                duration = Safety.MAX_BASAL_DURATION;
                Log.d(TAG, "Limited request basal duration from (" + pDuration + ") to (" + duration + ")");
            }

            duration = (int)this.alignBasalTimeToPump(duration);

            Log.d(TAG, "Mapping basal duration (" + pDuration + "mins)  to pump friendly (" + duration + "mins)");

            if (basal != null && Math.Abs(basal.rate - dosePerHour) < 0.1d && basal.isActiveDuringWholeSlot(this.metrics) && basal.isActiveDuringWholeNextSlot(this.metrics))
                return new Result(true, "No need to change temporary, it is similiar to request");

            if (dosePerHour > 0d && dosePerHour < this.pump.getMinimumBasalDosagePerHour())
                return new Result(true, "Not executing basal, as we are bellow basal capacity of pump with (" + dosePerHour.Text() + "iu/h)");

            if (duration == 0)
                return new Result(true, "Not executing basal, as we are at zero duration");

            var slotDose = dosePerHour / 12d;

            var result = doBasalAccounting(slotDose);
            if (result.isSuccess() == false)
                return result;

            result = await pump.executeBasal(dosePerHour, duration);

            // ERRORR DOSE PER HOUR
            if (result.isSuccess()==false)
            {                
                reverseAccounting();

                return new Result(false, "Error executing temporary basal (" + pDosePerHour.Text() + "iu, " + duration + "mins)");
            }

            return new Result(true, "Executed temporary basal (" + pDosePerHour.Text() + "iu, " + duration + "mins), with slotDose values (" + slotDose.Text() + "iu, " + duration + "mins)");
        }


        private Result doBolusAccounting(double pDose, Decision.ACCOUNT pAccount)
        {
            try
            {
                reverseAccountCB = null;

                switch (pAccount)
                {
                    
                    case Decision.ACCOUNT.BASAL:
                        this.metrics.insulin.basal.dose = (this.metrics.insulin.basal.dose ?? 0d) + pDose;
                        this.metrics.insulin.basal.onboard += pDose;
                        reverseAccountCB = (Metrics x) => { x.insulin.basal.dose -= pDose; x.insulin.basal.onboard -= pDose; };
                        break;
                    
                    case Decision.ACCOUNT.CARB_BOLUS:
                        this.metrics.insulin.carbs.dose = (this.metrics.insulin.carbs.dose ?? 0d) + pDose;
                        this.metrics.insulin.carbs.onboard += pDose;
                        reverseAccountCB = (Metrics x) => { x.insulin.carbs.dose -= pDose; x.insulin.carbs.onboard -= pDose; };
                        break;

                    case Decision.ACCOUNT.USER_BOLUS:
                        this.metrics.insulin.user.dose = (this.metrics.insulin.user.dose ?? 0d) + pDose;
                        this.metrics.insulin.user.onboard += pDose;
                        reverseAccountCB = (Metrics x) => { x.insulin.user.dose -= pDose; x.insulin.user.onboard -= pDose; };
                        break;

                    case Decision.ACCOUNT.CORRECTION_BOLUS:
                        this.metrics.insulin.correction.dose = (this.metrics.insulin.correction.dose ?? 0d) + pDose;
                        this.metrics.insulin.correction.onboard += pDose;
                        reverseAccountCB = (Metrics x) => { x.insulin.correction.dose -= pDose; x.insulin.correction.onboard -= pDose; };
                        break;
                }

                
                if (this.loop.save(this.metrics) == false)
                    return new Result(false, "Couldn't save during accounting for execution planner");

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during bolus accounthing (" + e.Message + ")", e);
                return new Result(false, "Had error during bolus accounthing (" + e.Message + ")");
            }

            return new Result(true);
        }


        private Result doBasalAccounting(double pSlotDose)
        {
            try
            {
                reverseAccountCB = null;

                var delta = this.metrics.insulin.basal.applyChange(pSlotDose, this.metrics.datetime);

                if (delta.HasValue==false)
                    return new Result(false, "Accouting error");

                reverseAccountCB = (x) => { x.insulin.basal.dose -= delta.Value; x.insulin.basal.onboard -= delta.Value; };

                if (this.loop.save(this.metrics) == false)
                    return new Result(false, "Couldn't save during accounting in execution planner");
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during basal accounthing (" + e.Message + ")", e);
                return new Result(false, "Had error during basal accounthing (" + e.Message + ")");
            }

            return new Result(true);
        }

        private Result reverseAccounting()
        {
            try
            {
                if (reverseAccountCB == null)
                    throw new Exception("No reverse account callback");

                reverseAccountCB(this.metrics);

                if (this.loop.save(this.metrics) == false)
                    return new Result(false, "Couldn't save during reverseAccounting in execution planner");

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during reverse accounthing (" + e.Message + ")", e);
                return new Result(false, "Had error during reverse accounthing (" + e.Message + ")");
            }

            return new Result(true);
        }

        public double alignBolusDoseToPump(double pDose)
        {
            var increments = this.pump.getBolusDosageIncrements();

            if (pDose == 0.05d)
            {
                var halt = true;
            }
            return Math.Floor(pDose / increments) * increments;
        }

        public double alignBasalTimeToPump(double pDuration)
        {
            var increments = this.pump.getBasalDurationIncrements();

            return Math.Floor(pDuration / increments) * increments;
        }

        public double alignBasalDoseToPump(double pDose) // per h
        {
            var increments = this.pump.getBasalDosageIncrements();

            return Math.Floor(pDose / increments) * increments;
        }
    }
}