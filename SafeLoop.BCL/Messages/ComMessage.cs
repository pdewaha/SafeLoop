using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SafeLoop.Common;

namespace SafeLoop.BCL
{
    public class ComMessage : Update
    {
        public const string TAG = "ComMessage";

        public enum TYPE
        {
            COMMAND_SEND_SMS = 0,
            COMMAND_SEND_INTENT = 1,
            COMMAND_SEND_CONFIRMED = 2,
            COMMAND_SEND_DELIVERED = 3,
            RECEIVED_SMS = 4,
            RECEIVED_INTENT = 5,
        };


        protected TYPE type;
        protected Result result;
        protected string phonenumber;

        public ComMessage(TYPE pType, string pMessage, string pPhonenumber=null) : base()
        {
            type = pType;
            result = new Result(true, pMessage);
            phonenumber = pPhonenumber;
        }

        public ComMessage(TYPE pType, Result pResult=null, string pPhonenumber=null) : base()
        {
            type = pType;
            result = pResult;
            phonenumber = pPhonenumber;
        }

        public string getPhonenumber()
        {
            return this.phonenumber;
        }

        public Result getResult()
        {
            return this.result;
        }
        public override string getTag()
        {
            return TAG;
        }

        public TYPE getType()
        {
            return type;
        }

        public ComMessage reply(string pMessage)
        {
            return new ComMessage(this.getType()==TYPE.RECEIVED_SMS ? TYPE.COMMAND_SEND_SMS : TYPE.COMMAND_SEND_INTENT, pMessage, this.getPhonenumber());
        }
        public string getMessage()
        {
            return this.result.getMessage();
        }
    }
}