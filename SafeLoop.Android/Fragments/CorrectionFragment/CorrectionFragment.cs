using Android.OS;
using Android.Views;
using Android.Widget;

namespace SafeLoop.Droid
{
    public class CorrectionFragment : SLFragment
    {

        public new static string TAG = nameof(CorrectionFragment);
        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Correction";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Create your fragment here
        }


        public override bool UserVisibleHint
        {
            get
            {
                return base.UserVisibleHint;
            }
            set
            {
                base.UserVisibleHint = value;
                if (value)
                {
                    //                 calculate();
                }
                //Log.d(TAG, "Changed visbility (" + value.ToString() + ")");
            }
        }


        public override void OnResume()
        {
            base.OnResume();
        }
        public override void OnStart()
        {
            base.OnStart();

        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            var ignored = base.OnCreateView(inflater, container, savedInstanceState);
            var view = inflater.Inflate(Resource.Layout.LogFragment, null);
            var table = view.FindViewById<ListView>(Resource.Id.LogView);


            //this.AddController();

            return view;
        }

    }
}