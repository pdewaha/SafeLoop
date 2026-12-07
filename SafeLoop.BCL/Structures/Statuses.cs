using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public partial class Statuses : CloudEntity
    {
        public const string TAG = "Statuses";
        public const string DOCUMENT = "Status/{session}";

        public Status current { get; set; }

        public Statuses()
        {

          
        }

        public static Status getLatest()        
        {

            if (Coordinator.get().inMasterMode())
                return Status.getFreshest<Status>();

             return Statuses.get<Statuses>()?.current;
        }        

        public async static Task<Status> fetchCurrent()
        {
            var result = await fetch<Statuses>(null, true);
            if (result == null)
                return null;

            return result.current;
        }

    }
}
