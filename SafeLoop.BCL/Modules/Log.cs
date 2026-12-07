using SQLite;
using System;
using System.IO;

namespace SafeLoop.BCL
{
    public class Log : module, SafeLoop.Common.ifLog
    {
        public const string TAG = "Log";

        public enum LEVEL
        {
            debug = 0,
            trace = 1,
            info = 2,
            warn = 3,
            error = 4,
            com = 5
        };

        protected bool debugDBLogging;

        public Log(SL pSL) : base(pSL)
        {
        }

        public virtual void Init()
        {

        }

        public SQLiteConnection getDBConnection()
        {
            return SL.db;
        }

        public void setDebugLogLevel(bool pDebugLoglevelEnabled)
        {
            debugDBLogging = pDebugLoglevelEnabled;
        }

        public void shutdown()
        {
        }

        public virtual void flag(string pKey, string pValue)
        {
            
        }

        public virtual void error(String logMessageTag, String logMessage)
        {
            logToDb(logMessageTag, LEVEL.error.ToString(), logMessage);
        }

        public virtual void error(String logMessageTag, String logMessage, Exception e)
        {
            logToDb(logMessageTag, LEVEL.error.ToString(), logMessage, e!=null ? e.ToString() : null);
        }

        public virtual void info(String logMessageTag, String logMessage)
        {

            logToDb(logMessageTag, LEVEL.info.ToString(), logMessage);
        }

        public virtual void com(String logMessageTag, String logMessage, string e)
        {

            logToDb(logMessageTag, LEVEL.com.ToString(), logMessage, e);
        }

        public virtual void warning(String logMessageTag, String logMessage)
        {

            logToDb(logMessageTag, LEVEL.warn.ToString(), logMessage);
        }

        public virtual void trace(String logMessageTag, String logMessage)
        {
            if (debugDBLogging)
            {
                logToDb(logMessageTag, LEVEL.trace.ToString(), logMessage);
            }
        }
        public virtual void debug(String logMessageTag, String logMessage)
        {

            if (debugDBLogging)
            {
                logToDb(logMessageTag, LEVEL.debug.ToString(), logMessage);
            }
        }

        private void logToDb(string pTAG, string pLevel, string pMsg, string pAdditionnal = null)
        {
            if (getDBConnection() != null)
            {
                try
                {
                    getDBConnection().Insert(new LogEntry() { tag = pTAG, message = pMsg, level = pLevel.ToString(), ts = DateTimeOffset.UtcNow.LocalDateTime, additional = pAdditionnal });
                } catch (Exception e)
                {
                    var halt = true;
                }
            }
        }


        public static void e(String logMessageTag, String logMessage) => SL.log.error(logMessageTag, logMessage);
        public static void e(String logMessageTag, String logMessage, Exception e) => SL.log.error(logMessageTag, logMessage, e);
        public static void i(String logMessageTag, String logMessage) => SL.log.info(logMessageTag, logMessage);
        public static void w(String logMessageTag, String logMessage) => SL.log.warning(logMessageTag, logMessage);
        public static void t(String logMessageTag, String logMessage) => SL.log.trace(logMessageTag, logMessage);
        public static void d(String logMessageTag, String logMessage) => SL.log.debug(logMessageTag, logMessage);
        public static void c(String logMessageTag, String logMessage, string pPayload=null) => SL.log.com(logMessageTag, logMessage, pPayload);
        public static void f(String key, String value) => SL.log.flag(key, value);

    }

}