namespace SafeLoop.Droid
{


    public static class Tools
    {

        public const string TAG = "Tools";

        /*
        public static DataUpdate dataUpdateFromIntent(Android.Content.Intent pIntent)
        {

            try
            {

                DataUpdate result = new DataUpdate()
                {
                    nextFetch = DateTime.FromFileTimeUtc(pIntent.GetLongExtra(DataFetcherJob.INTENT_NEXT_EXPECTED_DATA, 0)),
                    id = pIntent.GetIntExtra(DataFetcherJob.INTENT_DATAID, -1),
                    dataDate = pIntent.HasExtra(DataFetcherJob.INTENT_DATADATE) ? (DateTime?)DateTime.FromFileTimeUtc(pIntent.GetLongExtra(DataFetcherJob.INTENT_DATADATE, 0)) : null,
                    fetchDate = pIntent.HasExtra(DataFetcherJob.INTENT_FETCHDATE) ? (DateTime?)DateTime.FromFileTimeUtc(pIntent.GetLongExtra(DataFetcherJob.INTENT_FETCHDATE, 0)) : null,
                    state = (DataUpdate.STATE)pIntent.GetIntExtra(DataFetcherJob.INTENT_STATE, (int)DataUpdate.STATE.UNDEFINED),

                };

                Log.d(TAG, "Received new data in Backend Receiver with payload with datadate (" + (result.dataDate.HasValue ? result.dataDate.Value.ToString() : "<nodate>") + ")");

                return result;

            }
            catch (Exception e)
            {
                Log.e(TAG, "Could not handle received NS data with error (" + e.Message + ")", e);
            }

            return null;
        }
        */
    }
}
