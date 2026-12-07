using SafeLoop.BCL.Nightscout;
 
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class EventHypoSnack : Event, ifCarbsEvent
    {
        public const string TAG = nameof(EventHypoSnack);
        public const string NS_EVENT_TYPE = "Carb Correction";

        public EventHypoSnack() : base()
        {
        }
        public override string getTag() => TAG;

        public override string getLabel()
        {
            return string.Format("Hypo treatment");
        }
        public override bool shouldShowDetail()
        {
            return true;
        }


        public Event createNew(SOURCE pSource, double pQuantity, string pQuantityLabel)        {
            this.additional = new Dictionary<string, string>();
            /*
            int carbs = pFoodItem.getCarbsPerQuantity(pQuantity);

            this.set("carbs", carbs);
            this.set("foodID", pFoodItem.id);
            this.set("quantity", pQuantity);
            this.set("quantityLabel", pQuantityLabel);

            this.additional["foodName"] = pFoodItem.getName();

            base.createNew(pSource, DESTINATION.MASTER);

            //this.addJob(new jobIssueCarb().createNew(carbs));
            */
            return this; ;
        }


        public override string getDescription()
        {
            return string.Format("{0}g of carbs with {1} of {2}", this.getString("carbs"), this.getString("quantityLabel"), this.getAdditionnalInformation()["foodName"]);
        }
/*

        public override List<NSDocument> generateNSDocuments()
        {
            return base.generateNSDocuments();

            var docs = base.generateNSDocuments();

            var doc = this.createNSDocument(NS_EVENT_TYPE);
            doc.Add("carbs", this.getDouble("carbs").Text());

            docs.Add(doc);

            return docs;
        }
    */

        Carb ifCarbsEvent.getAsCarbs()
        {
            return new Carb() { datetime = this.getDate(), carb = Math.Round(this.getDouble("carbs"), 0), id = this.id };
        }
    }
}
