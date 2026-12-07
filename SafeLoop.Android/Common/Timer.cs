using Android.Content;
using Android.OS;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Text;

namespace BCL.Common
{
    public class Timer
    {
        System.Timers.Timer timer;
        Action cb;
        Context context;
        string name;

        public Timer(string pTimerName, Context pContext, Action pCB, long pInterval, bool pAutoRenew =true) //Settings.DASHBOARD_AGECLOCK_UPDATE_INTERVAL
        {
            cb = pCB;
            name = pTimerName;
            context = pContext;
            timer = new System.Timers.Timer(pInterval);
            timer.Enabled = false;
            timer.Elapsed += (a, b) =>
            {
                new Android.OS.Handler(Android.OS.Looper.MainLooper).Post(() =>
                {
                    if (cb != null)
                    {
                        //Android.Util.Log.Info("MONO", "MONO SAFELOOP TIMER TICK "+name);
                        cb();
                        //new Handler(this.context.MainLooper).Post(cb);
                    }
                });

                
            };
            timer.AutoReset = pAutoRenew;
        }

        public void reset()
        {
            timer.Stop();
            timer.Start();
        }
        public void stop()
        {
            timer.Stop();
        }

        public void start()
        {
            timer.Start();
        }
    }
}
