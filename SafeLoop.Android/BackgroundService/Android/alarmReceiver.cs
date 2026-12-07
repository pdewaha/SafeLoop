
using Android.App;
using Android.Content;
using System;

namespace SafeLoop.Droid.Background
{
    abstract public class alarmReceiver : BroadcastReceiver
    {
        public const string TAG = "AlarmReceiver";

        public alarmReceiver()
        {
        }

     
        public static void setAlarm<T>(Context pContext, long pOffsetInSeconds)
        {
            Log.t(TAG, "Settings alarm in (" + pOffsetInSeconds + "s)");

            AlarmManager manager = (AlarmManager)Application.Context.GetSystemService(Application.AlarmService);

            var pendingIntent = buildPendingIntent<T>();
            manager.Cancel(buildPendingIntent<T>());
            manager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, Java.Util.Calendar.GetInstance(Java.Util.TimeZone.GetTimeZone("UTC"), Java.Util.Locale.Default).TimeInMillis + (1000 * pOffsetInSeconds), pendingIntent);
            //manager.SetRepeating(AlarmType.RtcWakeup, 500, (1000 * Settings.ALARM_INTERVAL), pendingIntent);
            SL.storage.setDate(Storage.ALARM_NEXT_ACTION, DateTimeOffset.Now + new TimeSpan(0, 0, (int)pOffsetInSeconds));
        }

        protected static PendingIntent buildPendingIntent<T>()
        {
            return PendingIntent.GetBroadcast(Application.Context, 0, new Intent(Application.Context, typeof(T)), PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);
        }

        public static void cancelAlarm<T>(Context pContext)
        {
            if (isSet(pContext) == false)
            {
                return;
            }

            Log.t(TAG, "Alarm is being canceled");
            AlarmManager manager = (AlarmManager)Application.Context.GetSystemService(Application.AlarmService);

            manager.Cancel(buildPendingIntent<T>());

        }

        public static bool isSet(Context pContext)
        {
            var pintent = PendingIntent.GetBroadcast(pContext, 0, new Intent(pContext, typeof(sgvDemon)), PendingIntentFlags.NoCreate | PendingIntentFlags.Immutable);
            return pintent != null;
        }



    }
}
