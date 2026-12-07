using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventCancelTemporaryBasal : ExecutionEvent, ifBasalEvent
    {
        public const string TAG = nameof(EventCancelTemporaryBasal);
        public const string NS_EVENT_TYPE = "Temporary Target";

        public EventCancelTemporaryBasal() : base()
        {
        }
        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Cancelling temporary basal";
        }


        public override string getDescription()
        {
            return "Cancelling temporary basal";
        }

        public Event createNew(SOURCE pSource, StretchedDose pActiveBasal)
        {

            this.set("activeSince", pActiveBasal.activeSince());
            this.set("remaining", pActiveBasal.remaining());

     //       this.addJob(new jobStopTemporaryBasal().createNew());

            return base.createNew(pSource, DESTINATION.MASTER);
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            var result = await pContext.getPump().executeCancelTemporaryBasal();
            if (result.isSuccess() == false)
                return result;
       
            this.triggerStatusRefresh();

            return result;
        }


        StretchedDose ifDeferredBasedEvent.getAsDeferred()
        {
            return null;
        }


        /*
        public override  List<NSDocument> getNightscoutDocuments()
        {

        }
        */
    }
}
