using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventCancelEBolus : ExecutionEvent, ifEBolusEvent
    {
        public const string TAG = nameof(EventCancelEBolus);


        public EventCancelEBolus() : base()
        {
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Cancelling eBolus";
        }

        public override string getDescription()
        {
            return "Cancelling eBolus";
        }

        public Event createNew(SOURCE pSource, StretchedDose pActiveEBolus)
        {

            this.additional = new Dictionary<string, string>();

            this.additional["activeSince"] = pActiveEBolus.activeSince().ToString();
            this.additional["remaining"] = pActiveEBolus.remaining().ToString();


            return base.createNew(pSource, DESTINATION.MASTER);
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            /*
            var result = await pPump.executeCancelEBolus();
            if (result.isSuccess() == false)
                return result;
            */
            this.triggerStatusRefresh();

            return new Result(true);
        }

        public StretchedDose getAsDeferred()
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
