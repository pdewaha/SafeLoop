using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SafeLoop.Loop;
using static SafeLoop.Loop.ProfileConfiguration;

namespace SafeLoop.BCL
{
    public partial class Profiles : CloudEntity
    {

        public const string DEFAULT_PROFILE = "Profile1";
        public const string TAG = "Profiles";
        public const string DOCUMENT = "Profiles/{session}";

        public string active { get; set; }
        public double modulation { get; set; }

        public Dictionary<string, ProfileConfiguration> profiles { get; set; }

        public Profiles() : base()
        {
            this.modulation = 1;
            //  this.profiles = new Dictionary<string, ProfileConfiguration>();
        }
        public async static Task<Profiles> refreshProfiles()
        {

            var profiles = await CloudEntity.fetch<Profiles>(null, true);

            if (profiles != null)
            {
                Log.d(TAG, "Got new profiles during refresh");
                SL.bus.post<ProfilesUpdate>(new ProfilesUpdate(profiles));
            }   else
                Log.d(TAG, "Got no new profiles during refresh");

            return profiles;
        }

        public void Add(string pName, ProfileConfiguration pConfiguration)
        {
            profiles[pName] = pConfiguration;
        }


        public bool hasProfile(string pName)
        {
            return profiles != null && profiles.ContainsKey(pName);
        }

        public ProfileConfiguration getProfile(string pName=null)
        {
            return profiles[pName??active];
        }

        public async static Task create<T>(string pID = null) where T : Profiles, new()
        {
            if (await CloudEntity.fetch<Profiles>(pID ?? SL.session.getSessionID(), true) != null)
                return;

            var profiles = Profiles.createNew();
            profiles.saveAs<Profiles>(true);
            SL.bus.post<ProfilesUpdate>(new ProfilesUpdate(profiles));

            profiles.saveAs<Profiles>(true);
        }

        public static Profiles createNew()
        {
            var profiles = new Profiles();

            profiles.active = DEFAULT_PROFILE;
            profiles.profiles = new Dictionary<string, ProfileConfiguration>();

            profiles.Add(DEFAULT_PROFILE, ProfileConfiguration.createNew(DEFAULT_PROFILE,
             new ProfileSetting()
             {
                 isf = 120,
                 lowTarget = 90,
                 highTarget = 110,
                 cif = 4,
                 glycogenInflux = 10,
                 carbsPerHour = 25,
                 pumpBasal = 0.1
             }));

            return profiles;
        }
       
        public ProfileConfiguration getConfiguration(string pProfile)
        {
            return getProfile(pProfile);
        }

        public bool haveProfile(string pProfile)
        {
            return this.hasProfile(pProfile);
        }

        public string getActiveProfile()
        {
            return this.active;
        }
        /*
        public StretchedDose getActiveBasal(double pModulation)
        {

            if (hasProfileSetting() == false)
            {
                Log.w(TAG, "Couldn't load profile settings in getActiveBasal()");
                return null;
            }

            var startDate = DateTimeOffset.Now;
            var stopDate = DateTimeOffset.Now.Date.AddHours(startDate.Hour + 1);

            return getProfile(active).getBasalFor(startDate.Hour, pModulation);
            /*
            var basal = getProfileSetting(startDate.Hour).basal;

            while (basal == getProfileSetting(stopDate.Hour).basal && (stopDate - startDate).Hours <= 24)
                stopDate = stopDate.AddHours(1);

            return new DeferredTreatment()
            {
                type = (int)DeferredTreatment.TYPE.BASAL,
                datetime = startDate,
                duration = (long?)(stopDate - startDate).TotalMinutes,
                rate = basal,
            };
            
        }
    */
        public bool haveData()
        {
            return active != null;
        }


    }
}
