using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using SafeLoop.BCL;

namespace SafeLoop.Droid.Messages
{
    public class SettingsUpdate : Update
    {
        public const string TAG = "SettingsUpdate";

        private string settingName;

        public SettingsUpdate(string pKey) : base()
        {
            settingName = pKey;
        }
        
        public override string getTag()
        {
            return TAG;
        }

        public string getKey()
        {
            return this.settingName;
        }
    }
}