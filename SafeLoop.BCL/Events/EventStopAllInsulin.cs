using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventStopAllInsulin : ExecutionEvent, ifInsulinAdministration
    {
        public const string TAG = nameof(EventStopAllInsulin);



        public EventStopAllInsulin() : base()
        {
        }

        public override string getTag() => TAG;

  
        public override string getLabel()
        {
            return "Stopped all insulin";
        }

        public override string getDescription()
        {
            return "Stopping all insulin";
        }
        public override bool shouldShowDetail()
        {
            return true;
        }

        public Event createNew(SOURCE pSource, int pDuration = Settings.INSTRUCTION_STOP_ALL_DEFAULT_DURATION)
        {            
            this.set("duration", pDuration);

            return base.createNew(pSource, DESTINATION.MASTER);
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            /*
            var result = await pContext.getPump().executeCancelEBolus();
            if (result.isSuccess() == false)
                return result;*/


            var result = await pContext.getPump().executeBasal(0, (int)this.getDouble("duration"));
            if (result.isSuccess() == false)
                return result;

            var cloudSettings = pContext.getCloudSettings();

            cloudSettings.loopConfiguration.status.setState(LoopStatus.STATUS.SUSPEND_INSULIN, (long?) this.getDouble("duration"));

            if (cloudSettings.saveAs<CloudSettings>(true) == false)
                return new Result(false, "Cloud synchronization error");

            this.triggerStatusRefresh();

            return new Result(true);
        }

        public bool loopActive()
        {
            return false;
        }

        public long? getSuspensionDuration()
        {
            return (long) this.getDouble("duration");
        }       
    }
}
