using Android.App;
using Android.Content;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;
using System;

namespace SafeLoop.Droid.Background
{
    // todo adb shell test
    // https://devblogs.microsoft.com/xamarin/understanding-androids-doze-functionality/

    [BroadcastReceiver]
    public class timeoutDaemon : alarmReceiver
    {

        public static double baseValue = 100;
        private static double index = 0;

        public const string TAG = "timeoutDaemon";

        public timeoutDaemon()
        {
        }

        public override void OnReceive(Context context, Intent intent)
        {

            if (BackgroundService.startBackground(context))
                return;
            

            Log.t(TAG, "TimeoutDaemon is here");

            try
            {
                AlarmManager manager = (AlarmManager)Application.Context.GetSystemService(Application.AlarmService);
                manager.Cancel(buildPendingIntent<sgvDemon>());
            
                SL.bus.post<TimeoutCheck>(new TimeoutCheck(DateTimeOffset.UtcNow));

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during data grabbing with message (" + e.Message + ")", e);
            }
        }
    }
}
