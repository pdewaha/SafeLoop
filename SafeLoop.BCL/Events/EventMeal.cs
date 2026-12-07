using SafeLoop.BCL.Nightscout;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public class EventMeal : ExecutionEvent, ifCarbsEvent, ifBolusEvent
    {
        public const string TAG = nameof(EventMeal);
        public enum ABSORBTIONRATE
        {
            VERY_SLOW = -1,
            SLOW = 0,
            NORMAL = 1,
            FAST = 2,
            VERY_FAST = 3,
        }

        public EventMeal() : base()
        {
        }

        public override bool shouldShowDetail()
        {
            return true;
        }

        public override string getTag() => TAG;

        public override string getLabel()
        {
            return "Meal bolus";
        }

        public Event createNew(Event.SOURCE pSource, double pCarbs, double pGlyx, double pIU)
        {

            this.set("carbs", pCarbs);
            this.set("bolus", pIU);
            this.set("glyx", pGlyx);

            base.createNew(pSource, DESTINATION.MASTER);
         
            return this;
        }

        async public override Task<Result> execute(ifContext pContext)
        {                   
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");


            Log.i(TAG, "Executing event meal on status (" + pContext.getStatus().index + ")");

            var iu = this.has("bolus") ? this.getDouble("bolus") : 0d;
            var carbs = this.has("carbs") ? this.getDouble("carbs") : 0d;
            var glyx = this.has("carbs") && this.has("glyx") ? this.getDouble("glyx") : (double?)null;

            var result = await pContext.getLoopInterface().executeUserTreatment(pContext.getStatus().datetime.AddMinutes(1), iu, carbs, glyx);
            if (result.isSuccess() == false)
                return new Result(false, result.getMessage());

            this.triggerStatusRefresh();

            return new Result(true, "Executed successfully");
        }

        public override string getDescription()
        {

            var carbs = this.getDouble("carbs");
            var bolus = this.getDouble("bolus");
   
            if (bolus == 0)
            {
                return String.Format("No insulin needed for {1:0}g Meal", bolus, carbs);
            }
  
            return String.Format("For {0:0}g meal issuing {1:0.##}iu", carbs, bolus);
        }

        Carb ifCarbsEvent.getAsCarbs()
        {
            return new Carb() { datetime = this.getDate(), carb = Math.Round(this.getDouble("carbs"), 0), id = this.id };
        }

        Bolus ifBolusEvent.getAsBolus()
        {
            return new Bolus(this.getDate(), getDouble("bolus"));
        }

    }
}
