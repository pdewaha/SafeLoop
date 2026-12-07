using System;
using Android.OS;
//using Android.Support.V4.App;
//using Android.Support.V4.Widget;
using Android.Views;
using BCL.Common;

namespace SafeLoop.Droid
{
    public class DisclaimerFragment : SLFragment
    {
        public new static string TAG = nameof(DisclaimerFragment);
        
        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Disclaimer";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

        }

        public override void OnResume()
        {
            base.OnResume();
         //   (this.Activity as MainActivity).progress.bar.Indeterminate = true;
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

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.disclaimerFragment, null);
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            this.AddController<disclaimerController>(Resource.Id.disclaimerForm);

        }
    }
}