using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class EventStopLoop : Event, ifInsulinAdministration
    {
        public const string TAG = nameof(EventStopLoop);


        public EventStopLoop() : base()
        {
        }
        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Stopped Loop";
        }

        public override string getDescription()
        {
            return "Stopping Loop";
        }

        public Event createNew(SOURCE pSource)
        {
            //this.addJob(new jobSetLoop().createNew(false));

            return base.createNew(pSource, DESTINATION.MASTER);
        }

        bool ifInsulinAdministration.loopActive()
        {
            return true;
        }

        public long? getSuspensionDuration()
        {
            return null;
        }

        /*
        public override List<NSDocument> generateNSDocuments()
        {

        }
        */
    }
}
