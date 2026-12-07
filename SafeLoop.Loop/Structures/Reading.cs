using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Reading
    {
        public double? value;
        public DateTimeOffset ts;
        public double? activity;
        public Dictionary<DateTimeOffset, double> history;

        public Reading(double? pValue, DateTimeOffset pTS, double? pActivity=null, Dictionary<DateTimeOffset, double> pHistory=null)
        {
            value = pValue;
            ts = pTS;
            activity = pActivity;
            history = pHistory;
        }

        public Dictionary<DateTimeOffset, double> getHistory()
        {
            return this.history== null ? new Dictionary<DateTimeOffset, double>() : this.history;
        }
    }
}
