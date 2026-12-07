using System;
using System.Linq;


namespace SafeLoop.BCL
{
    public class Settings : module
    {

        public Settings(SL pSL) : base(pSL)
        {
        }


#if UAT
        public const bool DEBUG = true;
        public const string UAT_NIGHTSCOUT_IMPORT_URL = "https://your-nightscout-uat.example.com";
        public const string UAT_NIGHTSCOUT_URL = "https://your-nightscout.example.com";
        public const string UAT_NIGHTSCOUT_SECRET = "YOUR_NIGHTSCOUT_API_SECRET";
        //public const string SETTING_UAT_RELAY_ENTRIES_UPLOAD = "/api/v1/entries.json";
        //public const bool SETTING_UAT_RELAY_MODE = false;
        public const bool SETTING_DEFAULT_UAT_MODE = true;
        public const string SETTING_UAT_PHONE_NUMBER = "";
        public const string SETTING_UAT_BLUETOOTH_RECEIVER = "00:00:00:00:00:00";
        public const double AAPS_COMMAND_TIMEOUTS = 60;
        public const double AAPS_COMMAND_STALE = 30;
        
        public const double SETTING_RECOMMENDATION_IOB_THRESHOLD = 0.2;
        public const bool SETTING_DEFAULT_DEBUG_LOGGING = true;
        public const bool SETTING_DEFAULT_FABRIC = true;
        public const string SETTING_DEFAULT_AAPS_PHONENUMBER = "";
        public const bool SETTING_DEFAULT_USER_PRESENT_FEATURE = false;
        public const bool SETTING_DEFAULT_START_ONBOOT_ENABLED = true;
        public const bool SETTING_DEFAULT_POLLING_ENABLED = false;
        public const string SETTING_NS_DEFAULT_URL = "https://your-nightscout.example.com";
        public const string SETTING_NS_DEFAULT_NS_SECRET = "YOUR_NIGHTSCOUT_API_SECRET";
        public const int SETTING_DEFAULT_MAXIMUM_CARBS = 60;
        public const bool DEBUG_FORCE_FETCHER_UPDATE = true;

#else

        public const bool DEBUG = false;
        public const double AAPS_COMMAND_TIMEOUTS = 240;
        public const double AAPS_COMMAND_STALE = 60;
         
        public const double SETTING_RECOMMENDATION_IOB_THRESHOLD = 0.2;
        public const bool SETTING_DEFAULT_DEBUG_LOGGING = false;
        public const bool SETTING_DEFAULT_FABRIC = true;
        public const string SETTING_DEFAULT_AAPS_PHONENUMBER = null;
        public const bool SETTING_DEFAULT_USER_PRESENT_FEATURE = false;
        public const bool SETTING_DEFAULT_START_ONBOOT_ENABLED = true;
        public const bool SETTING_DEFAULT_POLLING_ENABLED = false;
        public const string SETTING_NS_DEFAULT_URL = null;
        public const string SETTING_NS_DEFAULT_NS_SECRET = null;
        public const int SETTING_DEFAULT_MAXIMUM_CARBS = 100;
        public const bool DEBUG_FORCE_FETCHER_UPDATE = DEBUG;

#endif


        public const int SETTING_PROFILE_NIGHTSCOUT_FETCH_INTERVAL = 1; // hours        
        public const int BACKGROUND_WAKE_INTERVAL = 25;
        public const int NS_POLL_INTERVAL = 300;
        public const int NS_POLL_GRACE_TIME_BEFORE_POLL = 15;
        public const int NS_MISSED_READING_POLL_INTERVAL = 30;
        public const int ALARM_INTERVAL = 35;

        public const int EXECUTION_TIMEOUT = 30;

        public const bool LOW_WARNING_DEFAULT = true;
        public const bool LOW_ALERT_DEFAULT = true;

        public const bool HIGH_WARNING_DEFAULT = false;
        public const bool HIGH_ALERT_DEFAULT = false;

