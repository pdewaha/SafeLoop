using System;
using System.Collections.Generic;
using System.Text;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class Alerts
    {
        public enum LEVEL
        {
            UNDEFINED,
            LOW_WARNING,
            LOW_ALERT,
            HIGH_WARNING,
            HIGH_ALERT
        };

        public enum INTENSITY
        {
            SEVERE,
            MODEST
        };

        public static bool allAlertTypesDisabled()
        {
            return  (    SL.storage.getBoolValue(Storage.LOW_ALERT_ALLOWED, Settings.LOW_ALERT_DEFAULT)==false
                    && SL.storage.getBoolValue(Storage.LOW_WARNING_ALLOWED, Settings.LOW_WARNING_DEFAULT)==false
                    && SL.storage.getBoolValue(Storage.HIGH_WARNING_ALLOWED, Settings.HIGH_WARNING_DEFAULT)==false
                    && SL.storage.getBoolValue(Storage.HIGH_ALERT_ALLOWED, Settings.HIGH_ALERT_DEFAULT)==false);
        }

        public static INTENSITY levelToIntensity(LEVEL pLevel)
        {
            return pLevel.Equals(LEVEL.HIGH_ALERT) || pLevel.Equals(LEVEL.LOW_ALERT) ? INTENSITY.SEVERE : INTENSITY.MODEST;
        }

        public static bool isAlarmTypeAllowed(LEVEL pLevel)
        {
            switch (pLevel)
            {
                case LEVEL.LOW_WARNING:
                    return SL.storage.getBoolValue(Storage.LOW_WARNING_ALLOWED, Settings.LOW_WARNING_DEFAULT);

                case LEVEL.LOW_ALERT:
                    return SL.storage.getBoolValue(Storage.LOW_ALERT_ALLOWED, Settings.LOW_ALERT_DEFAULT);

                case LEVEL.HIGH_WARNING:
                    return SL.storage.getBoolValue(Storage.HIGH_WARNING_ALLOWED, Settings.HIGH_WARNING_DEFAULT);

                case LEVEL.HIGH_ALERT:
                    return SL.storage.getBoolValue(Storage.HIGH_ALERT_ALLOWED, Settings.HIGH_ALERT_DEFAULT);

            }

            return true;
        }

        public static string createAlertMessage(LEVEL pLevel, CloudSettings pCS)
        {

            switch (pLevel)
            {
                case LEVEL.LOW_ALERT:
                    return isAlarmSilenced(pLevel, pCS)==false ? "Urgent" : string.Format("Muted <i>{0}</i>", SafeLoop.Common.CommonUtils.TimeSpanToLiteral(pCS.lowSilenced.Value - DateTimeOffset.UtcNow));

                case LEVEL.LOW_WARNING:
                    return isAlarmSilenced(pLevel, pCS) == false ? "Warning" : string.Format("Muted <i>{0}</i>", SafeLoop.Common.CommonUtils.TimeSpanToLiteral(pCS.lowSilenced.Value - DateTimeOffset.UtcNow));

                case LEVEL.HIGH_WARNING:
                    return isAlarmSilenced(pLevel, pCS) == false ? "Warning" : string.Format("Muted <i>{0}</i>", SafeLoop.Common.CommonUtils.TimeSpanToLiteral(pCS.highSilenced.Value - DateTimeOffset.UtcNow));

                case LEVEL.HIGH_ALERT:
                    return isAlarmSilenced(pLevel, pCS) == false ? "Urgent" : string.Format("Muted <i>{0}</i>", SafeLoop.Common.CommonUtils.TimeSpanToLiteral(pCS.highSilenced.Value - DateTimeOffset.UtcNow));
        
            }

            return null;        
        }

        public static bool isAlarmSilenced(LEVEL pLevel, CloudSettings pCS)
        {
            switch (pLevel)
            {
                case LEVEL.LOW_WARNING:
                case LEVEL.LOW_ALERT:
                    return pCS.lowSilenced.HasValue && (DateTimeOffset.UtcNow - pCS.lowSilenced.Value).TotalMinutes < 0;


                case LEVEL.HIGH_WARNING:
                case LEVEL.HIGH_ALERT:
                    return pCS.highSilenced.HasValue && (DateTimeOffset.UtcNow - pCS.highSilenced.Value).TotalMinutes < 0;

            }

            return false;
        }

        public static void setAlertState(LEVEL pLevel)
        {
            SL.storage.setIntValue(Storage.ALERT_WARNING_ACTIVE, (int)pLevel);
        }
        public static void resetState()
        {
            setAlertState(Alerts.LEVEL.UNDEFINED);
        }

        public static bool isActualLevelAllowed()
        {
            return isAlarmTypeAllowed(getActualLevel());
        }

        public static LEVEL getActualLevel()
        {
            return (LEVEL) SL.storage.getIntValue(Storage.ALERT_WARNING_ACTIVE, (int)LEVEL.UNDEFINED);
        }

        public static bool isHigh(LEVEL? pLevel = null)
        {
            var level = pLevel.HasValue ? pLevel : getActualLevel();

            return ((level.Equals(LEVEL.HIGH_ALERT) || level.Equals(LEVEL.HIGH_WARNING)));
        }

        public static bool isLow(LEVEL? pLevel=null)
        {

            var level = pLevel.HasValue ? pLevel : getActualLevel();

            return ((level.Equals(LEVEL.LOW_ALERT) || level.Equals(LEVEL.LOW_WARNING)));
        }

        public static bool isSilenced(CloudSettings pCloudSettings)
        {
            DateTimeOffset? ts = null;

            if (isLow())
            {
                ts = pCloudSettings.lowSilenced;
            }

            if (isHigh())
            {
                ts = pCloudSettings.highSilenced;
            }

            return ts.HasValue && (DateTimeOffset.UtcNow - ts.Value).TotalMinutes < 0;
        }

    }
}
