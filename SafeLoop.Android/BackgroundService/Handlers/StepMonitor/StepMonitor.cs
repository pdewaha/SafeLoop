using Android.App;
using Android.Content;
using Android.Hardware;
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

namespace SafeLoop.Droid
{
    public class StepMonitor : Java.Lang.Object, ISensorEventListener, iBackgroundHandler
    {
        public const string TAG = "StepMonitor";


        private SensorManager sManager;
        private BackgroundService service;
        private Dictionary<DateTimeOffset, int> log;
        private int? last;

        public StepMonitor(BackgroundService pService)
        {
            service = pService;
            log = new Dictionary<DateTimeOffset, int>();
            last = null;
        }

        public new void Dispose()
        {
            sManager.UnregisterListener(this);
            sManager.Dispose();
        }


        public void receiveUpdate(BCL.Update pUpdate)
        {
            if (pUpdate is ModeChange == false)
                return;

            var update = (pUpdate as ModeChange);

            if (update.isMasterEnabled())
                setupSensor();
            else
                stopSensor();
        }

        async public Task<bool> start()
        {          

            if (this.service.inMasterMode())
                setupSensor();

            return true;
        }

        private void setupSensor()
        {
            if (IsAvailable() == false && this.service.inMasterMode() || sManager!=null)
            {
                Log.i(TAG, "No stepCounter sensor available or not in mastermode or already configured");
                return;
            }

            sManager = (SensorManager)service.GetSystemService(Context.SensorService);

            if (sManager != null)
            {
                var sensor = sManager.GetDefaultSensor(SensorType.StepCounter);
                sManager.RegisterListener(this, sensor, SensorDelay.Normal, 10000000);
            }
        }

        private void stopSensor()
        {
            if (sManager == null)
                return;

            sManager.UnregisterListener(this);
            sManager.Dispose();
            sManager = null;
        }

     
        public int getSlotCount(DateTimeOffset pStartDate, DateTimeOffset pStopDate)
        {

            var result = 0;
            foreach (var item in this.log)
            {
                if (item.Key >= pStartDate && item.Key < pStopDate)
                    result += item.Value;
            }

            this.log = this.log.Where(x => x.Key > DateTimeOffset.UtcNow.AddHours(-2)).ToDictionary(x => x.Key, x => x.Value);
            

            return result;
        }

        public void OnAccuracyChanged(Sensor sensor, [GeneratedEnum] SensorStatus accuracy)
        {
            Log.d(TAG, "Accuracy changed on step monitor");
        }

        public void OnSensorChanged(SensorEvent e)
        {
            switch (e.Sensor.Type)
            {
                case SensorType.StepDetector:                 
                    break;
                case SensorType.StepCounter:
                    this.saveCount((int)e.Values[0]);
                    break;
            }
        }
        private void saveCount(int pCounts)
        {
            if (last.HasValue == false)
            {
                last = pCounts;
                return;
            }

            var count = pCounts - last.Value;

            last = pCounts;

            var ts = DateTimeOffset.UtcNow;
            ts = ts.AddSeconds(-ts.Second);

            this.log[ts] = (this.log.ContainsKey(ts) ? this.log[ts] : 0) + count;

            Log.d(TAG, "Logged (" + count + ") steps in current batch");
        }

        async public Task<bool> stop()
        {
            if (sManager!=null)
                sManager.UnregisterListener(this);

            return true;
        }
  

        public static bool IsAvailable()
        {
            return Application.Context.PackageManager.HasSystemFeature(Android.Content.PM.PackageManager.FeatureSensorStepCounter) && Application.Context.PackageManager.HasSystemFeature(Android.Content.PM.PackageManager.FeatureSensorStepDetector);
        }

        public void receiveIntent(Intent pIntent, int pResultCode)
        {
        }

    }
}