using SQLite;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class Transaction
    {
        public const string TAG = "Transaction";

        public enum CHANNEL
        {
            UNKNOWN = 0,
            SMS = 1,
            INTENT = 2
        }

        public enum PROGRESS
        {
            STARTED = 0,
            STALLING = 1,
            PROGRESS = 2,
            ENDED = 3
        }

        public enum STATE
        {
            INCREATION = 0,
            QUEUED = 1,
            STARTED = 2,
            FAILED = 3,
            FINISHED = 4
        }


        public STATE state { get; set; }
        public CHANNEL channel { get; set; }
        public bool silenceMode { get; set; }

        [Indexed]
        public DateTimeOffset? created { get; set; } 
        public DateTimeOffset? started { get; set; }
        public DateTimeOffset? ended { get; set; }
        public string message { get; set; }
        public bool success { get; set; }
        public List<string> log { get;set; }
    

        private ifContext context;

        public bool isSilent()
        {
            return this.silenceMode;
        }

        public Transaction()
        {
            this.log = new List<string>();
        }


        public CHANNEL getChannel()
        {
            return (CHANNEL)channel;
        }


        public bool wasSuccess()
        {
            return state.Equals(STATE.FINISHED);
        }

        public bool isFinished()
        {
            return wasSuccess() || state.Equals(STATE.FAILED);
        }

     
        public static Transaction createNew(Transaction.CHANNEL pChannel)
        {
            var transaction = new Transaction();       
            transaction.state = (int) STATE.INCREATION;
            transaction.created = DateTimeOffset.UtcNow;
            transaction.channel = pChannel;
            
            return transaction;
        }

    }
}