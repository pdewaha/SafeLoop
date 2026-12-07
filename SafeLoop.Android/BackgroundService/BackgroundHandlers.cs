using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Background;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    public abstract class BackgroundHandler : iBackgroundHandler
    {
        protected BackgroundService service;

        protected Status status { get { return this.service.getStatus(); } }
        protected CloudSettings settings { get { return this.service.getCloudSettings(); } }

        public BackgroundHandler(BackgroundService pService)
        {
            service = pService;
        }


        async public virtual Task<bool> start()
        {
            return true;
        }
        async public virtual Task<bool> stop()
        {
            return true;
        }
   
        public virtual void receiveUpdate(Update pUpdate)
        {

        }

        public virtual void receiveIntent(Intent pIntent, int pResultCode)
        {
        }
    }
}