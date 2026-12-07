using Android.App;

namespace SafeLoop.Droid.Dialogs
{
    class ErrorDialog : Dialog<bool>
    {

        public ErrorDialog(Activity pActivity, string pTitle, string pMessage) : base(pActivity, pTitle)
        {

            alert.SetMessage(pMessage);
            alert.SetPositiveButton("Ok", (senderAlert, args) =>
            {
                setResult(true);
            });

        }
    }
}