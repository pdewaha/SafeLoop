using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class Users : CloudEntity
    {
        public const string TAG = "Users";
        public const string DOCUMENT = "Users/{session}";

        public static void syncLocalSettings()
        {
            if (SL.session.haveSession() == false)
            {
                SL.storage.setBoolValue(Storage.USER_SYNC_NECESSARY, true);
                return;
            }

            SL.storage.getBoolValue(Storage.USER_SYNC_NECESSARY, false);

            User.spawnFromSettings().saveAs<User>(true);
        }      
    }
}
