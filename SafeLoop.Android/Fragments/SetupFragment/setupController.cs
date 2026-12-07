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
//using Android.Support.Design.Widget;
using SafeLoop.Droid.Background;
using Google.Android.Material.TextField;

namespace SafeLoop.Droid
{
    public class setupController : viewController
    {
        public const string TAG = "SetupController";

        //   Button skipButton;
        Button nsSaveButton;
        Button phoneNumberSave;
        Button nextButton;
        Button retryButton;

        EditText nightscoutURL;
        EditText phonenumber;

        List<string> log;

        public setupController() : base()
        {
            log = new List<string>();

        }

        public override void OnCreate()
        {
            base.OnCreate();

            /*nightscoutURL = this.addTextEntryDone(Resource.Id.nightscoutURL, async (a) => { nightscoutSave(); });*/
            phonenumber = this.addTextEntryDone(Resource.Id.aapsPhoneNumber, async (a) => { _ = phoneNumberCheck(); });

            //    skipButton = view.FindViewById<Button>(Resource.Id.skipButton);
            //nsSaveButton = view.FindViewById<Button>(Resource.Id.saveButton);            
            //phoneNumberSave = view.FindViewById<Button>(Resource.Id.numberSaveButton);
            nextButton = view.FindViewById<Button>(Resource.Id.nextButton);
            retryButton = view.FindViewById<Button>(Resource.Id.retryButton);
            //  addClickHandler(skipButton.Id, nightscoutSkip);
            //            addClickHandler(nsSaveButton.Id, nightscoutSave);
            //addClickHandler(phoneNumberSave.Id, async ()=> { phoneNumberCheck(); });
            addClickHandler(nextButton.Id, nextButtonPressed);
            addClickHandler(retryButton.Id, async () => { await probeSMS(phonenumber.Text); });


            Start();
        }



        public void addLog(string pEntry)
        {
            this.log.Add(pEntry);
            this.view.FindViewById<TextView>(Resource.Id.setupActivity).Text = string.Join("\n", this.log);
        }

        public override void OnResume()
        {
            base.OnResume();
        }

        public async void Start()
        {
            try
            {
                this.think(true);

                this.addLog("Check for AAPS installation");

                await Task.Delay(1000);

                var coord = Coordinator.get();

                if (coord.isAAPSInstalled() == false)
                {
                    this.addLog("No local AAPS installation found");
                    /*
                                        if (Coordinator.get().isNightscoutWorkable())
                                        {
                                            await Task.Delay(500);
                                            this.addLog("Found nightscout settings");
                                        }
                    */
                    if (Coordinator.get().haveAAPSReception())
                    {
                        await Task.Delay(500);
                        this.addLog("Found AAPS installation on other device");
                        proceedWithSetup();
                        return;
                    }

                    // needNightscout();
                    this.addLog("Can't continue, need AAPS");

                    return;
                }

                this.addLog("Found local AAPS installation");

                await Task.Delay(500);

                this.addLog("Synchronizig..this may take some time");

                var result = await new SetupProfiles(this.Activity).start((pRetry) => { }, 1, 60);

                if (result != null)
                {
                    this.addLog("Successfully paired with AAPS");
                    Coordinator.get().requestMasterMode();
                }
                else
                {
                    this.addLog("AAPS version not compatible");
              //      needNightscout();
                    return;
                }

                /*var haveAdvanced = await new probeAdvancedAAPS(this.Activity).start();
                
                if (haveAdvanced==false) {
                    this.addLog("AAPS only supports SMS communication");                    
                }   
                else
                {
                    this.addLog("Advanced AAPS communication supported");
                    await Task.Delay(500);
                    this.addLog("Initializing, this may take some time");

                    var result = await new SetupProfiles(this.Activity).start((pRetry) => {}, 1, 30);

                    if (result!=null)
                        this.addLog("Successfully paired with AAPS");
                    else
                        this.addLog("Didn't receive answers from AAPS");

                }*/

                proceedWithSetup();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had error during setup (" + e.Message + ")", e);
            }
            finally
            {
                this.think(false);
            }
        }

        private async Task needNightscout()
        {
            var needNightscout = Coordinator.get().haveAAPSReception() == false && Coordinator.get().isNightscoutWorkable() == false;

            this.think(false);

            if (needNightscout)
            {
                await Task.Delay(500);
                this.addLog("Need nightscout settings to continue");
                showNightscout(true);
            }
            else
                proceedWithSetup();
        }

        private void nextButtonPressed()
        {
            this.finalizeLogin();
        }

