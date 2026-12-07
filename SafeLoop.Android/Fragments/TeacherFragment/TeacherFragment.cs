using Android.OS;
using Android.Views;


namespace SafeLoop.Droid
{
    public class TeacherFragment : SLFragment
    {

        public new static string TAG = nameof(TeacherFragment);

        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Teacher";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
        }

        public override void OnResume()
        {
            base.OnResume();
            Log.d(TAG, "onResume");

        }

        public override void OnStart()
        {
            base.OnStart();
            Log.d(TAG, "onStart");
        }

        public override void OnPause()
        {
            base.OnPause();
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.TeacherFragment, null);
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            //     this.AddController<chartController>(Resource.Id.bgChart);

            AddController<bgHeaderController>(Resource.Id.bgHeader);

            AddController<hypoController>(Resource.Id.hypoView);

            AddController<carbController>(Resource.Id.carbView);

        }
    }
}