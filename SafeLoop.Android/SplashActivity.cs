using Android.App;
using Android.Content;
using Android.OS;
using Google.Android.Material.Tabs.AppCompat.App;
//using Android.Support.V7.App;
using SafeLoop.Droid;
using SafeLoop.Droid.Background;
using System.Threading.Tasks;

[Activity(Theme = "@style/MyTheme.Splash", MainLauncher = false, NoHistory = true)]
public class SplashActivity : Activity
{
    static readonly string TAG = "X:" + typeof(SplashActivity).Name;

    public override void OnCreate(Bundle savedInstanceState, PersistableBundle persistentState)
    {
        base.OnCreate(savedInstanceState, persistentState);

        // CurrentActivity plugin removed in .NET 10 migration
    }

    // Launches the startup task
    protected override void OnResume()
    {
        base.OnResume();
        Task startupWork = new Task(() => { Startup(); });
        startupWork.Start();
    }

    // Simulates background work that happens behind the splash screen
    async void Startup()
    {
        
        var SL = new SL(this);
        SL.Init();

     //   startBackgroundService();

        StartActivity(new Intent(Application.Context, typeof(MainActivity)));
    }

    public void startBackgroundService()
    {

        if (SL.session.haveSession() == false)
            return;

        var bsIntent = new Android.Content.Intent(Application.Context, typeof(BackgroundService));

        bsIntent.PutExtra(BackgroundService.COMMAND_KEY, BackgroundService.COMMAND_START);

        StartForegroundService(bsIntent);
    }
}