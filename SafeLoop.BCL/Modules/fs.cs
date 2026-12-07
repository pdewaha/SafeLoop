using System;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    abstract public class fs : module
    {
        public const string TAG = "firestore";
#if UAT
        public const string FIREBASE_PROJECT_ID = "safeloopuat";
#else
        public const string FIREBASE_PROJECT_ID = "safeloopapp";
#endif

        public ICloudStore store;

        public fs(SL pSL) : base(pSL)
        {
        }

        public virtual string getFirebaseProjectId()
        {
            return FIREBASE_PROJECT_ID;
        }

        public virtual void Init()
        {
        }

        /// <summary>
        /// Creates an HTTP-only store adapter. Call this on platforms without the Firebase SDK.
        /// Requires the user to be logged in so a token can be obtained.
        /// </summary>
        public void InitHttp()
        {
            store = new HttpCloudStoreAdapter(
                this.getFirebaseProjectId(),
                () => SL.session.getIdTokenAsync()
            );
        }
    }
}