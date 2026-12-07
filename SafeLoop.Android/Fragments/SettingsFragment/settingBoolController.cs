using Android.Widget;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class settingBoolController : viewController
    {
        public const string TAG = "SettingStringController";

        string title;
        bool blocked;

        Func<bool, Task<bool>> setter;
        Func<bool> getter;
        Switch input;

        public settingBoolController(string pTitle, Func<bool>  pGetter, Func<bool, Task<bool>> pSetter) : base()
        {
            title = pTitle;
            blocked = false;
            setter = pSetter;
            getter = pGetter;

        }

        public override void refresh()
        {
            base.refresh();

            if (this.input.Checked.Equals(getter())==false)
                setChecked(getter());
        }

        public void setChecked(bool pChecked)
        {


            if (input == null)
                return;

            try
            {
                blocked = true;
                input.Checked = pChecked;                
            } catch (Exception e)
            {
                Log.e(TAG, "Had error during item save (" + e.Message + ")", e);
            } finally
            {
                blocked = false;
            }
        }

        public override void OnCreate()
        {
            base.OnCreate();

            var title = view.FindViewById<TextView>(Resource.Id.settingTitle);
            title.Text = this.title;
            input = view.FindViewById<Switch>(Resource.Id.settingSwitch);

            setChecked(getter());

            input.CheckedChange += async (object sender, CompoundButton.CheckedChangeEventArgs e) =>
            {
                if (blocked)
                    return;                

                var isChecked = e.IsChecked;

                bool? backup = null;

                if (getter().Equals(isChecked))
                {
                    return;
                }

                if (await setter(isChecked)==false)
                {
                    setChecked(getter());
                    return;
                }

                showToast("Saved", ViewUtils.ATTENTION_LEVEL.OK);

            };
        }
    }
}