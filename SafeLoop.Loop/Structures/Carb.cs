using SafeLoop.Common;
using System;

namespace SafeLoop.Loop
{

    public class Carb
    {
        public string id { get; set; }
        public DateTimeOffset datetime { get; set; }
        public double carb { get; set; }

        public string ToFormatted(bool pShortform = false)
        {
            var longForm = string.Format("<b>{0}</b><i>g</i> <b>{1:0}</b><i>{2}</i> ago", carb, CommonUtils.dateToPrettyAge(datetime, false), CommonUtils.dateToPrettyAgeUnit(datetime, false, false));
            var shortForm = string.Format("<b>{0}</b><i>g</i>, <b>{1:0}</b><i>{2}</i> ago", carb, CommonUtils.dateToPrettyAge(datetime, false), CommonUtils.dateToPrettyAgeUnit(datetime, true, false));

            return pShortform ? shortForm : longForm;
        }

        public TimeSpan getAge()
        {
            return DateTimeOffset.Now - datetime;
        }

        public bool Equals(Carb pB)
        {
            return pB != null && (carb == pB.carb);
        }

        public Carb fuse(Carb pCarb)
        {
            this.carb += pCarb.carb;
            this.datetime = this.datetime > pCarb.datetime ? this.datetime : pCarb.datetime;

            return this;
        }
    }
}