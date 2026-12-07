using SafeLoop.BCL;
using System;
using System.Threading.Tasks;

namespace BCL.Common
{
    public class TaskCompletionSourceWithTimeout<TResult> : TaskCompletionSource<TResult> where TResult : class
    {
        public const string TAG = "TaskWait";

        private bool blocked;

        public void setResult(TResult pR)
        {
            if (blocked)
                return;

            blocked = true;

            base.TrySetResult(pR);
        }

        public void setTimeout(int pTimeout)
        {


            System.Threading.Tasks.Task.Delay(pTimeout * 1000).ContinueWith((t) =>
            {

                if (blocked)
                    return;

                blocked = true;

                base.TrySetResult(null);

            });
        }



        /// <summary>
        /// Blocks while condition is true or timeout occurs.
        /// </summary>
        /// <param name="condition">The condition that will perpetuate the block.</param>
        /// <param name="frequency">The frequency at which the condition will be check, in milliseconds.</param>
        /// <param name="timeout">Timeout in milliseconds.</param>
        /// <exception cref="TimeoutException"></exception>
        /// <returns></returns>
        ///         
        /*
        public static async Task WaitWhile(Func<bool> condition, int frequency = 25, int timeout = -1)
        {

            
            Log.d(TAG, "Set timeout to (" + timeout.ToString() + ")");

            
            var waitTask = Task.Run(async () =>
            {
                while (condition()) await Task.Delay(frequency);
            });

            if (waitTask != await Task.WhenAny(waitTask, Task.Delay(timeout*1000)))
                throw new TimeoutException();
            
            //await WaitUntil(() => { return !condition(); }, frequency, timeout);
        }

        */

        /// <summary>
        /// Blocks until condition is true or timeout occurs.
        /// </summary>
        /// <param name="condition">The break condition.</param>
        /// <param name="frequency">The frequency at which the condition will be checked.</param>
        /// <param name="timeout">The timeout in milliseconds.</param>
        /// <returns></returns>
        /*
        public static async Task WaitUntil(Func<bool> condition, int frequency = 25, int timeout = -1)
        {
            Log.d(TAG, "Set timeout to (" + timeout.ToString() + ")");

            var waitTask = Task.Run(async () =>
            {
                while (!condition()) await Task.Delay(frequency);
            });

            if (waitTask != await Task.WhenAny(waitTask, Task.Delay(timeout * 1000)))
            {
                throw new TimeoutException();
            }
        }
        */
        /*
        public static async Task WaitUntil(Func<bool> condition, int frequency = 150, int timeout = -1)
        {
            Log.d(TAG, "Set timeout to (" + timeout.ToString() + ")");

            long waitTime = 0;
            
            while (condition()==false)
            {
                await System.Threading.Tasks.Task.Delay(frequency);

                waitTime += frequency;
                if (waitTime > timeout * 1000)
                {
                    Log.d(TAG, "TaskWaitUntil, timedout");
                    throw new TimeoutException();
                }
            }

            Log.d(TAG, "TaskWaitUntil, condition is met");
        }*/
    }
}