        public const bool SETTING_RECEIVE_ALL_EVENTS = false;
        public const long DATAPOINT_INTERVAL = 5; //mins
        public const long WAKELOCK_TIMEOUT = 180000;

        public const bool SETTING_MASTER_MODE = false;
        public const bool SETTING_TEACHER_MODE = false;

        public const int BLUETOOTH_SOCKET_TIMEOUT = 3500;
        public const int AUTO_CANCEL_SUCCESSFUL_NOTIFICATION = 5000;

        public const int SETTING_DEFAULT_LOW_BG_WARNING = 80;
        public const int SETTING_DEFAULT_LOW_BG_ALERT = 70;
        public const int SETTING_DEFAULT_HIGH_BG_WARNING = 150;
        public const int SETTING_DEFAULT_HIGH_BG_ALERT = 170;



        public const double MINIMUM_IU_FOR_RECOMMENDATION = 0.1;


        public const string NS_TREATMENT_PROPERTY = "safeloop";

        public const bool SAFE_NO_FLEXIBILITY_WITH_STALE_DATA = false;

        public const int SAFETY_LAST_COMMAND_FILTER_TTL = 30; //s
        public const double SAFETY_MAXIMUM_INSULIN = 2;

        public const int MINIMUM_TARGET_DURATION = 30;

        public const double SAFETY_DEFAULT_PROMPT_ON_BOLUS_HIGHER_THAN = 0.5;
        public const long SETTING_INSULIN_PEAKTIME = 55;

        public const double HARD_MAX_QUICK_BOLUS_AMOUNT = 1;
        public const int SAFETY_MINIMUM_CALCULATOR_TARGET = 80;
        public const int SAFETY_MINIMUM_CALCULATOR_ISF = 75;
        public const int SAFETY_MINIMUM_CALCULATOR_CF = 5;
        public const int SAFETY_MINIMUM_REQUIRED_DATA_AGE = 30;

        
        // General therapy settings

        public const int PHONE_BATTERY_LOW_WARNING = 25;
        public const int PHONE_BATTERY_LOW_ALERT = 10;

        public const int PUMP_BATTERY_LOW_WARNING = 25;
        public const int PUMP_BATTERY_LOW_ALERT = 15;

        public const int PUMP_IAGE_WARNING = (6 * 24) - 16;
        public const int PUMP_IAGE_ALERT = (6 * 24) - 8;

        public const int PUMP_CAGE_WARNING = (3 * 24) - 16;
        public const int PUMP_CAGE_ALERT = (3 * 24) - 8;

        public const int PUMP_SAGE_WARNING = (10 * 24) - 24;
        public const int PUMP_SAGE_ALERT = (10 * 24) - 18;

        public const int PUMP_RESERVOIR_WARNING = 15;
        public const int PUMP_RESERVOIR_ALERT = 8;

        //        public const string APP_ID = "1019532731723";

        public const int PROGRESS_YELLOW_MODE = 330; //s 
        public const int PROGRESS_RED_MODE = 630; //s 

        public const string BROADCASTCHANNEL_CLOUD_UPDATE = "com.insulinBot.app.BackgroundService.cloudUpdate";
        public const string BROADCASTCHANNEL_FETCHER_UPDATE = "com.insulinBot.app.BackgroundService.fetcherupdate";
        public const string BROADCASTCHANNEL_DATA_UPDATE = "com.insulinBot.app.BackgroundService.dataupdate";
        public const string BROADCASTCHANNEL_EVENT_UPDATE = "com.insulinBot.app.BackgroundService.eventupdate";
        public const string BROADCASTCHANNEL_SYNC_UPDATE = "com.insulinBot.app.BackgroundService.syncupdate";
        public const string BROADCASTCHANNEL_AAPS_BUSY = "com.insulinBot.app.BackgroundService.aaps.busy";
        public const string BROADCASTCHANNEL_AAPS_RESULT = "com.insulinBot.app.BackgroundService.aaps.result";
        public const string BROADCASTCHANNEL_AAPS_SERVICEPROGRESS = "com.insulinBot.app.BackgroundService.aaps.serviceprogress";

