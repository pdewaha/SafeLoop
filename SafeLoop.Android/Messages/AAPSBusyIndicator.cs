using SafeLoop.BCL;

namespace SafeLoop.Droid
{
    public class AAPSBusyIndicator : Update
    {

        public const string TAG = "AAPSBusy";

        private bool isBusyIndicator;

        public AAPSBusyIndicator(bool pIsBusy)
        {
            isBusyIndicator = pIsBusy;
        }

        public bool isBusy()
        {
            return isBusyIndicator;
        }
        public override string getTag()
        {
            return TAG;
        }



    }
}