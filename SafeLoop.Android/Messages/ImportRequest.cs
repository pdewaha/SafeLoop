using Android.Content;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.Droid.Messages
{
    public class ImportRequest : Update
    {
        public const string TAG = "ImportRequest";

        private string type;
        private Intent payload;
        private bool delta;

        public override string getTag()
        {
            return TAG;
        }

        public ImportRequest(string pType, Intent pIntent, bool pIsDelta) : base()
        {
            type = pType;
            payload = pIntent;
            delta = pIsDelta;
        }

        public bool isDelta()
        {
            return delta;
        }

        public string getType()
        {
            return type;
        }

        public Intent getIntent() { 
            return this.payload;
        }
    }
}