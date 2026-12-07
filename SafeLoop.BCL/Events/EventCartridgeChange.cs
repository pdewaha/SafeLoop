using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class EventCartridgeChange : Event, ifCareEvent
    {
        public const string TAG = nameof(EventCartridgeChange);
        public const string NS_EVENT_TYPE = "Insulin Change";

        public EventCartridgeChange() : base()
        {
        }
        public override string getTag() => TAG;
        public override string getLabel()
        {
            return "New insulin";
        }

        public Event createNew(Event.SOURCE pSource)
        {
            return base.createNew(pSource, DESTINATION.MASTER);
        }

        public override string getDescription()
        {
            return string.Format("Insulin cartridge changed");
        }
    
    }
}
