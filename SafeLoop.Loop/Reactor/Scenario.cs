using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    abstract public class Scenario
    {
        protected Configuration loopConfiguration;
        protected ProfileSetting loopProfileSetting;

        protected Configuration reactConfiguration;
        protected ProfileSetting reactProfileSetting;


        private Dictionary<long, string> logHistory;
        protected ifLog log;
        protected Simulator simulator;
        private int iterations;
        private long? executionSize;
        private long runtime;
        private long exceptions;
        public Scenario(ifLog pLog=null)
        {
            this.log = pLog!=null ? pLog : new ScenarioLog(this);

        }

        public void init()
        {
            simulator = new Simulator(this.log);
            this.simulator.build();

        }

        public void addLog(string pLog)
        {
            if (this.getCurrent() == null)
                return;

            if (logHistory.ContainsKey(this.getCurrent().index) == false)
                logHistory[this.getCurrent().index] = "";

            logHistory[this.getCurrent().index] += pLog + "\n";
        }

        public void addException(Exception e)
        {
            exceptions++;
        }

        public long getExceptionsCount()
        {
            return this.exceptions;
        }
        abstract protected void callback(Metrics pMetrics, double pProgress);

        abstract protected void finished();

        public bool execute(long pIterations)
        {
            try
            {
                logHistory = new Dictionary<long, string>();
                exceptions = 0;
                executionSize = pIterations;
                var startTime = DateTimeOffset.UtcNow;
                Log.i(this.GetType().Name, "Starting (" + pIterations + ") iterations");

                for (iterations = 0; iterations < pIterations; iterations++)
                    this.iterate();

                this.callback(this.simulator.getCurrent(), this.getProgress());

                runtime = (long) (DateTimeOffset.UtcNow - startTime).TotalSeconds;

                Log.i(this.GetType().Name, "Finished (" + pIterations + ") iterations within (" + runtime + "s) with ("+exceptions+") exceptions");

                finished();
                
            } catch (Exception e)
            {
                Log.e(this.GetType().Name, "Failed, exception during run ("+e.Message+")");
            }
            finally
            {
                executionSize = null;
            }

            return true;
        }

        public long getRunTime()
        {
            return runtime;
        }

        public long getHistorySize()
        {
            return this.simulator.getLoop().getHistory().Count;
        }
        public double getProgress()
        {
            return executionSize.HasValue ? (double)iterations/(double)executionSize : 0d;
        }

        public void iterate(bool pWithSensorReading = true)
        {
            this.simulator.iterate(pWithSensorReading);
        }

        public Simulator getSimulator()
        {
            return this.simulator;
        }

        public Metrics getMetricsByID(long pIndex)
        {
            return this.simulator.getHistory().getMetricByID(pIndex);
        }

        public void bumpBG(int pBGJump, int pIterations)
        {
            this.simulator.getReactor().bumpBG(pBGJump, pIterations);
        }

        public void executeEBolus(StretchedDose pEbolus)
        {
            this.simulator.getPump().Ebolus = pEbolus;
        }

        public void setModulation(double pModulation)
        {
            this.simulator.setPumpProfile(pModulation);
            this.loopConfiguration.profile.modulation = pModulation;
            this.simulator.setLoopConfiguration(loopConfiguration, loopProfileSetting);
        }



        async public Task<bool> executeBolus(double pBolus)
        {

            var isAllowed = this.simulator.getLoop().getPump().isBolusAllowed(pBolus);
            if (isAllowed.isSuccess() == false)
                return false;

            if ((await this.simulator.getLoop().getPump().executeBolus(pBolus)).isSuccess())
            {
                this.simulator.getCurrent().insulin.user.dose += pBolus;
                this.simulator.updateCurrent();
                return true;
            }
            return false;
        }

        public void failNextExecution()
        {
            this.simulator.getPump().failNextExecutionTest();
        }

        public void bumpActivity(int pLevel, int pIterations)
        {
            this.simulator.getReactor().bumpActivity(pLevel, pIterations);
        }

        public void dropBGs(int pAmount)
        {
            if (pAmount == 1)
                this.simulator.getReactor().dropBG();
            else
                this.simulator.getReactor().muteBG(pAmount);
        }

        public void createOutlierBG()
        {
            this.simulator.getReactor().outlierBG();
        }

        public void setModelEnabled<T>(bool pEnabled) where T : DecisionModel
        {
            this.simulator.getLoop().getModel<T>().setEnabled(pEnabled);
        }

        public Metrics getCurrent()
        {
            return this.simulator!=null ? this.simulator.getCurrent() : null;
        }

        public Series getSeries()
        {
            return this.simulator.getLoop().getSeries(this.simulator.getCurrent());
        }

        public bool setLoopConfiguration(LoopStatus pLoopState, int pIHalf, int pIPeak, int pCHalf, int pCPeak, int pCPerHour, int pTarget, double pCif, double pIsf, double pGlycoInflux, double pPumpBasal, double pModulation)
        {
            loopConfiguration = new Configuration()
            {
                insulinLead = 5,
                insulinEffectHalfLife = pIHalf,
                insulinEffectPeaktime = pIPeak,
                carbAbsorptionHalftime = pCHalf,
                carbAbsorptionPeaktime = pCPeak,
                carbAbsorptionPerHour = pCPerHour,
                profile = new Profile() { modulation = pModulation},
                status = new LoopStatus(pLoopState.state)
            };

            loopProfileSetting = new ProfileSetting()
            {
                highTarget = pTarget * 1.1d,
                lowTarget = pTarget * 0.9d,
                cif = pCif,
                isf = pIsf,
                glycogenInflux = pGlycoInflux,
                pumpBasal = pPumpBasal,
                carbsPerHour = pCPerHour,
            };

            this.simulator.setLoopConfiguration(loopConfiguration, loopProfileSetting);

            return true;
        }

        public void setVirtualPersonSettings(LoopStatus pLoopState, int pIHalf, int pIPeak, int pCHalf, int pCPeak, int pCPerHour, int pTarget, double pCif, double pIsf, double pGlycoInflux, double pPumpBasal)
        {
            reactConfiguration = new Configuration()
            {
                insulinLead = 5,
                insulinEffectHalfLife = pIHalf,
                insulinEffectPeaktime = pIPeak,
                carbAbsorptionHalftime = pCHalf,
                carbAbsorptionPeaktime = pCPeak,
                carbAbsorptionPerHour = pCPerHour,
                profile = new Profile(),
                status = new LoopStatus(pLoopState.state)
            };

            reactProfileSetting = new ProfileSetting()
            {
                highTarget = pTarget * 1.1d,
                lowTarget = pTarget * 0.9d,
                cif = pCif,
                isf = pIsf,
                glycogenInflux = pGlycoInflux,
                pumpBasal = pPumpBasal,
                carbsPerHour = pCPerHour,
            };

            this.simulator.setReactConfiguration(reactConfiguration, reactProfileSetting);
        }
    }
}
