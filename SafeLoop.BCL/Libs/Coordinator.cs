using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using SafeLoop.BCL.Nightscout;

namespace SafeLoop.BCL
{
    public class Coordinator
    {
        public const string TAG = "Coordinator";
        public const string AAPS_PACKAGE_NAME = "info.nightscout.androidaps";

        protected static Coordinator instance;

        private CloudSettings _cSettings;

        protected CloudSettings cloudsettings {
            get
            {
                if (_cSettings == null)
                {
                    _cSettings = CloudSettings.get<CloudSettings>();
                }

                return _cSettings;
            }
            set { _cSettings = value; }
        }
        /*
        public void start(BackgroundService pService)
        {
        }


        public void stop(BackgroundService pService)
        {            
        }*/

        public void receivedAAPSBroadcast()
        {

        }

        public bool isAAPSInstalled()
        {
            return SL.core.havePackageInstalled(AAPS_PACKAGE_NAME);
        }

 
        public void receiveUpdate(Update pUpdate)
        {
            if (pUpdate is CloudSettingsUpdate)
                cloudsettings = (pUpdate as CloudSettingsUpdate).get();
        }

        public bool haveAAPSPhonenumber()
        {
            if (cloudsettings == null)
                return false;

            return cloudsettings.aapsNumber!=null;
        }

        public bool haveAAPSAuthority()
        {
            if (cloudsettings == null)
                return false;

            return cloudsettings.aapReceptionDevice!=null && SL.storage.getDeviceID().Equals(cloudsettings.aapReceptionDevice);
        }

        public bool haveAAPSReception()
        {
            if (cloudsettings == null)
                return false;

            return cloudsettings.aapReceptionDevice!=null;
        }


        public bool isNightscoutWorkable()
        {
            if (cloudsettings == null)
                return false;

            return cloudsettings.nightscoutWorking;
        }

    

        public bool requestMasterMode()
        {

            Log.i(TAG, "Receivde MasterMode request");

            if (cloudsettings == null)
                return false;
            /*
            if (cloudsettings.masterDeviceID == SL.storage.getDeviceID())
                return true;
            */

            cloudsettings.masterDeviceID = SL.storage.getDeviceID();
      
            cloudsettings.aapReceptionDevice = SL.getDevice();
            cloudsettings.aapReceptionDevice.mode = (int)Device.MODE.MASTER;

            if (cloudsettings.saveAs<CloudSettings>(true))
                SL.storage.setBoolValue(BCL.Storage.SETTING_MASTER_MODE, true);

            SL.bus.post<ModeChange>(new ModeChange(true));

            Users.syncLocalSettings();

            return true;
        }

        public bool resetMasterMode()
        {

            if (cloudsettings == null)
                return false;

            if (SL.storage.getDeviceID().Equals(cloudsettings.masterDeviceID))
            {
                cloudsettings.masterDeviceID = null;
                cloudsettings.saveAs<CloudSettings>(true);
            }

            SL.storage.setBoolValue(BCL.Storage.SETTING_MASTER_MODE, false);
            SL.bus.post<ModeChange>(new ModeChange(false));

            return true;
        }
        public bool inMasterMode()
        {
            if (cloudsettings == null)
                return false;

            return SL.storage.getDeviceID().Equals(cloudsettings.masterDeviceID);
        }

        public Event.DELIVERY getDeliveryMethod(bool pForceSMS = false)
        {
            if (pForceSMS)
                return Event.DELIVERY.SMS;

            return Event.DELIVERY.CLOUD;
        }



        public async Task<bool> probeNightscoutURL(string pURL)
        {
            if (pURL == null)
                return false;

            var url = pURL.ToLower().StartsWith("https://") || pURL.ToLower().StartsWith("http://") ? pURL : "https://"+pURL;

            var isValid = Uri.IsWellFormedUriString(url, UriKind.Absolute);

            if (isValid == false)
                return false;

            var uri = new Uri(url);

            if (uri == null)
                return false;

            var fetcher = new RestSyncFetcher<List<ExtendedStatus>>(url + Settings.NS_DEVICESTATUS_URL + "?count=1");

            var data = fetcher.execute();

            if (data == null)
                return false;

            cloudsettings.nightscoutURL = url;
            cloudsettings.nightscoutWorking = true;
            cloudsettings.saveAs<CloudSettings>(true);

            return true;
        }

        private void probePhonenumber(string pNumber)
        {
            //SL.bus.post<ComMessage>(new ComMessage(ComMessage.TYPE.RECEIVED_SMS, new BCL.Result(true, smstext.ToString())));
        }


        public static Coordinator get()
        {
            if (instance == null)
                instance = new Coordinator();

            return instance;
        }
    }
}
