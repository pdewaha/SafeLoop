
using Android.App;
using Android.App.Job;
using Android.Content;
using Android.OS;

namespace SafeLoop.Droid.BackgroundService
{

    public static class JobHelper
    {
        public static JobInfo.Builder CreateJobBuilderUsingJobId<T>(this Context context, int jobId) where T : JobService
        {
            var javaClass = Java.Lang.Class.FromType(typeof(T));
            var componentName = new ComponentName(context, javaClass);
            return new JobInfo.Builder(jobId, componentName);
        }


        public static bool createFetcherJob(Activity activity)
        {
            var jobParameters = new PersistableBundle();
            jobParameters.PutInt("LoopCount", 11);
            //  .SetMinimumLatency(3000)
            var jobInfo = activity.CreateJobBuilderUsingJobId<FetcherJob>(FetcherJob.ID)
                                 .SetExtras(jobParameters)
                                 //.SetPeriodic(Settings.BACKGROUND_WAKE_INTERVAL*1000)
                                 .SetPersisted(false)
                                 .SetRequiresCharging(false)
                                 .SetRequiresDeviceIdle(false)
                                 .SetOverrideDeadline(1000)
                                 .SetRequiresCharging(false)
                                 .SetRequiredNetworkType(NetworkType.Any)
                                 .SetBackoffCriteria(10000, BackoffPolicy.Linear)
                                 .Build();

            //jobInfo.per
            var jobScheduler = (JobScheduler)activity.GetSystemService(Android.Content.Context.JobSchedulerService);
            var scheduleResult = jobScheduler.Schedule(jobInfo);

            return JobScheduler.ResultSuccess == scheduleResult;
        }

        public static bool cancelAllJobs(Activity activity)
        {
            var jobScheduler = (JobScheduler)activity.GetSystemService(Android.Content.Context.JobSchedulerService);
            if (jobScheduler != null)
            {
                jobScheduler.CancelAll();
            }

            return true;
        }

    }

}