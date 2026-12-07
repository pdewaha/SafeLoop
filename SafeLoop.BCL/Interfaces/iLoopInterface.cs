using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public interface iLoopInterface
    {
        Task<Result> executeUserTreatment(DateTimeOffset pTS, double pBolus, double pCarbs, double? pGlyx);
        Task<bool> execute(Reading pReading);
        Task<bool> runOptimizer();
        List<Metrics> loadRecent(DateTimeOffset pTS, int pBackCount, int pForwardCount);
    }
}
