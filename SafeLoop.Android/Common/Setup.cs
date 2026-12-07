using BCL.Common;
 
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{/*
    class Setup
    {

        public const string TAG = "Setup";
        public const long TIMER = 2000;

        public enum STATE { 
            PROBE = 0,
            LOAD_PROFILES = 2
        };

        private STATE state;
        private ifAAPSCommunicator com;
        private Timer timer;
        private Action<Result> outerCB;
        private Activity activity;
        private SetupProfiles profiles;

        public Setup(Activity pActivity)
        {
            activity = pActivity;
        }

        public void init()
        {
            SL.core.setActiveCommunicatorFor(false);
            com = SL.core.getAAPSCommunicator();
            com.registerDelivered(aapsDelivered);
            com.registerReceived(aapsReception);
            com.registerSent((pR)=> { });
        }

        public void probeAAPS(Action<Result> pCB)
        {
            startProcess(4, STATE.PROBE, pCB);
            com.sendText("PING");
        }

        // after nightscout restart, profiles might be send again
        public void loadProfiles(Action<Result> pCB)
        {
            startProcess(10, STATE.LOAD_PROFILES, pCB);
            profiles = new SetupProfiles(this.activity);
            profiles.start((pR)=> { this.stop();  pCB(pR); });
        }

        public void stop()
        {
            if (timer!=null)
                this.timer.stop();
        }


        private void aapsDelivered(Result pR)
        {

            if (pR.isSuccess() == false)
                deliver(false, "Delivery failed during probe");

        }

        private void aapsReception(string pAnswer)
        {
            switch (state)
            {
                case STATE.PROBE :

                    this.stop();
                    deliver(pAnswer != null && pAnswer.ToLower().Equals("pong"), "AAPS response failed during probe");

                    break;

                default:
                    Log.i(TAG, "Received answer (" + pAnswer + ") from aaps");
                    break;
            }
        }

        private void deliver(bool pSuccess, string pErrorMessage)
        {
            outerCB(new Result(pSuccess, pSuccess == false ? pErrorMessage : null));
        }

        private void startProcess(double pTimeout, STATE pState, Action<Result> pCB)
        {
            state = pState;
            outerCB = pCB;

            if (this.timer!=null)
                this.timer.stop();

            this.timer = new Timer(timerCB, (long)pTimeout * 1000);
            this.timer.start();
        }

        private void timerCB()
        {
            timer.stop();
            this.timer = null;            

            if (state.Equals(STATE.LOAD_PROFILES))
                profiles.stop();

            this.activity.RunOnUiThread(() =>
            {
                deliver(false, "Timeout");
            });
        }
    }*/
}
