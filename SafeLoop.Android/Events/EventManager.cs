using System;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    public class EventManager : BCL.EventManager
    {

        private Event.DELIVERY defaultDeliveryMethod;

        public EventManager(SL pSL) : base(pSL)
        {
            defaultDeliveryMethod = Event.DELIVERY.CLOUD;
        }

        public override bool execute(Event pEvent)
        {
            if (base.execute(pEvent) == false)
                return false;

            try
            {

                if (pEvent.state.Equals(Event.STATE.UNDEFINED) || pEvent.state.Equals(Event.STATE.PENDING))
                {


                    if (pEvent is ExecutionEvent)
                    {
                        pEvent.executionTimeout = DateTimeOffset.UtcNow.AddSeconds(Settings.EXECUTION_TIMEOUT);

                        if (pEvent.getDeliveryMethod().Equals(Event.DELIVERY.UNDEFINED))
                            pEvent.deliveryMethod = this.defaultDeliveryMethod;

                        /*
                        if (SL.settings.inMasterMode()==false && SL.settings.haveInternet() == false)
                        {
                            pEvent.getTransaction().changeState((int)Transaction.STATE.FAILED, false);
                            pEvent.changeState(Event.STATE.FAILED);
                            pEvent.getTransaction().errorMessage = "Internet not available";
                        }
                        else*/
                        {
                            pEvent.changeState(Event.STATE.PENDING, Transaction.STATE.QUEUED);
                        }

                    }
                    else
                    {
                        pEvent.changeState(Event.STATE.SUCCESS, Transaction.STATE.FINISHED);
                    }

                    if (pEvent.saveAs<Event>(true) == false)
                        return false;

                    Task.Run(() => { SL.bus.post<EventUpdate>(new EventUpdate(pEvent)); });

                    return true;
                }

                return pEvent.saveAs<Event>(true);

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during executing event (" + e.Message + ")", e);
            }

            return false;
        }

    }
}