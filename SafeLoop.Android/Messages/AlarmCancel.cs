using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SafeLoop.BCL;

namespace SafeLoop.Droid.Messages
{
    public class AlarmCancel : Update
    {
        public const string TAG = "AlarmCancel";

        public AlarmCancel() : base()
        {
        }
        
        public override string getTag()
        {
            return TAG;
        }
    }
}