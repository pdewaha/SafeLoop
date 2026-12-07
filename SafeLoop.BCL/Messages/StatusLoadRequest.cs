using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace SafeLoop.BCL
{
    public class StatusLoadRequest : Update
    {
        public const string TAG = "StatusLoadRequest";

        public override string getTag()
        {
            return TAG;
        }

        private bool forcedRefresh;

        public StatusLoadRequest(bool pForcedRefresh) : base()
        {
            forcedRefresh = pForcedRefresh;
        }

        public bool isForcedRefresh()
        {
            return forcedRefresh;
        }

    }
}