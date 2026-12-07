using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using SafeLoop.BCL.Nightscout;

namespace SafeLoop.BCL
{
    public class StatusImport : DataSourceUpdate<BCL.Status>
    {

        public StatusImport(BCL.Status pData) : base(pData)
        {
        }
    }
}