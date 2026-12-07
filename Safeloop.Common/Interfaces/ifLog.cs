using System;

namespace SafeLoop.Common
{
    public interface ifLog
    {
        void error(String logMessageTag, String logMessage);
        void error(String logMessageTag, String logMessage, Exception e);
        void info(String logMessageTag, String logMessage);
        void warning(String logMessageTag, String logMessage);
        void trace(String logMessageTag, String logMessage);
        void debug(String logMessageTag, String logMessage);
        void com(String logMessageTag, String logMessage, string e);
        void flag(string pKey, string pValue);
    }

}