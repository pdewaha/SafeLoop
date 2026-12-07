using Android.App;
using Android.Views;
using Android.Widget;
using System;

namespace SafeLoop.Droid
{
    public class settingButtonController : viewController
    {
        public const string TAG = "SettingButtonController";

        string title;
        string buttonText;
        Action cb;

        public settingButtonController(string pTitle, string pButtonText, Action pCB) : base()
        {
            title = pTitle;
            buttonText = pButtonText;
            cb = pCB;

        }

        public override void OnCreate()
        {
            base.OnCreate();

            view.Visibility = ViewStates.Visible;

            var title = view.FindViewById<TextView>(Resource.Id.settingTitle);
            title.Text = this.title;

            var button = view.FindViewById<Button>(Resource.Id.settingButton);
            button.Text = buttonText;

            button.Click += (object sender, EventArgs e) =>
            {
                cb();
            };

        }
    }
}