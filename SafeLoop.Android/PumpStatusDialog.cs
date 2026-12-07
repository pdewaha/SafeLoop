
using Android.App;

namespace SafeLoop.Droid.Dialogs
{
    public class PumpStatusDialog : Dialog<bool>
    {

        public const string TAG = "PumpStatusDialog";
        public PumpStatusDialog(Activity pActivity, string pTitle, string pMessage) : base(pActivity, pTitle)
        {
            alert.SetMessage(pMessage);

            alert.SetPositiveButton("OK", (senderAlert, args) =>
            {
                setResult(true);
            });
        }

    }
}