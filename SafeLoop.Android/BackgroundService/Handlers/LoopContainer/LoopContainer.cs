using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;

using SafeLoop.Common;
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SafeLoop.Loop.ProfileConfiguration;
using Result = SafeLoop.Common.Result;

namespace SafeLoop.Droid.Background
{
    public class LoopContainer : BackgroundHandler, iDB, iLoopInterface
    {
        public const string TAG = "LoopContainer";
        protected LoopRunner runner;
        protected List<Metrics> backLog;

        public LoopContainer(BackgroundService pService) : base (pService)
        {
        }

        async public override Task<bool> start()
        {
            if (await base.start() == false)
                return false;

            backLog = Store.loadRecent<Metrics>(Configuration.BACKLOG_SIZE);

            return true;
        }

        async public Task<bool> execute(Reading pReading)
        {
            try
            {
                if (this.service.inMasterMode() == false)
                {
                    Log.i(TAG, "Loop container ignoring BG reading, not in complete master mode");
                    return false;
                }


                if (await this.cleanState() == false)
                {
                    Log.e(TAG, "Couldn't clean state of configurations");
                    return false;
                }

                Log.d(TAG, "Loop run invoked with (" + (pReading == null ? "<NOREADING>" : pReading.value.ToString()) + ")");

                if (pReading != null && pReading.value.HasValue && Coordinator.get().inMasterMode())
                {
                    var span = this.rescheduleTimeout(pReading.ts);
                    if (span.HasValue == false)
                        Log.i(TAG, "LoopContainer preventive rescheduled to nothing");
                    else
                        Log.i(TAG, "Received valid BG ("+pReading.value.Value.ToString("###0")+"), timeout check planned in (" + span.Value.TotalSeconds + "s)");
                }

                var metrics = await runLoop(pReading);

                if (metrics == null)
                {
                    Log.e(TAG, "Couldn't runLoop, no Metrics received");
                    return false;
                }

                if (runStatusHandler(metrics) == null)
                {
                    Log.e(TAG, "Couldn't run status handler");
                    return false;
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during evaluation of loop in container (" + e.Message + ")", e);
                return false;
            }
            finally
            {
                runner = null;
            }

            return true;
        }

        private TimeSpan? rescheduleTimeout(DateTimeOffset pReadingTS)
        {
            if ((this.service.getStatus() == null || pReadingTS >= this.service.getStatus().datetime))
            {
                var gap = Configuration.READING_INTERVAL + Configuration.TIMEOUT_CHECK_GAP;

                if ((pReadingTS.AddSeconds(gap) - Loop.Loop.getTime()).TotalSeconds > 0)
                    gap = (long)(pReadingTS.AddSeconds(gap) - Loop.Loop.getTime()).TotalSeconds;

                timeoutDaemon.cancelAlarm<timeoutDaemon>(Application.Context);
                timeoutDaemon.setAlarm<timeoutDaemon>(Application.Context, gap);

                return new TimeSpan(0,0, (int)gap);
            }

            return null;
        }

        async private Task<bool> cleanState()
        {
            // clean target & profile
            var cloudSettings = this.service.getCloudSettings();
            var loopConfig = cloudSettings.loopConfiguration;
            var changes = false;

            if (loopConfig.status.isTemporary() == false && loopConfig.status.deadline.HasValue && loopConfig.status.temporaryState.HasValue)
            {
                Log.d(TAG, "Cleaning up expired loopstatus");

                if (loopConfig.status.temporaryState.Value.Equals(LoopStatus.STATUS.AAPS))
                {
                    if ((await this.service.getPump().executeOpenLoop()).isSuccess() == false)
                    {
                        Log.e(TAG, "Couldn't set open loop during status cleanup");
                        return false;
                    }
                }

                if (loopConfig.status.state.Equals(LoopStatus.STATUS.AAPS))
                {
                    if ((await this.service.getPump().executeStartLoop()).isSuccess() == false)
                    {
                        Log.e(TAG, "Couldn't start loop during status cleanup");
                        return false;
                    }
                }

                loopConfig.status.cancelTemporary();

                changes = true;
            }

            if (loopConfig.profile.isTemporary() && loopConfig.profile.getDuration() == 0)
            {
                Log.d(TAG, "Cleaning up expired temporary profile");
                loopConfig.profile = new Profile()
                {
                    deadline = null,
                    modulation = 1,
                    name = this.service.getProfiles().getActiveProfile()
                };

                changes = true;

                if ((await this.service.getPump().executeChangeProfile(this.service.getProfiles().getActiveProfile(), 1d)).isSuccess() == false)
                {
                    Log.e(TAG, "Error during reseting profile on AAPS");
                    return false;
                }

            }

            if (cloudSettings.target != null && cloudSettings.target.isTemporary() && cloudSettings.target.isActive() == false)
            {
                Log.d(TAG, "Cleaning up expired temporary target");
                cloudSettings.target = new Target()
                {

                    high = this.service.getProfiles().getProfile().getSettingFor(DateTimeOffset.Now.Hour.ToString(), cloudSettings.loopConfiguration.profile.getModulation()).highTarget,
                    low = this.service.getProfiles().getProfile().getSettingFor(DateTimeOffset.Now.Hour.ToString(), cloudSettings.loopConfiguration.profile.getModulation()).lowTarget,
                    deadline = null,
                    type = Target.TYPE.PROFILE,
                };

                changes = true;

                if ((await this.service.getPump().executeCancelTarget()).isSuccess() == false)
                {
                    Log.e(TAG, "Error during resetting target on AAPS");
                    return false;
                }

            }

            if (changes && cloudSettings.saveAs<CloudSettings>(true) == false)
                return false;

            this.backLog = this.backLog.Where(x => x.datetime > Loop.Loop.getTime().AddDays(-8)).ToList();

            return true;
        }


        private LoopRunner getLoopRunner()
        {
            var runner = new LoopRunner();

            var loopConfig = this.service.getCloudSettings().loopConfiguration;
            var profile = this.service.getProfiles().getProfile();
            var target = this.service.getCloudSettings().target;

            runner.configure(loopConfig, this.service.getPump(), profile, this, () => { return DateTimeOffset.UtcNow; }, SL.log, target);

            return runner;
        }

        async public Task<bool> runOptimizer()
        {
            try
            {
                this.runner = getLoopRunner();

                var recommandations = await this.runner.runOptimizer();

                var result = new Tuning()
                {
                    id = Loop.Loop.getTime().ToString(),
                    datetime = Loop.Loop.getTime(),
                    optimizations = new Dictionary<int, List<Optimization>>()
                };

                if (recommandations != null)
                {
                    foreach (var item in recommandations)
                    {
                        if (result.optimizations.ContainsKey((int)item.source) == false)
                            result.optimizations.Add((int)item.source, new List<Optimization>());

                        result.optimizations[(int)item.source].Add(item);
                    }
                }

                if (result.saveAs<Tuning>(true) == false)
                    Log.e(TAG, "Error during saving of recommandations");
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during loop optimizer in container", e);
                return false;
            }
            

            return true;
        }

        async private Task<Metrics> runLoop(Reading pReading = null)
        {
            try
            {
                this.runner = getLoopRunner();

                Metrics metric = null;

                if (pReading != null && pReading.ts < DateTimeOffset.UtcNow.AddMinutes(-1 * Configuration.BG_READING_FILTER_AGE))
                {
                    Log.w(TAG, "Ignoring bg reading of date (" + pReading.ts.ToLocalTime().ToString() + "), too old");
                    return null;
                }

                if (pReading != null && pReading.value.HasValue)
                    metric = await runner.updateBySensorReading(pReading);

                if (pReading != null && pReading.value.HasValue == false)
                    metric = await runner.updateByTimeout(pReading.ts);

                if (pReading == null)
                {
                    var freshest = Store.getFreshest<Metrics>();

                    if (freshest != null)
                        metric = await runner.updateExisting(freshest);
                    else
                        Log.w(TAG, "Couldn't refresh existing, during loop run, metrics not found");
                }

                if (metric == null)
                {
                    Log.e(TAG, "Couldn't evaluate reading (" + (pReading != null ? pReading.value.ToString() : "<null>") + ")");
                    return null;
                }

                return metric;
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during loop run in container", e);
                return null;
            }
            finally
            {
             //   this.runner = null;
            }

            return null;
        }

        private Status runStatusHandler(Metrics pMetrics)
        {
            try
            {
                Log.d(TAG, "Running status handler");

                var statusHandler = new StatusHandler(this.service.getCloudSettings(), this.service.getCloudSettings().loopConfiguration, this.service.getProfiles().getProfile(), this.service.getPump(), this.runner);

                if (statusHandler.execute(pMetrics) == false)
                    return null;

                SL.bus.post<StatusImport>(new StatusImport(statusHandler.getStatus()));

                return statusHandler.getStatus();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during evaluation of statusHandler (" + e.Message + ")", e);
                return null;
            }

            return null;
        }


        public List<Metrics> loadRecent(DateTimeOffset pTS, int pBackCount, int pForwardCount)
        {

            return this.backLog==null ? new List<Metrics>() :   this.backLog.Where(x => x.datetime <= pTS)
                                                                .OrderByDescending(x => x.index)
                                                                .Take(pBackCount)
                                                                .Union(this.backLog.Where(x => x.datetime > pTS).OrderBy(x => x.index).Take(pForwardCount)).ToList();


        }

        public bool save(Metrics pMetric)
        {
            if (pMetric == null)
                return false;

            var index = this.backLog.FindIndex(x => x.index == pMetric.index);

            if (index == -1)
                this.backLog.Add(pMetric);
            else
                this.backLog[index] = pMetric;

            return Store.save<Metrics>(pMetric, pMetric.index.ToString());
        }

        async public Task<Result> executeUserTreatment(DateTimeOffset pTS, double pBolus, double pCarbs, double? pGlyx)
        {
            return await this.service.executeContext("UserTreatment", async () =>
            {
                try
                {
                    this.runner = getLoopRunner();

                    var result = await this.runner.executeUserTreatment(pTS, pBolus, pCarbs, pGlyx);
                    if (result.isSuccess() == false)
                        return new Result(result);

                /*    var status = runStatusHandler(result.getPayload<Metrics>());
                    if (status == null)
                        return new Result(false, "Couldn't run status on metrics by usertreatment");
*/
                    return new Result(result);
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Exception during executeUserTreatment (" + e.Message + ")", e);
                }
                finally
                {
                    // this.runner = null;
                }

                return new Result(false, "Error during executeUserTreatment in container");

            }, true);
        }
    }
}