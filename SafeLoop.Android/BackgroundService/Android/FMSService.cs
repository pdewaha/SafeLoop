using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
 
using Firebase.Messaging;
using Newtonsoft.Json;
using BCL;
//using Android.Support.V4.Content;
using SafeLoop.BCL;
//using Org.Greenrobot.Eventbus;
using SafeLoop.Droid.Messages;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background.FCM
{
    [Service(Name = "org.safeloop.app.FMSService", Exported = false)]
    [IntentFilter(new[] { "com.google.firebase.MESSAGING_EVENT" })]
    public class FMSService : FirebaseMessagingService
    {
        const string TAG = "FMSService";

        public override void OnCreate()
        {
            base.OnCreate();

            if (SL.isInited() == false)
                return;

            
        }

        public override void OnNewToken(string token)
        {
            //   Log.d(TAG, "Refreshed token: " + token);
            SL.storage.setString(Storage.FCM_TOKEN, token);
            Users.syncLocalSettings();
        }

        public async override void OnMessageReceived(RemoteMessage message)
        {
            try
            {
                if (SL.isInited() == false)
                    return;

                if (SL.session.haveSession()==false)
                {
                    Log.w(TAG, "Received FMS message, but have no session");
                    return;
                }
                var data = message.Data;

                var keys = new List<string>() { "CloudSettings", "Event", "Status", "Profiles", "Foods" };

                if (data.ContainsKey("type") == false || data.ContainsKey("id") == false || keys.Contains(data["type"]) == false)
                    return;

                var type = data["type"];
                var id = data["id"];
                var json = data.ContainsKey("data") ? data["data"] : null;

                Log.d(TAG, "Received push update (" + type + ") with id (" + id + "), forwarding to backend");

                CloudEntity result;

                switch (type)
                {
                    case "Status":
                        result = await this.handleCloudUpdate<Status>(id, json);

                        var status = result as Status;

                        if (result != null)
                        {
                            Log.c(TAG, "Received status from cloud with index (" + (result as Status).index + ")");
                        }

                        if (result != null && status.profileSettings != null)
                        {
                            SL.bus.post<StatusImport>(new StatusImport(status));
                        }
                        break;

                    case "Foods":

/*                        result = await this.handleCloudUpdate<Foods>(id, json);

                        if (result != null)
                        {
                        //    CommunicationResult.log("Food", CommunicationResult.STATE.RECEIVED, "Received food update from cloud", json);
                      //      SL.bus.post<FoodsUpdate>(new FoodsUpdate(result as Foods));
                        }*/
                        break;

                    case "Event":

                        result = await this.handleEventUpdate(id, json);

                        if (result != null)
                        {
                            Log.c(TAG, "Received event update from cloud with state (" + (result as Event).getState().ToString() + ")");
                            SL.bus.post<EventUpdate>(new EventUpdate(result as Event));
                        }

                        break;

                    case "CloudSettings":

                        result = await this.handleCloudUpdate<BCL.CloudSettings>(id, json);

                        if (result != null)
                        {
                            Log.c(TAG, "Received cloudsettings from cloud with state");
                            SL.bus.post<CloudSettingsUpdate>(new CloudSettingsUpdate(result as CloudSettings));
                        }

                        break;

                    case "PlatformState":

                        result = await this.handleCloudUpdate<PlatformState>(id, json);

                        if (result != null)
                        {
                            Log.c(TAG, "Received PlatformState from cloud with state");
                            SL.bus.post<CloudSettingsUpdate>(new CloudSettingsUpdate(result as CloudSettings));
                        }

                        break;
                }

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during FMS message received (" + e.Message + ")", e);
            }
        }


        public async Task<T> handleCloudUpdate<T>(string pID, string pData) where T : CloudEntity, new()
        {
            try
            {
                Log.d(TAG, "Updating (" + typeof(T).Name + ") with id (" + pID + ")");

                T e = null;

                if (pData == null)
                    e = await CloudEntity.fetch<T>(pID, false);
                else
                    e = JsonConvert.DeserializeObject<T>(pData); 

                if (e == null)
                    return null;


                if (e.updater.id.Equals(SL.storage.getDeviceID()))
                {
                    Log.e(TAG, "Received fms update which came from cloud, but was updated locally");
                    return null;
                }

                if (e != null)
                    e.saveAs<T>(false);


                return e;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during backendreceiver of cloud update (" + e.Message + ")", e);
            }

            return null;
        }

        public async Task<Event> handleEventUpdate(string pID, string pData)
        {
            try
            {
                Log.d(TAG, "Updating event with id (" + pID + ")");


                var localEvent = Event.get<Event>(pID);

                Event e = pData != null ? Event.deserialize(pID, pData) : await Event.fetch(pID);

                if (e == null)
                    return null;

                e.saveAs<Event>(false);

                if ((localEvent != null && localEvent.getState().Equals(e.getState())))
                {
                    Log.c(TAG, "Ignoring reception of event where local event had the same state (" + localEvent.getState().ToString() + ")");
                    return null;
                }

                return e;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during backendreceiver of event update (" + e.Message + ")", e);
            }

            return null;
        }
    }
}
