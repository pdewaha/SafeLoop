using Android.Widget;
using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class generalCareController : viewController
    {

        public const string TAG = "generalCareController";

        private CheckBox insulinChange;
        private CheckBox batteryChange;
        private CheckBox canulaChange;
        private CheckBox sensorChange;

        public generalCareController() : base()
        {

        }
        public override void OnCreate()
        {
            base.OnCreate();


            addButtonHandler(Resource.Id.careSaveButton, saveActivities);

            insulinChange = view.FindViewById<CheckBox>(Resource.Id.careInsulinChange);
            batteryChange = view.FindViewById<CheckBox>(Resource.Id.careBatteryChange);
            canulaChange = view.FindViewById<CheckBox>(Resource.Id.careCanulaChange);
            sensorChange = view.FindViewById<CheckBox>(Resource.Id.careSensorChange);

            insulinChange.CheckedChange += checkChanged;
            batteryChange.CheckedChange += checkChanged;
            canulaChange.CheckedChange += checkChanged;
            sensorChange.CheckedChange += checkChanged;
        }

        private void checkChanged(object sender, CompoundButton.CheckedChangeEventArgs e)
        {
            enableButtons(haveChanges(), Resource.Id.careSaveButton);
        }

        private bool haveChanges()
        {
            return insulinChange.Checked || batteryChange.Checked || canulaChange.Checked || sensorChange.Checked;
        }

        private void saveActivities(object sender, EventArgs args)
        {

            if (haveChanges() == false)
            {
                showToast("No options selected to save", ViewUtils.ATTENTION_LEVEL.NEUTRAL);
                return;
            }

            if (insulinChange.Checked)
            {
                if (saveInsulingChange() == false)
                {
                    showToast("Had error during saving, check protocol", ViewUtils.ATTENTION_LEVEL.ALERT);
                    return;
                }
            }

            if (batteryChange.Checked)
            {
                if (savePumpBatteryChanged() == false)
                {
                    showToast("Had error during saving, check protocol", ViewUtils.ATTENTION_LEVEL.ALERT);
                    return;
                }
            }

            if (canulaChange.Checked)
            {
                if (saveCanulaChanged() == false)
                {
                    showToast("Had error during saving, check protocol", ViewUtils.ATTENTION_LEVEL.ALERT);
                    return;
                }
            }

            if (sensorChange.Checked)
            {
                if (saveCGMChanged() == false)
                {
                    showToast("Had error during saving, check protocol", ViewUtils.ATTENTION_LEVEL.ALERT);
                    return;
                }
            }

            showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);


            insulinChange.Checked = false;
            batteryChange.Checked = false;
            canulaChange.Checked = false;
            sensorChange.Checked = false;
        }

        private bool saveInsulingChange()
        {
            var evt = this.getContext().spawnEvent<EventCartridgeChange>().createNew(Event.SOURCE.HUMAN);

            return SL.eventMng.execute(evt);
        }

        private bool savePumpBatteryChanged()
        {

            var evt = this.getContext().spawnEvent<EventPumpBatteryChange>().createNew(Event.SOURCE.HUMAN);

            return SL.eventMng.execute(evt);
        }

        private bool saveCanulaChanged()
        {

            var evt = this.getContext().spawnEvent<EventPumpSiteChange>().createNew(Event.SOURCE.HUMAN);

            return SL.eventMng.execute(evt);
        }
        private bool saveCGMChanged()
        {
            var evt = this.getContext().spawnEvent<EventCGMChange>().createNew(Event.SOURCE.HUMAN);

            return SL.eventMng.execute(evt);
        }
    }
}