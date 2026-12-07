using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SafeLoop.BCL;

namespace SafeLoop.BCL
{
    public class AlarmRequest : Update
    {
        public const string TAG = "AlarmRequest";

        private EventAlarm evt;

        public AlarmRequest(EventAlarm pEvent) : base()
        {
            this.evt = pEvent;
        }
        
        public override string getTag()
        {
            return TAG;
        }

        public EventAlarm getEvent()
        {
            return this.evt;
        }
    }
}