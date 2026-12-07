using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SafeLoop.BCL;
using SafeLoop.Loop;

namespace SafeLoop.Droid.Messages
{
    public class BGReadingUpdate : Update
    {
        public const string TAG = "BGReadingUpdate";

        private Reading reading;

        public BGReadingUpdate(Reading pReading) : base()
        {
            reading = pReading;
        }

        public override string getTag()
        {
            return TAG;
        }

        public Reading getReading()
        {
            return this.reading;
        }
    }
}