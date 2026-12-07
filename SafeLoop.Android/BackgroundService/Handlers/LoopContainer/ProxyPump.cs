using Android.Content;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    public class ProxyPump : iPump
    {
        public StretchedDose temporaryBasal;
        public StretchedDose eBolus;

        public double? reservoir;
        public double? battery;

        protected Context context;

        public ProxyPump(Context pContext)
        {
            context = pContext;
        }


        public async Task<Result> executeChangeProfile(string pProfile, double pModulation)
        {
            var aapsc = new AAPSCommand(this.context);
            var profile = await aapsc.execute("PROFILE STATUS", new string[] {""}, false);
            if (profile.isSuccess() == false)
                return null;

            aapsc = new AAPSCommand(this.context);
            var list = await aapsc.execute("PROFILE LIST", new string[] { "" }, false);
            if (profile.isSuccess() == false)
                return null;

            var items = list.getMessage().Split("\n");

            string active = null;
            string key = null;
            for (var i = 0; i < items.Length; i++)
            {
                var p = items[i].Substring(2).Trim();
                var expected = NSTreatmentManager.extractProfileFromNSTreatment(profile.getMessage());

                if (p.Equals(expected))
                {
                    active = items[i].Substring(2);
                    key = items[i].Substring(0, 1);
                }
            }

            if (active == null || key == null)
                return new Result(false, "AAPS negotiation error");

            var command = String.Format("PROFILE "+key+" "+(100*pModulation).ToString("##0"));
            var result = await new AAPSCommand(context).execute(command, new string[] { "switch created" }, true);

            return result;
        }

        public async Task<Result> executeBasal(double pDosePerHour, int pDurationInMinutes)        
        {
            var command = String.Format("basal {0:##0.##} {1:##0}", pDosePerHour, pDurationInMinutes);
            var result = await new AAPSCommand(context).execute(command, new string[] { "started successfully" }, true);

            if (result.isSuccess())
            {
                temporaryBasal = new StretchedDose() { duration = pDurationInMinutes, type = StretchedDose.TYPE.TBASAL , datetime = Loop.Loop.getTime()};
                temporaryBasal.setRate(pDosePerHour);
            }

            return result;
        }

        public async Task<Result> executeEBolus(double pDose, int pDurationInMinutes)
        {
            var command = String.Format("extended {0:##0.0#} {1:##0}", pDose, pDurationInMinutes);
            var result = await new AAPSCommand(context).execute(command, new string[] { "started successfully" }, true);

            if (result.isSuccess())
            {
                eBolus = new StretchedDose() { duration = pDurationInMinutes, type = StretchedDose.TYPE.EBOLUS, datetime = Loop.Loop.getTime() };
                eBolus.setAbsolute(pDose);
            }


            return result;
        }


        public async Task<Result> executeBolus(double pDose)
        {
            var command = String.Format("bolus {0:##0.0#}", pDose);
            var result = await new AAPSCommand(context).execute(command, new string[] { "delivered successfully", "Verify real state" }, true);

            return result;
        }

        public async Task<Result> executeCancelTemporaryBasal()
        {
            var command = String.Format("basal stop");
            var result = await new AAPSCommand(context).execute(command, new string[] { "Temp basal canceled" }, true);
            if (result.isSuccess())
                temporaryBasal = null;


            return result;
        }

        public async Task<Result> executeCancelEBolus()
        {
            var command = String.Format("extended stop");
            var result = await new AAPSCommand(context).execute(command, new string[] { "Extended bolus canceled" }, true);

            if (result.isSuccess())
                eBolus = null;

            return result;
        }


        public StretchedDose getEBolus()
        {
            return this.eBolus!=null && this.eBolus.isActive() ? this.eBolus : null;
        }

        public StretchedDose getTemporaryBasal()
        {
            return this.temporaryBasal!=null && this.temporaryBasal.isActive() ? this.temporaryBasal : null;
        }

        public double getBattery()
        {
            return this.battery ?? 0d;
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
            return 15;
        }

        public double getBasalDurationIncrements()
        {
            return 15;
        }

        public double getBolusDosageIncrements()
        {
            return 0.1;
        }

        double iPump.getReservoir()
        {
            return this.reservoir ?? 0d;
        }

        async public Task<Result> executeSetTarget(long pTarget, long pDuration)
        {
            var command = String.Format("TEMPTARGET "+pTarget+" "+pDuration+"m");
            var result = await new AAPSCommand(context).execute(command, new string[] { "Target started success" }, true);

            return result;
        }

        async public Task<Result> executeCancelTarget()
        {
            var command = String.Format("TEMPTARGET STOP");
            var result = await new AAPSCommand(context).execute(command, new string[] { "target cancelled" }, false);

            return result;
        }

        async public Task<Result> executeOpenLoop()
        {
            var command = String.Format("LOOP OPEN");
            var result = await new AAPSCommand(context).execute(command, new string[] { "Open Loop" }, true);

            return result;
        }



        async public Task<Result> executeStopLoop()
        {
            var command = String.Format("LOOP STOP");
            var result = await new AAPSCommand(context).execute(command, new string[] { "disabled" }, true);

            return result;
        }

        async public Task<Result> executeStartLoop()
        {
            var command = String.Format("LOOP START");
            var result = await new AAPSCommand(context).execute(command, new string[] { "Loop has been enabled", "loop is enabled" }, true);

            return result;
        }

        async public Task<Result> executeCarbs(int pCarbs)
        {
            var command = String.Format("CARBS "+pCarbs);
            var result = await new AAPSCommand(context).execute(command, new string[] { "entered successfully", "real state" }, true);

            return result;
        }
    }
}