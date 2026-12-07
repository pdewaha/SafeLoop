using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace SafeLoop.Droid.Messages
{
    public class LoopDebug : Update
    {
        public const string TAG = "LoopDebug";

        public enum MODE
        {
            RECALCULATE,

        }

        private MODE mode;

        public override string getTag()
        {
            return TAG;
        }

        public LoopDebug(MODE pMode) : base()
        {
            mode = pMode;
        }

        public MODE getMode()
        {
            return mode;
        }
    }
}