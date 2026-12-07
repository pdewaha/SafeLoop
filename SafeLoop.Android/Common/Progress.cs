using Android.Widget;
using BCL.Common;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;
using System;

namespace SafeLoop.Droid
{
    public class Progress
    {
        public const string TAG = "DataAgeProgress";
        private const int MAX_PROGRESS_SETTING = 1000;
        private MainActivity activity;
        public ProgressBar bar;
        private TimeSpan dataAge;
        private Timer timer;

        public Progress(MainActivity pActivity)
        {
            activity = pActivity;
            timer = new Timer("Progress", this.activity, update, 4000);
        }

        private void updateProgressBar()
        {

            if (this.activity.hasStatus()==false)
            {
                bar.SetProgress(0, true);
                return;
            }


            var nextFetchDate = this.activity.getStatus().getDate().Add(new TimeSpan(0, 6, 0));

            var timeToWait = Math.Max(0,(nextFetchDate - DateTimeOffset.Now).TotalSeconds/360d);

            double progress = timeToWait;

            //Log.d(TAG, "Progress at ("+progress.ToString()+")");


            if (timeToWait < 0)
            {
                progress = 0;
                bar.SetProgress(0, true);
                //    bar.Indeterminate = true;
            }
            else
            {
                bar.SetProgress((int)Math.Min(MAX_PROGRESS_SETTING, Math.Ceiling(1.05 * (1 - progress) * MAX_PROGRESS_SETTING)), false);
            }

        }

        public void update()
        {
            try
            {
                updateProgressBar();
                updateDataAge();
            }
            catch (Exception e)
            {
                Log.d(TAG, "Had exception during progress (" + e.Message + ")");
            }
            finally
            {
            }

        }

        private void updateDataAge()
        {

            try
            {
                //@vishal, progressBar.getProgressDrawable().setColorFilter(Color.RED, android.graphics.PorterDuff.Mode.SRC_IN);
                var drawable = activity.GetDrawable(Resource.Drawable.progressbar);

                //     bar.SecondaryProgress = 0;
                if (dataAge.TotalSeconds > Settings.PROGRESS_RED_MODE)
                {
                    drawable = activity.GetDrawable(Resource.Drawable.progressbarRed);
                    //bar.SecondaryProgress = 100;
                }

                if (dataAge.TotalSeconds > Settings.PROGRESS_YELLOW_MODE && dataAge.TotalSeconds <= Settings.PROGRESS_RED_MODE)
                {
                    drawable = activity.GetDrawable(Resource.Drawable.progressbarYellow);
                    //bar.SecondaryProgress = 100;
                }

                bar.ProgressDrawable = drawable;
            }

            catch (Exception e)
            {
                Log.d(TAG, "Error during progress update (" + e.Message + ")");
            }

        }


        public void Start()
        {
            Log.d(TAG, "DataAge progress updater started");

            if (bar == null)
            {
                bar = activity.FindViewById<ProgressBar>(Resource.Id.DataAgeProgressbar);
                bar.Max = MAX_PROGRESS_SETTING;
                bar.SetZ(1000);
            }
        }

        public void pause()
        {
            timer.stop();
        }

        public void resume()
        {
            if (bar == null)
                Start();

            timer.start();
        }

        public void handleDataUpdate(StatusUpdate pData)
        {


                dataAge = DateTimeOffset.Now - this.activity.getStatus().getDate();

                update();
            
        }

    }
}