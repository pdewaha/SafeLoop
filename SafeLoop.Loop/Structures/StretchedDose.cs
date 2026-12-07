using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class StretchedDose
    {
        public const string TAG = "StretchedDose";

        public enum TYPE
        {
            BASAL = 0,
            TBASAL = 1,
            EBOLUS = 2
        }

        public TYPE type { get; set; }
        public double rate { get; set; }
        public double absolute { get; set; }
        public long? duration { get; set; }
        public DateTimeOffset datetime { get; set; }

        public bool isActive(DateTimeOffset? pForDate = null)
        {
            var tmpDate = pForDate.HasValue ? pForDate.Value : Loop.getTime();

            return tmpDate > this.datetime && tmpDate < this.getEndDate();
        }

        public long remaining()
        {
            return (long)(datetime.AddMinutes(duration.Value) - Loop.getTime()).TotalSeconds;
        }

        public long activeSince()
        {
            return (long)(Loop.getTime() - datetime).TotalSeconds;
        }

        public DateTimeOffset getEndDate()
        {
            return this.datetime.AddMinutes(duration.Value);
        }

        public void setAbsolute(double pAbsolute)
        {
            absolute = pAbsolute; 
            rate = pAbsolute / (duration.Value / 60d);
        }

        public void setRate(double pRate)
        {
            rate = pRate;
            absolute = pRate * (duration.Value / 60d);
        }
        public bool isSuspended()
        {
            return rate == 0;
        }
        public bool isActiveDuringWholeNextSlot(Metrics pMetrics)
        {
            return isActive(pMetrics.datetime.AddSeconds(Configuration.READING_INTERVAL));// this.datetime < pMetrics.datetime && this.datetime.AddMinutes(duration.Value) > pMetrics.datetime.AddMinutes(5);
        }

        public bool isActiveDuringWholeSlot(Metrics pMetrics)
        {
            return isActive(pMetrics.datetime);// this.datetime < pMetrics.datetime && this.datetime.AddMinutes(duration.Value) > pMetrics.datetime.AddMinutes(5);
        }
        public bool isTemporaryBasal()
        {
            return type.Equals(TYPE.TBASAL);
        }

        public double getDoseFor(Metrics pMetrics)
        {
            var endDate = this.datetime.AddMinutes(duration.Value);

            if (isActiveDuringWholeSlot(pMetrics))
                return absolute / 12d;

            if (datetime > pMetrics.datetime)
                return (5d - (datetime     - pMetrics.datetime).TotalMinutes) * absolute / 60d;

            if (endDate > pMetrics.datetime && endDate < pMetrics.datetime.AddMinutes(5))
                return (endDate - pMetrics.datetime).TotalMinutes * absolute / 60d;

            return 0.0d;
        }

        public bool Equals(StretchedDose pT)
        {

            if (pT == null)
                return false;

            if (pT.type != this.type || pT.duration != this.duration)
                return false;

            if (pT.type.Equals(TYPE.EBOLUS) && pT.absolute != this.absolute)
                return false;

            if ((pT.type.Equals(TYPE.TBASAL) || (pT.type.Equals(TYPE.BASAL))) && pT.rate != this.rate)
                return false;

            return true;
        }

        public double getEnactedIn(double pMins)
        {
            if (absolute == 0 && rate > 0 || rate == 0 && absolute > 0)
                Log.e("Deferred", "Anomalie, have 0 rate or absolute but other is > 0");

            return ((double)duration.Value) < 60d ? ((double)absolute) / ((double)duration.Value / (double)pMins) : (double)rate / (60d / (double)pMins);
        }


    }


}
