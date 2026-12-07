using Android.App;

namespace SafeLoop.Droid.Dialogs
{
    class ConfirmationDialog : Dialog<bool>
    {

        public ConfirmationDialog(Activity pActivity, string pTitle, string pMessage) : base(pActivity, pTitle)
        {

            alert.SetMessage(pMessage);

            alert.SetPositiveButton("OK", (senderAlert, args) =>
            {
                setResult(true);
            });

        }

        public void addNegativeButton()
        {
            alert.SetNegativeButton("NO", (senderAlert, args) =>
            {
                setResult(false);
            });

        }
    }
}