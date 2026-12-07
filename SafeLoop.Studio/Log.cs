using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Common;

namespace SafeLoop.Studio
{
    public class Log : ifLog
    {

        Main main;

        public Log(Main pMain)
        {
            main = pMain;
        }

        public void flag(string pKey, string pValue)
        {
            this.debug("FLAG", "SET FLAG (" + pKey + ") to (" + pValue + ")");
        }
        public void com(string logMessageTag, string logMessage, string pAdditional)
        {
            main.addLog("COM: " + logMessageTag, logMessage);
        }

        public void debug(string logMessageTag, string logMessage)
        {
            main.addLog("DEBUG: " + logMessageTag, logMessage);
        }

        public void error(string logMessageTag, string logMessage)
        {
            main.addLog("ERROR: " + logMessageTag, logMessage);
        }

        public void error(string logMessageTag, string logMessage, Exception e)
        {
            main.addLog("ERROR: " + logMessageTag, logMessage);
        }

        public void info(string logMessageTag, string logMessage)
        {
            main.addLog("INFO: " + logMessageTag, logMessage);
        }

        public void trace(string logMessageTag, string logMessage)
        {
            main.addLog("TRACE: " + logMessageTag, logMessage);
        }

        public void warning(string logMessageTag, string logMessage)
        {
            main.addLog("WARNING: " + logMessageTag, logMessage);
        }
    }
}
