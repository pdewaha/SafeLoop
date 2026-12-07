using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class CloudSettings : CloudEntity
    {
        public const string TAG = "CloudSettings";
        public const string DOCUMENT = "CloudSettings/{session}";
        public bool nightscoutSync { get; set; }
        public string nightscoutURL { get; set; }
        public string nightscoutSecret { get; set; }
        public bool nightscoutWorking { get; set; }
        public Device aapReceptionDevice { get; set; }

        public string masterDeviceID { get; set; }
        public string aapsNumber { get; set; }

        public bool playSoundOnBolus { get; set; }

        public long maximumCarbs { get; set; }

        public long bgHighAlert { get; set; }

        public long bgHighWarning { get; set; }

        public long bgLowWarning { get; set; }

        public long bgLowAlert { get; set; }


        public double quickBolusDose { get; set; }

  //      public long insulinPeakTime { get; set; }

        public double safetyPromptOnHighBolus { get; set; }

        public DateTimeOffset? lowSilenced { get; set; }
        public DateTimeOffset? highSilenced { get; set; }

        public SafeLoop.Loop.Configuration loopConfiguration { get; set; }

        public Target target;

        public CloudSettings()
        {

            nightscoutSync = false;
            playSoundOnBolus = false;

            masterDeviceID = SL.storage.getDeviceID();
            maximumCarbs = BCL.Settings.SETTING_DEFAULT_MAXIMUM_CARBS;
            bgHighAlert = BCL.Settings.SETTING_DEFAULT_HIGH_BG_ALERT;
            bgHighWarning = BCL.Settings.SETTING_DEFAULT_HIGH_BG_WARNING;
            bgLowWarning = BCL.Settings.SETTING_DEFAULT_LOW_BG_WARNING;
            bgLowAlert = BCL.Settings.SETTING_DEFAULT_LOW_BG_ALERT;
            safetyPromptOnHighBolus = BCL.Settings.SAFETY_DEFAULT_PROMPT_ON_BOLUS_HIGHER_THAN;
       //     insulinPeakTime = BCL.Settings.SETTING_INSULIN_PEAKTIME;
            this.loopConfiguration = Configuration.getDefault();
        }

        public override bool saveAs<T>(bool pSyncCloud = false) 
        {
            if (base.saveAs<T>(pSyncCloud) == false)
                return false;

            SL.bus.post<CloudSettingsUpdate>(new CloudSettingsUpdate(this));

            return true;
        }
    }
}
