namespace SafeLoop.BCL
{
    public abstract class module /*: ifEventCatcher*/
    {

        public SL core;

        public module(SL core)
        {
            this.core = core;
        }

        /*public virtual void catchEvent(smEvent pE)
        {

        }*/
    }
}