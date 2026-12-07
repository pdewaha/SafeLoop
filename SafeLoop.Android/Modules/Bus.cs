using Android.App;
using Android.Content;
using Firebase;
using Firebase.Messaging;
using Java.Lang;
using SafeLoop.BCL;
using SafeLoop.Droid.Background.FCM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class Bus : BCL.Bus
    {
        public const string TAG = "Bus";


        public Bus(SL pSL) : base(pSL)
        {
        }

        public override void Init()
        {
            base.Init();
        }



        protected override void InvokeOnMainThread(global::System.Action pAction)
        {
            if (pAction == null)
                return;

            if (global::Android.OS.Looper.MainLooper?.IsCurrentThread == true)
            {
                pAction();
                return;
            }

            new global::Android.OS.Handler(global::Android.OS.Looper.MainLooper).Post(() => pAction());
        }

        public override void post<T>(Update pUpdate, bool pAsync = false)
        {
            if (pAsync)
            {
                new Task(() => { post<T>(pUpdate, false); }).Start();
                return;
            }

            base.post<T>(pUpdate);

            if (pUpdate.isIntercepted() == false)
            {
                MessagingCenter.Send<T>(pUpdate as T, "");

                if (typeof(Update).Equals(pUpdate) == false)
                    MessagingCenter.Send<Update>(pUpdate as Update, "");
            }
        }

    }
}
