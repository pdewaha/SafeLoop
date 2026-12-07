using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
 
using SafeLoop.Common;
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    public class BGReadingHandler : AAPSHandler
    {
        public const string TAG = "BGReadingHandler";
        private static long lastID;
        public BGReadingHandler(BackgroundService pService) : base(pService)
        {
        }

        public bool execute(List<SafeLoop.BCL.Nightscout.SGV> pBGReadings)
        {
            try
            {

                var csettings = this.getContext().getCloudSettings();

                if (this.context.inMasterMode() == false)
                {
                    Log.c(TAG, "Not in Master Mode, not accepting BgReadings.");
                    return false;
                }

                var values = pBGReadings.Where(x=> true /*x.NsclientId.HasValue==false-*/).OrderBy(x => x.Mills!=null ? x.Mills : x.date).ToList();

                if (values.Count() == 0)
                {
                    Log.c(TAG, "Received empty bg reading list");
                    return false;
                }

                var last = values.Last();

                if (last.Mills.HasValue == false)
                    last.Mills = last.date;

                if (last.Mills.HasValue == false || lastID >= last.Mills)
                {
                    Log.d(TAG, "Received double information, ignoring");
                    return false;
                }

                lastID = last.Mills.Value;

                if (last!=null && (last.Mgdl.HasValue || last.sgv.HasValue)) {

                    var millis = last.Mills.HasValue ? last.Mills : last.date;
                    var reading = new Reading(last.Mgdl.HasValue ? last.Mgdl.Value : last.sgv.Value, new DateTimeOffset(CommonUtils.MillisToDate(millis).Value));

                    if (reading.ts < DateTimeOffset.UtcNow.AddMinutes(-1 * Configuration.BG_READING_FILTER_AGE))
                    {
                        Log.c(TAG, "Reading too old, ignoring");
                        return false;
                    }

                    SL.bus.post<BGReadingUpdate>(new BGReadingUpdate(reading));

                    Log.c(TAG, "Absorbed BG Reading ("+reading.value.Text()+")");
                    return true;
                }

                Log.c(TAG, "No bgreading provided");

            }
            catch (Exception e)
            {
                Log.c(TAG, "Error during bgReading handling", e.ToString());
            }

            return false;

        }     
    }
}
