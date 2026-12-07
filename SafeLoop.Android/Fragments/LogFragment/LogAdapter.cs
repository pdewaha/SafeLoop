using Android.Content;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Droid.Fragments.LogFragment;
using System.Collections.Generic;

namespace SafeLoop.Droid
{

    public class LogAdapter : ArrayAdapter<ListEntry>
    {

        public LogAdapter(Context context, List<ListEntry> entries) : base(context, Resource.Id.LFmessage, entries)
        {
        }

        public override View GetView(int position, View convertView, ViewGroup parent)
        {


            // Check if an existing view is being reused, otherwise inflate the view
            if (convertView == null)
            {
                convertView = LayoutInflater.From(Context).Inflate(Resource.Layout.LogEntry, parent, false);
            }

            // Get the data item for this position
            ListEntry entry = GetItem(position);

            // Lookup view for data population
            TextView ts = (TextView)convertView.FindViewById(Resource.Id.LFts);
            TextView message = (TextView)convertView.FindViewById(Resource.Id.LFmessage);
            TextView level = (TextView)convertView.FindViewById(Resource.Id.LFlevel);

            // Populate the data into the template view using the data object
            ts.Text = CommonUtils.getPrettyDateDelta(entry.datetime);
            level.Text = entry.tag.ToUpper();
            message.Text = entry.message;
            // tag.Text = ""; //entry.tag.ToUpper()+": ";



        


            // Return the completed view to render on screen
            return convertView;
        }
    }

}