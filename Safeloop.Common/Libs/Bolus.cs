using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Bolus
    {
        public DateTimeOffset datetime { get; set; }
        public double absolute { get; set; }

        public Bolus()
        {

        }

        public Bolus(DateTimeOffset pTS, double pDose)
        {
            datetime = pTS;
            absolute = pDose;
        }

        public TimeSpan getAge()
        {
            return DateTimeOffset.Now - datetime;
        }

        public bool Equals(Bolus pB)
        {
            return pB != null && (pB.datetime == this.datetime);
        }

        public Bolus fuse(Bolus pBolus)
        {
            this.absolute += pBolus.absolute;
            this.datetime = this.datetime > pBolus.datetime ? this.datetime : pBolus.datetime;

            return this;
        }
    }
}
