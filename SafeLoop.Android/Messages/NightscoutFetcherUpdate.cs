using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using SafeLoop.BCL;

namespace SafeLoop.Droid.Messages
{
    public class NightscoutFetcherUpdate : Update
    {
        public const string TAG = "NightscoutFetcherUpdate";

        bool finished;

        public NightscoutFetcherUpdate(bool pIsFinished) : base()
        {
            finished = pIsFinished;
        }

        public bool isFinished()
        {
            return finished;
        }

        public override string getTag()
        {
            return TAG;
        }
    }
}