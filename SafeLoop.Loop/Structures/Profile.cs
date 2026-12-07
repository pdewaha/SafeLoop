using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class Profile
    {
        public string name { get; set; }
        public double modulation { get; set; }
        public DateTimeOffset? deadline { get; set; }

        public Profile()
        {
            name = "Profile1";
            modulation = 1d;
            deadline = null;                
        }

        public string getName()
        {
            return name;
        }

        public long getDuration()
        {
            return this.deadline.HasValue==false ? 0 : Math.Max(0, (long) (deadline.Value - Loop.getTime()).TotalMinutes);
        }


        public double getModulation(DateTimeOffset? pPivotDate=null)
        {
            if (deadline.HasValue == false)
                return modulation;

            if (deadline.HasValue && (pPivotDate.HasValue ? pPivotDate.Value : Loop.getTime()) < deadline.Value)
                return modulation;

            return 1d;
        }

        public bool isTemporary()
        {
            return deadline.HasValue;
        }
    }
}
