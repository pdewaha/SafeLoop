using SafeLoop.BCL;
using System;

namespace SafeLoop.Droid.Messages
{
    public class LogUploadRequest : Update

    {   public const string TAG = "LogUploadRequest";

        public override string getTag()
        {
            return Tag;
        }

        public LogUploadRequest()
        {
        }
    }
}
