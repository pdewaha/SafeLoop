using Android.Content;
using BCL.Common;
using Newtonsoft.Json;
 
using SafeLoop.Droid;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    class SetupProfiles : AAPSDirect
    {
        public const string TAG = "SetupProfiles";

        Profiles profiles;
        private TaskCompletionSourceWithTimeout<Profiles> tcs;
        Context context;
        public SetupProfiles(Context pC) : base (pC)
        {
            context = pC;
            profiles = null;
            tcs = new TaskCompletionSourceWithTimeout<Profiles>();
        }

        public async Task<BCL.Profiles> start(Action<int> pRetryCB = null, int pMaxAttempts = 1, int pWaitDuration = 10)
        {
            try
            {

                var command = new AAPSCommand(this.context);
                var profile = await command.execute("PROFILE STATUS", new string[] { "" }, false);
                if (profile.isSuccess() == false)
                    return null;

                var expected = NSTreatmentManager.extractProfileFromNSTreatment(profile.getMessage());

                command = new AAPSCommand(this.context);
                var list = await command.execute("PROFILE LIST", new string[] { "" }, false);
                if (profile.isSuccess() == false)
                    return null;

                var items = list.getMessage().Split("\n");

                string active = null;
                string key = null;
                for (var i = 0; i < items.Length; i++)
                {
                    var p = items[i].Substring(2).Trim();
                    
                    if (p.Equals(expected))
                    {
                        active = items[i].Substring(2).Trim();
                        key = items[i].Substring(0, 1);
                    }
                }

                if (active == null)
                    return null;

                Log.i(TAG, "SetupProfiles starting");

                this.registerToBus();

                command = new AAPSCommand(this.context);

                var result = await command.execute("PROFILE " + key, new string[] { "Profile Switch created" }, true);


                Log.i(TAG, "SetupProfiles found profile active ("+active+") with key ("+key+")");
                
                tcs.setTimeout(pWaitDuration);

                return await tcs.Task;
            }
            catch (TimeoutException e)
            {
                Log.d(TAG, "Waiting for profiles timed out");
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during setup profiles direct wait (" + e.Message + ")", e);
            }
            finally
            {
                this.unregisterFromBus();
            }

            return profiles;
        }




        public override bool receiveUpdate(Update pUpdate)
        {

            if (pUpdate is ProfilesUpdate == false)
                return base.receiveUpdate(pUpdate);

            try
            {
                Log.d(TAG, "Received new ProfilesUpdate");
                tcs.setResult((pUpdate as ProfilesUpdate).get());
                //this.profiles = ;
                return true;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during callback (" + e.Message + ")", e);
            }


            return false;
        }

    }
}