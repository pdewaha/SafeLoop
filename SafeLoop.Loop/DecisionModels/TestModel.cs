using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    public class TestModel : DecisionModel
    {
        public const string TAG = "TestModel";

        public override bool run()
        {
            if (base.run() == false)
                return false;
            /*
                        this.addDecision(Double.NegativeInfinity, Decision.Priority.IMPORTANT);
                        this.addDecision(Double.NegativeInfinity, Decision.Priority.URGENT);
                        this.addDecision(-10, Decision.Priority.URGENT);
            */

            return true;
        }
        private void addDecision(double pIRQ, Decision.Priority pP)
        {
            //base.addDecision(pIRQ, Decision.ACCOUNT.BASAL, pP,ull , 0);
        }

        public override bool qualify(Metrics pMetrics, Features pFeatures, MetaData pMetaData)
        {

            if (base.qualify(pMetrics, pFeatures, pMetaData) == false)
                return false;

            return true;
        }

        public override bool init()
        {
            this.setEnabled(false);

            return base.init();
        }


        public TestModel(Loop pLoop) : base(pLoop)
        {

        }
    }
}
