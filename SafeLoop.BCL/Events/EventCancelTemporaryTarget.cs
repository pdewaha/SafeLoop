using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventCancelTemporaryTarget : ExecutionEvent, ifLiveFillIn
    {
        public const string TAG = nameof(EventCancelTemporaryTarget);

        public const string NS_EVENT_TYPE = "Cancel Temporary Target";

        public EventCancelTemporaryTarget() : base()
        {
        }

        public override string getTag() => TAG;


        public override string getLabel()
        {
            return "Cancel Temporary Target";
        }

        public override string getDescription()
        {
            return string.Format("Temporary target cancelled");
        }


        public Event createNew(SOURCE pSource)
        {        
            return base.createNew(pSource, DESTINATION.MASTER);
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            var result = await pContext.getPump().executeCancelTarget();
            if (result.isSuccess() == false)
                return result;

            var cloudSettings = pContext.getCloudSettings();

            cloudSettings.target = null;

            if (cloudSettings.saveAs<CloudSettings>(true) == false)
                return new Result(false, "Cloud synchronization error");

            this.triggerStatusRefresh();

            return new Result(true);
        }


    }
}
