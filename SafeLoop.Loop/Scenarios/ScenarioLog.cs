using SafeLoop.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Loop
{
    class ScenarioLog : ifLog
    {

        private Scenario scenario;
        public ScenarioLog(Scenario pScenario)
        {
            scenario = pScenario;
        }
     
        public void flag(string pKey, string pValue)
        {
            this.debug("FLAG", "Key (" + pKey + ") set to value (" + pValue + ")");
        }

        public void error(string logMessageTag, string logMessage)
        {
            this.scenario.addLog("ERROR:"+logMessageTag + "> " + logMessage);
        }

        public void error(string logMessageTag, string logMessage, Exception e)
        {
            this.scenario.addLog("ERROR:" + logMessageTag + "> " + logMessage+"\n"+e.StackTrace);
            this.scenario.addException(e);
        }

        public void info(string logMessageTag, string logMessage)
        {
            this.scenario.addLog("INFO:" + logMessageTag + "> " + logMessage);
        }

        public void warning(string logMessageTag, string logMessage)
        {
            this.scenario.addLog("WARNING:" + logMessageTag + "> " + logMessage);
        }

        public void trace(string logMessageTag, string logMessage)
        {
            this.scenario.addLog("TRACE:" + logMessageTag + "> " + logMessage);
        }

        public void com(string logMessageTag, string logMessage, string e=null)
        {
            this.scenario.addLog("COM:" + logMessageTag + "> " + logMessage + "["+e??""+"]");
        }
        public void debug(string logMessageTag, string logMessage)
        {
            this.scenario.addLog("DEBUG:" + logMessageTag + "> " + logMessage);
        }
    }
}
