using Android.App;
using Android.Content;
using Android.Telephony;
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
    class SMSDirect : ifUpdateReceiver
    {
        public const string TAG = "SMSDirect";

        private Context context;
        private TaskCompletionSourceWithTimeout<string> tcs;

        public SMSDirect(Context pC)
        {
            context = pC;
            tcs = new TaskCompletionSourceWithTimeout<string>();
        }
        

        public async Task<string> start(string pNumber, string pCommand, int pWaitDuration = 10)
        {
            Log.i(TAG, "AAPDirect starting");

            SL.bus.addListener(this);

            try
            {
                tcs.setTimeout(pWaitDuration);
                SmsManager.Default.SendTextMessage(pNumber, null, pCommand, null, null);
                SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.COMMAND_SEND_INTENT, pCommand));
            }
            catch (Exception e)
            {
                Log.e(TAG, "Exception during aapsDirect (" + pCommand + ")", e);
            }
            finally
            {
                SL.bus.removeListener(this);
            }

            return await tcs.Task;
        }


        public virtual bool receiveUpdate(Update pUpdate)
        {

            if (pUpdate is ComMessage)
            {
                var update = (pUpdate as ComMessage);

                if (update.getType().Equals(ComMessage.TYPE.RECEIVED_SMS))
                {
                     tcs.setResult(update.getResult().getMessage());
                }
            }

            return false;
        }

    }
}
