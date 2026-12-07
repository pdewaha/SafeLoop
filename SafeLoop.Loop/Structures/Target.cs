using SafeLoop.Loop;
using System;
using static SafeLoop.Loop.ProfileConfiguration;

namespace SafeLoop.Loop
{
    public class Target
    {

        public enum TYPE
        {
            PROFILE = 0,
            TEMPORARY = 1
        }
        
        public DateTimeOffset? deadline { get; set; }
        public TYPE type { get; set; }
        public double high { get; set; }
        public double low { get; set; }

        public Target()
        {
        }
       

        public Target(ProfileSetting pProfile)
        {
            if (pProfile == null)
                return;

            this.deadline = null;// Loop.getTime();
            this.type = TYPE.PROFILE;
            this.high = pProfile.highTarget;
            this.low = pProfile.lowTarget;
        }


        public Target(DateTimeOffset pStart, double pHigh, double pLow, int pDuration)
        {
            deadline = pStart.AddMinutes(pDuration);
            high = pHigh;
            low = pLow;
            this.type = (pDuration == 0 ? TYPE.PROFILE : TYPE.TEMPORARY);
        }


        public bool isActive(DateTimeOffset? pTimeReference = null)
        {
            if (this.type.Equals(TYPE.PROFILE))
                return true;
            
            return this.deadline > (pTimeReference.HasValue ? pTimeReference.Value : Loop.getTime());
        }

        public int getAverage()
        {
            return (int)((high + low) / 2d);
        }


        public int getDuration()
        {
            return this.deadline.HasValue==false ? 0 : Math.Max(0, (int) (this.deadline.Value - Loop.getTime()).TotalMinutes);
        }

        public bool isTemporary()
        {
            return type.Equals(TYPE.TEMPORARY); 
        }

        public bool isActive()
        {
            return type.Equals(TYPE.PROFILE) || getDuration()>0;
        }

      

    }
}