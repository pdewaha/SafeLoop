using Android.Content;
//using Android.Support.Design.Widget;
using Android.Views.InputMethods;
using Android.Widget;
using Google.Android.Material.TextField;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class settingNumberController : viewController
    {
        public const string TAG = "SettingNumberController";

        string title;
        bool intMode;
  
        Func<double> getter;
        Func<double, Task<bool>> setter;

        public EditText input;

        public settingNumberController(string pTitle, Func<double> pGet, Func<double, Task<bool>> pSet, bool pIntMode = true) : base()
        {
            setter = pSet;
            getter = pGet;
            title = pTitle;
            intMode = pIntMode;
        }

        private string stringGetter()
        {
            return intMode ? getter().ToString("0") : getter().ToString("0.##");
        }

        public override void refresh()
        {
            base.refresh();

            if (input.Text.Equals(stringGetter())==false)
                input.Text = stringGetter();
        }

        public override void OnCreate()
        {
            base.OnCreate();

            var title = view.FindViewById<TextView>(Resource.Id.settingTitle);

            title.Text = this.title;

            input = view.FindViewById<EditText>(Resource.Id.intSettingInput);

            input.SetSelectAllOnFocus(true);
            input.Text = stringGetter();

            input.EditorAction += async (object sender, TextView.EditorActionEventArgs e) =>
            {

                e.Handled = false;
                if (e.ActionId == ImeAction.Send || e.ActionId == ImeAction.Done)
                {
                    //view.RequestFocus();
                    e.Handled = true;
                    InputMethodManager inputManager = (InputMethodManager)fragment.Activity.GetSystemService(Context.InputMethodService);
                    inputManager.HideSoftInputFromWindow(input.WindowToken, HideSoftInputFlags.None);
                    input.ClearFocus();

                    if (await save(input.Text))
                    {
                        input.Text = stringGetter();
                    }
                }
            };

        }

        private async Task<bool> save(string pValue)
        {

            var val = Convert.ToDouble(pValue);

            if (await this.setter(val) == false)
            {
                input.Text = stringGetter();
                return false;
            }

            showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);

            return true;
        }

    }
     
}