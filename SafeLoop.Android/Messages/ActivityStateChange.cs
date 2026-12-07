using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace SafeLoop.BCL
{
    public class ActivityStateChange : Update
    {
        public const string TAG = "ActivityStateChange";

        public override string getTag()
        {
            return TAG;
        }

        private bool isactive;

        public ActivityStateChange(bool pIsActive) : base()
        {
            isactive = pIsActive;
        }

        public bool isActive()
        {
            return isactive;
        }

    }
}