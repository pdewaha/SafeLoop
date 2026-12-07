using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class LoopRunner
    {
        public const string TAG = "LoopRunner";

        private SafeLoop.Common.ifLog log;
        private iDB db;
        private SafePump pump;
        private ProfileConfiguration profile;
        private Configuration configuration;
        private Loop loop;
        private Func<DateTimeOffset> clock;
        private Target target;
        private Optimizer optimizer;
        private List<Optimization> optimizations;
        public LoopRunner()
        {

        }

        public bool configure(Configuration pConfiguration, SafePump pPump, ProfileConfiguration pProfile, iDB pDB, Func<DateTimeOffset> pClock, SafeLoop.Common.ifLog pLogger, Target pTarget)
        {
            log = pLogger;
            db = pDB;
            pump = pPump;
            profile = pProfile;
            configuration = pConfiguration;
            clock = pClock;
            target = pTarget;

            return spawnLoop();
        }

        async public Task<PayloadResult> executeUserTreatment(DateTimeOffset pTS, double pBolus, double pCarbs, double? pGlyx)
        {
            Log.i(TAG, "Loop received treatment request for datetime (" + pTS + ") with bolus (" + pBolus.Text() + "iu) for carbs (" + pCarbs.Text() + ") with glyx (" + (pGlyx.HasValue ? pGlyx.Text() : "0") + ")");

            var metric = this.loop.getHistory().prepare(pTS, Configuration.ANALYSIS_ITEM_SIZE);

            if (metric == null)
                return new PayloadResult(null, "Couldn't find dataset entry for (" + pTS + ")");

            Result result = null;

            if (pBolus > 0)
            {

                result = this.pump.isBolusAllowed(pBolus);
                if (result.isSuccess() == false)
                    return new PayloadResult(null, result.getMessage());

                result = await this.pump.executeBolus(pBolus);
                if (result.isSuccess() == false)
                    return new PayloadResult(null, result.getMessage());

                if (pCarbs > 0)
                    metric.insulin.carbs.dose += pBolus;
                else
                    metric.insulin.user.dose += pBolus;
            }

            if (pCarbs > 0)
            {
                result = await this.pump.executeCarbs((int)pCarbs);
                if (result.isSuccess() == false)
                    return new PayloadResult(null, result.getMessage());

                metric.carb.dose += pCarbs;
                metric.carb.glyIndex = pGlyx ?? 0d;
            }

            if (this.db.save(metric) == false)
            {
                Log.e(TAG, "Loop couldn't save data in metrics (" + pTS + ") for treatment");
                return new PayloadResult(null, "Couldn't save metric");
            }

            metric = await this.loop.update(new Reading(null, metric.datetime));

            if (metric == null)
                return new PayloadResult(null, "Couldn't re-evaluate loop situation");

            Log.i(TAG, "Treatment on (" + pTS + ") finished successfully");

            return new PayloadResult(metric); 
        }

        async public Task<List<Optimization>> runOptimizer()
        {
            try
            {

                var pivot = this.loop.getHistory().prepare(Loop.getTime(), 12 * 24 * 9, 0);

                this.optimizer = new Optimizer(this.loop);

                var data = this.loop.getHistory().getSubSet(Loop.getTime().ToLocalTime().AddDays(-8).Date, Loop.getTime()/*Loop.getTime().ToLocalTime().Date*/);

                if (this.optimizer.init(data) == false)
                {
                    Log.e(TAG, "Optimizer init failed");
                    return null;
                }

                if (this.optimizer.run() == false)
                    Log.e(TAG, "Couldn't run optimizer");

                this.optimizations = this.optimizer.getRecommendations();

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during optimization run (" + e.Message + ")", e);
            }

            return this.optimizations;
        }

        async public Task<Metrics> updateExisting(Metrics pMetrics)
        {

            Log.i(TAG, "LoopInvokation for existing (" + pMetrics.index.ToString() + ")");

            if (spawnLoop() == false)
                return null;

            var metric = await this.loop.update(new Reading(null, pMetrics.datetime));
            if (metric == null)
                Log.e(TAG, "Runner failed on direct metrics update, due to loop error");

            return metric;
        }
        async public Task<Metrics> updateBySensorReading(Reading pReading)
        {

            Log.i(TAG, "LoopInvokation for reading (" + pReading.value.Text() + ") for clock (" + pReading.ts.ToString() + ")");

            if (spawnLoop() == false)
                return null;

            var metric = await this.loop.update(pReading);
            if (metric == null)
                Log.e(TAG, "Runner failed on Sensor Reading update, due to loop error");

            return metric;
        }

        async public Task<Metrics> updateByTimeout(DateTimeOffset pExpectedReading)
        {
            Log.i(TAG, "LoopInvokation timeout update for clock (" + pExpectedReading.ToString() + ")");

            if (spawnLoop() == false)
                return null;

            var metric = await this.loop.update(new Reading(null, pExpectedReading));

            if (metric == null)
                Log.e(TAG, "Runner failed on Timeout, due to loop error");

            return metric;
        }


        public Loop getLoop()
        {
            return this.loop;
        }

        private bool spawnLoop()
        {
            this.loop = new Loop();

            if (this.loop.init(this.configuration, this.pump, this.target, this.profile, this.db, clock, this.log) == false)
            {
                Log.e(TAG, "Couldn't init loop");
                return false;
            }

            return true;
        }

        public List<Decision> getDecisions()
        {
            return this.loop.getDecisions();
        }
    }
}
