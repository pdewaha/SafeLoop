using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class SafePump : iPump
    {
        private iPump pump;
        private Dictionary<DateTimeOffset, double> bolusLog;
        private Dictionary<DateTimeOffset, double> correctionLog;

        public SafePump (iPump pRealPump)
        {
            pump = pRealPump;
            bolusLog = new Dictionary<DateTimeOffset, double>();
            correctionLog = new Dictionary<DateTimeOffset, double>();
        }

        public iPump getRealPump()
        {
            return this.pump;
        }

        public async Task<Result> executeChangeProfile(string pProfile, double pModulation)
        {
            if (pModulation > Safety.LIMIT_PROFILE_MODULATION)
                return new Result(false, "Profile modulation limit ("+ Safety.LIMIT_PROFILE_MODULATION.Text()+"x) reached");

            return await pump.executeChangeProfile(pProfile, pModulation);
        }

        public async Task<Result> executeBasal(double pDosePerHour, int pDurationInMinutes)
        {

            if (pDosePerHour > Safety.LIMIT_BASAL_PER_HOUR)
                return new Result(false, "Basal rate limit (" + Safety.LIMIT_BASAL_PER_HOUR.Text() + "ui/h) reached");


            return await pump.executeBasal(pDosePerHour, pDurationInMinutes);            
        }

        public async Task<Result> executeEBolus(double pDose, int pDurationInMinutes)
        {
            if ((60*pDose/(double)pDurationInMinutes) > Safety.LIMIT_EBOLUS_PER_HOUR)
                return new Result(false, "Ebolus rate limit (" + Safety.LIMIT_EBOLUS_PER_HOUR.Text() + "ui/h) reached");

            return await pump.executeEBolus(pDose, pDurationInMinutes);            
        }

        public Result isBolusAllowed(double pDose)
        {
            return this.isAllowed(pDose, this.bolusLog);
        }

        public Result isCorrectionAllowed(double pDose)
        {
            return this.isAllowed(pDose, this.correctionLog);
        }

        private Result isAllowed(double pDose, Dictionary<DateTimeOffset, double> pFilterLog)
        {
            if (pDose > Safety.LIMIT_BOLUS)
                return new Result(false, "Bolus dose limit (" + Safety.LIMIT_BOLUS.Text() + "iu) reached");

            if (pFilterLog.Where(x => x.Key > Loop.getTime().AddMinutes(-10)).Sum(x => x.Value) + pDose > Safety.LIMIT_BOLUS_DOSE_OVER_10MINS)
                return new Result(false, "Bolus dose over 10mins breached (" + Safety.LIMIT_BOLUS_DOSE_OVER_10MINS.Text() + "iu)");

            if (pFilterLog.Where(x => x.Key > Loop.getTime().AddMinutes(-Safety.LIMIT_BOLUS_FREQUENCY)).Count() > 0)
                return new Result(false, "Max bolus frequency breached (" + Safety.LIMIT_BOLUS_FREQUENCY.Text() + "mins) breached");

            return new Result(true);
        }

        public async Task<Result> executeCorrection(double pDose)
        {
            return await executeBolus(pDose, this.correctionLog);
        }

        public async Task<Result> executeBolus(double pDose)
        {
            return await executeBolus(pDose, this.bolusLog);
        }

        private async Task<Result> executeBolus(double pDose, Dictionary<DateTimeOffset, double> pFilterLog)
        {

            var allowed = this.isAllowed(pDose, pFilterLog);
            if (allowed.isSuccess() == false)
                return allowed;

            var result = await pump.executeBolus(pDose);

            if (result.isSuccess())
                pFilterLog.Add(Loop.getTime(), pDose);

            return result;
        }

        public async Task<Result> executeCancelTemporaryBasal()
        {
            return await pump.executeCancelTemporaryBasal();
        }

        public async Task<Result> executeCancelEBolus()
        {
            return await pump.executeCancelEBolus();
        }


        public StretchedDose getEBolus()
        {
            return pump.getEBolus();
        }

        public StretchedDose getTemporaryBasal()
        {
            return pump.getTemporaryBasal();
        }

        public double getBattery()
        {
            return pump.getBattery();
        }

        public double getBasalDosageIncrements()
        {
            return pump.getBasalDosageIncrements();
        }

        public double getMinimumBasalDosagePerHour()
        {
            return pump.getMinimumBasalDosagePerHour();
        }

        public double getMinimumBasalDuration()
        {
            return pump.getMinimumBasalDosagePerHour();
        }

        public double getBasalDurationIncrements()
        {
            return pump.getBasalDurationIncrements();
        }

        public double getBolusDosageIncrements()
        {
            return pump.getBolusDosageIncrements();
        }

        double iPump.getReservoir()
        {
            return pump.getReservoir();
        }

        async public Task<Result> executeSetTarget(long pTarget, long pDuration)
        {
            if (pTarget < Safety.LIMIT_LOWER_TARGET)
                return new Result(false, "Target lower limit (" + Safety.LIMIT_LOWER_TARGET.Text() + ") reached");

            return await pump.executeSetTarget(pTarget, pDuration);
        }

        async public Task<Result> executeCancelTarget()
        {
            return await pump.executeCancelTarget();
        }
        async public Task<Result> executeOpenLoop()
        {
            return await pump.executeOpenLoop();
        }

        async public Task<Result> executeStopLoop()
        {
            return await pump.executeStopLoop();
        }

        async public Task<Result> executeStartLoop()
        {
            return await pump.executeStartLoop();
        }

        async public Task<Result> executeCarbs(int pCarbs)
        {
            return await pump.executeCarbs(pCarbs);
        }
    }
}
