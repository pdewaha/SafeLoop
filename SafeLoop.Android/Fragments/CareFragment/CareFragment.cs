using Android.OS;
using Android.Views;

namespace SafeLoop.Droid
{
    public class CareFragment : SLFragment
    {

        public new static string TAG = nameof(CareFragment);
        public override string getTag() { return TAG; }


        public override string getTitle()
        {
            return "Pump & care";
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.CareFragment, null); ;
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

           
      //      AddController<fingerBGController>(Resource.Id.careFinger);
            AddController<generalCareController>(Resource.Id.generalCare);
            //AddController<pumpController>(Resource.Id.pumpView);

        }
    }
}