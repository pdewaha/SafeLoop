using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SafeLoop.BCL;
using SafeLoop.BCL.Store;

namespace SafeLoop.Droid.Dialogs
{
    public class profileDialog : InstructionsDialog
    {

        public new const string TAG = "profileDialog";
        
        private List<string> profiles;
        private int profile;

        private long modulation;

        public profileDialog(MainActivity pActivity) : base(pActivity)
        {
        }

        protected async override void createView(int pLayout = Resource.Layout.correctionDialog)
        {
            base.createView(Resource.Layout.eBolusDialog);
            var current = (this.activity as MainActivity).getStatus().profileName;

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
            

            var d = configureDoubleAdjust("Percent", view, Resource.Id.adjustHeader2, (string pValue, int direction) =>
            {
                var val = pValue.Length == 0 ? modulation : Convert.ToInt64(pValue);

                if (direction > 0)
                    val += 5;

                if (direction < 0)
                    val -= 5;

                modulation = val;

                ReInit();

                return string.Format("{0:0}", val);
            });

            modulation = (long)((this.activity as MainActivity).getStatus().profileModulation * 100);
            d.Text = modulation.ToString();

            var profiles = await Profiles.fetch<Profiles>(Settings.CURRENT_DOCUMENT, true);
            if (profiles == null)
            {
                this.showOrHideFeedback("Couldn't load profiles", ViewUtils.ATTENTION_LEVEL.ALERT);
                return;
            }

            this.profiles = profiles.profiles.Keys.OrderBy(x=>x).ToList();

            profile = this.profiles.FindIndex(x=>x.ToLower().Equals(current.ToLower()));
        }

        private bool didProfileChange(string pProfile, double pModulation)
        {
            return pProfile != (this.activity as MainActivity).getStatus().profileName || pModulation != (this.activity as MainActivity).getStatus().profileModulation * 100;
        }
        private void ReInit()
        {

            if (didProfileChange(profiles[profile], modulation))
            {
                showOrHideFeedback(null);
                setConfirmEnabled(true);
                setInstructions(calculateInstructionsFor(profiles[profile], ((double)modulation)/100d));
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

        protected Event calculateInstructionsFor(string pProfile, double pModulation)
        {       
            var evt = new EventProfileSwitch().createNew(Event.SOURCE.HUMAN, pProfile, pModulation);

            setInstructions(evt);
            showOrHideFeedback(null);

            return evt;
        }

    }
}