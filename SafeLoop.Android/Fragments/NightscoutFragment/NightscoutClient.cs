using Android.Webkit;


namespace SafeLoop.Droid
{
    public class NightscoutClient : WebViewClient
    {
        // For API level 24 and later
        public override bool ShouldOverrideUrlLoading(WebView view, IWebResourceRequest request)
        {

            // view.LoadUrl(request.Url.ToString());
            return false;
        }

    }
}