using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class VirtualPump : iPump
    {
        private StretchedDose basal;
        public StretchedDose Ebolus;

        private Bolus lastBolus;
        private double reservoir;
        private bool failNextExecution;

        public VirtualPump()
        {
            reservoir = 300d;
        }

        public void failNextExecutionTest()
        {
            failNextExecution = true;
        }

        async public Task<Result> executeBasal(double pDosePerHour, int pDurationInMinutes)
        {
            if (failNextExecution)
            {
                failNextExecution = false;
                return new Result(false);
            }

            basal = new StretchedDose()
            {                
                duration = pDurationInMinutes,
                datetime = Loop.getTime()
            };

            basal.setRate(pDosePerHour);

            return new Result(true);
        }

        async public Task<Result> executeEBolus(double pDosePerHour, int pDurationInMinutes)
        {
            if (failNextExecution)
            {
                failNextExecution = false;
                return new Result(false);
            }

            Ebolus = new StretchedDose()
            {
                duration = pDurationInMinutes,
                datetime = Loop.getTime()
            };

            Ebolus.setAbsolute(pDosePerHour);

            return new Result(true);
        }

        async public Task<Result> executeBolus(double pDose) {

            if (failNextExecution)
            {
                failNextExecution = false;
                return new Result(false);
            }

            this.lastBolus = new Bolus(Loop.getTime(), pDose);
            this.reservoir -= pDose;

            return new Result(true);
        }

        async public Task<Result> executeCancelTemporaryBasal()
        {
            basal = null;

            return new Result(true);
        }

        async public Task<Result> executeCancelEBolus()
        {
            basal = null;

            return new Result(true);
        }

        public double getBasalDosageIncrements()
        {
            return 0.01;
        }

        public double getMinimumBasalDosagePerHour()
        {
            return 0.01;
        }

        public double getMinimumBasalDuration()
        {
            return 60;
        }

        public double getBasalDurationIncrements()
        {
            return 60;
        }

        public double getBolusDosageIncrements()
        {
            return 0.1;
        }

        public void readingTick()
        {

            this.reservoir -= basal!=null ? basal.absolute / 12d : 0;

        }

        public double getBattery()
        {
            return 1;
        }

        public StretchedDose getTemporaryBasal()
        {
            return basal!=null && basal.isActive() ? basal : null;
        }


        public StretchedDose getEBolus()
        {
            return Ebolus!=null && Ebolus.isActive() ? Ebolus :null ;
        }


        public double getReservoir()
        {
            throw new NotImplementedException();
        }


        async public Task<bool> setProfile(string pProfile, double pModulation)
        {
            return true;
        }

        async public Task<Result> executeChangeProfile(string pProfile, double pModulation)
        {
            return new Result(true);
        }

        public Task<Result> executeSetTarget(long pTarget, long pDuration)
        {
            throw new NotImplementedException();
        }

        public Task<Result> executeCancelTarget()
        {
            throw new NotImplementedException();
        }
        public Task<Result> executeOpenLoop()
        {
            throw new NotImplementedException();
        }
        public Task<Result> executeStopLoop()
        {
            throw new NotImplementedException();
        }

        public Task<Result> executeStartLoop()
        {
            throw new NotImplementedException();
        }

        public Task<Result> executeCarbs(int pCarbs)
        {
            throw new NotImplementedException();
        }
    }
}
