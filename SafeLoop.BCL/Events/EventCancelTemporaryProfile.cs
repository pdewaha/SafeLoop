using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventCancelTemporaryProfile : ExecutionEvent, ifLiveFillIn
    {
        public const string TAG = nameof(EventCancelTemporaryProfile);

        public const string NS_EVENT_TYPE = "Cancel Temporary Profile";

        public EventCancelTemporaryProfile() : base()
        {
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Cancel Temporary Profile";
        }

        public override string getDescription()
        {
            return string.Format("Temporary profile cancelled");
        }


        public Event createNew(SOURCE pSource)
        {
            return base.createNew(pSource, DESTINATION.MASTER);
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            var cloudSettings = pContext.getCloudSettings();

            var result = await pContext.getPump().executeChangeProfile(cloudSettings.loopConfiguration.profile.getName(), 1d);
            if (result.isSuccess() == false)
                return result;

            cloudSettings.loopConfiguration.profile.deadline = null;
            cloudSettings.loopConfiguration.profile.modulation = 1d;

            if (cloudSettings.saveAs<CloudSettings>(true) == false)
                return new Result(false, "Cloud synchronization error");

            this.triggerStatusRefresh();

            return new Result(true);
        }

    }
}
