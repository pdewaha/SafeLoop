using SafeLoop.BCL.Nightscout;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class EventAlarm : Event, ifExecutionEvent
    {

        public const string TAG = nameof(EventAlarm);

        public EventAlarm() : base()
        {
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Alarm";
        }

        public override string getDescription()
        {
            if (this.source.Equals(SOURCE.HUMAN))
                return "Caretaker initiated Alarm";

            string message = null;
            
            switch (this.getLevel())
            {
                case Alerts.LEVEL.HIGH_ALERT:
                    message = string.Format("High alert with {0:0}bg", this.getDouble("bg"));
                    break;

                case Alerts.LEVEL.HIGH_WARNING:
                    message = string.Format("High warning with {0:0}bg", this.getDouble("bg"));
                    break;

                case Alerts.LEVEL.LOW_WARNING:
                    message = string.Format("Low warning with {0:0}bg", this.getDouble("bg"));
                    break;

                case Alerts.LEVEL.LOW_ALERT:
                    message = string.Format("Urgent low alert with {0:0}bg", this.getDouble("bg"));
                    break;
            }

            return message!=null ? message : "Automated alarm";
        }

        public Alerts.INTENSITY getIntensity()
        {
            return (Alerts.INTENSITY) (int) this.getDouble("intensity");
        }

        public Event createNew(SOURCE pSource, Alerts.LEVEL pLevel, Alerts.INTENSITY pIntensity, long? pBG)
        {

            if (pBG.HasValue)
                this.set("bg", pBG.Value);

            this.set("intensity", (int) pIntensity);
            this.set("level", (int)pLevel);            

            return base.createNew(pSource, DESTINATION.ALL);            
        }

        public Alerts.LEVEL getLevel()
        {
            return (Alerts.LEVEL) (int) this.getDouble("level");
        }

        public bool excecute()
        {

            SL.bus.post<AlarmRequest>(new AlarmRequest(this));

            return true;
        }
    }
}
