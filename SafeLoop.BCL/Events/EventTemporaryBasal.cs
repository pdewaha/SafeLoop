using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using SafeLoop.Loop;
using System.Threading.Tasks;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventTemporaryBasal : ExecutionEvent, ifBasalEvent
    {
        public const string TAG = nameof(EventTemporaryBasal);
        public const string NS_EVENT_TYPE = "Temp Basal";

        public EventTemporaryBasal() : base()
        {
        }
        public override string getTag() => TAG;

        public override string getLabel()
        {
            return this.getDouble("basal")==0 ? "Basal suspension" : "Temporary Basal";
        }

        public override string getDescription()
        {
            if (this.getDouble("basal")==0)            
                return string.Format("Basal suspended for {0:0}", this.getDouble("duration"));
            

            return string.Format("Issuing basal {0:0.##} over {1:0}", this.getDouble("basal"), this.getDouble("duration"));
        }

        public Event createNew(SOURCE pSource, double pIU, double pDuration)
        {
       
            this.set("basal", pIU);
            this.set("duration", pDuration);

            return base.createNew(pSource, DESTINATION.MASTER);
        }

        public StretchedDose getAsDeferred()
        {
            var result = new StretchedDose()
            {
                type = StretchedDose.TYPE.TBASAL,
                datetime = this.getDate(),
                duration = (long?)getDouble("duration"),
                
            };

            result.setRate(getDouble("basal"));

            return result;
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");


            var result = await pContext.getPump().executeBasal(this.getDouble("basal"), (int)this.getDouble("duration"));
                if (result.isSuccess() == false)
                    return result;

            this.triggerStatusRefresh();

            return result;
        }

    }
}
