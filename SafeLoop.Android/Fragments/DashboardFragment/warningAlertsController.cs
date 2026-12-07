using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using SafeLoop.Droid.Messages;

namespace SafeLoop.Droid
{
    public class warningAlertsController : viewController
    {
        public const string TAG = "warningAlertsController";

        LinearLayout warningBox;
        //TextView warningText;
        Action updateTimerCB;
        Alerts.LEVEL level;

        public warningAlertsController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            warningBox = view.FindViewById<LinearLayout>(Resource.Id.warningAlertText);

            this.setComplexTitle(warningBox.Id, "Alarm");

            addClickHandler(warningBox.Id, warningDialog);
            addLongClickHandler(warningBox.Id, waningBoxLongClick);
        }

        private void waningBoxLongClick()
        {
            var enable = Alerts.allAlertTypesDisabled();

            SL.storage.setBoolValue(Storage.LOW_ALERT_ALLOWED, enable);
            SL.storage.setBoolValue(Storage.LOW_WARNING_ALLOWED, enable);
            SL.storage.setBoolValue(Storage.HIGH_WARNING_ALLOWED, enable);
            SL.storage.setBoolValue(Storage.HIGH_ALERT_ALLOWED, enable);
        }

        public override void OnResume()
        {
            base.OnResume();

            renderWarningAlert(Alerts.getActualLevel());
        }

        public async void warningDialog()
        {
            var level = Alerts.getActualLevel();

            if (level.Equals(Alerts.LEVEL.UNDEFINED) == false && Alerts.isAlarmTypeAllowed(level))
                await new SilenceDialog(Activity, Alerts.isSilenced(this.getCloudSettings()), Alerts.getActualLevel()).Show();
            else
                await new AlarmSettingsDialog(Activity).Show();
        }

        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);

            try
            {
                string[] keys = { Storage.HIGH_ALERT_ALLOWED, Storage.HIGH_WARNING_ALLOWED, Storage.LOW_ALERT_ALLOWED, Storage.LOW_WARNING_ALLOWED, Storage.ALERT_WARNING_ACTIVE };

                if (pUpdate is SettingsUpdate && keys.Contains((pUpdate as SettingsUpdate).getKey()))
                    this.renderWarningAlert(Alerts.getActualLevel());

                if (pUpdate is CloudSettingsUpdate)
                    this.renderWarningAlert(Alerts.getActualLevel());

                if (pUpdate is AlarmRequest)
                    this.renderWarningAlert((pUpdate as AlarmRequest).getEvent().getLevel());

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }

        public override void timerUpdate()
        {
            if (updateTimerCB != null)
                updateTimerCB();
        }

        private void renderWarningAlert(Alerts.LEVEL pLevel)
        {

            updateTimerCB = null;

            var cs = this.getCloudSettings();

            if (cs == null)
            {
                renderText(pLevel, string.Format("Error"), ViewUtils.ATTENTION_LEVEL.WARNING);
                return;
            }

            if (pLevel.Equals(Alerts.LEVEL.UNDEFINED))
            {
                if (Alerts.allAlertTypesDisabled())

                    renderText(pLevel, string.Format("Disabled"), ViewUtils.ATTENTION_LEVEL.WARNING);
                else
                    renderText(pLevel, string.Format("Enabled"), ViewUtils.ATTENTION_LEVEL.OK);


                return;
            }

            updateTimerCB = () =>
            {
                var message = Alerts.createAlertMessage(pLevel, cs);
                if (message != null)
                    renderText(pLevel, message);
            };

            updateTimerCB();
        }


        private void renderText(Alerts.LEVEL pLevel, string pText, ViewUtils.ATTENTION_LEVEL? pAttention = null)
        {

            ViewUtils.ATTENTION_LEVEL attention;

            if (pLevel.Equals(Alerts.LEVEL.UNDEFINED))
                attention = ViewUtils.ATTENTION_LEVEL.NEUTRAL;
            else
                attention = pLevel.Equals(Alerts.LEVEL.HIGH_ALERT) || pLevel.Equals(Alerts.LEVEL.LOW_ALERT) ? ViewUtils.ATTENTION_LEVEL.ALERT : ViewUtils.ATTENTION_LEVEL.WARNING;

            if (pAttention.HasValue)
                attention = pAttention.Value;

            this.setComplexValue(warningBox.Id, pText, attention);
            //warningText.setHTMLWithFading(pText, attention);
        }
    }
}