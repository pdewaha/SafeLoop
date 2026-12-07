using SafeLoop.BCL;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class Tuning : CloudEntity
    {
        public const string TAG = "Tuning";
        public const string DOCUMENT = "Tuning/{session}";

      

        public override string id { get; set; }
        public override DateTimeOffset datetime { get; set; }
        public Dictionary<int, List<Optimization>> optimizations { get; set; }
        
        public static Tuning getLatest()
        {

            if (Coordinator.get().inMasterMode())
                return Tuning.getFreshest<Tuning>();

            return Tuning.get<Tuning>();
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
