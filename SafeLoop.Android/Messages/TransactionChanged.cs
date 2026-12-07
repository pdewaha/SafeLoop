using SafeLoop.BCL;
using SafeLoop.Common;

namespace SafeLoop.Droid
{
    public class TransactionChanged : Update
    {

        public const string TAG = "TransactionChanged";

        private Event evt;
        private Transaction transaction;
        private Transaction.PROGRESS progress;
        private Result result;

        public override string getTag()
        {
            return TAG;
        }

        public TransactionChanged(Event pE, Transaction pT, Transaction.PROGRESS pP, Result pResult=null)
        {
            this.evt = pE;
            this.transaction = pT;
            this.progress = pP;
            this.result = pResult;
        }

        public Event getEvent()
        {
            return this.evt;
        }
        public bool isFinished()
        {
            return this.progress.Equals(Transaction.PROGRESS.ENDED);
        }

        public Transaction getTransaction()
        {
            return transaction;
        }

        public Transaction.PROGRESS getProgress()
        {
            return this.progress;
        }

    }
}