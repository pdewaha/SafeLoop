using SafeLoop.Common;
using System;
using System.Collections.Generic;

namespace SafeLoop.Loop
{
    public class ProfileConfiguration
    {
        public const string TAG = "ProfileConfiguration";

        //DateTime ts { get; set; }
        public string profileName { get; set; }

        public Dictionary<string, ProfileSetting> settings { get; set; }

        public ProfileConfiguration()
        {
            //  settings = new Dictionary<long, ProfileSetting>();
        }

        public string getName()
        {
            return profileName;
        }

        public void Add(string pHour, ProfileSetting pSetting)
        {
            settings.Add(pHour, pSetting);
        }


        public ProfileSetting getSettingFor(string pHour, double pModulation)
        {
            var template = getRawSettingFor(pHour);
            var result = new ProfileSetting();

            CommonUtils.copyObject<ProfileSetting>(template, result);

            result.modulation = pModulation;
            result.glycogenInflux = result.glycogenInflux * pModulation;
            result.pumpBasal = result.pumpBasal * pModulation;

            return result;
        }

        public ProfileSetting getRawSettingFor(string pHour)
        {
            return settings[pHour];
        }

        
        public StretchedDose getBasalFor(int pHour, double pModulation)
        {
            var setting = getSettingFor(pHour.ToString(), pModulation);

            long start = pHour, stop = pHour;

            while (start > 0 && getSettingFor((start - 1).ToString(), pModulation).pumpBasal.Equals(setting.pumpBasal))
                start--;

            while (stop + 1 < 24 && getSettingFor((stop + 1).ToString(), pModulation).pumpBasal.Equals(setting.pumpBasal))
                stop++;

            var result = new StretchedDose()
            {
                type = (int)StretchedDose.TYPE.BASAL,
                duration = (stop - start + 1) * 60,
                datetime = DateTimeOffset.Now.Date.AddHours(start)
            };

            result.setRate(setting.pumpBasal);

            return result;
        }

        public static ProfileConfiguration createNew(string pName, ProfileSetting pTemplate=null)
        {
            var result = new ProfileConfiguration();
            result.profileName = pName;
            result.settings = new Dictionary<string, ProfileSetting>();

            for (var i = 0; i < 24; i++)
            {
                result.Add(i.ToString(), pTemplate ?? new ProfileSetting());
            }

            return result;
        }
    }
}