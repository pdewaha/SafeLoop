using Android;
using Android.App;
using Android.Support.V4.App;

namespace SafeLoop.Droid.Dialogs
{
    class PermissionRequestDialog : Dialog<bool>
    {

        public PermissionRequestDialog(Activity pActivity, string pTitle, string pMessage) : base(pActivity, pTitle)
        {

            alert.SetMessage(pMessage);

            alert.SetPositiveButton("Ok", (senderAlert, args) =>
            {
                RequestSMSPermissions();
                setResult(true);
            });

        }

        public void addNegativeButton()
        {
            alert.SetNegativeButton("No", (senderAlert, args) =>
            {
                setResult(false);
            });

        }


        public static bool haveSMSPermissions(Activity activity)
        {
            return (ActivityCompat.CheckSelfPermission(activity, Manifest.Permission.ReceiveSms) == (int)Android.Content.PM.Permission.Granted
             && ActivityCompat.CheckSelfPermission(activity, Manifest.Permission.SendSms) == (int)Android.Content.PM.Permission.Granted);

        }

        public static bool haveStoragePermissions(Activity activity)
        {
            return (ActivityCompat.CheckSelfPermission(activity, Manifest.Permission.ReadExternalStorage) == (int)Android.Content.PM.Permission.Granted
             && ActivityCompat.CheckSelfPermission(activity, Manifest.Permission.WriteExternalStorage) == (int)Android.Content.PM.Permission.Granted);

        }


        async private void RequestSMSPermissions()
        {
            string[] PERMISSIONS = {
                Manifest.Permission.ReceiveSms,
                Manifest.Permission.SendSms,
                Manifest.Permission.ReadExternalStorage,
                Manifest.Permission.WriteExternalStorage
            };

            ActivityCompat.RequestPermissions(activity, PERMISSIONS, MainActivity.SMS_PERMISSION_CODE);

        }

        public static void requestCameraPermission(Activity activity)
        {
            /*
            if (ActivityCompat.CheckSelfPermission(activity, Manifest.Permission.ReceiveSms) != (int)Android.Content.PM.Permission.Granted
             || ActivityCompat.CheckSelfPermission(activity, Manifest.Permission.SendSms) != (int)Android.Content.PM.Permission.Granted)

                RequestSMSPermissions();

            else
                Log.i(TAG, "Have SMS receive/send permissions");

            // Here, thisActivity is the current activity
            // System.out.println("requestCameraPermission() INITIAL");
            // Toast.makeText(this, "requestCameraPermission() INITIAL",
            // Toast.LENGTH_LONG).show();
            if (Act.checkSelfPermission(activity, Manifest.permission.CAMERA) != PackageManager.PERMISSION_GRANTED)
            {

                // Should we show an explanation?
                if (ActivityCompat.shouldShowRequestPermissionRationale(activity, Manifest.permission.CAMERA))
                {
                    // Toast.makeText(activity, "Camera permission is
                    // needed for this app to run ",
                    // Toast.LENGTH_SHORT).show();
                    // System.out.println("requestCameraPermission() SHOW INFO");

                    // Show an explanation to the user *asynchronously* -- don't
                    // block
                    // this thread waiting for the user's response! After the user
                    // sees the explanation, try again to request the permission.
                    ActivityCompat.requestPermissions(activity, new String[] { Manifest.permission.CAMERA },
                            REQUEST_PERMISSION_CAMERA);

                }
                else
                {
                    // No explanation needed, we can request the permission.
                    // System.out.println("requestCameraPermission() ASK
                    // PERMISSION");

                    ActivityCompat.requestPermissions(activity, new String[] { Manifest.permission.CAMERA },
                            REQUEST_PERMISSION_CAMERA);
                }
                // Permission is granted
            }
            else
            {
                System.out.println("requestCameraPermission() PERMISSION ALREADY GRANTED");

            }
            */
        }
    }

}