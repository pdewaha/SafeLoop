using Android.Util;
using System;

namespace SafeLoop.Droid
{
    public class Log : BCL.Log
    {

        public Log(SL pSL) : base(pSL)
        {

        }

        public override void Init()
        {
            Loop.Log.logger = this;

            if (SL.storage.getBoolValue(Storage.SETTING_FABRIC, BCL.Settings.SETTING_DEFAULT_FABRIC))
            {
                // Crashlytics removed in .NET 10 migration
  //              if (SL.session.getSessionID() != null)
//                    CrossFirebaseCrashlytics.Current.SetUserId(SL.session.getSessionID() + ":" + SL.getDevice().author);

            }
        }

        public override void flag(string pKey, string pValue)
        {
            // Crashlytics removed in .NET 10 migration
        }
        
        private void logToCrashlytics(String pType, String logMessageTag, String logMessage, Exception exception=null)
        {
            if (SL.storage.getBoolValue(Storage.SETTING_FABRIC, BCL.Settings.SETTING_DEFAULT_FABRIC) == false)
                return;

            if (false)
            {
                Android.Util.Log.Debug(logMessageTag, pType + "> " + logMessage);
                if (exception!=null)
                    Android.Util.Log.Error(logMessageTag, exception.ToString());
            }
        }

        public override void error(String logMessageTag, String logMessage)
        {

            Android.Util.Log.Debug("SL:" + logMessageTag, logMessage);

            logToCrashlytics("ERROR", logMessageTag, logMessage);


            base.error(logMessageTag, logMessage);
        }

        public override void error(String logMessageTag, String logMessage, Exception e)
        {

            Android.Util.Log.Debug("SL:" + logMessageTag, logMessage + (e != null ? "\n" + e.ToString() : ""));

            logToCrashlytics("ERROR", logMessageTag, logMessage, e);

            base.error(logMessageTag, logMessage, e);
        }

        public override void info(String logMessageTag, String logMessage)
        {

            Android.Util.Log.Debug("SL:" + logMessageTag, logMessage);

            logToCrashlytics("INFO", logMessageTag, logMessage);


            base.info(logMessageTag, logMessage);
        }


        public override void warning(String logMessageTag, String logMessage)
        {
            Android.Util.Log.Debug("SL:" + logMessageTag, logMessage);

            logToCrashlytics("WARNING", logMessageTag, logMessage);

            base.warning(logMessageTag, logMessage);


        }

        public override void debug(String logMessageTag, String logMessage)
        {
            if (debugDBLogging)
            {
                Android.Util.Log.Debug("SL:" + logMessageTag, logMessage);

                logToCrashlytics("DEBUG", logMessageTag, logMessage);
            }
            base.debug(logMessageTag, logMessage);
        }

    }
}