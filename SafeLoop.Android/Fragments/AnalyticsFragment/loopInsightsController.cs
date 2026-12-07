using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System;
using System.Linq;

namespace SafeLoop.Droid
{
    class loopInsightsController : viewController
    {
        public const string TAG = "loopInsightsController";

        string opinion;

        public override void OnCreate()
        {
            base.OnCreate();
        }

        public async override void dataUpdate(Status pStatus)
        {
            try
            {
                var explanationView = view?.FindViewById<TextView>(Resource.Id.apsExplanation);
                if (explanationView == null)
                    return;

                var result = "";
                var decisions = pStatus?.conclusion?.decisions?.Where(x => x != null && x.isChosen()).ToList();

                if (decisions != null && decisions.Count > 0)
                {
                    foreach (var item in decisions)
                        result += item.ToString() + "\n";
                }

                explanationView.Text = string.IsNullOrEmpty(result) ? "No decision" : result;
            }
            catch (Exception)
            {
            }
        }
    }
}