using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using SafeLoop.Loop;
using System.Threading.Tasks;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventTemporaryTarget : ExecutionEvent, ifLiveFillIn
    {
        public const string TAG = nameof(EventTemporaryTarget);

        public const string NS_EVENT_TYPE = "Temporary Target";

        public enum SOFT_TARGET
        {
            MEAL = 0,
            ACTIVITY = 1,
            HYPO = 2
        }

        public EventTemporaryTarget() : base()
        {
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Temporary Target";
        }

        public override string getDescription()
        {                      
            if (getHigh().Equals(getLow()))
                return string.Format("Temporary target {0:0} over {1:0}mins", getHigh(), getDuration());

            return string.Format("Temporary target high {0:0}, low {1:0} over {2:0}mins", getHigh(), getLow(), getDuration());
        }

        public Event createNew(SOURCE pSource, double pHigh, double pLow, long pDuration)
        {
       
            this.set("high", pHigh);
            this.set("low", pLow);
            this.set("duration", pDuration);


            return base.createNew(pSource, DESTINATION.MASTER);
        }

        public Event createNew(SOURCE pSource, SOFT_TARGET pTarget)
        {
            this.set("softTarget", (long) pTarget);

            return base.createNew(pSource, DESTINATION.MASTER);
        }

        public bool isActive(DateTimeOffset? pOptionalTimeReference=null)
        {
            var timeReference = pOptionalTimeReference.HasValue ? pOptionalTimeReference.Value : DateTimeOffset.UtcNow;

            return (timeReference - this.getDate()).TotalMinutes < this.getDuration();
        }


        public int getDuration()
        {
            return (int) this.getDouble("duration");
        }

        public double getHigh()
        {
            return this.getDouble("high");
        }


        public double getLow()
        {
            return this.getDouble("low");
        }

        public double getAverage()
        {
            return (this.getLow() + getHigh())/2d;
        }
        public DateTimeOffset? getDeadline()
        {
            return getDuration() > 0 ? DateTimeOffset.UtcNow.AddMinutes(getDuration()) : (DateTimeOffset?)null;
        }

        public Target getAsTarget()
        {
            return new Target() {  deadline = getDeadline(),  high = this.getHigh(), low = this.getLow(), type =  Target.TYPE.TEMPORARY };
        }


        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            var result = await pContext.getPump().executeSetTarget((long)this.getAverage(), this.getDuration());
            if (result.isSuccess() == false)
                return result;

            var cloudSettings = pContext.getCloudSettings();
            cloudSettings.target = getAsTarget();

            if (cloudSettings.saveAs<CloudSettings>(true) == false)
                return new Result(false, "Cloud synchronization error");

            this.triggerStatusRefresh();

            return new Result(true);
        }

    }
}
