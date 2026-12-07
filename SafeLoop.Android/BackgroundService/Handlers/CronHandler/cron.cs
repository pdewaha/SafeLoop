
using Android.App;
using Android.App.Job;
using Android.Content;
using SafeLoop.BCL;
using SafeLoop.BCL.Messages;
 
using SafeLoop.Droid.Dialogs;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace SafeLoop.Droid.Background
{

    [Service(Name = "org.safeloop.app.cron", Permission = "android.permission.BIND_JOB_SERVICE")]
    public class cron : JobService
    {
        public const string TAG = "cron";
        public const int ID = 2;
        public const int PERIOD = 15;

        private static Dictionary<string, DateTimeOffset> filter = new Dictionary<string, DateTimeOffset>();

        public override bool OnStartJob(JobParameters jobParams)
        {
            try
            {

               if (BackgroundService.startBackground(this.BaseContext))
                    return false;

                Log.d(TAG, "Cronjob is here to do business");

                List<Task> tasks = new List<Task>();

                if (SL.isInited())
                {
                    tasks.Add(invokeCleanDB());
                    //tasks.Add(invokeOptimizer());
                    //tasks.Add(updateData());
                    //tasks.Add(checkPlatformState());
                    Task.WaitAll(tasks.ToArray());
                }
            } catch(Exception e)
            {
                Log.e(TAG, "Had exception during cron (" + e.Message + ")", e);
            }
            finally
            {
                JobFinished(jobParams, false);
            }

            return true;
        }


        private async Task updateData()
        {
            try
            {
                if (didLastRunWithin("updateData", 120))
                    return;

                if (SL.session.haveSession() == false)
                    return;

                Log.d(TAG, "Upading profiles");

                Profiles.refreshProfiles();

            } catch (Exception e)
            {
                Log.e(TAG, "Error during datarefresh in cron (" + e.Message + ")", e);
            }
        }

        private async Task invokeCleanDB()
        {
            try
            {
                if (didLastRunWithin("cleanDB", 120))
                    return;

                cleanDB();
                
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during DBCleaner with message (" + e.Message + ")", e);
            }
        }

        private async Task invokeOptimizer()
        {
            try
            {
                if (didLastRunWithin("loopOptimizer", 60*23, false) && DateTimeOffset.UtcNow.LocalDateTime.Hour==0)
                    return;

                SL.bus.post<RequestOptimizer>(new RequestOptimizer());

                noteRunOf("loopOptimizer");

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during invokeOptimizer with message (" + e.Message + ")", e);
            }
        }

        private async Task checkPlatformState()
        {
            try
            {
                if (didLastRunWithin("plateformState", 120))
                    return;

                Log.d(TAG, "Refreshing platform state");

                var state = await PlatformState.fetch();

                if (state != null)
                {
                    Log.d(TAG, "Received platformstate update");
                    SL.bus.post<PlatformStateUpdate>(new PlatformStateUpdate(state));
                }
                else
                    Log.d(TAG, "Couldn't fetch platform update");

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during DBCleaner with message (" + e.Message + ")", e);
            }


        }

        private void noteRunOf(string pLabel)
        {
            filter.Add(pLabel, DateTimeOffset.UtcNow);
        }

        private bool didLastRunWithin(string pLabel, long pMinutes, bool pNoteAsRun=true)
        {
            if (filter.ContainsKey(pLabel) && (DateTimeOffset.UtcNow - filter[pLabel]).Minutes < pMinutes)
                return true;

            if (pNoteAsRun)
                noteRunOf(pLabel);

            return false;
        }

        public override bool OnStopJob(JobParameters jobParams)
        {
            // we don't want to reschedule the job if it is stopped or cancelled.
            return true;
        }

        public static void cleanDB()
        {
            try
            {
                Log.d(TAG, "Cleaning db");

                SL.db.Execute("DELETE FROM StoreCapsule WHERE datetime < ? and type = ?", DateTimeOffset.UtcNow.AddDays(-31).Date, typeof(SafeLoop.BCL.Event).Name);
                SL.db.Execute("DELETE FROM LogEntry WHERE ts < ?", DateTimeOffset.UtcNow.AddDays(-2));
                SL.db.Execute("DELETE FROM CommunicationResult WHERE datetime < ?", DateTimeOffset.UtcNow.AddDays(-1));
                //  SL.db.Execute("DELETE FROM CommitTracker WHERE datetime < ?", DateTimeOffset.UtcNow.AddDays(-3));

                StoreCache.trim(DateTimeOffset.UtcNow.AddDays(-8));
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during DBCleaner with message (" + e.Message + ")", e);
            }
        }
    }
}
