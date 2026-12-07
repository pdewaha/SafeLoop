using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class LoopResult
    {
        public const string TAG = "LoopResult";
        public enum RESULT
        {
            NOT_RUN,
            IGNORED,
            IGNORED_OFFLINE,
            FAILED,
            TECHNICAL_FAIL,
            SUCCESS
        };

        public LoopResult()
        {
            errors = new Dictionary<int, string>();
        }

        public void Add(Loop.ERROR pError, string pReason)
        {
            Log.e(TAG, pReason);

            this.errors[(int)pError] = pReason;
        }

        public RESULT result { get; set; }
        public double runtime { get; set; }

        public Dictionary<int, string> errors { get; set; }
        public List<Decision> decisions { get; set; }
    }
}
