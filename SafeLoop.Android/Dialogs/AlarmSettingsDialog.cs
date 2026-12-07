//using Android.Support.Design.Widget;
using Android.Text;
using Android.Widget;
using Google.Android.Material.TextField;
using SafeLoop.BCL;
using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SafeLoop.Droid.Dialogs
{
    public class AlarmSettingsDialog : SafeLoop.Droid.Dialogs.Dialog<bool>
    {

        public const string TAG = "AlarmSettingsDialog";

        private Switch lowAlert;
        private Switch lowWarning;
        private Switch highWarning;
        private Switch highAlert;

        private EditText lowAlertThreshold;
        private EditText lowWarningThreshold;
        private EditText highWarningThreshold;
        private EditText highAlertThreshold;

        public AlarmSettingsDialog(MainActivity pActivity) : base(pActivity, "Alerts")
        {

            alert.SetPositiveButton("Save", (senderAlert, args) =>
            {
                setResult(true);

                execute();

            });
            

            alert.SetNegativeButton("Cancel", (senderAlert, args) =>
            {
                setResult(false);
            });
        }

        protected override void createView(int pLayout = Resource.Layout.instructionDialog)
        {
            view = setCustomView(Resource.Layout.AlarmSettingsDialog);

            lowAlert = configureSwitch(view, Resource.Id.lowAlertCheckbox, SL.storage.getBoolValue(Storage.LOW_ALERT_ALLOWED, Settings.LOW_ALERT_DEFAULT), (bool pEnabled) =>
             {
                 if (pEnabled==false)
                     lowWarning.Checked = false;

                 /* SL.storage.setBoolValue(Storage.LOW_ALERT_ALLOWED, pEnabled);
                  (this.activity as MainActivity).showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);*/
             });

            lowWarning = configureSwitch(view, Resource.Id.lowWarningCheckbox, SL.storage.getBoolValue(Storage.LOW_WARNING_ALLOWED, Settings.LOW_WARNING_DEFAULT), (bool pEnabled) =>
            {
                if (pEnabled)
                    lowAlert.Checked = true;
              /*  SL.storage.setBoolValue(Storage.LOW_ALERT_ALLOWED, pEnabled);
                (this.activity as MainActivity).showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);*/
            });

            highWarning = configureSwitch(view, Resource.Id.highWarningCheckbox, SL.storage.getBoolValue(Storage.HIGH_WARNING_ALLOWED, Settings.HIGH_WARNING_DEFAULT), (bool pEnabled) =>
            {

                if (pEnabled)
                    highAlert.Checked = true;
                /*SL.storage.setBoolValue(Storage.LOW_ALERT_ALLOWED, pEnabled);
                (this.activity as MainActivity).showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);*/
            });

            highAlert = configureSwitch(view, Resource.Id.highAlertCheckbox, SL.storage.getBoolValue(Storage.HIGH_ALERT_ALLOWED, Settings.HIGH_ALERT_DEFAULT), (bool pEnabled) =>
            {
                if (pEnabled == false)
                    highWarning.Checked = false;

                /*   SL.storage.setBoolValue(Storage.LOW_ALERT_ALLOWED, pEnabled);
                   (this.activity as MainActivity).showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);*/
            });

        

        }

        private string validateNumberInput(string pValue, long pDefaultValue, long pLowerLimit, long pUpperLimit)
        {
            if (pValue == null || pValue.Length == 0)
                return pDefaultValue.ToString();

            try
            {
                var value =  Int32.Parse(pValue);

                if (value < pLowerLimit)
                    return pLowerLimit.ToString();

                if (value > pUpperLimit)
                    return pUpperLimit.ToString();

                return value.ToString();
            } catch (Exception e)
            {
                Log.e(TAG, "Error during number verification ("+e.Message+")", e);
                
            }

            return pDefaultValue.ToString();
        }


        public override void OnStart()
        {

            var cs = (this.activity as MainActivity).getCloudSettings();
            if (cs==null)
            {
                showOrHideFeedback("Couldn't load current configuration", ViewUtils.ATTENTION_LEVEL.WARNING);
                setConfirmEnabled(false);
                return;
            }

            this.lowAlertThreshold = configureTextInput(view, Resource.Id.lowAlertThreshold, (pValue) => { return validateNumberInput(pValue, cs.bgLowAlert, 50, 130);  });
            this.lowWarningThreshold = configureTextInput(view, Resource.Id.lowWarningThreshold, (pValue) => { return validateNumberInput(pValue, cs.bgLowWarning, 50, 130); });
            this.highWarningThreshold = configureTextInput(view, Resource.Id.highWarningThreshold, (pValue) => { return validateNumberInput(pValue, cs.bgHighWarning, 140, 400); });
            this.highAlertThreshold = configureTextInput(view, Resource.Id.highAlertThreshold, (pValue) => { return validateNumberInput(pValue, cs.bgHighAlert, 140, 400); });

            this.lowAlertThreshold.Text = cs.bgLowAlert.ToString();
            this.lowWarningThreshold.Text = cs.bgLowWarning.ToString();
            this.highWarningThreshold.Text = cs.bgHighWarning.ToString();
            this.highAlertThreshold.Text = cs.bgHighAlert.ToString();
            
            showOrHideFeedback(null);
            setConfirmEnabled(true);
        }

        private void execute()
        {
            var cs = (this.activity as MainActivity).getCloudSettings();

            if (cs == null)
            {
                (this.activity as MainActivity).showToast("Couldn't save changes", ViewUtils.ATTENTION_LEVEL.ALERT);
                return;

            }

            SL.storage.setBoolValue(Storage.LOW_ALERT_ALLOWED, lowAlert.Checked);

            SL.storage.setBoolValue(Storage.LOW_WARNING_ALLOWED, lowWarning.Checked);

            SL.storage.setBoolValue(Storage.HIGH_WARNING_ALLOWED, highWarning.Checked);

            SL.storage.setBoolValue(Storage.HIGH_ALERT_ALLOWED, highAlert.Checked);

            
            cs.bgLowAlert = CommonUtils.Text2Duration(this.lowAlertThreshold.Text);

            cs.bgLowWarning = CommonUtils.Text2Duration(this.lowWarningThreshold.Text);

            cs.bgHighWarning = CommonUtils.Text2Duration(this.highWarningThreshold.Text);

            cs.bgHighAlert = CommonUtils.Text2Duration(this.highAlertThreshold.Text);

            if (cs.saveAs<CloudSettings>(true))  
                (this.activity as MainActivity).showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);
            else
                (this.activity as MainActivity).showToast("Couldn't save", ViewUtils.ATTENTION_LEVEL.ALERT);
        }

     
    }
}