        public const string NS_TREATMENT_URL = "/api/v1/treatments";
        public const string NS_FOOD_URL = "/api/v1/food";
        public const string NS_PROFILE_URL = "/api/v1/profile/current";
        public const string NS_DEVICESTATUS_URL = "/api/v1/devicestatus";
        public const string NS_DATAPOINTS_URL = "/api/v1/entries?count=144";
        public const string NS_PROPERTIES_URL = "/api/v2/properties/upbat,openaps,iob,cob,cage,pump,direction,sage,iage,delta,basal,bgnow";

        public const int NS_AMOUNT_TREATMENTS_TO_GET = 60;


        public const int DATAAGE_DEAD_TIME = (60 * 15) + 30;
        public const int DATAAGE_ALERT_TIME = (60 * 10) + 30;
        public const int DATAAGE_WARNING_TIME = (60 * 5) + 30;

        public const int INSTRUCTION_STOP_ALL_DEFAULT_DURATION = 60;
        public const int AAPS_SANITY_CHECK_INTERVAL = 5000;

        public const int DATA_STALE_LIMIT = 360;


        public const int LOG_TURNOVER_LIMIT = 200;
        public const int LOG_TURNOVER_CUTSIZE = 50;

        public const int DASHBOARD_AGECLOCK_UPDATE_INTERVAL = 3000;

        public bool inTeacherMode()
        {
            return core.storageInstance.getBoolValue(Storage.SETTING_TEACHER_MODE, Settings.SETTING_TEACHER_MODE);
        }

        public virtual bool haveCellular()
        {
            return false;
        }

        public string getNightscoutImportURL()
        {
#if UAT
            return Settings.UAT_NIGHTSCOUT_IMPORT_URL;
#endif
            return getNightscoutURL();
        }

        public string getNightscoutURL(string pSuffix=null)
        {
#if UAT
            return Settings.UAT_NIGHTSCOUT_URL + ( pSuffix ?? "");
#endif

            return SL.storage.getString(Storage.SETTING_NS_URL, Settings.SETTING_NS_DEFAULT_URL) + ( pSuffix ?? "");
        }

        public string getNightscoutSecret()
        {
            
#if UAT
                return Settings.UAT_NIGHTSCOUT_SECRET;
#endif

            return core.storageInstance.getString(Storage.SETTING_NS_SECRET, Settings.SETTING_NS_DEFAULT_NS_SECRET);
        }


        public string getAAPSPhoneNumber()
        {
#if UAT
                return Settings.SETTING_UAT_PHONE_NUMBER.Replace(" ", String.Empty);
#endif

            return CloudSettings.get<CloudSettings>().aapsNumber;
        }

        public bool haveWorkingNightscout()
        {
#if UAT
            return true;
#endif
            return CloudSettings.get<CloudSettings>().nightscoutWorking;
        }


     
        public virtual bool haveSMS()
        {

            string number = null;

#if UAT
            return true;
            //number = SL.storage.getString(Storage.SETTING_AAPS_PHONENUMBER, Settings.SETTING_UAT_PHONE_NUMBER);
#else

            //number = SL.storage.getString(Storage.SETTING_AAPS_PHONENUMBER, Settings.SETTING_DEFAULT_AAPS_PHONENUMBER);
            number = CloudSettings.get<CloudSettings>().aapsNumber;
#endif

            return  number != null && number.Length > 6;

        }

        public bool debugging()
        {
            return SL.storage.getBoolValue(Storage.SETTING_DEBUG_LOGGING, Settings.SETTING_DEFAULT_DEBUG_LOGGING);
        }

        public virtual bool haveInternet()
        {
            return true;
        }
    }
}