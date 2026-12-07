using SafeLoop.BCL;
using SafeLoop.Common;
using SQLite;
using System;
using System.Collections.Generic;

namespace SafeLoop.BCL
{

    public class LogEntry
    {
        public const string TAG = "LogEntry";

        [PrimaryKey, AutoIncrement]
        public int id { get; set; }

        [Indexed]
        public DateTime ts { get; set; }
        public string level { get; set; }
        public string tag { get; set; }
        public string message { get; set; }
        public string additional { get; set; }

        public LogEntry()
        {
        }

        public string getPrettyDateDelta(bool pToLocal = false)
        {
            return CommonUtils.getPrettyDateDelta(pToLocal ? ts.ToLocalTime() : ts);

        }

        public static List<LogEntry> load(int pCount)
        {
            var db = SL.log.getDBConnection();

            if (db == null)
            {
                Log.e(TAG, "Couldn't load db driver for logs database");
                return null;
            }

            return db.Query<LogEntry>("SELECT * FROM LogEntry order by ts desc LIMIT ?", pCount);
        }
    }
}