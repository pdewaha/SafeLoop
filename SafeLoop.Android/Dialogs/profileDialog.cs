using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SafeLoop.BCL;
 

namespace SafeLoop.Droid.Dialogs
{
    public class profileDialog : InstructionsDialog
    {

        public new const string TAG = "profileDialog";
        
        private List<string> profiles;
        private int profile;


        public profileDialog(MainActivity pActivity) : base(pActivity, null, "Change profile")
        {
        }

        protected async override void createView(int pLayout = Resource.Layout.correctionDialog)
        {
            base.createView(Resource.Layout.eBolusDialog);
            var current = (this.activity as MainActivity).getStatus().profile.getName();
            /*
            var t = configureDoubleAdjust("Profile", view, Resource.Id.adjustHeader1, (string pValue, int direction) =>
            {

                profile += direction;

                if (this.profiles.Count <= profile)
                    profile = this.profiles.Count - 1;

                if (profile < 0)
                    profile = 0;

                ReInit();

                return this.profiles[profile];
            });

            t.Text = current.ToString();

            */

            var a = addPercentButton(Resource.Id.adjustHeader1, (long)((this.activity as MainActivity).getStatus().profile.modulation * 100));
            var b = addDurationButton(Resource.Id.adjustHeader2, 60, 15);
            
        }

        private bool didProfileChange(string pProfile, double pModulation)
        {
            return pProfile != (this.activity as MainActivity).getStatus().profile.getName() || pModulation != (this.activity as MainActivity).getStatus().profile.modulation;
        }
        protected override void ReInit()
        {
            var activeModulation = (this.activity as MainActivity).getStatus().profile.getModulation();
            
            if (duration>0 && modulation!= activeModulation)
            {
                showOrHideFeedback(null);
                setConfirmEnabled(true);
                setInstructions(calculateInstructionsFor(this.duration, ((double)modulation)/100d));
                return;

            }
            else
            {
                showOrHideFeedback("These profile settings are already active", ViewUtils.ATTENTION_LEVEL.NEUTRAL);
                setConfirmEnabled(false);
                evt = null;
                return;

            }
        }

        public override Task<bool> Show()
        {
            var result = base.Show();

            showOrHideFeedback("Please select profile and percentage", ViewUtils.ATTENTION_LEVEL.NEUTRAL);


            return result;
        }

        protected Event calculateInstructionsFor(double pDuration, double pModulation)
        {       
            var evt = this.getContext().spawnEvent<EventProfileSwitch>().createNew(Event.SOURCE.HUMAN, pModulation, pDuration);

            setInstructions(evt);
            showOrHideFeedback(null);

            return evt;
        }

    }
}