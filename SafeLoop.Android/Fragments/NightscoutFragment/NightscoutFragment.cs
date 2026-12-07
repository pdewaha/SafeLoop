using Android.OS;
using Android.Views;
using Android.Webkit;

namespace SafeLoop.Droid
{
    public class NightscoutFragment : SLFragment
    {

        public new static string TAG = nameof(NightscoutFragment);


        public override string getTag() { return TAG; }


        public override string getTitle()
        {
            return "Nightscout";
        }

        bool loaded;
        WebView nsView;

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);


            // Create your fragment here
            loaded = false;

        }
        public override bool UserVisibleHint
        {
            get
            {
                return base.UserVisibleHint;
            }
            set
            {
                base.UserVisibleHint = value;
                if (value && loaded == false)
                {
                    CookieManager.Instance.SetAcceptCookie(true);
                    CookieManager.Instance.SetAcceptThirdPartyCookies(nsView, true);

                    nsView.LoadUrl(SL.settings.getNightscoutURL());
                    loaded = true;
                }
            }
        }


        public override void OnResume()
        {
            base.OnResume();
        }

        public override void OnStart()
        {
            base.OnStart();
            nsView = View.FindViewById<WebView>(Resource.Id.webView);
            nsView.Settings.JavaScriptEnabled = true;
            nsView.SetWebViewClient(new NightscoutClient());
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.NightscoutFragment, null);
        }


    }
}