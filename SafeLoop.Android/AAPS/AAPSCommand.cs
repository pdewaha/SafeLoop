using Android.Content;
using BCL.Common;
using Newtonsoft.Json;

using SafeLoop.Droid;
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using SafeLoop.Common;
using SafeLoop.Loop;

namespace SafeLoop.BCL
{
    class AAPSCommand 
    {
        public const string TAG = "AAPSCommand";

        private Context context;
       // private readonly SemaphoreSlim mutex = new SemaphoreSlim(1);

        public AAPSCommand(Context pC)
        {
            context = pC;
        }

        async public Task<Result> execute(string pCommand, string[] pSuccessPattern, bool pIsConfirmationJob=true)
        {

      /*      if (await mutex.WaitAsync((int) (Configuration.PUMP_EXECUTION_TIMEOUT * 1000 * 1.1d)) == false)
            {
                Log.w(TAG, "Semaphore denied access to pump");
                return new Result(false, "Couldn't get pump resource");
            }
      */

            try
            {           
                var aaps = new AAPSDirect(this.context as BackgroundService);

                Log.i(TAG, "Issuing command (" + pCommand + ") to aaps");

                var result = await aaps.startDirectCommand(pCommand, Configuration.PUMP_EXECUTION_TIMEOUT);

                if (result == null)
                {
                    Log.e(TAG, "Didn't receive response from AAPS on command(" + pCommand + ")");
                    return new Result(false, "No response");
                }

                if (evaluateResult(result, pSuccessPattern).isSuccess())
                {
                    return new Result(true, result);
                }

                if (pIsConfirmationJob)
                {
                    var challenge = makeChallengeResponse(result);

                    if (challenge == null)
                    {
                        Log.e(TAG, "Couldn't create challenge response using response (" + result + ")");
                        return new Result(false, result);
                    }

                    var responseAaps = new AAPSDirect(this.context as BackgroundService);
                    result = await responseAaps.startDirectCommand(challenge, Configuration.PUMP_EXECUTION_TIMEOUT);
                }

                if (result == null)
                {
                    Log.e(TAG, "Couldn't receive challenge response");
                    return new Result(false, "No challenge response");
                }

                return evaluateResult(result, pSuccessPattern);
            } catch (Exception e)
            {
                Log.e(TAG, "Had error during AAPSCommand (" + pCommand + ") with (" + e.Message + ")", e);
            }
            finally
            {
          //      mutex.Release();
            }

            return new Result(false, "Technical error");
        }
        private Result evaluateResult(string pPayload, string[] pSuccessPattern)
        {
            foreach (var pattern in pSuccessPattern)
            if (pPayload.ToLower().Contains(pattern.ToLower()))
                    return new Result(true, pPayload);

            return new Result(false, pPayload);
        }

        private string makeChallengeResponse(string pChallenge)
        {
            Regex regex = new Regex(@" with code ([A-Za-z]{3})$");
            //Regex regex = new Regex(@"To .* with code ([A-Za-z]{3})$");
            Match match = regex.Match(pChallenge);

            return (match.Success && match.Groups.Count == 2) ? match.Groups[1].Value : null;

        }
    }
}
