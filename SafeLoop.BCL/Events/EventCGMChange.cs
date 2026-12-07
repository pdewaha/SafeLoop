using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class EventCGMChange : Event, ifCareEvent
    {
        public const string TAG = nameof(EventCGMChange);
        public const string NS_EVENT_TYPE = "Sensor Start";


        public override string getTag() => TAG;
        public EventCGMChange() : base()
        {
        }
        
        public Event createNew(Event.SOURCE pSource)
        {
            return base.createNew(pSource, DESTINATION.MASTER);
        }
        
        public override string getLabel()
        {
            return "CGM Changed";
        }

        public override string getDescription()
        {
            return string.Format("New CGM inserted & started");
        }
    }
}
