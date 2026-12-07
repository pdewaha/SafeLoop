using Android.Content;
//using Android.Support.Design.Widget;
using Android.Telephony;
using Android.Text;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using Google.Android.Material.TextField;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class settingStringController : viewController
    {
        public const string TAG = "SettingStringController";

        string title;

        EditText input;
        Func<string> getter;
        Func<string, Task<bool>> setter;

        public settingStringController(string pTitle, Func<string> pGetter, Func<string, Task<bool>> pSetter) : base()
        {
            title = pTitle;
            getter = pGetter;
            setter = pSetter;
        }
   
        public void setText(string pS)
        {
            if (this.input.Text.Equals(pS)==false)
                this.input.Text = pS;
        }

        public override void refresh()
        {
            base.refresh();

            setText(getter());
        }

        public settingStringController setPhoneInputMask()
        {
            input.AddTextChangedListener(new PhoneNumberFormattingTextWatcher());
            input.InputType = InputTypes.ClassPhone;

            return this;
        }

        public override void OnCreate()
        {
            base.OnCreate();

            var title = view.FindViewById<TextView>(Resource.Id.settingTitle);
            title.Text = this.title;

            input = view.FindViewById<EditText>(Resource.Id.stringSettingInput);
            input.Text = this.getter();
            input.SetSelectAllOnFocus(true);
            /*
            input.FocusChange += async (object sender, View.FocusChangeEventArgs e) =>
            {
                if (e.HasFocus)
                {
                    //originalText = input.Text;
                }

                if (e.HasFocus == false) // && getter() != input.Text && await saveNewValue() == false)
                {
                    input.Text = getter();
                }
            };
            */

            input.EditorAction += async (object sender, TextView.EditorActionEventArgs e) =>
            {

                e.Handled = false;
                if (e.ActionId == ImeAction.Send || e.ActionId == ImeAction.Done)
                {
                    //view.RequestFocus();
                    e.Handled = true;
                    InputMethodManager inputManager = (InputMethodManager)fragment.Activity.GetSystemService(Context.InputMethodService);
          

                    saveNewValue();

                    inputManager.HideSoftInputFromWindow(input.WindowToken, HideSoftInputFlags.None);
                    input.ClearFocus();
                }
            };
        }

        private async Task<bool> saveNewValue()
        {
            var result = await setter(input.Text);

            input.Text = getter();

            if (result == false)
                return false;

            //originalText = input.Text;

            showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);

            return true;
        }
    }
}