using Android.OS;
using Android.Views;

namespace SafeLoop.Droid
{
    public class TreatmentFragment : SLFragment
    {

        public new static string TAG = nameof(TreatmentFragment);
        public override string getTag() { return TAG; }


        public override string getTitle()
        {
            return "Protocol";
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.TreatmentFragment, null); ;
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            AddController<hypoController>(Resource.Id.hypoView);
            AddController<carbController>(Resource.Id.carbView);
            AddController<bolusController>(Resource.Id.bolusView);
             //AddController<deferredController>(Resource.Id.deferredView);
            AddController<stopController>(Resource.Id.stopView);
            AddController<loopController>(Resource.Id.loopView);
        }
    }
}