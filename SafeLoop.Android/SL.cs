using Android.Content;
using Android.Content.PM;
using Android.Icu.Util;
using SafeLoop.BCL;
using System;

namespace SafeLoop.Droid
{
    public class SL : BCL.SL
    {

        public const string TAG = "Droid";

        private Context context;


        public SL(Context pC) : base()
        {
            context = pC;
        }

        public override string getTag()
        {
            return TAG;
        }

        public Context getContext()
        {
            return context;
        }

        public override void Init()
        {

            base.Init();

            settingsInstance = new Settings(this);

            busInstance = new Bus(this);

            storageInstance = new Storage(this);

            logInstance = new Log(this);
            logInstance.setDebugLogLevel(storageInstance.getBoolValue(Storage.SETTING_DEBUG_LOGGING, Settings.SETTING_DEFAULT_DEBUG_LOGGING));
            logInstance.Init();
            Loop.Log.logger = logInstance;

            sessionInstance = new Session(this);

            eventMngInstance = new EventManager(this);


            fsInstance = new fs(this);
            fsInstance.Init();



        }
        public override bool havePackageInstalled(string pPackage)
        {
            try
            {

#if ANDROID_13_OR_NEWER
                context.PackageManager.GetPackageInfo(pPackage, Android.Content.PM.PackageManager.PackageInfoFlags.Of(0));
#else
                context.PackageManager.GetPackageInfo(pPackage, Android.Content.PM.PackageInfoFlags.MatchUninstalledPackages);
#endif

//                context.PackageManager.GetApplicationInfo(pPackage, 0);
                return true;
            }
            catch (PackageManager.NameNotFoundException e)
            {
                return false;
            }
        }

        public override string GetVersionAndBuildNumber()
        {
            Context context = global::Android.App.Application.Context;
            Android.Content.PM.PackageManager manager = context.PackageManager;
            Android.Content.PM.PackageInfo info = manager.GetPackageInfo(context.PackageName, 0);

            return info.VersionCode.ToString();
        }
    }
}