//using Android.Support.Design.Widget;
using Android.Widget;
using Google.Android.Material.TextField;
using SafeLoop.BCL;
using SafeLoop.Common;
using System;
using System.Collections.Generic;

namespace SafeLoop.Droid
{
    public class fingerBGController : viewController
    {

        public const string TAG = "fingerBGController";

        public fingerBGController() : base()
        {

        }
        public override void OnCreate()
        {
            base.OnCreate();


            addButtonHandler(Resource.Id.careBGButton, saveFingerBG);

            addTextInputHandler(Resource.Id.careBGInput, (sender, args) =>
            {
                enableButtons(CommonUtils.validateInteger((sender as EditText).Text), Resource.Id.careBGButton);
            });

        }


        private void saveFingerBG(object sender, EventArgs args)
        {

            var input = view.FindViewById<EditText>(Resource.Id.careBGInput);
            var bgvalue = input.Text;

            hideKeyboard();
            input.ClearFocus();

            Log.d(TAG, "Received finger stick bg value of (" + bgvalue.ToString() + ") saving");

            var evt = this.getContext().spawnEvent<EventManualBGCheck>().createNew(Event.SOURCE.HUMAN, double.Parse(bgvalue));

            if (SL.eventMng.execute(evt) == false)
            {
                showToast("Had error during publishing", ViewUtils.ATTENTION_LEVEL.ALERT);
            }
            else
            {
                showToast("Saving", ViewUtils.ATTENTION_LEVEL.OK);
            }

            input.Text = "";
        }
    }
}