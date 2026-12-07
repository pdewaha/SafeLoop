using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class ExecutionPlanner
    {
        public const string TAG = "ExecutionPlanner";

        private Loop loop;
        private SafePump pump;
        private Configuration configuration;

        private double irq;
        private Decision.Priority priority;
        private LoopStatus level;
        private Decision.ACCOUNT account;
        private Metrics metrics;
        private Action<Metrics> reverseAccountCB;
        private Executor executor;
        private bool stopExecution;
        private double? duration;
        private double minimumIRQ;
        private bool isBasalRequest;

        public ExecutionPlanner(Loop pLoop)
        {
            loop = pLoop;
            this.pump = pLoop.getPump();
            this.configuration = this.loop.getConfiguration();
            this.reverseAccountCB = null;
            this.stopExecution = false;

        }

        async public Task<Result> execute(Decision pDecision)
        {
            try
            {
                this.executor = new Executor(this.loop, pDecision.getMetrics());

                irq = pDecision.getInsulinRQ();                
                priority = pDecision.getPriority();
                account = pDecision.getAccount();
                metrics = pDecision.getMetrics();
                level = configuration.status;
                duration = pDecision.getDuration();
                minimumIRQ = Configuration.MINIMUM_BG_IMPACT_IRQ / this.metrics.features.isf;
                isBasalRequest = duration.HasValue /*|| (irq==0 && account.Equals(Decision.ACCOUNT.BASAL))*/;

                Result result = this.filter();

                if (result.isSuccess()==false || this.stopExecution)
                    return result;

                return isBasalRequest ? await planBasal() : await planInsulinAdministration();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Exception during decision execution (" + e.Message + ")");
                return new Result(false, "Exception during decision execution (" + e.Message + ")");
            }

            return new Result(true, "IRQ (" + irq.Text() + ") considered");
        }

        async private Task<Result> planBasal()
        {

            Log.i(TAG, "Received basal as irq (" + irq.Text() + ") with duration ("+ this.duration.Text() + ")");

            if (this.irq == 0)
            {
                Log.i(TAG, "Activating basal for irq (" + irq.Text() + ")");
                return await executor.ensureBasalRunning();
            }

            if (this.duration.Value <= 0)
                return new Result(false, "Illegal duration ("+this.duration.Text()+")");

            if (double.IsNegativeInfinity(irq))
                return await executor.setTemporaryBasal(0, (int)this.duration.Value);

         
            var irqSlotDose = this.irq / (this.duration.Value/5d);

            if (Math.Abs(irqSlotDose / this.metrics.insulin.basal.dose.Value) < 0.1)
            {
                Log.i(TAG, "Dismissed marginal irq (" + irq.Text() + ") for basal");
                return new Result(true, "Noted, but not executed");
            }

            var basalPerHour = (this.metrics.insulin.basal.planned.dose.Value + irqSlotDose) * 12d;

            var absoluteBasal = this.executor.alignBasalDoseToPump(Math.Max(0, Math.Min(basalPerHour, Safety.LIMIT_BASAL_PER_HOUR)));
            
            return await this.executor.setTemporaryBasal(absoluteBasal, (int)this.executor.alignBasalTimeToPump(this.duration.Value));
        }


        async private Task<Result> planInsulinAdministration()
        {

            if (irq >= 0)
            {
                Log.d(TAG, "Enabling basal in insulin administration");

                var result = await this.executor.ensureBasalRunning();
                if (result.isSuccess() == false)
                    return result;
            }

            double stretchFactor = 1;

            if (this.level.Equals(LoopStatus.STATUS.AGGRESSIVE))
                stretchFactor = 0.5;

            if (this.level.Equals(LoopStatus.STATUS.MODERATE))
                stretchFactor = 0.25;

            var dose = this.executor.alignBolusDoseToPump(irq * stretchFactor);

            Log.i(TAG, "Reduced irq (" + irq.Text() + ") to (" + dose.Text() + ") due to agressivity level and pump dose alignment");

            if (dose > Safety.MAX_AUTOBOLUS_PER_ITERATION)
            {
                dose = this.executor.alignBolusDoseToPump(Safety.MAX_AUTOBOLUS_PER_ITERATION);
                Log.i(TAG, "Executioner limiting auto bolus (" + this.irq.Text() + ") to (" + dose.Text() + ")");
            }

            if (dose <= 0)
                return new Result(true, "Executionner stopped, as dose diminished to (0iu)");

            return await this.executor.setBolus(dose, this.account.Equals(Decision.ACCOUNT.BASAL) ? Decision.ACCOUNT.CORRECTION_BOLUS : this.account);
        }

        private Result filter()
        {
            if (double.IsPositiveInfinity(this.irq))
            {
                this.stopExecution = true;

                return new Result(false, "Illegal state in executionPlanner, got positiv infinity on source");
            }

            if (this.level.getStatus().Equals(LoopStatus.STATUS.LOW_BG_SUSPEND) && irq > 0)
            {
                Log.i(TAG, "In low BG suspend mode but got high IRQ (" + irq.Text() + ", limiting to (0)");
                irq = 0;
            }

            if (irq > 0 && this.metrics.getInsulinOnBoard(true, true) + irq > Safety.MAX_IOB_FOR_AUTOBOLUS && (this.account.Equals(Decision.ACCOUNT.CORRECTION_BOLUS)|| this.account.Equals(Decision.ACCOUNT.BASAL)))
            {
                Log.i(TAG, "IRQ (" + irq.Text() + ") too high, it exceed max autobolus iob (" + Safety.MAX_IOB_FOR_AUTOBOLUS.Text() + ")");
                irq = Math.Max(0, Math.Min(irq, Safety.MAX_IOB_FOR_AUTOBOLUS - this.metrics.getInsulinOnBoard(true, true)));

                if (irq == 0)
                {
                    this.stopExecution = true;
                    return new Result(true, "Insulin request ignored due to max iob limit");
                }
            }

            var aligned = this.executor.alignBolusDoseToPump(irq);


            if (aligned == 0 && this.account.Equals(Decision.ACCOUNT.BASAL) == false)
            {
                Log.i(TAG, "Decision ignored, IRQ (" + irq.Text() + ") not technically doable");

                this.stopExecution = true;

                return new Result(true, "Bolus ("+aligned.Text()+") request  marginal, ignoring");
            }

            return new Result(true);
        }      
    }
}