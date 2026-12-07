using SafeLoop.Loop;
using System.Threading.Tasks;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventSetLoop : ExecutionEvent, ifInsulinAdministration
    {
        public const string TAG = nameof(EventSetLoop);
        public const string NS_EVENT_TYPE = "";

        public EventSetLoop() : base()
        {
        }


        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Changing Loop";
        }
        public override string getDescription()
        {
            return "Changing Loop mode";
        }

        public Event createNew(SOURCE pSource, LoopStatus.STATUS pStatus, long? pDuration)
        {
            this.set("status", (double)pStatus);

            if (pDuration.HasValue && pDuration.Value > 0)
                this.set("duration", (double)pDuration.Value);

            return base.createNew(pSource, DESTINATION.MASTER);
        }
        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            var status = (LoopStatus.STATUS)(int)this.getDouble("status");

            Result result;
            if (status.Equals(LoopStatus.STATUS.SUSPEND_INSULIN) || status.Equals(LoopStatus.STATUS.OFFLINE) || status.Equals(LoopStatus.STATUS.AAPS))
            {
                result = await pContext.getPump().executeCancelEBolus();
                if (result.isSuccess() == false)
                    return result;

            }

            if (status.Equals(LoopStatus.STATUS.SUSPEND_INSULIN))
            {
                result = await pContext.getPump().executeBasal(0, Safety.BASAL_DURATION_TIMEWINDOW);
                if (result.isSuccess() == false)
                    return result;

            }

            if (status.Equals(LoopStatus.STATUS.OFFLINE) && pContext.getPump().getTemporaryBasal()!=null)
            {
                result = await pContext.getPump().executeCancelTemporaryBasal();
                if (result.isSuccess() == false)
                    return result;

            }

            result = (status.Equals(LoopStatus.STATUS.AAPS)) ? await pContext.getPump().executeStartLoop() : await pContext.getPump().executeOpenLoop();
            if (result.isSuccess() == false)
                return result;

            var cloudSettings = pContext.getCloudSettings();

            cloudSettings.loopConfiguration.status.setState(status, this.has("duration") ? (long?)this.getDouble("duration") : (long?)null);

            if (cloudSettings.saveAs<CloudSettings>(true) == false)
                return new Result(false, "Cloud synchronization error");

            this.triggerStatusRefresh();

            return new Result(true);
        }


        bool ifInsulinAdministration.loopActive()
        {
            return true;
        }

        public long? getSuspensionDuration()
        {
            return null;
        }
    }
}
