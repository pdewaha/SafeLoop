using Android.App;
using Android.Content;
using SafeLoop.Droid.Background.FCM;
using SafeLoop.Droid.Dialogs;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class Settings : BCL.Settings
    {
        public Settings(SL pSL) : base(pSL)
        {

        }
        
        public override bool haveSMS()
        {
            if (PermissionRequestDialog.needRequestSMSPermission((this.core as SL).getContext()) == false)
                return false;

            return base.haveSMS();
        }

        public override bool haveInternet()
        {
            var context = (this.core as SL)?.getContext() ?? Application.Context;
            var cm = context?.GetSystemService(Context.ConnectivityService) as Android.Net.ConnectivityManager;
            var network = cm?.ActiveNetwork;
            var caps = network != null ? cm.GetNetworkCapabilities(network) : null;
            return caps != null && caps.HasCapability(Android.Net.NetCapability.Internet);
        }

        public override bool haveCellular()
        {
            var context = (this.core as SL)?.getContext() ?? Application.Context;
            var cm = context?.GetSystemService(Context.ConnectivityService) as Android.Net.ConnectivityManager;
            var network = cm?.ActiveNetwork;
            var caps = network != null ? cm.GetNetworkCapabilities(network) : null;
            return caps != null && caps.HasTransport(Android.Net.TransportType.Cellular);
        }
    }
}
