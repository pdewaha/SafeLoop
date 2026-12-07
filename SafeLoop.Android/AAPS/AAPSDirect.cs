using Android.App;
using Android.Content;
using BCL.Common;
using Newtonsoft.Json;
 
using SafeLoop.Droid;
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    class AAPSDirect : ifUpdateReceiver
    {
        public const string TAG = "AAPSDirect";

        private Context context;
        private string answer;
        private int registrationCount;
        private TaskCompletionSourceWithTimeout<string> tcs;

        public AAPSDirect(Context pC)
        {
            context = pC;   
            answer = null;
            registrationCount = 0;
            tcs = new TaskCompletionSourceWithTimeout<string>();
        }

        protected void registerToBus()
        {
            if (registrationCount==0)
                SL.bus.addListener(this, 100);

            registrationCount += 1;
        }

        protected void unregisterFromBus()
        {
            registrationCount -= 1;

            if (registrationCount==0)
                SL.bus.removeListener(this);
        }


        public async Task<string> startDirectCommand(string pCommand, int pWaitDuration, ComMessage.TYPE pMode = ComMessage.TYPE.COMMAND_SEND_INTENT)
        {
            Log.i(TAG, "AAPDirect starting");

     
            this.registerToBus();
            
            try
            {
                try
                {
                    tcs.setTimeout(pWaitDuration);

                    SL.bus.post<ComMessage>(new ComMessage(pMode, pCommand));

                    return await tcs.Task;
                    //await TaskWait.WaitWhile(() => { return answer != null; }, 150, pWaitDuration);
                }
                catch (TimeoutException e)
                {
                    Log.i(TAG, "Direct AAPS Command (" + pCommand + "), timeout");
                }
            }

            catch (Exception e)
            {
                Log.e(TAG, "Exception during aapsDirect (" + pCommand + ")", e);
            }
            finally
            {
                unregisterFromBus();                
            }

            return null;
        }


        public virtual bool receiveUpdate(Update pUpdate)
        {

            if (pUpdate is ComMessage)
            {
                var update = (pUpdate as ComMessage);

                if (update.getType().Equals(ComMessage.TYPE.RECEIVED_INTENT) || update.getType().Equals(ComMessage.TYPE.RECEIVED_SMS))
                {
                     tcs.setResult(update.getResult().getMessage());
                }
            }

            return false;
        }

    }
}
