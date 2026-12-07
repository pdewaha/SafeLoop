using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace SafeLoop.BCL
{
    abstract public class Bus : module
    {

        protected class listenerItem
        {
            public int priority;
            public WeakReference<ifUpdateReceiver> receiver;
        }

        public const string TAG = "Bus";

        protected List<listenerItem> listeners;

        public Bus(SL pSL) : base(pSL)
        {
            listeners = new List<listenerItem>();
        }

        public void addListener(ifUpdateReceiver pReceiver, int pPriority=0) 
        {
            var item = findListener(pReceiver);
            if (item != null)
            {
                item.priority = Math.Max(item.priority, pPriority);
                return;
            }

            listeners.Add(new listenerItem()
            {
                priority = pPriority,
                receiver = new WeakReference<ifUpdateReceiver>(pReceiver, false)
            });
        }

        private listenerItem findListener(ifUpdateReceiver pReceiver)
        {
            ifUpdateReceiver tmp = null;

            foreach (var item in listeners)
                if (item.receiver.TryGetTarget(out tmp) && tmp != null)
                    if (tmp.Equals(pReceiver))
                        return item;

            return null;
        }
        public void removeListener(ifUpdateReceiver pReceiver)
        {

            var item = findListener(pReceiver);
            if (item!=null)
                listeners.Remove(item);
        }

        public virtual void Init()
        {

        }


        protected virtual void InvokeOnMainThread(Action pAction)
        {
            pAction?.Invoke();
        }

        protected void catcher(Update pUpdate)
        {
            var items = this.listeners.OrderByDescending(x => x.priority).ToList();

            foreach (var item in items)
            {
                ifUpdateReceiver tmp = null;
                if (item.receiver.TryGetTarget(out tmp) && tmp != null)
                {

                    InvokeOnMainThread(() =>
                    {
                        if (tmp.receiveUpdate(pUpdate) || pUpdate.isIntercepted())
                        {
                            pUpdate.setIntercepted(true);
                            return;
                        }
                    });
                }
            }
        }

        public virtual void post<T>(Update pUpdate, bool pAsync = false) where T : Update
        {
            catcher(pUpdate);
        }
    }
}
