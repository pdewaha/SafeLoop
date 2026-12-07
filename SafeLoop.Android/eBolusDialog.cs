using System.Collections.Generic;
using System.Threading.Tasks;
using SafeLoop.BCL;

namespace SafeLoop.Droid.Dialogs
{
    public class eBolusDialog : deferredTreatmentDialog
    {

        public new const string TAG = "eBolusDialog";

        public eBolusDialog(MainActivity pActivity, double? pIU, double? pDuration) : base(pActivity, "Extended Bolus", pIU, pDuration)
        {
        }

        protected override void createView(int pLayout = Resource.Layout.mealDialog)
        {
            base.createView(Resource.Layout.eBolusDialog);
        }

        public override Task<bool> Show()
        {
            var result = base.Show();


            showOrHideFeedback("Please select eBolus duration and dosage", ViewUtils.ATTENTION_LEVEL.NEUTRAL);

            if (verifyInput(this.units, this.duration))          
                this.calculateInstructionsFor(this.units, this.duration);
            

            return result;
        }

        protected override Event calculateInstructionsFor(double pUnits, double pDuration)
        {

            if (this.verifyInput(pUnits, pDuration) == false)
                return null;

            var evt = new EventEBolus().createNew(Event.SOURCE.HUMAN, pUnits, (int)pDuration);// base.calculateInstructionsFor(pUnits, pDuration);

            setInstructions(evt);

            showOrHideFeedback(null);

            return evt;

        }

    }
}