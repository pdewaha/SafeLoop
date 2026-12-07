using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static SafeLoop.BCL.Status;
using static SafeLoop.Loop.ProfileConfiguration;

namespace SafeLoop.Droid.Background
{
    public class StatusHandler 
    {
        public const string TAG = "StatusHandler";
        protected Loop.ProfileConfiguration profile;
        protected Configuration configuration;
        protected CloudSettings cSettings;
        protected iPump pump;
        protected ProfileSetting profileSetting;
        protected Status status;
        protected Loop.Metrics metrics;
        protected Loop.LoopRunner loopRunner;

        public StatusHandler(CloudSettings pCloudsettings, Configuration pLoopConfiguration, Loop.ProfileConfiguration pProfile, iPump pPump, LoopRunner pLoopRunner)
        {
            profile = pProfile;
            configuration = pLoopConfiguration;
            cSettings = pCloudsettings;
            pump = pPump;
            loopRunner = pLoopRunner;
            profileSetting = profile.getSettingFor(DateTimeOffset.Now.Hour.ToString(), this.configuration.profile.getModulation());
        }

        public bool execute(Metrics pMetrics)
        {
            try
            {
                Log.d(TAG, "Received metric for status building (" + pMetrics.index + ")");

                var loop = this.loopRunner.getLoop();

                metrics = pMetrics;
                
                status = new Status();

                status.setID(pMetrics.index);
                status.bg = (long?) pMetrics.BG;
                status.delta = (long?) pMetrics.delta;
                status.datetime = pMetrics.datetime;
                status.metrics = pMetrics;
                status.profileSettings = this.profileSetting;
                status.profile = configuration.profile;
                status.status = this.configuration.status;
                status.peripherals = evalPeripherals();
                status.target = evalTarget();
                status.basal = evalBasal();
                status.eBolus = pump.getEBolus();
                status.lastBolus = evalLastBolus();
                status.lastCarb = evalLastCarbs();                
                status.series = evalSeries(pMetrics, loop);
                status.conclusion = evalLoopResult(pMetrics, loop);


                if (status.saveAs<Status>(true) == false)
                {
                    Log.e(TAG, "Couldn't save status (" + status.index + ")");
                    return false;
                }
                else
                    Log.c(TAG, "Status ("+status.index+") apparently saved on cloud");



            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during evaluation of status handler  (" + e.Message + ")", e);
                return false;
            }

            return true;
        }

        public Status getStatus()
        {
            return status;
        }

        private Peripherals evalPeripherals()
        {
            var result = new Peripherals();

            result.iReservoir = this.pump.getReservoir();
            result.pumpBattery = this.pump.getBattery();
            var bm = Android.App.Application.Context.GetSystemService(Android.Content.Context.BatteryService) as Android.OS.BatteryManager;
            int bmPct = bm != null ? bm.GetIntProperty((int)Android.OS.BatteryProperty.Capacity) : -1;
            result.phoneBattery = (bmPct >= 0 && bmPct <= 100) ? bmPct / 100.0 : -1.0;

            result.iage = TreatmentAnalyser.getAgeInMinutes(EventCartridgeChange.TAG, this.status.getDate().AddMinutes(Settings.DATAPOINT_INTERVAL));
            result.cage = TreatmentAnalyser.getAgeInMinutes(EventPumpSiteChange.TAG, this.status.getDate().AddMinutes(Settings.DATAPOINT_INTERVAL));
            result.sage = TreatmentAnalyser.getAgeInMinutes(EventCGMChange.TAG, this.status.getDate().AddMinutes(Settings.DATAPOINT_INTERVAL));
            result.bage = TreatmentAnalyser.getAgeInMinutes(EventPumpBatteryChange.TAG, this.status.getDate().AddMinutes(Settings.DATAPOINT_INTERVAL));

            return result;
        }

        private StretchedDose evalBasal()
        {
            var tempBasal = this.pump.getTemporaryBasal();

            if (tempBasal != null && tempBasal.isActive())
                return tempBasal;

            return this.profile.getBasalFor(DateTimeOffset.UtcNow.ToLocalTime().Hour, this.configuration.profile.getModulation());
        }

        private Bolus evalLastBolus()
        {
            // Not correct, reeturns only one in the slot, maybe use events to find
            return TreatmentAnalyser.calculateLastBolus(this.status.datetime.AddMinutes(Settings.DATAPOINT_INTERVAL));
        }
        private Carb evalLastCarbs()
        {
            // Not correct, reeturns only one in the slot
            return TreatmentAnalyser.calculateLastCarbs(this.status.datetime.AddMinutes(Settings.DATAPOINT_INTERVAL));
        }

        private Target evalTarget()
        {
            if (this.cSettings.target != null && (this.cSettings.target.type.Equals(Target.TYPE.PROFILE) || this.cSettings.target.isActive()))
                return this.cSettings.target;
            else
                return new Target() { high = this.metrics.features.highTarget, low = this.metrics.features.lowTarget, type = (int)Target.TYPE.PROFILE };
        }
          
        private LoopResult evalLoopResult(Metrics pMetrics, Loop.Loop pLoop)
        {
            return pLoop.getResult();
        }

        private CompactSeries evalSeries(Metrics pMetrics, Loop.Loop pLoop)        
        {
            return this.loopRunner.getLoop().getCompactSeries(pMetrics, 3 * 12, 3 * 12);            
        }
        
    }
}