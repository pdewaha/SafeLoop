using Android.Text;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using System;
using SafeLoop.Droid.Messages;
//using Android.Support.Design.Widget;
using SafeLoop.Droid.Background;

namespace SafeLoop.Droid
{
    public class disclaimerController : viewController
    {
        public const string TAG = "disclaimerController";

        Button readButton;
        CheckBox agreed;
        TextView agreedText;


        public disclaimerController() : base()
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            readButton = view.FindViewById<Button>(Resource.Id.readTermsButton);
            agreed = view.FindViewById<CheckBox>(Resource.Id.termsAgreed);
            agreedText = view.FindViewById<TextView>(Resource.Id.termsAgreedText);

            addClickHandler(agreed.Id, () =>
            {

            });

            addClickHandler(agreedText.Id, () =>
            {
                agreed.Checked = true;
            });

            addClickHandler(readButton.Id, readTerms);

            var text = "<h3>Please read carefully</h3> <p>SafeLoop is a prototype to allow remote treatments of diabetic patients in combination with AndroidAPS as treatment host.</p> <ul> <li><b>Do not</b> use or rely on this software for medical decision making</li> <li><b>Do not</b> rely on this software for real-time alarms</li> <li><b>Do not</b> base your treatment on information presented by this software</li> <li><b>SafeLoop is a prototype</b> and may malfunction at any moment</li> <li><b>SafeLoop is</b> delivered in its actual state <b>without any support</b></li> <li>Only base your decisions on approved equipment/software accepted by your medical doctor</li> <li>This software is not in any way related to other manufacturers or software</li> <li>The user agrees that the use of this software is <b>at his own risk</b></li> <li><b>The developper of this software is not responsible</b> for any misuse or unwanted consequences by the use of this software</li> <li>The user of this software agrees that he/she <b>at least 18 years old</b></li> <li>The user of this software agrees that he/she <b>has a very good understanding of diabetes and the medical treatment involved</b></li> <li>The user of this software agrees that he/she <b>understands the risks involved with wrong treatment decisions</b> and will take every precaution to avoid a harmful outcome</li> <li>SafeLoop might cause significant charges on the users phone bill, as all communication with AndroidAPS is done by SMS</li><li>SafeLoop <b>will not send SMS commands without your explicit consent</b> each time</li><li>This software <b>will save information in the cloud</b>, for the sole purpose of the users convenience</li></ul>";

            this.view.FindViewById<TextView>(Resource.Id.disclaimerText).setHTMLWithFading(text, null, false);

            var haveSession = SL.session.haveSession();
        }

        public override void OnResume()
        {
            base.OnResume();
        }


        private async void readTerms()
        {


            if (this.agreed.Checked)
                this.Activity.loadFragment(SetupFragment.TAG, false, true);
            else
                this.showToast("Please agree to the terms and conditions", ViewUtils.ATTENTION_LEVEL.WARNING);
        }


    }
}