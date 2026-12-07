using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class EventPumpBatteryChange : Event, ifCareEvent
    {
        public const string TAG = nameof(EventPumpBatteryChange);
        public const string NS_EVENT_TYPE = "Pump Battery Change";

        public EventPumpBatteryChange() : base()
        {
        }
        
        public Event createNew(Event.SOURCE pSource)
        {
            return base.createNew(pSource, DESTINATION.MASTER);
        }

        public override string getTag() => TAG;


        public override string getLabel()
        {
            return "Pump battery change";
        }

        public override string getDescription()
        {
            return string.Format("Pump battery changed");
        }
        /*
        public override List<NSDocument> generateNSDocuments()
        {
            var docs = base.generateNSDocuments();

            var doc = this.createNSDocument(NS_EVENT_TYPE);
            
            docs.Add(doc);

            return docs;
        }
        /*
        public override List<NSTreatment> consumeNSDocuments(List<NSTreatment> pNSTreatment)
        {

            return prefilterNSTreatments(pNSTreatment).Where(x => x.EventType.Equals(NS_EVENT_TYPE)).ToList();
        }
        */
    }
}
