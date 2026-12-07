using Android.App;
using Android.Content;
using Android.OS;
using Android.Provider;
using Android.Net;

public static class ExactAlarmPermissionHelper
{
    public static bool HasExactAlarmPermission(Context context)
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.S)
            return true; // before Android 12, permission not required

        var am = (AlarmManager)context.GetSystemService(Context.AlarmService);
        return am.CanScheduleExactAlarms();
    }

    public static void OpenExactAlarmPermissionSettings(Context context)
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.S)
        {
            var intent = new Intent(Settings.ActionRequestScheduleExactAlarm)
                .SetData(Uri.Parse($"package:{context.PackageName}"))
                .AddFlags(ActivityFlags.NewTask);

            context.StartActivity(intent);
        }
    }
}
