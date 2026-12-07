using SafeLoop.BCL;
using System;

namespace SafeLoop.Droid.Messages
{
    public class TimerAlarm : Update

    {   public const string TAG = "TimerAlarm";

        public enum ALARMS
        {
            ALARM_UAT_SGV_SPAWN,
        };

        ALARMS alarm;

        public override string getTag()
        {
            return Tag;
        }

        public TimerAlarm(ALARMS pType)
        {
            alarm = pType;
        }

        public ALARMS getType()
        {
            return alarm;
        }
    }
}
