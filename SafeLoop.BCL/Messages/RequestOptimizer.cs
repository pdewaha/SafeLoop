using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class RequestOptimizer : Update
    {
        public const string TAG = "RequestOptimizer";


        public RequestOptimizer() : base()
        {
        }

        
        public override string getTag()
        {
            return TAG;
        }
    }
}