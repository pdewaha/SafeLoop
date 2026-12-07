using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.Support.V4.App;
using Android.Content;
using Android.Views;
using Android.Widget;
using System.IO;
using Android.App;

namespace iBot
{

    public class LogAdapter : ArrayAdapter<LogEntry>
    {


        public LogAdapter(Context context, List<LogEntry> entries) : base(context, Resource.Id.LFmessage, entries)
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
            LogEntry entry = GetItem(position);

            // Lookup view for data population
            TextView ts = (TextView)convertView.FindViewById(Resource.Id.LFts);
            TextView message = (TextView)convertView.FindViewById(Resource.Id.LFmessage);
            TextView level = (TextView)convertView.FindViewById(Resource.Id.LFlevel);
            TextView tag = (TextView)convertView.FindViewById(Resource.Id.LFTag);

            // Populate the data into the template view using the data object
            ts.Text = entry.getPrettyDateDelta();
            level.Text = entry.level.ToUpper();
            message.Text = entry.message;
            tag.Text = ""; //entry.tag.ToUpper()+": ";

            // Return the completed view to render on screen
            return convertView;
        }
    }

}