        private void proceedWithSetup()
        {
            var needPhonenumber = false; // Coordinator.get().haveAdvancedAAPSConnection() == false;

            this.think(false);

            if (needPhonenumber)
            {
                showPhonenumber(true);
                //this.addLog("Please specify phonenumber of AAPS");

            }
            else
                this.enableNext();
        }

        private void showPhonenumber(bool pEnabled)
        {
            if (pEnabled)
            {
                think(false);
                this.phonenumber.RequestFocus();
                this.showKeyboard();
            }

            this.view.FindViewById(Resource.Id.setupPhoneNumber).setVisible(pEnabled);
        }

        private void showNightscout(bool pEnabled)
        {
            if (pEnabled)
            {
                think(false);
                this.nightscoutURL.RequestFocus();
                this.showKeyboard();
            }

            this.view.FindViewById(Resource.Id.setupNightscoutForm).setVisible(pEnabled);
        }

        private async Task phoneNumberCheck()
        {
            showPhonenumber(false);

            var number = this.phonenumber.Text;

            if (number.Length < 6)
            {
                this.showToast("Invalid phone nuber", ViewUtils.ATTENTION_LEVEL.WARNING);
                this.showPhonenumber(true);
                return;
            }

            think(true);

            this.view.FindViewById(Resource.Id.setupPhoneNumber).setVisible(false);

            this.addLog("Contacting AAPS through SMS");

            _ = probeSMS(number);
        }

        private async Task probeSMS(string pNumber)
        {
            if (PermissionRequestDialog.needRequestSMSPermission(this.Activity) == false)
            {
                var validated = await new PermissionRequestDialog(this.Activity).Show();

                this.addLog("Waiting for permissions");

                if (validated)
                {
                    validated = false;

                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(2000);

                        if (PermissionRequestDialog.needRequestSMSPermission(this.Activity))
                        {
                            validated = true;
                            break;
                        }
                    }
                }

                if (validated == false)
                {
                    this.addLog("Couldn't test AAPS communication");
                    this.enableNext(false);
                    this.enableRetry();
                    return;
                }
                else
                    this.addLog("Permissions granted");
            }

            try
            {
                this.addLog("Testing SMS communication");
                think(true);

                var result = await new SMSDirect(this.Activity).start(pNumber, "BG", 25);

                think(false);

                if (result == null)
                {
                    var dialog = new ConfirmationDialog(this.Activity, "No response", "Didn't receive a response from AAPS through SMS, please whitelist this phonenumber in AAPS and enable SMS remote control");

                    await dialog.Show();

                    //this.showToast("No response received from AAPS", ViewUtils.ATTENTION_LEVEL.WARNING);
                    this.enableNext(false);
                    this.enableRetry();

                    return;
                }

                Log.d(TAG, "Received answer during sms text (" + result + ")");

                this.addLog("AAPS responded");

                this.enableNext();
            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during sms test (" + e.Message + ")", e);
            }
        }


        private void enableRetry()
        {
            this.view.FindViewById<Button>(Resource.Id.retryButton).setVisible(true);
        }

        private void enableNext(bool pFinished = true)
        {
            if (pFinished)
                this.addLog("Configuration finished");
            this.view.FindViewById<Button>(Resource.Id.nextButton).setVisible(true);
        }
        /*
        private async Task nightscoutSave()
        {
            think(true);

            this.showToast("Verifying Nightscout");

            showNightscout(false);

            var url = this.nightscoutURL.Text.ToLower().StartsWith("https://") || this.nightscoutURL.Text.ToLower().StartsWith("http://") ? this.nightscoutURL.Text : "https://" + this.nightscoutURL.Text;

            if (await Coordinator.get().probeNightscoutURL(url) == false)
            {
                this.showToast("No valid nightscout url", ViewUtils.ATTENTION_LEVEL.ALERT);
                showNightscout(true);
                return;
            }

            this.addLog("Nightscout verified");

            this.getCloudSettings().nightscoutURL = url;
            this.getCloudSettings().saveAs<CloudSettings>(true);


            this.showToast("Nightscout verified", ViewUtils.ATTENTION_LEVEL.OK);

            this.addLog("Importing nightscout data");

            Coordinator.get().requestMasterMode();

            this.addLog("Nightscout imported");

            this.proceedWithSetup();
        }
        */

        private void finalizeLogin()
        {
            think(false);

            this.showToast("We are all set", ViewUtils.ATTENTION_LEVEL.OK);

            SL.storage.setBoolValue(Storage.SETUP_FINALIZED, true);
            SL.bus.post<SetupFinished>(new SetupFinished());
            this.Activity.initSessionState(true);
        }

        public override void receiveUpdate(Update pUpdate)
        {
            base.receiveUpdate(pUpdate);

            try
            {

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during dataupdate (" + e.Message + ")", e);
            }
        }
    }
}