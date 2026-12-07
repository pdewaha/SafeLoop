using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public interface iPump
    {
        Task<Result> executeChangeProfile(string pProfile, double pModulation);
        Task<Result> executeEBolus(double pDose, int pDurationInMinutes);
        Task<Result> executeBasal(double pDosePerHour, int pDurationInMinutes);
        Task<Result> executeBolus(double pDose);        
        Task<Result> executeCarbs(int pCarbs);
        Task<Result> executeCancelTemporaryBasal();
        Task<Result> executeCancelEBolus();
        Task<Result> executeSetTarget(long pTarget, long pDuration);
        Task<Result> executeCancelTarget();

        Task<Result> executeOpenLoop();
        Task<Result> executeStopLoop();
        Task<Result> executeStartLoop();

        double getMinimumBasalDosagePerHour();
        double getBolusDosageIncrements();
        double getBasalDosageIncrements();
        double getBasalDurationIncrements();
        double getReservoir();
        double getBattery();
        StretchedDose getTemporaryBasal();
        StretchedDose getEBolus();
        
    }
}
