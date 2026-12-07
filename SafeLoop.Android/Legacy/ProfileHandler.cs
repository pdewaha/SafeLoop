using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SafeLoop.BCL;
 
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;

namespace SafeLoop.Droid.Background
{
    public class ProfileHandler : AAPSHandler
    {
        public const string TAG = "ProfileHandler";

        private BCL.Profiles profiles;

        public ProfileHandler(ifContext pContext) : base(pContext)
        {
  
        }

        public BCL.Profiles getResult()
        {
            return profiles;
        }

        public bool execute(SafeLoop.BCL.Nightscout.Profiles pProfiles, string pActive)
        {
            try
            {
                var profiles = Profiles.createNew();

                if (pProfiles.DefaultProfile == null || pProfiles.Store == null)
                {
                    Log.c(TAG, "Received profiles, but data incomplete");
                    return false;
                }

                profiles.active = NSTreatmentManager.extractProfileFromNSTreatment(pActive ?? pProfiles.DefaultProfile);
                // profiles.modulation = pModulation;

                foreach (var item in pProfiles.Store)
                {
                    var profile = configureProfileConfiguration(item.Key, item.Value);
                    profiles.Add(item.Key, profile);
                }

                if (profiles.saveAs<BCL.Profiles>(true) == false)
                {
                    Log.c(TAG, "Couldn't save profiles in local/cloud");
                    return false;
                }

                SL.bus.post<ProfilesUpdate>(new ProfilesUpdate(profiles));

                Log.c(TAG, string.Format("Received {0} profiles", pProfiles.Store.Count));

                return true;

            } catch (Exception e)
            {
                Log.c(TAG, "Couldn't import profiles", e.ToString());
            }

            return false;
        }

        public bool shortcutImport(SafeLoop.BCL.Nightscout.Profile pProfiles, string pActive)
        {
            try
            {
                var profiles = Profiles.createNew();

                profiles.active = pActive;

                var profile = configureProfileConfiguration(pActive, pProfiles);
                profiles.Add(pActive, profile);

                if (profiles.saveAs<BCL.Profiles>(true) == false)
                {
                    Log.c(TAG, "Couldn't save profiles in local/cloud");
                    return false;
                }

                SL.bus.post<ProfilesUpdate>(new ProfilesUpdate(profiles));

                Log.c(TAG, string.Format("Imported profile (" + pActive + ")"));

                return true;
            }
            catch (Exception e)
            {
                Log.c(TAG, "Error during profile importing (" + e.Message + ")", e.ToString());
            }

            return false;
        }

        private ProfileConfiguration configureProfileConfiguration(string pName, BCL.Nightscout.Profile pNSProfile)
        {
            var result = ProfileConfiguration.createNew(pName);

            for (var i = 0; i < 24; i++)
            {
                var setting = result.getRawSettingFor(i.ToString());

                setting.carbsPerHour = Convert.ToDouble(pNSProfile.CarbsHr);
                setting.isf = findValueForHour(i, pNSProfile.Sens);
                //setting.carbRatio = findValueForHour(i, pNSProfile.Carbratio);
                setting.pumpBasal = findValueForHour(i, pNSProfile.Basal);
                setting.highTarget = findValueForHour(i, pNSProfile.TargetHigh);
                setting.lowTarget = findValueForHour(i, pNSProfile.TargetLow);

                result.getRawSettingFor(((i+1)%24).ToString()).glycogenInflux  = setting.pumpBasal * setting.isf; 
                //setting.glycogenInflux = setting.pumpBasal * setting.isf;
                setting.cif = setting.isf / findValueForHour(i, pNSProfile.Carbratio);
            }

            return result;
        }

        private double findValueForHour(int pHour, List<BCL.Nightscout.TimeElement> pElements)
        {

            double? last = null;

            if (pElements.Count == 0)
                throw new Exception("No values given to base calculations on");

            foreach (var item in pElements)
            {
                var timeItems = item.Time.Split(':');

                if (timeItems.Length != 2)
                {
                    continue;
                }

                var hour = Convert.ToInt32(timeItems[0]);
                var value = Convert.ToDouble(item.Value);

                if (pHour == hour)
                {
                    return value;
                }

                if (pHour < hour)
                {
                    if (last.HasValue == false)
                        throw new Exception("No value found with this timeframe");

                    return last.Value;
                }

                last = value;
            }

            return last.Value;
        }
    }
}
