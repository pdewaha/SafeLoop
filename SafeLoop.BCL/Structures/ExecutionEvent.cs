using Newtonsoft.Json;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Common;
using SafeLoop.Loop;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class ExecutionEvent : Event
    {

        public ExecutionEvent() : base()        {
            this.transaction = Transaction.createNew(Transaction.CHANNEL.UNKNOWN);
        }

        async public virtual Task<Result> execute(ifContext pContext)
        {


            return new Result(true);
        }

    }
}