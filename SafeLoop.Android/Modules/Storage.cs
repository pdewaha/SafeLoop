
using Android.App;
using Android.Content;
using Android.Preferences;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    class Storage : BCL.Storage
    {

        public const string VERSION = "1";

        public Storage(SL pSL) : base(pSL)
        {

        }

        public override string getDeviceName()
        {
            return getString(Storage.SETTING_USERNAME, Android.OS.Build.Model ?? "Android");
        }

        public override void setString(string pKey, string pValue)
        {
            if (pValue == null)
            {
                return;
            }

            ISharedPreferences prefs = PreferenceManager.GetDefaultSharedPreferences(Application.Context);
            ISharedPreferencesEditor editor = prefs.Edit();

            editor.PutString(VERSION + pKey, pValue);
            editor.Apply();

            SL.bus.post<SettingsUpdate>(new SettingsUpdate(pKey));
        }

        public override string getString(string pKey, string pDefault = null)
        {
            ISharedPreferences prefs = PreferenceManager.GetDefaultSharedPreferences(Application.Context);
            //mBool = prefs.GetBoolean("key_for_my_bool_value", < default value >);
            //mInt = prefs.GetInt("key_for_my_int_value", < default value >);
            return prefs.GetString(VERSION + pKey, pDefault);
        }

        public override void removeKey(string pKey)
        {
            var prefs = PreferenceManager.GetDefaultSharedPreferences(Application.Context);
            prefs.Edit().Remove(VERSION + pKey).Commit();
        }
    }
}