
using Android.App;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;

namespace SafeLoop.Droid
{
    class OptimizationDetailDialog : SafeLoop.Droid.Dialogs.Dialog<bool>

    {

        public const string TAG = "OptimizationDetailDialog";

        protected Event evt;
        protected View view;

        public OptimizationDetailDialog(Activity pActivity, Event pEvent) : base(pActivity, "Details")
        {
            evt = pEvent;

            createView();

            alert.SetPositiveButton("Close", (senderAlert, args) =>
            {
                setResult(true);
            });

        }

        protected void createView()
        {
            view = setCustomView(Resource.Layout.EventDetailDialog);

            view.FindViewById<TextView>(Resource.Id.EventTag).Text = evt.getLabel();
            view.FindViewById<TextView>(Resource.Id.EventAuthor).Text = evt.creator.author;

            var stateView = view.FindViewById<TextView>(Resource.Id.EventState);
            stateView.Text = ((Event.STATE)evt.state).ToString();

            var level = ViewUtils.ATTENTION_LEVEL.OK;
            if (Event.STATE.FAILED.Equals(((Event.STATE)evt.state)))
            {
                level = ViewUtils.ATTENTION_LEVEL.ALERT;
            }

            if (Event.STATE.PENDING.Equals(((Event.STATE)evt.state)))
            {
                level = ViewUtils.ATTENTION_LEVEL.WARNING;
            }

            stateView.updateAttentionLevel(level);

            var syncedView = view.FindViewById<TextView>(Resource.Id.EventTS);
            syncedView.Text = evt.getDate().LocalDateTime.ToString("HH:mm MM/dd"); //Utils.dateToPrettyAge(evt.datetime, true) + Utils.dateToPrettyAgeUnit(evt.datetime, true, true)
            //syncedView.updateAttentionLevel(evt.synced ? ViewUtils.ATTENTION_LEVEL.OK : ViewUtils.ATTENTION_LEVEL.WARNING);

            view.FindViewById<TextView>(Resource.Id.EventMessage).Text = evt.getDescription();

            var moreInfo = CommonUtils.iBotEncoding(evt.getAdditionnalInformation()).Replace(',', '\n').Trim();
            
            configureFlipBox(view, Resource.Id.EventAdditional, "More information", moreInfo.Length==0 ? null : moreInfo);
            configureFlipBox(view, Resource.Id.EventContext, "Context", evt.context.iBotEncoding().Replace(',', '\n'));

            configureFlipBox(view, Resource.Id.EventDetailLog, "Log", evt is ExecutionEvent ? evt.transaction?.message  : null);

        }
    }
}