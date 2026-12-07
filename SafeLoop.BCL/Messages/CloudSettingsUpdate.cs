using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace SafeLoop.BCL
{
    public class CloudSettingsUpdate : DataSourceUpdate<BCL.CloudSettings>
    {
        public CloudSettingsUpdate(BCL.CloudSettings pData) : base(pData)
        {

        }
    }
}