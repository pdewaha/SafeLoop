using Android.App;
using Android.Content;
using Android.OS;
//using Android.Support.V4.Content;
using BCL.Common;
using Newtonsoft.Json;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Droid.Messages;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    public class ImportReceiver
    {
        private const string TAG = "AAPSReceiver";
        public const string AAPS_PACKAGE = "info.nightscout.androidaps";

        public const string ACTION_NEW_TREATMENT = "info.nightscout.client.NEW_TREATMENT";
        public const string ACTION_NEW_PROFILE = "info.nightscout.client.NEW_PROFILE";
        public const string ACTION_NEW_SGV = "info.nightscout.client.NEW_SGV";
        public const string ACTION_NEW_DEVICESTATUS = "info.nightscout.client.NEW_DEVICESTATUS";



        BackgroundService service;
        private readonly Object statusLock = new Object();
        private Queue<ImportRequest> queue;
        private Thread worker;

        PowerManager powerManager;
        PowerManager.WakeLock wakeLock;

        public ImportReceiver(BackgroundService pService) : base()
        {
            service = pService;
            powerManager = (PowerManager)Application.Context.GetSystemService(Context.PowerService);
            wakeLock = powerManager.NewWakeLock(WakeLockFlags.Partial, "SafeLoop");
            this.queue = new Queue<ImportRequest>();
        }

        public void receive(ImportRequest pRequest)
        {
            this.queue.Enqueue(pRequest);
            Log.d(TAG, "Import queue size now (" + this.queue.Count().ToString() + ")");

            if (this.worker == null || this.worker.IsAlive == false)
            {

                Log.d(TAG, "Import worker not alive, starting new imort");
                this.worker = new Thread(() =>
                {
                    wakeLock.Acquire(Settings.WAKELOCK_TIMEOUT);
                    try
                    {

                        do
                        {
                            var item = this.queue.Dequeue();
                            if (item != null)
                                this.work(item.getType(), item.getIntent(), item.isDelta());

                        } while (this.queue.Count > 0);

                    }
                    finally
                    {
                        Log.d(TAG, "Worker thread finished importing");
                        wakeLock.Release();
                    }
                });

                this.worker.Start();
            }
        }

        public void work(string pAction, Intent pIntent, bool isDelta)
        {
            Log.d(TAG, "Importing (" + pAction + ") with delta (" + isDelta.ToString() + ")");

            try
            {
                Log.c("TEST", "Received " + pIntent.Action);

                switch (pIntent.Action)
                {

                    case ACTION_NEW_TREATMENT:
                        handleTreatment(pIntent, isDelta);
                        break;
                    case ACTION_NEW_SGV:
                        handleSGV(pIntent, isDelta);
                        break;
                    case ACTION_NEW_DEVICESTATUS:
                        handleDeviceStatus(pIntent, isDelta);
                        break;
                    case ACTION_NEW_PROFILE: // is covered through treatment now
                        handleProfile(pIntent, isDelta);
                        break;
                    default:
                        Log.d(TAG, "Unhandled AAPS intent (" + pAction + ")");
                       // pIntent.getex
                        break;

                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during Import (" + e.Message + ")", e);
            }

        }

        private void handleSGV(Intent intent, bool pDelta)
        {

            String data = null;

            if (intent.HasExtra("sgvs"))
                data = intent.GetStringExtra("sgvs");

            if (intent.HasExtra("entries"))
                data = intent.GetStringExtra("entries");

            if (data != null)
            {
                var bgReadings = JsonConvert.DeserializeObject<List<SGV>>(data);

                Log.d(TAG, "Received new sgv with (" + (data ?? "null") + ") with delta (" + pDelta.ToString() + ")");

                new BGReadingHandler(this.service).execute(bgReadings);
            }
        }

        private void handleTreatment(Intent intent, bool pDelta)
        {
            var data = new List<NSTreatment>();

            if (intent.HasExtra("treatment"))
            {
                var tmp = intent.GetStringExtra("treatment");

                Log.d(TAG, "Received new treatment with (" + tmp + ") in delta (" + pDelta.ToString() + ")");

                var treatment = JsonConvert.DeserializeObject<NSTreatment>(tmp);
                if (treatment == null)
                    return;

                data.Add(treatment);
            }


            if (intent.HasExtra("treatments"))
            {
                var tmp = intent.GetStringExtra("treatments");

                Log.d(TAG, "Received new treatments with (" + tmp + ") in delta (" + pDelta.ToString() + ")");

                var treatments = JsonConvert.DeserializeObject<List<NSTreatment>>(tmp);
                if (treatments == null)
                    return;

                data.AddRange(treatments);
            }

            if (data.Count > 0) 
                new TreatmentHandler(this.service).execute(data, pDelta);

        }

        private void handleDeviceStatus(Intent intent, bool pDelta)
        {

            var data = intent.GetStringExtra("devicestatuses");

            
            Log.c(TAG, "Received new devicestatus with with delta (" + pDelta.ToString() + ")", data);

            var status = JsonConvert.DeserializeObject<List<BCL.Nightscout.ExtendedStatus>>(data);

            // Filter, nonsense out
            var item = status.Where(x => x.NsclientId.HasValue && x.NsclientId.Value > SL.storage.getIntValue(Storage.LAST_AAPS_EVENT, 0) && x.CreatedAt > DateTimeOffset.UtcNow.AddMinutes(-15)).OrderByDescending(x => x.NsclientId).FirstOrDefault();

            if (item == null || item.Pump == null)
                return;

            var changes = false;
            var pump = (this.service.getPump().getRealPump() as ProxyPump);

            if (item.Pump?.Battery?.Percent.HasValue == true && (pump.battery.HasValue == false || pump.battery.Value != item.Pump.Battery.Percent.Value / 100d))
            {
                pump.battery = item.Pump.Battery.Percent.Value / 100d;
                changes = true;
            }

            if (item.Pump?.Reservoir.HasValue == true && (pump.reservoir.HasValue == false || pump.reservoir.Value != item.Pump.Reservoir.Value))
            {
                pump.reservoir = item.Pump.Reservoir.Value;
                changes = true;
            }           
        }



        private void handleProfile(Intent intent, bool pDelta)
        {
            var data = intent.GetStringExtra("profile");

            try
            {
                Log.d(TAG, "Received new profile with (" + data + ")");

                var profiles = JsonConvert.DeserializeObject<SafeLoop.BCL.Nightscout.Profiles>(data);
                // var modulation = intent.GetIntExtra("percentage", 100);

                new ProfileHandler(this.service).execute(profiles, null);

            }
            catch (Exception e)
            {
                Log.e(TAG, "Profile update failed", e);
            }
        }

    }
}