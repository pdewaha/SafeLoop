using Android.Widget;
using SafeLoop.BCL;
using System;

namespace SafeLoop.Droid
{
    public class pumpController : viewController
    {

        public const string TAG = "pumpController";

  //      private Switch switchNightscout;
        //private Switch switchCommandsound;
        private Button measurePumpButton;
        private Button playAlertButton;
        private Button askPumpButton;

        private CloudSettings settings;

        public pumpController() : base()
        {

        }

        public override async void OnCreate()
        {
            base.OnCreate();

            //switchNightscout = addSwitchHandler(Resource.Id.switchSyncNightscout, saveSyncNightscout);
            //switchCommandsound = addSwitchHandler(Resource.Id.switchCommandSound, savePlaySoundOnCommand);
            addButtonHandler(Resource.Id.playAlertButton, playAlert, true);
            addButtonHandler(Resource.Id.askPumpButton, askPumpHandler, true);
            addButtonHandler(Resource.Id.askBGButton, askBGHandler, true);
            addButtonHandler(Resource.Id.measurePumpButton, measurePumpButtonHandler, true);

            settings = await CloudSettings.fetch<CloudSettings>(null, true);

//            switchNightscout.Checked = settings.nightscoutSync;
            //switchCommandsound.Checked = settings.playSoundOnBolus;
        }
        /*
        private async void saveSyncNightscout(object sender, CompoundButton.CheckedChangeEventArgs e)
        {
            settings.nightscoutSync = e.IsChecked;
            settings.save();
        }


        private async void savePlaySoundOnCommand(object sender, CompoundButton.CheckedChangeEventArgs e)
        {
            settings.playSoundOnBolus = e.IsChecked;
            settings.save();
        }
        */

        private void playAlert(object sender, EventArgs args)
        {
            SL.eventMng.execute(this.getContext().spawnEvent<EventAlarm>().createNew(Event.SOURCE.HUMAN, Alerts.LEVEL.LOW_ALERT, Alerts.INTENSITY.SEVERE, null));
        }

        private void askPumpHandler(object sender, EventArgs args)
        {
          //  SL.eventMng.execute(this.getContext().spawnEvent<EventPumpInquiry>().createNew(Event.SOURCE.HUMAN));
        }

        private void askBGHandler(object sender, EventArgs args)
        {
           // SL.eventMng.execute(this.getContext().spawnEvent<EventBGInquiry>().createNew(Event.SOURCE.HUMAN));
        }


        private void measurePumpButtonHandler(object sender, EventArgs args)
        {
            SL.eventMng.execute(this.getContext().spawnEvent<EventPing>().createNew(Event.SOURCE.HUMAN));            
        }


    }
}