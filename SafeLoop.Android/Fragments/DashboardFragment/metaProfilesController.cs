using Android.Content;
using Android.Views;
using Android.Widget;
using Newtonsoft.Json;
using SafeLoop.BCL;
using SafeLoop.BCL.Messages;
 
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class metaProfilesController : viewController
    {
        public const string TAG = "metaProfilesController";

        public metaProfilesController() : base()
        {

        }
        /*
        public class PersonConverter : CustomCreationConverter<DateTimeOffset>
        {
            public override DateTimeOffset Create(Type objectType)
            {
                return null;
            }
        }
        */

        public override void OnCreate()
        {
            base.OnCreate();

            view.Visibility = ViewStates.Visible;

            var btn1 = view.FindViewById<Button>(Resource.Id.SchoolBtn);
            btn1.Text = "RecalcLoop";

            if (btn1 != null)
            {
                btn1.Click += async (s, e) =>
                {

                    BackgroundService.isBackgroundServiceRunning();

                    return;

                    var random = new Random();


                    SL.bus.post<ReRunStatusUpdate>(new ReRunStatusUpdate(true));
                    ///SL.eventMng.execute(new EventCorrection().createNew(Event.SOURCE.HUMAN, 0.2));
                    //SL.eventMng.execute(new EventCorrection().createNew(Event.SOURCE.HUMAN, random.Next(1)));

                    return;
                    {
                        String test = null;
                        test.ToString();
                    }
                    return;

                    var result = await CloudSettings.fetch<CloudSettings>(null);
                    return;

                    cron.cleanDB();
                    return;

                    var profiles = await Profiles.fetch<Profiles>();

                    return;

                    Log.i(TAG, "Elements "+SL.dbModule.getTableCount("Metrics"));

                    return;

                    sgvDemon.sendValue(111);

                    return;

                    SafeLoop.Droid.MessagingCenter.Send<LoopDebug>(new LoopDebug(LoopDebug.MODE.RECALCULATE), "");

                    return;
                    var pl = new PlatformState()
                    {
                        blockAnnouncement = "Testing system",
                        isBlocked = true
                        
                    };

                    pl.saveAs<PlatformState>(true);

                    SL.bus.post<PlatformStateUpdate>(new PlatformStateUpdate(pl));


                    return;

                    var i = new Intent("org.safeloop.app.uatsgv");

                    i.PutExtra(sgvDemon.EXTRA_BG_ESTIMATE, 100);
                    i.PutExtra(sgvDemon.EXTRA_BG_SLOPE, 0d);
                    i.PutExtra(sgvDemon.EXTRA_BG_SLOPE_NAME, "9");
                    i.PutExtra(sgvDemon.EXTRA_SENSOR_BATTERY, 50);
                    i.PutExtra(sgvDemon.EXTRA_TIMESTAMP, (long)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                    i.AddFlags((ActivityFlags)0x01000000);
                    /*Intent intent = new Intent(Intents.ACTION_NEW_BG_ESTIMATE);
                    intent.putExtras(bundle);
                    context.sendBroadcast(intent, Intents.RECEIVER_PERMISSION);*/

                    this.Activity.SendBroadcast(i);
                    return;
                    SL.dbModule.wipeTable("ORMCapsule");
                    SL.dbModule.wipeTable("Metrics");
                    SL.dbModule.wipeTable("CommitTracker");

                    
                    new Thread(() =>
                    {
                 
                          //  _ = new NightscoutFetcher(this.Activity).execute();
                        
                    }).Start();
                    return;

                    SL.storage.setBoolValue(Storage.SETTING_POLLING_ENABLED, true);
  //                  new NightscoutFetcher(this.Activity).execute();
//
                    return;

                    await SL.fs.store.EnableNetworkAsync();
                    showToast("Enabled");
                    return;

                    //       await SL.fs.store.DisableNetworkAsync();

                    Users.syncLocalSettings();

                    return;

                    var stat = this.getStatus();
                    stat.id = DateTimeOffset.UtcNow.ToFileTime().ToString();
                    stat.saveAs<Status>(true);

                    // SGVTracker.sync(this.getStatus().index, true);

                    sgvDemon.baseValue =70;

                    return;

                    //SL.bus.post<AlarmRequest>(new AlarmRequest(new EventAlarm().createNew(Event.SOURCE.HUMAN) as EventAlarm));

                    //SL.eventMng.execute();

                    return;

               /*     var sgv = new BCL.Store.SGV() {
                        id = DataPoints.dateToReadingIndex(DateTimeOffset.UtcNow).ToString(),
                        datetime = DateTimeOffset.UtcNow,
                        bg = 120,
                    
                    };
*/


                    return;


                    //await new TreatmentSyncer().executeBulk();

                    //await new TreatmentSyncer().executeBulk();

                    /*
                    var profiles = await SL.fs.get<BCL.Store.Profiles>();
                    profiles.getProfile("Profile1").getBasalFor(23);
                    return;*/


                    return;
                    /*
                    var result = await Event.get<Event>("04547905-480d-41ca-9619-a1691323e38c", false);

                    return;
                    var at = new LiteDB.BsonDocument();
                    at.Add("test", "TEST");
                    SL.ldb.store.GetCollection("TEST").Insert(at);

                    //
                    var t =  BCL.Transactions.Transaction.createNew("a", 0, "c");
                  
                    try
                    {
                     //   Task.Run(()=>SL.fs.store.GetCollection("Test").AddDocumentAsync<BCL.Transactions.Transaction>(t));
                        var b = true;
                    }
                    catch (Exception aae)
                    {
                        var tsad = true;
                    }*/
                };
            }

            var btn2 = view.FindViewById<Button>(Resource.Id.ActiveBtn);


      
        }
    }
}

