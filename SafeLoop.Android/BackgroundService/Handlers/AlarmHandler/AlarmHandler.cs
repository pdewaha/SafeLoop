using SafeLoop.Droid;
using SafeLoop.Droid.Background;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeLoop.BCL
{
    class AlarmHandler : BackgroundHandler
    {

        public const string TAG = "LowWarningAndAlert";

        private Status current;

        public AlarmHandler(BackgroundService pService) : base(pService)
        {
        }

          
        public override void receiveUpdate(Update pUpdate)
        {
         
            if (pUpdate is SettingsUpdate)
            {
                monitorSettings(pUpdate as SettingsUpdate);
                return;
            }

            if ((pUpdate is StatusUpdate) == false)
                return;

            if (current!=null && current.index== (pUpdate as StatusUpdate).get().index)
                return;

            current = (pUpdate as StatusUpdate).get();

            determineState();
            checkForAlarm();
        }

        private void monitorSettings(SettingsUpdate pUpdate)
        {
            try
            {
                string[] keys = { Storage.HIGH_ALERT_ALLOWED, Storage.HIGH_WARNING_ALLOWED, Storage.LOW_ALERT_ALLOWED, Storage.LOW_WARNING_ALLOWED, Storage.ALERT_WARNING_ACTIVE };

                if (keys.Contains(pUpdate.getKey()))

                    if (Alerts.isActualLevelAllowed() == false)
                        SL.bus.post<AlarmCancel>(new AlarmCancel());

            }
            catch (Exception e)
            {
                Log.e(TAG, "Error during settings update in alarmhandler (" + e.Message + ")", e);
            }
        }

        private void determineState()
        {
            Log.d(TAG, "Checking if alarm is necessary");

            if (this.current.bg.HasValue == false)
            {
                Log.i(TAG, "Couldn't evaluate alarm as there is no BG value");
                return;
            }

            Log.d(TAG, "Checking alarm logic");

            var bg = this.current.bg.Value;
            var hasAlarm = false;

            hasAlarm = checkFor(Alerts.LEVEL.LOW_ALERT, bg, this.current.delta, this.settings.bgLowAlert);

            if (hasAlarm == false)
                hasAlarm = checkFor(Alerts.LEVEL.LOW_WARNING, bg, this.current.delta, this.settings.bgLowWarning, false);

            if (hasAlarm == false)
                hasAlarm = checkFor(Alerts.LEVEL.HIGH_ALERT, bg, this.current.delta, this.settings.bgHighAlert);

            if (hasAlarm == false)
                hasAlarm = checkFor(Alerts.LEVEL.HIGH_WARNING, bg, this.current.delta, this.settings.bgHighWarning, false);
            
            if (hasAlarm == false)
                setAlarmState(Alerts.LEVEL.UNDEFINED);
        }

    
        private bool checkFor(Alerts.LEVEL pLevel, long pBG, long? pDelta, long pThreshold, bool pPreciseArithmetic=true) {

 
            if (pDelta.HasValue == false || pPreciseArithmetic)
            {
                
                if ((Alerts.isLow(pLevel) && (pBG <= pThreshold)) || (Alerts.isHigh(pLevel) && (pBG>=pThreshold)))
                {
                    setAlarmState(pLevel);
                    return true;
                }

            } else { 

                var delta = this.current.delta.Value;

                if ((Alerts.isLow(pLevel) && (pBG + delta <= pThreshold)) || (Alerts.isHigh(pLevel) && (pBG+delta >= pThreshold)))
                {
                    setAlarmState(pLevel);
                    return true;
                }
            }

            return false;
        }

        private void checkForAlarm()
        {
            Log.d(TAG, "Checking if alarm notification is necessary");

            var silenced = (this.settings.lowSilenced.HasValue && DateTimeOffset.UtcNow < this.settings.lowSilenced.Value);

            var level = Alerts.getActualLevel();

            if (level == Alerts.LEVEL.UNDEFINED)
                return;

            if (Alerts.isAlarmTypeAllowed(level) == false)
            {
                Log.d(TAG, "Alarm ("+level.ToString()+") is set, but not allowed");
                return;
            }

            if (Alerts.isAlarmSilenced(level, this.settings))
            {
                Log.d(TAG, "Alarm (" + level.ToString() + ") is set & allowed and silenced");
                return;
            }

            Log.d(TAG, "Dispatching alarm (" + level.ToString() + ")");

            this.dispatchAlarm(this.current.bg, level);
        }     

        private static void setAlarmState(Alerts.LEVEL pLevel)
        {
            var tmp = Alerts.getActualLevel();

            if (tmp.Equals(pLevel))
                return;

            Alerts.setAlertState(pLevel);
            
            if (pLevel.Equals(Alerts.LEVEL.UNDEFINED))
                SL.bus.post<AlarmCancel>(new AlarmCancel());
        }

     

        private void dispatchAlarm(long? pBG, Alerts.LEVEL pLevel)
        {
            if (pBG.HasValue == false)
            {
                Log.i(TAG, "Should dispatch alarm, but BG has no value");
                return;
            }

            if (Alerts.isSilenced(this.settings))
            {
                Log.i(TAG, "Silenced, not alarming eventhough (" + pLevel.ToString() + ")");
                return;
            }

            var update = new AlarmRequest(this.service.spawnEvent<EventAlarm>().createNew(Event.SOURCE.SAFELOOP, pLevel, Alerts.levelToIntensity(pLevel), pBG) as EventAlarm);

            SL.bus.post<AlarmRequest>(update);

            

            createAlarmNotification("Alarm", update.getEvent().getDescription(), update.getEvent().getIntensity());
        }

        public void createAlarmNotification(string pTitle, string pDescription, Alerts.INTENSITY pIntenstity)
        {
            try
            {
                var handler = this.service.getHandler<Notifications>();
                var notification = handler.createAlarmNotification(pTitle, pDescription, pIntenstity).Build();

                if (handler.getNotificationManager() != null)
                {
                    handler.getNotificationManager().Notify(handler.getIDFor(pIntenstity.Equals(Alerts.INTENSITY.SEVERE) ? Notifications.CHANNEL_ALARMS : Notifications.CHANNEL_WARNINGS), notification);
                }
            }
            catch (Exception e)
            {
                Log.e(TAG, "Had exception during alarmNotifcation (" + e.Message + ")", e);
            }
        }
    }
}
