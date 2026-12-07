using Android.App;
using Android.Content;
using Android.OS;
using Android.Provider;
using Android.Runtime;
using Android.Telephony;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Result = SafeLoop.Common.Result;

namespace SafeLoop.Droid.Background
{
    class LogUploader : BackgroundHandler
    {
        public const string TAG = "SMSHost";
       
        public LogUploader(BackgroundService pService) : base(pService)
        {

        }

        public async override Task<bool> start()
        {
            if (await base.start()==false)
                return false;
  

            return true;
        }

        async public Task<bool> stop()
        {
            return true;
        }

        public override void receiveUpdate(Update pUpdate)
        {
            if (pUpdate is LogUploadRequest == false)
                return;

            var logs = new Logs()
            {
                datetime = DateTimeOffset.UtcNow,
                entries = LogEntry.load(200)
            };

            if (logs.saveAs<Logs>(true))
                Log.i(TAG, "Saved log entries to the cloud");
            else
                Log.i(TAG, "Couldn't save log entries to cloud");
            
        }
    }
}