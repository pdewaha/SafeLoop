using SafeLoop.BCL;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class Logs : CloudEntity
    {
        public const string TAG = "Logs";
        public const string DOCUMENT = "Logs/{session}";

        public override string id { get; set; }
        public override DateTimeOffset datetime { get; set; }

        public List<LogEntry> entries { get; set; }
        
        public Logs()
        {
            this.entries = new List<LogEntry>();
        }
        /*
        public void Add(DateTimeOffset pTS, string pTAG, string pMessage, string pAdditional)
        {
            this.entries.Add(new LogEntry()
            {
                ts = pTS,
                level = pLevel,
                tag = pTAG,
                message = pMessage,
                additional = pAdditional
            });
        }
        */
    }
}
