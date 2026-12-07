using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Loop;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventRequestOptimizer : ExecutionEvent
    {
        public const string TAG = nameof(EventRequestOptimizer);



        public EventRequestOptimizer() : base()
        {
        }

        public override string getTag() => TAG;

  
        public override string getLabel()
        {
            return "Requesting optimizer";
        }

        public override string getDescription()
        {
            return "Analyze historical data and optimize";
        }
        public override bool shouldShowDetail()
        {
            return true;
        }

        public Event createNew(SOURCE pSource)
        {                    
            return base.createNew(pSource, DESTINATION.MASTER);
        }

        async public override Task<Result> execute(ifContext pContext)
        {

            SL.bus.post<RequestOptimizer>(new RequestOptimizer());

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
