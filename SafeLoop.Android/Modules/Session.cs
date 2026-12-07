using System;
using Android.App;
using Firebase;

namespace SafeLoop.Droid
{
    public class Session : BCL.Session
    {

        public Session(SL pSL) : base(pSL)
        {

        }

        public override string getFirebaseApiKey()
        {
            var options = FirebaseOptions.FromResource(Application.Context);
            if (!string.IsNullOrWhiteSpace(options?.ApiKey))
                return options.ApiKey;

            int resId = Application.Context.Resources.GetIdentifier(
                "google_api_key", "string", Application.Context.PackageName);
            if (resId != 0)
                return Application.Context.GetString(resId);

            return base.getFirebaseApiKey();
        }

    }
}