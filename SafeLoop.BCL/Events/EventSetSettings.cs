using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class EventSetSettings : Event { 

        public const string TAG = nameof(EventSetSettings);

        public EventSetSettings() : base()
        {
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
        return "Set settings";
        }
        public override string getDescription()
        {
            return "Setting cloud settings";
        }

        public Event createNew(SOURCE pSource)
        {

        //    this.addJob(new job().createNew());

            return base.createNew(pSource, DESTINATION.MASTER);            
        }
    }
}
