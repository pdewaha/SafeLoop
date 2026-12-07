using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public static class Extensions
    {

        public static bool save(this Metrics pMetrics, bool pSyncCloud=false)
        {
            return Store.save<Metrics>(pMetrics, pMetrics.index.ToString(), pSyncCloud);
        }
    }
}
