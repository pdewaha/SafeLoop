using Android.Content;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using System.Collections.Generic;

namespace SafeLoop.Droid
{

    public class EventAdapter : ArrayAdapter<Event>
    {
        private EventFragment fragment;

        public EventAdapter(Context context, EventFragment pFragment, List<Event> entries) : base(context, Resource.Id.LFmessage, entries)
        {
            fragment = pFragment;
        }

        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            // Check if an existing view is being reused, otherwise inflate the view
            if (convertView == null)
            {
                convertView = LayoutInflater.From(Context).Inflate(Resource.Layout.EventEntry, parent, false);
            }

            // Get the data item for this position
            Event entry = GetItem(position);

            var isNew = entry.datetime > fragment.getLastVisit();

            // Lookup view for data population
            TextView ts = (TextView)convertView.FindViewById(Resource.Id.LFts);
            TextView message = (TextView)convertView.FindViewById(Resource.Id.LFmessage);
            TextView level = (TextView)convertView.FindViewById(Resource.Id.LFlevel);
            ImageView unreadDot = convertView.FindViewById<ImageView>(Resource.Id.unreadDot);

            unreadDot.setVisible(isNew);

            var eventLabel = entry.label ?? "No name set yet";

            // Populate the data into the template view using the data object
            ts.Text = entry.getPrettyDateDelta(true);
            level.Text = eventLabel;
            message.Text = entry.getDescription() ?? "No label set yet"; // entry.getLabel();

            var attentionLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL;

            if (entry.state.Equals(Event.STATE.SUCCESS))
            {
                attentionLevel = ViewUtils.ATTENTION_LEVEL.OK;
            }

            if (entry.state.Equals(Event.STATE.PENDING))
            {
                attentionLevel = ViewUtils.ATTENTION_LEVEL.WARNING;
            }

            if (entry.state.Equals(Event.STATE.FAILED))
            {
                attentionLevel = ViewUtils.ATTENTION_LEVEL.ALERT;
            }

            level.updateAttentionLevel(attentionLevel);
            /*
            var warnList = new List<string>() { Event.EVENT_TAG.CORRECTION.ToString(), Event.EVENT_TAG.MANUAL_BOLUS.ToString(), Event.EVENT_TAG.MANUAL_BASAL.ToString(), Event.EVENT_TAG.MANUAL_EBOLUS.ToString() };

            if (warnList.Contains(entry.tag.ToString().ToLower()))
                ViewUtils.updateAttentionLevel(level, ViewUtils.ATTENTION_LEVEL.WARNING);
            else
                ViewUtils.updateAttentionLevel(level, ViewUtils.ATTENTION_LEVEL.NEUTRAL);
                */

            // Return the completed view to render on screen
            return convertView;
        }
    }

}