using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class ReRunStatusUpdate : Update
    {
        public const string TAG = "ReRunStatus";


        private bool refreshLoop;

        public ReRunStatusUpdate(bool pLoopToo) : base()
        {
            refreshLoop = pLoopToo;
        }

        public bool shouldRefreshLoopToo()
        {
            return this.refreshLoop;
        }
        public override string getTag()
        {
            return TAG;
        }
    }
}