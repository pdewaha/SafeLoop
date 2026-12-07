using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public abstract class Model
    {
        protected Loop loop;
        protected DataSet history;
        protected Metrics current;

        public Model(Loop pLoop)
        {
            loop = pLoop;
            history = pLoop.getHistory();
        }

        public virtual bool init()
        {
            return true;
        }

    }
}
