using SafeLoop.BCL;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeLoop.Droid.Dialogs
{
    public class basalDialog : deferredTreatmentDialog
    {

        public new const string TAG = "eBolusDialog";

        public basalDialog(MainActivity pActivity, double? pIU, double? pDuration) : base(pActivity, "Temporary Basal", pIU, pDuration)
        {
        }

        protected override void createView(int pLayout = Resource.Layout.mealDialog)
        {

            base.createView(Resource.Layout.eBolusDialog);


        }

        public override Task<bool> Show()
        {
            var result = base.Show();

            showOrHideFeedback("Please select basal duration and dosage", ViewUtils.ATTENTION_LEVEL.NEUTRAL);

            return result;
        }


        protected override Event calculateInstructionsFor(double pUnits, double pDuration)
        {

            Event evt;

            if (this.verifyInput(pUnits, pDuration) == false)
                return null;

            evt = this.getContext().spawnEvent<EventTemporaryBasal>().createNew(Event.SOURCE.HUMAN, pUnits, pDuration);// base.calculateInstructionsFor(pUnits, pDuration);

            setInstructions(evt);
            showOrHideFeedback(null);

            return evt;
        }

    }
}