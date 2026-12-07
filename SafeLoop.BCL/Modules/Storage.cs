using System;

namespace SafeLoop.BCL
{
    abstract public class Storage : module
    {

        public const string DEVICE_ID = "deviceid";

        public const string TIP_TRACKER = "tipTrker";

        public const string TRACK_ID = "trackKey";

        public const string AGREED_TO_TERMS = "aTt";
        public const string SETUP_FINALIZED = "stpfin";
        public const string SESSION_ID = "sessID";
        public const string SESSION_INITED = "sessionInited";
        public const string SETTING_TEACHER_MODE = "teacherMode";
        public const string SETTING_MASTER_MODE = "masterMode";
        public const string SETTING_ADVANCED_AAPS_MODE= "advdAAPSMode";
        public const string SETTING_NIGHTSCOUT_WORKING = "nsWorking";

        public const string LAST_AAPS_EVENT = "lastAAPSevent";

        public const string LAST_PLATFORM_STATE = "lastPlatformState";
        public const string SETTING_POLLING_ENABLED = "pollEnabled";

        public const string SETTING_REMOTE_AAPS_BLUETOOTH_ADDRESS = "appsBLadr";

        public const string SETTING_UAT_RELAY_MODE = "uatRelayMode";
        public const string SETTING_UAT_TEST_MODE = "uatMode";
        public const string SETTING_RECOMMENDATION_IOB_THRESHOLD = "iuCalcReciobThreshold";


        public const string SETTING_FABRIC = "fabric";
        public const string SETTING_DEBUG_LOGGING = "debugLogging";
        public const string SETTING_BLUETOOTH_ENABLED = "btEnabled";
        public const string SETTING_AAPS_PHONENUMBER = "aapsPhonenumber";
        public const string SETTING_SIMULATE_INTERACTION = "simulateInteraction";
        public const string SETTING_USER_PRESENT_FEATURE = "userPresentFeature";
        public const string SETTING_START_ONBOOT_ENABLED = "startOnBoot";
        public const string SETTING_NS_URL = "nsURL";
        public const string SETTING_NS_SECRET = "nsSecret";
        public const string SETTING_USERNAME = "uName";

        public const string LAST_EVENT_ID_SPOOLED = "lastSpooledEventID";
        public const string ALARM_LAST_ACTION = "alarmLastAction";
        public const string ALARM_NEXT_ACTION = "alarmNextAction";

        public const string STORAGE_LAST_PROFILE_FETCH = "lastProfileFetch";

        public const string STORAGE_LAST_TUNING_VISIT = "lastTuningVisit";
        public const string STORAGE_LAST_EVENT_VISIT = "lastEventVisit";
        public const string STORAGE_UNREAD_EVENT = "unreadEventCounts";

        public const string STORAGE_STATUS_ID = "statudI";
        public const string STORAGE_DATA_DATE = "NSTimestamp";
        //        public const string STORAGE_DATA_DATE_CONSUMED = "NSTimestampConsumed";

        public const string STORAGE_FETCH_TS = "SyncTS";

        public const string PHONE_BATTERY_LOW_WARNING = "phoneblw";
        public const string PHONE_BATTERY_LOW_ALERT = "phonebla";

        public const string PUMP_BATTERY_LOW_WARNING = "pumpblw";
        public const string PUMP_BATTERY_LOW_ALERT = "pumpbla";

        public const string PUMP_IAGE_WARNING = "pumpiage";
        public const string PUMP_IAGE_ALERT = "pumpiage";

        public const string PUMP_SAGE_WARNING = "pumpsage";
        public const string PUMP_SAGE_ALERT = "pumpsage";

        public const string PUMP_CAGE_WARNING = "pumpcage";
        public const string PUMP_CAGE_ALERT = "pumpcage";


        public const string PUMP_RESERVOIR_WARNING = "pumpreservoir";
        public const string PUMP_RESERVOIR_ALERT = "pumpreservoir";

        public const string HASH_CODE_STATUS = "statusHashFilter";
        public const string HASH_CODE_PROFILES = "profileHashFilter";
        public const string HASH_CODE_TREATMENTS = "treatmentsHashFilter";
        public const string HASH_CODE_FOOD = "foodHashFilter";

