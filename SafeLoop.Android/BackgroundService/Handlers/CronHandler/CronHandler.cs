using Android.App.Job;
using Android.Content;
using Android.OS;
using BCL.Common;
using Newtonsoft.Json;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Droid.Messages;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Background
{
    public class CronHandler : BackgroundHandler
    {
        private const string TAG = "CronHandler";

        public CronHandler(BackgroundService pService) : base(pService)
        {

        }
        async public override Task<bool> start()
        {
            if (await base.start() == false)
                return false;

            return createCronJob();
        }

        async public override Task<bool> stop()
        {            
            return cancelAllJobs();
        }

        private JobInfo.Builder CreateJobBuilderUsingJobId<T>(int jobId) where T : JobService
        {
            var javaClass = Java.Lang.Class.FromType(typeof(T));
            var componentName = new ComponentName(this.service, javaClass);
            return new JobInfo.Builder(jobId, componentName);
        }


        private bool createCronJob()
        {
            var jobParameters = new PersistableBundle();

            //jobParameters.PutInt("LoopCount", 11);
            //  .SetMinimumLatency(3000)

            var jobInfo = this.CreateJobBuilderUsingJobId<cron>(cron.ID)
                                 .SetExtras(jobParameters)
                                 //.SetPeriodic(Settings.BACKGROUND_WAKE_INTERVAL*1000)
                                 .SetPersisted(false)
                                 .SetRequiresCharging(false)
                                 .SetRequiresDeviceIdle(false)
                                 //       .SetOverrideDeadline(1000)
                                 .SetRequiresCharging(false)
                                 //                                 .SetRequiredNetwork(Android.Net.NetworkRequest.)
                                 .SetRequiredNetworkType(NetworkType.Any)
                                 .SetBackoffCriteria(10000, BackoffPolicy.Linear)
                                 .SetPeriodic(cron.PERIOD * 60 * 1000, 30 * 1000)
                                 .Build();

            //jobInfo.per
            var jobScheduler = (JobScheduler)this.service.GetSystemService(Android.Content.Context.JobSchedulerService);
            var scheduleResult = jobScheduler.Schedule(jobInfo);

            return JobScheduler.ResultSuccess == scheduleResult;
        }

        public bool cancelAllJobs()
        {
            var jobScheduler = (JobScheduler)this.service.GetSystemService(Android.Content.Context.JobSchedulerService);
            if (jobScheduler != null)
                jobScheduler.CancelAll();

            return true;
        }
    }
}