using System;

namespace iBot
{

    public class LogEntry
    {

        public DateTime ts;
        public string level;
        public string tag;
        public string message;
        public string additional;

        public LogEntry()
        {
        }

        public string getPrettyDateDelta()
        {
            return Utils.getPrettyDateDelta(ts);

        }

       
    }
}