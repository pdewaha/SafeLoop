using System;

namespace SafeLoop.BCL
{
    public class SessionEnded : Update

    {   public const string TAG = "SessionEnded";

        public override string getTag()
        {
            return Tag;
        }

        public SessionEnded()
        {
        }

    }
}
