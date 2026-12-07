using System;

namespace SafeLoop.Loop
{
    public class LoopStatus
    {

        public enum STATUS
        {
            OFFLINE = 0,
            SUSPEND_INSULIN = 1,
            LOW_BG_SUSPEND = 2,
            MODERATE = 3,
            AGGRESSIVE =4,
            AAPS = 5
        };


        // need to rethink everything
        public STATUS state { get; set; }
        public STATUS? temporaryState { get; set; }
        public  DateTimeOffset? deadline { get; set; }

        public LoopStatus()
        {
            deadline = null;
            temporaryState = null;
        }

        public void setState(STATUS pMode, long? pDuration)
        {
            if (pDuration.HasValue && pDuration.Value > 0)
            {
                this.temporaryState = pMode;
                this.deadline = Loop.getTime().AddMinutes(pDuration.Value);
            }   else
            {
                this.state = pMode;
                this.temporaryState = null;
                this.deadline = null;
            }
        }

        public bool cancelTemporary()
        {
            this.temporaryState = null;
            this.deadline = null;

            return true;
        }

        public bool isTemporary()
        {
            return (getDuration() > 0 && temporaryState.HasValue);
        }

        public STATUS getBaseStatus()
        {
            return (STATUS) this.state;
        }

        public STATUS getStatus()
        {
            return isTemporary() ? temporaryState.Value : this.state;
        }

        public LoopStatus(STATUS pStatus)
        {
            state = pStatus;
        }

        public bool isActive(STATUS pStatus)
        {
            return getStatus().Equals(pStatus);
        }


        public static string ToString(STATUS pS)
        {
            switch (pS)
            {
                case STATUS.AAPS:
                    return "AAPS";
                case STATUS.AGGRESSIVE:
                    return "Aggressive";
                case STATUS.MODERATE:
                    return "Moderate";
                case STATUS.LOW_BG_SUSPEND:
                    return "Low suspend";
                case STATUS.SUSPEND_INSULIN:
                    return "Stop insulin";
                case STATUS.OFFLINE:
                    return "Offline";

            }

            return "";
        }

        public string ToString()
        {
            return ToString(getStatus());
        }
        /*
        public bool isEnabled()
        {
            return ((STATUS)this.state).Equals(STATUS.OFFLINE) ==false;
        }

        public bool isSuspended()
        {
            return ((STATUS)this.state).Equals(STATUS.SUSPENDED) && (deadline.HasValue==false || getDuration()>0);
        }

        public bool isDisabled()
        {
            return ((STATUS)this.state).Equals(STATUS.OFFLINE) && (deadline.HasValue==false || getDuration()>0);
        }
        */
        public long getDuration()
        {
            return deadline.HasValue==false? 0 :  (long)(deadline.Value - Loop.getTime()).TotalMinutes;
        }
    }
}