using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class Simulator : iDB
    {
        public const string TAG = "LoopSimulator";
        private const int TRIM_INTERVAL = 24;
        private ifLog log;

        private long iterations;
        private List<Metrics> history;
        private VirtualPump pump;
        private LoopRunner runner;
        private Metrics current;
        private TimeSpan clockOffset;
        private Dictionary<long, Metrics> metricsHistory;
        private Dictionary<long, List<Decision>> decisionHistory;
        private CompactSeries compactSeries;        

        ReactModel react;

        public Simulator(ifLog pLog)
        {
            log = pLog;
            history = new List<Metrics>();
            clockOffset = new TimeSpan();
            pump = new VirtualPump();
            metricsHistory = new Dictionary<long, Metrics>();
            decisionHistory = new Dictionary<long, List<Decision>>();
            iterations = 0;
        }


        public VirtualPump getPump()
        {
            return this.pump;
        }

        public void setLoopConfiguration(Configuration pConfiguration, ProfileSetting pSettings)
        {

            var profile = ProfileConfiguration.createNew("Profile1", pSettings);

            this.runner.configure(pConfiguration, new SafePump(pump), profile, this, ()=> { return getTime(); }, log, new Target() { deadline=null, high = pSettings.highTarget, low = pSettings.lowTarget, type=(int)Target.TYPE.PROFILE});
        }

        public double getActivity()
        {
            return this.getReactor().getActivity();
        }

        public DateTimeOffset getTime()
        {
            return DateTime.UtcNow.Add(this.clockOffset);
        }

        public void setReactConfiguration(Configuration pConfiguration, ProfileSetting pSettings)
        {
            this.react.setConfiguration(pConfiguration, pSettings);
        }

        public Decision getChosenDecisionFor(long pIndex)
        {
            for (var i = pIndex; i > pIndex - 12 * 10; i--) {
                var chosen = this.decisionHistory[pIndex].Where(x => x.isChosen()).FirstOrDefault();
                if (chosen != null)
                    return chosen;
            }

            return null;
        }

        public List<string> getDecisionsFor(long pIndex)
        {
            return this.decisionHistory[pIndex].Select(x => x.ToString()).ToList();
        }

        public void build()
        {
            runner = new LoopRunner();
            react = new ReactModel();
        }
        
        public bool updateCurrent()
        {
            this.runner.updateExisting(current);
            this.react.postLoopReact(current, getHistory().Values.Where(x => x.index <= current.index).ToList());

            return true;
        }

        private void trimHistory()
        {
          
            Log.d(TAG, "Trimming history of size (" + history.Count() + ")");

            var result = new List<Metrics>();
            var max = metricsHistory.Keys.Max();
            var limit = max - 12 * 24 * 14;

            metricsHistory = metricsHistory.Values.Where(x => x.datetime > getTime().AddHours(-10)).ToDictionary(x => x.index, x => x);
            decisionHistory = decisionHistory.Where(x => x.Key>limit).ToDictionary(x => x.Key, x => x.Value);
        }

        public Metrics getCurrent()
        {
            return current;
        }

        public void incrementClock()
        {
            this.clockOffset = this.clockOffset.Add(new TimeSpan(0, 5, 0));
        }

        async public Task<bool> iterate(bool pWithSensorReading = true)
        {
            iterations++;
            incrementClock();

            if (iterations % TRIM_INTERVAL == 0)
                trimHistory();

            var reading = new Reading(null, getTime());

            if (getHistory().Count == 0)
            {
                getHistory().prepare(reading.ts);
            }

            var history = getHistory().Values.Where(x => x.datetime < reading.ts).OrderBy(x=>x.index).ToList();

            if (current != null && history.Count() > 0) 
                reading.value = react.react(current, history);
            else
                reading.value = ReactModel.START_BG;

            reading.activity = react.getActivity();

            if (pWithSensorReading == false)
                reading.value = null;

            if (this.runner != null && this.react != null)
                if (reading.value.HasValue)
                    current = await this.runner.updateBySensorReading(reading);
                else
                    current = await this.runner.updateByTimeout(reading.ts);

            if (current != null)
            {
                this.decisionHistory[current.index] = getLoop().getDecisions();
                this.compactSeries = this.getLoop().getCompactSeries(current);

                this.react.postLoopReact(current, history);

            }
            else
                Log.e(TAG, "Loop didn't return metrics");

            (this.pump as VirtualPump).readingTick();

            return true;
        }

        async public Task<List<Optimization>> runOptimizer()
        {
            return await this.runner.runOptimizer();
        }
        public Dictionary<string, CompactDataPoints> getCompactSeries()
        {
            return this.compactSeries;
        }

        public void setPumpProfile(double pModulation)
        {
            this.pump.setProfile("Profile1", pModulation);            
        }

        public ReactModel getReactor()
        {
            return this.react;
        }

        public LoopRunner getRunner()
        {
            return this.runner;
        }

        public Loop getLoop()
        {
            return this.runner.getLoop();
        }

       

        public DataSet getHistory()
        {
            return getLoop().getHistory();
        }

        public bool save(Metrics pMetrics)
        {            
            this.metricsHistory[pMetrics.index] = pMetrics;
            return true;

        }

        public List<Metrics> loadRecent(DateTimeOffset pPivot, int pBackwardCount, int pForwardCount)
        {
            var result = new List<Metrics>();

            foreach (var item in metricsHistory)
                if (item.Value.datetime >= pPivot.AddSeconds(-1 * Configuration.READING_INTERVAL * (pBackwardCount+1))
                       && item.Value.datetime <= pPivot.AddSeconds(+1 * Configuration.READING_INTERVAL * (pForwardCount+1)))
                    result.Add(item.Value);

            return result;
        }
    }
}
