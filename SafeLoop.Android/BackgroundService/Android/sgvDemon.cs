
using Android.App;
using Android.Content;
using SafeLoop.BCL;
using SafeLoop.Loop;
using System;

namespace SafeLoop.Droid.Background
{
    // todo adb shell test
    // https://devblogs.microsoft.com/xamarin/understanding-androids-doze-functionality/

    [BroadcastReceiver]
    public class sgvDemon : alarmReceiver
    {

        public static double baseValue = 100;
        private static double index = 0;

        public const string TAG = "ALARMRECEIVER";

        public const string ACTION_NEW_BG_ESTIMATE = "com.eveningoutpost.dexdrip.BgEstimate";
        public const string EXTRA_BG_ESTIMATE = "com.eveningoutpost.dexdrip.Extras.BgEstimate";
        public const string EXTRA_BG_SLOPE = "com.eveningoutpost.dexdrip.Extras.BgSlope";
        public const string EXTRA_BG_SLOPE_NAME = "com.eveningoutpost.dexdrip.Extras.BgSlopeName";
        public const string EXTRA_SENSOR_BATTERY = "com.eveningoutpost.dexdrip.Extras.SensorBattery";
        public const string EXTRA_TIMESTAMP = "com.eveningoutpost.dexdrip.Extras.Time";

        public const string ACTION_NEW_BG_ESTIMATE_NO_DATA = "com.eveningoutpost.dexdrip.BgEstimateNoData";

        private static int counter = 0;

        public sgvDemon()
        {
        }

        public override void OnReceive(Context context, Intent intent)
        {
            Log.t(TAG, "Alarmreceiver is here");

            try
            {
                var random = new Random();

                index = random.Next(70, 120);
                AlarmManager manager = (AlarmManager)Application.Context.GetSystemService(Application.AlarmService);
                manager.Cancel(buildPendingIntent<sgvDemon>());

#if UAT
             //   setAlarm<sgvDemon>(Application.Context, Configuration.READING_INTERVAL);
#endif

                if (Coordinator.get().inMasterMode() == false)
                    return;

                //if (index%==0)
                
                sendDexcomValue( index, 24, true);
              //  sendValue(getValue(index));

                counter++;

                index = ++index % 60;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during data grabbing with message (" + e.Message + ")", e);
            }

        }

        private static double getValue(double pIndex)
        {
            return 100d + (Math.Sin(pIndex * (Math.PI / 30)) * 40);
        }

        public static void sendDexcomSensorChange()
        {
          
        //    var values = new Android.OS.Bundle();

           
        }
        

       

        public static void sendDexcomValue(double pBG, int pDepth = 0, bool pSendCGMChange=false)
        {
            var intent = new Intent(DexcomHandler.DEXCOM_ACTION);

            var values = new Android.OS.Bundle();

            for (var i = 0; i < pDepth+1;i++)
            {
                var b = new Android.OS.Bundle();
                b.PutInt("glucoseValue", (int) getValue((index-i)%60));
                b.PutLong("timestamp", (long) (DateTimeOffset.UtcNow.AddMinutes(-5*i).ToUnixTimeMilliseconds()/1000d));

                values.PutBundle(i.ToString(), b);
            }

            var bundle = new Android.OS.Bundle();
            bundle.PutLong("sensorInsertionTime", (long)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d));

            if (pSendCGMChange)
            {
                intent.PutExtra("sensorInsertionTime", bundle);
                //intent.Extras.PutLong("sensorInsertionTime", );
            }

            intent.PutExtra("glucoseValues", values);            
            intent.AddFlags((ActivityFlags)0x01000000);

            Application.Context.SendBroadcast(intent);
        }



        public static void sendValue(double pBG)
        {
            var i = new Intent("org.safeloop.app.uatsgv");
            i.PutExtra(EXTRA_BG_ESTIMATE, pBG);
            i.PutExtra(EXTRA_BG_SLOPE, 0d);
            i.PutExtra(EXTRA_BG_SLOPE_NAME, "9");
            i.PutExtra(EXTRA_SENSOR_BATTERY, 50);
            i.PutExtra(EXTRA_TIMESTAMP, (long) (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/1000d));
            i.AddFlags((ActivityFlags)0x01000000);


            Application.Context.SendBroadcast(i);
        }
    }
}
