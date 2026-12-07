using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class User : CloudEntity
    {
        public const string TAG = "User";
        public const string DOCUMENT = "Users/{session}/list/{id}";

        public string device { get; set; }
        public string token { get; set; }
        public string user { get; set; }
        public bool receiveAllEvents { get; set; }

        public bool lowWarning { get; set; }
        public bool lowAlert { get; set; }
        public bool highAlert { get; set; }
        public bool highWarning { get; set; }
        public long mode { get; set; }
        public string platform { get; set; }
        public string platformVersion { get; set; }
        public string appVersion { get; set; }

        public static User spawnFromSettings()
        {
            return new User()
            {
                id = SL.storage.getDeviceID(),
                device = SL.storage.getDeviceID(),
                token = SL.storage.getString(Storage.FCM_TOKEN),
                user = SL.storage.getDeviceName(),
                datetime = DateTimeOffset.UtcNow,
                receiveAllEvents = SL.storage.getBoolValue(Storage.SETTING_RECEIVE_ALL_EVENTS, Settings.SETTING_RECEIVE_ALL_EVENTS),

                lowWarning = SL.storage.getBoolValue(Storage.LOW_WARNING_ALLOWED, Settings.LOW_WARNING_DEFAULT),
                lowAlert = SL.storage.getBoolValue(Storage.LOW_ALERT_ALLOWED, Settings.LOW_ALERT_DEFAULT),
                highAlert = SL.storage.getBoolValue(Storage.HIGH_ALERT_ALLOWED, Settings.HIGH_ALERT_DEFAULT),
                highWarning = SL.storage.getBoolValue(Storage.HIGH_WARNING_ALLOWED, Settings.HIGH_WARNING_DEFAULT),

                mode = Coordinator.get().inMasterMode() ? (int)CloudEntity.AUTHOR.MASTER : (int)CloudEntity.AUTHOR.SLAVE,

                platform = "android",
                platformVersion = "1", //todo Android.OS.Build.VERSION.Release.ToString(),

                appVersion = SL.core.GetVersionAndBuildNumber()

            };
           
        }

     


    }
}
