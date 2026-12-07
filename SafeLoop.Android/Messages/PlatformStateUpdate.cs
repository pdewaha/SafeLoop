using SafeLoop.Droid;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL.Messages
{
    public class PlatformStateUpdate : DataSourceUpdate<BCL.PlatformState>
    {
        public PlatformStateUpdate(BCL.PlatformState pData) : base(pData)
        {

        }
    }
}