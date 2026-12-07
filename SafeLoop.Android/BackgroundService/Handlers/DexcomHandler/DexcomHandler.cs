using Android.Content;
using Android.Content.Res;
using Android.OS;
using BCL.Common;
using Newtonsoft.Json;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Common;
using SafeLoop.Droid.Messages;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    public class DexcomHandler : BackgroundHandler
    {
        private const string TAG = "DexcomReceiver";

        public const string DEXCOM_ACTION = "com.dexcom.cgm.EXTERNAL_BROADCAST";

        private readonly string[] PACKAGE_NAMES = {
            "com.dexcom.cgm.region1.mgdl",
            "com.dexcom.cgm.region2.mgdl",
            "com.dexcom.g6.region2.mgdl",
            "com.dexcom.g6.region3.mgdl"
            //"com.dexcom.cgm.region1.mmol",
            //"com.dexcom.g6.region3.mmol" 
            //"com.dexcom.cgm.region2.mmol",
            //"com.dexcom.g6.region1.mmol",
        };
   
        private DateTimeOffset? lastSyncDate;

        public DexcomHandler(BackgroundService pService) : base(pService)
        {

        }

        async public override Task<bool> start()
        {
            if (await base.start() == false)
                return false;


            service.registerIntentFilter(new IntentFilter(DEXCOM_ACTION));

            return true;
        }

        public override void receiveIntent(Intent pIntent, int pResultCode)
        {

            try
            {

                if (pIntent.Action != DEXCOM_ACTION)
                    return;

                if (this.service.inMasterMode() == false)
                {
                    Log.c(TAG, "Ignoring dexcom intent, not in complete master mode");
                    return;
                }

                Log.c(TAG, "Received dexcom import packet (" + pIntent.Action + ")");

                var glucoseBundle = pIntent.GetBundleExtra("glucoseValues");

                if (glucoseBundle != null)
                {
                    Log.c(TAG, "Received dexcom glucose bundle", JsonConvert.SerializeObject(glucoseBundle));

                    var readings = new Dictionary<DateTimeOffset, double>();

                    for (var i = 0; i < glucoseBundle.Size(); i++)
                    {
                        var bundle = glucoseBundle.GetBundle(i.ToString());
                        var sgv = (double)bundle.GetInt("glucoseValue");
                        var date = CommonUtils.MillisToDate(bundle.GetLong("timestamp") * 1000);

                        Log.d(TAG, "Received dexcom glucose (" + sgv + ") with datetime (" + date.ToString() + ")");

                        if ((date.HasValue && sgv > 0 && sgv < 600) && (lastSyncDate.HasValue==false || (lastSyncDate.Value > date)))
                            readings.Add(date.Value, sgv);
                    }

                    if (readings.Count() > 0)
                        submitReadings(readings);

                }

                if (pIntent.HasExtra("sensorInsertionTime"))
                    parseInsertionTime(pIntent.GetBundleExtra("sensorInsertionTime"));

                Log.c(TAG, "Handled new sgvs from dexcom");

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during dexcom reception (" + e.Message + ")", e);
            }
        }

        private void submitReadings(Dictionary<DateTimeOffset, double> pReadings)
        {

            if (pReadings.Count() == 0)
                return;

            lastSyncDate = pReadings.Keys.Max();

            var sgv = pReadings[lastSyncDate.Value];
            pReadings.Remove(lastSyncDate.Value);

#if UAT
            SL.bus.post<BGReadingUpdate>(new BGReadingUpdate(new Loop.Reading(sgv, lastSyncDate.Value, null, pReadings)));
#endif
        }

        private bool parseInsertionTime(Bundle? pExtras)
        {

            var ts = CommonUtils.MillisToDate(pExtras.GetLong("sensorInsertionTime") * 1000);
            if (ts.HasValue == false)
                return false;

            var time = new DateTimeOffset(ts.Value);

            Log.c(TAG, "Received insertiontime for sensor (" + time.ToString() + ")");

            var nearest = TreatmentAnalyser.findNearestCGMChange(time);

            if (nearest!=null && Math.Abs((nearest.datetime - time).TotalMinutes) < Settings.DATAPOINT_INTERVAL * 2)
                return true;

            var e = new EventCGMChange().createNew(Event.SOURCE.SAFELOOP);
            e.datetime = time;

            SL.eventMng.execute(e);

            return true;
        }
    }
}