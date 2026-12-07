using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
using Status = SafeLoop.BCL.Status;

namespace SafeLoop.Droid.Messages
{
    public class StatusUpdate : DataSourceUpdate<Status>
    {
        ExtendedStatus originatingStatus;

        public StatusUpdate(Status pData, BCL.Nightscout.ExtendedStatus pOriginatingStatus=null) : base(pData)
        {
            originatingStatus = pOriginatingStatus;
        }

        public bool hasOriginal()
        {
            return this.originatingStatus != null;
        }

        public ExtendedStatus getOriginal()
        {
            return originatingStatus;
        }
    }
}