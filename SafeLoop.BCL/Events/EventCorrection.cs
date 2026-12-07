using SafeLoop.BCL.Nightscout;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Common;

namespace SafeLoop.BCL
{ 
    public class EventCorrection : ExecutionEvent, ifBolusEvent
    {
        public const string TAG = nameof(EventCorrection);
        public const string NS_EVENT_TYPE = "Correction Bolus";

        public EventCorrection() : base()
        {
        }

        public override string getTag() => TAG;

        public override bool shouldShowDetail()
        {
            return true;
        }

        public Event createNew(NSTreatment pT)
        {
            this.set("bolus", pT.Insulin.Value);

            return base.createNew(pT);
        }

        public Event createNew(SOURCE pSource, double pIU)
        {
            this.set("bolus", pIU);

            return base.createNew(pSource, DESTINATION.MASTER);

        }
        public override string getDescription()
        {
            return String.Format("Issuing {0:0.##}iu bolus", this.getDouble("bolus"));
        }

        public override string getLabel()
        {
            return "Correction Bolus";
        }

        async public override Task<Result> execute(ifContext pContext)
        {

            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");

            var bolus = this.getDouble("bolus");

            var result = await pContext.getLoopInterface().executeUserTreatment(pContext.getStatus().datetime.AddMinutes(1), bolus, 0, null);
            if (result.isSuccess() == false)
                return new Result(false, result.getMessage());

            this.triggerStatusRefresh();

            return new Result(true);
        }


        public Bolus getAsBolus()
        {
            return new Bolus(this.getDate(), getDouble("bolus"));
        }

        /*
        public override  List<NSDocument>  generateNSDocuments()
        {

        }
        */
    }
}
