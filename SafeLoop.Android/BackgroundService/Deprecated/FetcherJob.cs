using Android.App;
using Android.App.Job;
using System.Threading.Tasks;



namespace SafeLoop.Droid.BackgroundService
{
    [Service(Permission = "android.permission.BIND_JOB_SERVICE", Exported = true)]
    class FetcherJob : JobService
    {

        public const string TAG = "Fetcher";
        public const int ID = 1;

        public override void OnCreate()
        {
            base.OnCreate();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
        }

        public override bool OnStartJob(JobParameters jobParams)
        {

            //var loopCount = jobParams.Extras.GetInt("LoopCount", 10);

            Task.Run(() =>
            {
                // Work is happening asynchronously
                Log.i(TAG, "Job is active");
                // Have to tell the JobScheduler the work is done. 
                JobFinished(jobParams, false); // if not up to date, pass true
            });

            // Return true because of the asynchronous work
            return true;
        }

        public override bool OnStopJob(JobParameters jobParams)
        {
            // we don't want to reschedule the job if it is stopped or cancelled.
            //   if (mDownloadArtworkTask != null) {
            //  mDownloadArtworkTask.cancel(true);


            return false;
        }
    }
}