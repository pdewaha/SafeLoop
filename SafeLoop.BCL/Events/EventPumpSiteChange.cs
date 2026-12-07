using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class EventPumpSiteChange : Event, ifCareEvent
    {
        public const string TAG = nameof(EventPumpSiteChange);
        public const string NS_EVENT_TYPE = "Site Change";

        public override string getTag() => TAG;

        public EventPumpSiteChange() : base()
        {
        }

        
        public Event createNew(Event.SOURCE pSource)
        {
            return base.createNew(pSource, DESTINATION.MASTER);
        }
              

        public override string getLabel()
        {
            return "Canula changed";
        }

        public override string getDescription()
        {
            return string.Format("Canula changed");
        }

        /*

        public override List<NSDocument> generateNSDocuments()
        {
            var docs = base.generateNSDocuments();

            var doc = this.createNSDocument(NS_EVENT_TYPE);

            docs.Add(doc);

            return docs;
        }
        */

    }
}
