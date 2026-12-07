using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;
using SafeLoop.Loop;
using System.Threading.Tasks;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventPing : ExecutionEvent
    {
        public const string TAG = nameof(EventPing);

        public EventPing() : base()
        {
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Ping inquiry";
        }
        public override string getDescription()
        {
            return "Ping inquiry";
        }

        public Event createNew(SOURCE pSource)
        {   
            return base.createNew(pSource, DESTINATION.MASTER);            
        }

        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            return new Result(true);
        }
    }
}
