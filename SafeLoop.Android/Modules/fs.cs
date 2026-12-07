using Android.App;
using Firebase;
using Firebase.Installations;
using Firebase.Messaging;
using SafeLoop.BCL;
using SafeLoop.Droid.Background.FCM;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class fs : BCL.fs
    {
        private static bool fbInitialized = false;

        public fs(SL pSL) : base(pSL)
        {
        }

        public override string getFirebaseProjectId()
        {
            var options = FirebaseOptions.FromResource(Application.Context);
            if (!string.IsNullOrWhiteSpace(options?.ProjectId))
                return options.ProjectId;

            int resId = Application.Context.Resources.GetIdentifier(
                "project_id", "string", Application.Context.PackageName);
            if (resId != 0)
                return Application.Context.GetString(resId);

            return base.getFirebaseProjectId();
        }

        async public override void Init()
        {
            base.Init();

            try
            {
                initializeFirebase();

                // Skip the Plugin.CloudFirestore SDK entirely — use HTTP fallback
                // The Plugin has compatibility issues with newer Firebase SDK versions
                Log.w(TAG, "Using HTTP REST adapter for Firestore (Plugin.CloudFirestore compatibility issue)");
                InitHttp();

#if DEBUG || UAT
                // Firestore native logging removed (HTTP REST adapter used)
#endif
                FirebaseMessaging.Instance.AutoInitEnabled = true;

                string token = null;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during init fs (" + e.Message + "), using HTTP store", e);
                InitHttp();
            }
        }

        public static void initializeFirebase()
        {
            try
            {
                if (fbInitialized)
                    return;

                fbInitialized = true;
                FirebaseApp.InitializeApp(Application.Context);
            }
            catch (Exception)
            {
            }
        }
    }
}