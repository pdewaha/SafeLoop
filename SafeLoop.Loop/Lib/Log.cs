
using SafeLoop.Common;
using System;

namespace SafeLoop.Loop
{
    public class Log : ifLog
    {

        public static SafeLoop.Common.ifLog logger;

        public static void e(String logMessageTag, String logMessage) => logger.error(logMessageTag, logMessage);
        public static void e(String logMessageTag, String logMessage, Exception e) => logger.error(logMessageTag, logMessage+"\n"+e.StackTrace, e);
        public static void i(String logMessageTag, String logMessage) => logger.info(logMessageTag, logMessage);
        public static void w(String logMessageTag, String logMessage) => logger.warning(logMessageTag, logMessage);
        public static void t(String logMessageTag, String logMessage) => logger.trace(logMessageTag, logMessage);
        public static void d(String logMessageTag, String logMessage) => logger.debug(logMessageTag, logMessage);

        public static void c(String logMessageTag, String logMessage, string pAdditionnal=null) => logger.com(logMessageTag, logMessage, pAdditionnal);

        public void flag(string pKey, string pValue)
        {
            if (logger != null)
                logger.flag(pKey, pValue);
        }
        public void error(string logMessageTag, string logMessage)
        {
            if (logger != null)
                logger.error(logMessageTag, logMessage);
        }

        public void error(string logMessageTag, string logMessage, Exception e)
        {
            if (logger != null)
                logger.error(logMessageTag, logMessage, e);
        }

        public void info(string logMessageTag, string logMessage)
        {
            if (logger != null)
                logger.info(logMessageTag, logMessage);
        }

        public void warning(string logMessageTag, string logMessage)
        {
            if (logger != null)
                logger.warning(logMessageTag, logMessage);
        }

        public void trace(string logMessageTag, string logMessage)
        {
            if (logger != null)
                logger.trace(logMessageTag, logMessage);
        }
        public void com(string logMessageTag, string logMessage, string e =null)
        {
            if (logger != null)
                logger.com(logMessageTag, logMessage, e);
        }

        public void debug(string logMessageTag, string logMessage)
        {
            if (logger != null)
                logger.debug(logMessageTag, logMessage);
        }
    }
}