        public const string ACTUAL_PROFILE = "actualProfile";
        public const string LAST_TREATMENT_FETCH = "lasttreatmentFetch";
        public const string LAST_FOOD_FETCH = "lastFoodFetch";
        public const string LAST_PROFILE_FETCH = "lastProfileFetch";

        public const string LAST_SEEN_EVENT_ID = "lasteventid";
        public const string LAST_SEEN_DEVICE_STATUS = "lastdevicestatus";

        public const string DATAMASTER_LAST_SGV_MILLS = "dmLastSGVMills";

        public const string SETTING_RECEIVE_ALL_EVENTS = "rcvAllEvts";
        public const string FCM_TOKEN = "fcmToken";

        public const string ALERT_WARNING_ACTIVE = "lowActive";

        public const string LOW_WARNING_ALLOWED = "lowWarningAllowed";
        public const string LOW_ALERT_ALLOWED = "lowAlertAllowed";
        public const string HIGH_ALERT_ALLOWED = "highAlertAllowed";
        public const string HIGH_WARNING_ALLOWED = "highWarningAllowed";

        public const string LATEST_CONFIRMED_TRACK = "latestTrack";

        public const string USER_SYNC_NECESSARY = "usrSynNcs";

        public Storage(SL core) : base(core)
        {
        }

        public string getDeviceID()
        {
            string did = this.getString(DEVICE_ID, null);
            if (did != null)
                return did;

            did = Guid.NewGuid().ToString();
            this.setString(DEVICE_ID, did);

            return did;
        }

        public abstract string getDeviceName();

        public bool isNewHashCodeFor(string pKey, int pHashCode)
        {
            if (getIntValue(pKey, 0) != pHashCode)
            {
                setIntValue(pKey, pHashCode);
                return true;
            }

            return false;
        }

        public bool isAbleToRun(string pKey, int pMinutes)
        {
            var lastRun = this.GetDateTimeValue(pKey, null);

            if (lastRun.HasValue && lastRun.Value.AddMinutes(pMinutes)>DateTimeOffset.UtcNow)
                return false;

            this.setDate(pKey, DateTimeOffset.UtcNow);

            return true;
        }



        public bool getBoolValue(string pKey, bool pDefault = false)
        {
            var value = getIntValue(pKey, 0);
            if (value == 0)
            {
                return pDefault;
            }

            return value == 1;
        }

        public void setBoolValue(string pKey, bool pValue)
        {
            var value = pValue ? 1 : -1;
            setIntValue(pKey, value);            
        }



        public void setDate(string pKey, DateTimeOffset pValue)
        {
            setString(pKey, pValue.ToString());
        }

        public DateTimeOffset? GetDateTimeValue(string pKey, DateTimeOffset? pDefault = null)
        {
            var tmp = getString(pKey, null);
            if (tmp == null)
            {
                return pDefault;
            }

            return DateTimeOffset.Parse(tmp);
        }

        public long increment(string pKey)
        {
            var result = getIntValue(pKey, 0) + 1;
            setIntValue(pKey, result);
            return result;
        }


        public bool getBoolValue(string pName)
        {
            return getIntValue(pName, 0) == 1;
        }


        public void setDoubleValue(string pName, double pValue)
        {
            setString(pName, pValue.ToString());
        }

        public double getDoubleValue(string pName, double pDefault)
        {

            var tmp = getString(pName);

            if (tmp == null || tmp.Length == 0)
            {
                return pDefault;
            }

            return Double.Parse(tmp);
        }

        public long getIntValue(string pName, int pDefault)
        {

            var tmp = getString(pName);

            if (tmp == null || tmp.Length == 0)
            {
                return pDefault;
            }

            return long.Parse(tmp);
        }

        public void setIntValue(string pName, long pValue)
        {
            setString(pName, pValue.ToString());
        }

        
        abstract public string getString(string pName, string pDefault = null);
        abstract public void setString(string pName, string pValue);

        abstract public void removeKey(string pName);
        /*

        abstract public void removeVariable(string pName);

        abstract public string getFileContents(string pFilename);

        abstract public bool writeFileContents(string pFilename, string pContent);
        */
    }

}