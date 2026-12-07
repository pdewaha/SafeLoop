using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SafeLoop.BCL;

namespace SafeLoop.Droid.Messages
{
    public class TimeoutCheck : Update
    {
        public const string TAG = "TimeoutCheck";

        private DateTimeOffset ts;

        public TimeoutCheck(DateTimeOffset pInvocationTS) : base()
        {
            ts = pInvocationTS;
        }
        
        public DateTimeOffset getInvocationTS()
        {
            return ts;
        }
        public override string getTag()
        {
            return TAG;
        }
    }
}