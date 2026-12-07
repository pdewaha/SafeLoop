using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.Loop
{
    public class DecisionMaker
    {

        public const string TAG = "DecisionMaker";
        
        private Loop loop;
        private List<Decision> decisions;

        public DecisionMaker(Loop pLoop)
        {
            loop = pLoop;
            decisions = new List<Decision>();
        }

        public bool add(List<Decision> pDecisions)
        {

            this.decisions.AddRange(pDecisions);

            return true;
        }
        public void reset()
        {
            decisions.Clear();
        }     

        async public Task<bool> run(Metrics pMetrics, Configuration pConfiguration)
        {
            try
            {
                Result result = null;

                Log.i(TAG, "Decisionmaker got (" + this.decisions.Count + ") decisions");

                var decisions = filterDecisions(pMetrics, pConfiguration, pConfiguration.status);

                Log.d(TAG, "After filtering got (" + decisions.Count + ") decisions left");

                if (decisions.Count() == 0)
                    return true;

                // Basal
                var decision = findDecision(decisions, x => x.duration.HasValue);

                if (prepareDecision(decision) && await executeDecision(decision) == false)
                    return false;

                // Bolus
                decision = findDecision(decisions, x => x.duration.HasValue==false);

                if (prepareDecision(decision) && await executeDecision(decision) == false)
                    return false;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during DecisionMaking with error (" + e.Message + ")", e);
                return false;
            }

            return true;
        }

        private bool prepareDecision(Decision pDecision)
        {
            if (pDecision == null)
            {
                Log.i(TAG, "No decisions to prepare at this stage");
                return false;
            }

            pDecision.setChosen();

            var status = this.loop.getConfiguration().status;

            if (status.isActive(LoopStatus.STATUS.OFFLINE) || status.isActive(LoopStatus.STATUS.AAPS))
                return false;

            if (status.isActive(LoopStatus.STATUS.SUSPEND_INSULIN))
                if (pDecision.getInsulinRQ() >= 0)
                    return false;

            return true;
        }

        private Decision findDecision(List<Decision> pDecisions, Func<Decision, bool> pSelector)
        {
            return pDecisions.Where(pSelector).OrderByDescending(x => x.getPriority()).ThenBy(x => x.insulinRq).ToList().FirstOrDefault();
        }

        private async Task<bool> executeDecision(Decision pDecision)
        {
            var result = await new ExecutionPlanner(this.loop).execute(pDecision);
            pDecision.setResult(result);


            if (result.isSuccess() == false)
            {
                Log.e(TAG, result.getMessage());
                return false;
            }

            Log.i(TAG, result.getMessage());

            if (Double.IsNegativeInfinity(pDecision.getInsulinRQ()) && this.loop.getPump().getEBolus() != null && this.loop.getPump().getEBolus().isActive())
            {
                Log.d(TAG, "Negative insulinRQ, but ebolus active, deactivating");

                result = await this.loop.getPump().executeCancelEBolus();

                if (result.isSuccess())
                    Log.i(TAG, "Cancelled eBolus due to stop Insulin request, in decisionmaker");
                else
                    Log.i(TAG, "Couldn't cancel eBolus despite stop Insulin request, in decisionmaker");
            }

            return true;
        }

        private List<Decision> filterDecisions(Metrics pMetrics, Configuration pConfiguration, LoopStatus pStatus)
        {

            var status = pConfiguration.status;          

            if (pStatus.isActive(LoopStatus.STATUS.SUSPEND_INSULIN))
            {
                Log.d(TAG, "Suspend Insulin active, decision maker fitlering anything but stop decisions");
                return this.decisions.Where(x => double.IsNegativeInfinity(x.insulinRq)).ToList();
            }


            if (pStatus.isActive(LoopStatus.STATUS.LOW_BG_SUSPEND))
            {
                Log.d(TAG, "Low bg suspend active, decision maker fitlering positive IRQ requests");
                return this.decisions.Where(x => x.insulinRq < 0).ToList();
            }

            return this.decisions.ToList();
        }
        public List<Decision> getDecisions()
        {
            return this.decisions;
        }
    }
}
