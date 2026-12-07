using System;
using Android.OS;
//using Android.Support.V4.Widget;
using Android.Views;
using BCL.Common;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    public class AnalyticsFragment : SLFragment
    {
        public new static string TAG = nameof(AnalyticsFragment);

        public override string getTag() { return TAG; }

        public override string getTitle()
        {
            return "Analytics";
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

        }


        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.AnalyticsFragment, null);
        }

        public override void OnViewCreated(View view, Bundle savedInstanceState)
        {
            base.OnViewCreated(view, savedInstanceState);

            AddController<statisticsController>(Resource.Id.openApsView);
            AddController<phoneAndPumpDataController>(Resource.Id.pumpAndPhoneView);
            AddController<loopInsightsController>(Resource.Id.openApsInsights);
            AddController<analyticsTreatmentController>(Resource.Id.treatmentView);

            setupSwipeRefresh(Resource.Id.dashboardSwipeRefresh, async ()=>
            {
                SL.bus.post<StatusLoadRequest>(new StatusLoadRequest(true));
            });

        }
    }
}