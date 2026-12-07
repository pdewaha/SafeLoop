using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;


namespace SafeLoop.BCL
{
    public class EventManualBGCheck : Event
    {
        public const string TAG = nameof(EventManualBGCheck);
        public const string NS_EVENT_TYPE = "BG Check";

        public EventManualBGCheck() : base()
        {
        }

        public override string getTag() => TAG;


        public Event createNew(SOURCE pSource, double pBG)
        {
            base.createNew(pSource, DESTINATION.MASTER);
            this.set("bg", pBG);

            return this;
        }

        public string getDescription()
        {
            return string.Format("Manual BG test with {0:0}mg/dl result", this.getDouble("bg"));
        }

        public override string getLabel()
        {
            return "Manual BG check";
        }
        /*
        public override List<NSDocument> generateNSDocuments()
        {

            var docs = base.generateNSDocuments();

            var doc = this.createNSDocument(NS_EVENT_TYPE);
            doc.Add("units", "mg/dl");
            doc.Add("glucoseType", "Finger");
            doc.Add("glucose", this.getDouble("bg").Text());
            docs.Add(doc);

            return docs;

        }*/
    }
}
