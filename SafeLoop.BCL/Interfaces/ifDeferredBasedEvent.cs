using System;
using SafeLoop.Loop;

namespace SafeLoop.BCL
{

    public interface ifUpdateReceiver
    {
        bool receiveUpdate(Update pUpdate);
    }

    public interface ifExecutionEvent
    {

    }

    public interface ifInsulinAdministration
    {
        bool loopActive();
        long? getSuspensionDuration();
    }

    public interface ifCareEvent
    {

    }

    public interface ifLiveFillIn
    {

    }


    public interface ifDeferredBasedEvent : ifLiveFillIn
    {
        StretchedDose getAsDeferred();
    }

    public interface ifBasalEvent : ifDeferredBasedEvent
    {      
    }

    public interface ifEBolusEvent : ifDeferredBasedEvent 
    {
    }

    public interface ifBolusEvent : ifLiveFillIn
    {
        Bolus getAsBolus();
    }


    public interface ifCarbsEvent : ifLiveFillIn
    {
        Carb getAsCarbs();
    }
}
