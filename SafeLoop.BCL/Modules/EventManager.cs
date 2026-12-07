using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class EventManager : BCL.module
    {

        public const string TAG = "EventManager";

        public EventManager(SL pSL) : base(pSL)
        {
        }

        public List<Event> getEventsByIndex(long pIndex)
        {
            return Store.loadByIndex<Event>(pIndex);
        }

        public List<Event> getEventsByRange(DateTimeOffset pStartDate, DateTimeOffset pStopDate)
        {
            return Store.loadByTypeAndRange<Event>(pStartDate, pStopDate);
        }

        public virtual void EventFinished(Event pE, SafeLoop.Common.Result pR, Status pCurrentStatus)
        {

        }

        public List<Event> getEventsByID(List<string> pIDs)
        {

                List<Event> result = new List<Event>();

                foreach (var id in pIDs)
                {

                    var e = Event.get<Event>(id);
                    if (e != null)
                        result.Add(e);
                }

            return result;
        }
        public virtual bool execute(Event pEvent)
        {
            return true;
        }

    }
}
