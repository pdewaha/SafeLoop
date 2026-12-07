using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public interface iDB
    {        
        bool save(Metrics pMetric);        
        List<Metrics> loadRecent(DateTimeOffset pPivot, int pBackwardCount, int pForwardCount);


    }
}
