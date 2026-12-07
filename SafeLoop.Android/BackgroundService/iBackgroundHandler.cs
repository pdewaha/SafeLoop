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
    public interface iBackgroundHandler
    {  
        public abstract Task<bool> start();
        public abstract Task<bool> stop();

        public abstract void receiveIntent(Intent pIntent, int pResultcode);
        public abstract void receiveUpdate(Update pUpdate);
  
               
    }
}