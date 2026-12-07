using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Droid.Background
{
    public abstract class AAPSHandler
    {

        protected ifContext context;

        public AAPSHandler(ifContext pService)
        {
            context = pService;
        }
        public ifContext getContext()
        {
            return context;
        }

        public Status getStatus()
        {
            return this.context.getStatus();
        }

       
    }
}
