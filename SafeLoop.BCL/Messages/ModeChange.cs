using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class ModeChange : Update
    {
        public const string TAG = "ModeChange";
        private bool masterEnabled;

        public override string getTag()
        {
            return TAG;
        }

        public ModeChange(bool pIsMasterEnabled) : base()
        {
            masterEnabled = pIsMasterEnabled;
        }

        public bool isMasterEnabled()
        {
            return masterEnabled;
        }
    }
}