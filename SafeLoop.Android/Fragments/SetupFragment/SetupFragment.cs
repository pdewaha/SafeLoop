using System;
using System.Threading.Tasks;
using Android.OS;
//using Android.Support.V4.App;
//using Android.Support.V4.Widget;
using Android.Views;
using BCL.Common;
using SafeLoop.BCL;
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    public class SetupFragment : SLFragment
    {
        public new static string TAG = nameof(SetupFragment);
        
        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Setup";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

        }

        public override void OnResume()
        {
            base.OnResume();
        }


        public override void OnStop()
        {
            base.OnStop();
        }

        public override void OnStart()
        {
            base.OnStart();
            (this.Activity as MainActivity).setOptionsVisible(false);
        }

        public override void OnPause()
        {
            base.OnPause();        
        }

        private void nightscoutSkip()
        {
            this.finalizeLogin();
        }

        private async Task setup()
        {
            try
            {

                if (Coordinator.get().haveAAPSReception() == false)
                {                    
                    var haveAdvanced = await new probeAdvancedAAPS(this.Activity).start();

                    Coordinator.get().requestMasterMode();                    
                }

                var needNightscout = Coordinator.get().haveAAPSReception() == false && Coordinator.get().isNightscoutWorkable() == false;
                var needPhonenumber = false; // Coordinator.get().haveAdvancedAAPSConnection() == false;

                if (needNightscout)
                {
                    //showNightscoutForm(Coordinator.haveAAPSReception());
                }

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during setup (" + e.Message + ")", e);
            }

        }

        private void finalizeLogin()
        {
            SL.storage.setBoolValue(Storage.SETUP_FINALIZED, true);            
            (this.Activity as MainActivity).initSessionState(true);
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.SetupFragment, null);
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            this.AddController<setupController>(Resource.Id.setupForm);

        }
    }
}