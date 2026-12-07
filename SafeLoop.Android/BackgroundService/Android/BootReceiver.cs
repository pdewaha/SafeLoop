
using Android.App;
using Android.Content;
using Android.Preferences;
using SafeLoop.Droid.Background;


// adb root shell am broadcast -a android.intent.action.BOOT_COMPLETED 
namespace SafeLoop.Droid
{

    [BroadcastReceiver(Enabled = true, Exported = true)]
    [IntentFilter(new[] { Intent.ActionBootCompleted })]
    public class BootBroadcastReceiver : BroadcastReceiver
    {

        public const string TAG = "BootReceiver";

        public override void OnReceive(Context context, Intent pIntent)
        {
            Android.Util.Log.Debug("SL:" + TAG, "ActionBoot received");

            ISharedPreferences prefs = PreferenceManager.GetDefaultSharedPreferences(Application.Context);

            if (prefs != null && prefs.GetString(Storage.VERSION+Storage.SETTING_START_ONBOOT_ENABLED, "1") == "0")
                return;

            Android.Util.Log.Debug("SL:" + TAG, "Starting backgroundservice");
            //context.StartForegroundService(new Intent(context, typeof(BackgroundService)));
            BackgroundService.startBackground(context);
        }
    }
}