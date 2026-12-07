using Android.App;
using Android.Content;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{/*
    public class Instructions
    {
        public const string TAG = "Instructions";
        
        private Dictionary<string, string> properties;

        public Instructions(SOURCE pSource, string pTransactionDescription)
        {

            creation = DateTimeOffset.Now;

            transaction = Transaction.createNew(pTransactionDescription, (int)pSource, SL.storage.getString(Storage.SETTING_USERNAME, Settings.SETTING_DEFAULT_USERNAME));

            context = new Dictionary<string, string>();
        }


        public void commit(Event.EVENT_TAG pTag, Dictionary<string, string> pContext = null)
        {

            contextTag = pTag;

            if (pContext != null)
                pContext.ToList().ForEach(x => context[x.Key] = x.Value);

            makeExecutionPlan();            

            foreach (var job in this.transaction.getJobs())
                job.getData().ToList().ForEach(x => context[x.Key] = x.Value);
        }

        private async Task<bool> prepareTransactionAndSubmit()
        {
            if (modes.Count() == 0)
            {
                Log.i(TAG, "Not executing treatment transaction, as there no instructions/needed");
                return true;
            }

            if (await transaction.saveAllAndQueue() == false)
            {
                return false;
            }

            var intent = new Intent(BackgroundService.BackgroundService.ACTION_SPOOL_TRANSACTION, null, Application.Context, typeof(BackgroundService.BackgroundService));

            intent.PutExtra(BackgroundService.BackgroundService.INTENT_TRANSACTION_ID, transaction.getID());

            Application.Context.StartForegroundService(intent);

            return true;
        }

        public async Task<bool> execute()
        {

            if (context == null)
            {
                throw new Exception("Have no context, can't execute instructions");
            }

            var evt = Event.fromTransaction(transaction, contextTag, context);

            transaction.Event = evt.id;

            if (await prepareTransactionAndSubmit() == false)
            {
                return false;
            }

            return await evt.save<Event>();
        }        
    }*/
}