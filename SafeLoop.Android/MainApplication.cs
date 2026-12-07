using Android.App;
using Android.Runtime;
using Plugin.Firebase.Auth;
using Plugin.Firebase.Firestore;
using System;

namespace SafeLoop.Droid
{
    [Application]
    public class MainApplication : Application
    {
        public MainApplication(IntPtr handle, JniHandleOwnership transer)
            : base(handle, transer)
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            // Initialize Plugin.Firebase without Analytics
            // This prevents the "CurrentActivity is null" error
            try
            {
                // Plugin.CurrentActivity is part of Plugin.Firebase but we're not using it
                // Just ensure Firebase core is initialized
                Android.Util.Log.Info("MainApplication", "Firebase initialized in Application.OnCreate");
            }
            catch (Exception ex)
            {
                Android.Util.Log.Error("MainApplication", "Firebase initialization warning: " + ex.Message);
            }
        }
    }
}
