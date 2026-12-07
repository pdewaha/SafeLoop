using Android.Content;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;


namespace SafeLoop.Droid
{

    public class OptimizationAdapter : ArrayAdapter<Optimization>
    {
        private OptimizationFragment fragment;

        public OptimizationAdapter(Context context, OptimizationFragment pFragment, List<Optimization> entries) : base(context, Resource.Id.LFmessage, entries)
        {
            fragment = pFragment;
        }

        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            // Check if an existing view is being reused, otherwise inflate the view
            if (convertView == null)
            {
                convertView = LayoutInflater.From(Context).Inflate(Resource.Layout.OptimizationView, parent, false);
            }

            Optimization entry = GetItem(position);

            // Lookup view for data population
            TextView name = (TextView)convertView.FindViewById(Resource.Id.ovTitle);
            TextView samples = (TextView)convertView.FindViewById(Resource.Id.ovSamples);
            TextView current = (TextView)convertView.FindViewById(Resource.Id.ovCurrent);
            TextView observed = (TextView)convertView.FindViewById(Resource.Id.ovObserved);
            TextView dev = (TextView)convertView.FindViewById(Resource.Id.ovMetrics);


            
            var percent = entry.active != 0 ? (100 * entry.observed / entry.active) : (double?) null;
            var percentStr = percent.HasValue ? percent.Value.ToString("###0")+"%" : "";
            
            name.Text = entry.hour.HasValue ? entry.hour.Value + ":00" :  entry.source.ToString();
            samples.Text = string.Format("{0} samples", entry.samples);

            current.setHTMLWithFading(string.Format("<b>{0:##0.##}</B>", entry.active), null, false);
            //var attention = entry.samples > 0 && percent.HasValue && Math.Abs(100 - percent.Value) > 0.2 ? ViewUtils.ATTENTION_LEVEL.OK : (ViewUtils.ATTENTION_LEVEL?)null;
            observed.setHTMLWithFading(string.Format("<b>{0:##0.##}</B> (<i>{1}</i>)", entry.observed, percentStr), null, false);

            dev.setHTMLWithFading(string.Format("<i>min</i> <b>{0:##0.##}</b> max</i> <b>{1:##0.##}</b> <b>{2:##0.##}</b><i>σ</i>", entry.min, entry.max, entry.deviation), null, false);

            return convertView;
        }
    }

}