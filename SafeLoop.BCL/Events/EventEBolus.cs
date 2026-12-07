using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.BCL.Nightscout;
using SafeLoop.Common;
using SafeLoop.Loop;

namespace SafeLoop.BCL
{
    public class EventEBolus : ExecutionEvent, ifEBolusEvent
    {
        public const string TAG = nameof(EventEBolus);
        public const string NS_EVENT_TYPE = "Temp Basal";

        public EventEBolus() : base()
        {
        }
        public override string getTag() => TAG;
        public override string getLabel()
        {
            return "Extended Bolus";
        }

        public override string getDescription()
        {
            var timespan = new TimeSpan(0, (int)this.getDouble("duration"), 0);

            return string.Format("Setting eBolus {0:0.##}iu over {1}{2}", this.getDouble("eBolus"), CommonUtils.TimeSpanToStringValue(timespan), CommonUtils.TimeSpanToStringUnit(timespan));
        }

        public Event createNew(SOURCE pSource, double pIU, int pDuration)
        {
            this.set("eBolus", pIU);
            this.set("duration", pDuration);

            return base.createNew(pSource, DESTINATION.MASTER);
        }

        public StretchedDose getAsDeferred()
        {
            var result = new StretchedDose()
            {
                type = StretchedDose.TYPE.EBOLUS,
                datetime = this.getDate(),
                duration = (long?) getDouble("duration"),                
            };

            result.setAbsolute(getDouble("eBolus"));

            return result;
        }


        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");


            var result = await pContext.getPump().executeEBolus(this.getDouble("eBolus"), (int)this.getDouble("duration"));
            if (result.isSuccess() == false)
                return result;

            this.triggerStatusRefresh();

            return result;
        }

        /*
        public override List<NSTreatment> consumeNSDocuments(List<NSTreatment> pNSTreatment)
        {

            var result = new List<NSTreatment>();

            var treatments = prefilterNSTreatments(pNSTreatment).Where(x => (x.EventType.Equals("Combo Bolus")) && x.Enteredinsulin.HasValue && x.Duration.Value.Equals(this.getDouble("duration")) && x.Enteredinsulin.Value.Equals(this.getDouble("eBolus"))).OrderBy(x => Math.Abs((x.CreatedAt.Value - this.datetime).TotalSeconds));
            if (treatments.Count() > 0)
                result.Add(treatments.First());

            return result;
        }*/

        /*
        public override  List<NSDocument>  generateNSDocuments()
        {

        }
        */
    }
}
