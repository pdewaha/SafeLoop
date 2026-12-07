using Android.App;
using Android.Content;
//using Android.Support.Design.Widget;
using Android.Text;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using Google.Android.Material.TextField;
using SafeLoop.BCL;
using System;
using System.Threading.Tasks;
using static Android.Views.View;


//https://stuff.mit.edu/afs/sipb/project/android/docs/guide/topics/ui/dialogs.html
namespace SafeLoop.Droid.Dialogs
{
    public abstract class Dialog<T>
    {


        protected MainActivity activity;
        //protected View customView;
        protected TaskCompletionSource<T> task;
        protected Dialog dialog;
        protected Android.App.AlertDialog.Builder alert;
        protected View view;
        private bool locked;
        public Dialog(Activity pActivity, string pTitle)
        {
            activity = pActivity as MainActivity;
            task = new TaskCompletionSource<T>();
            locked = true;
            alert = new Android.App.AlertDialog.Builder(pActivity);
            alert.SetTitle(pTitle);

        }
        
        public void setTitle(string pTitle)
        {
            alert.SetTitle(pTitle);
        }

        public ifContext getContext()
        {
            return this.activity as MainActivity;
        }

        public Status getStatus()
        {
            return (this.activity as MainActivity).getStatus();
        }

        public async virtual Task<bool> execute(Event pEvt)
        {
            return SL.eventMng.execute(pEvt);
        }


        public void setFormAppendix(bool pEnabled)
        {
            setVisible(Resource.Id.instructionFormAppendix, pEnabled);
        }

        public void setOptionsVisible(bool pEnabled)
        {
            setVisible(Resource.Id.instructionOptions, pEnabled);
        }


        public void setDoubleAdjustVisible(bool pEnabled)
        {
            setVisible(Resource.Id.adjustHeader, pEnabled);
        }

        protected void setVisible(int pResource, bool pEnabled)
        {
            view.FindViewById(pResource).setVisible(pEnabled);
        }

        //  abstract void DataChanged();

        protected EditText configureTextInput(View pView, int pResourceID, Func<string, string> pCB)
        {

            var input = pView.FindViewById<EditText>(pResourceID);
            input.SetSelectAllOnFocus(true);

            input.FocusChange += (object sender, FocusChangeEventArgs e) =>
            {
                string value = null;
                bool changes = false;

                if (e.HasFocus)
                {
                    setConfirmEnabled(false);
                    value = input.Text;
                    /*                    value = input.Text;
                                        input.Text = "";*/
                    //this.showKeyboard(); */
                }
                else
                {
                    setConfirmEnabled(true);
                    if (value != input.Text && locked == false)
                    {
                        locked = true;
                        input.Text = pCB(input.Text);
                        locked = false;
                    }
                }
            };
            
            /*
            input.AfterTextChanged += (object sender, AfterTextChangedEventArgs e) =>
            {
                if (locked)
                    return;

                var check = pCB(input.Text);

                if (input.Text != check)
                {
                    input.Text = check;
                    //DataChanged();
                }

            };
            */

            input.EditorAction += (object sender, TextView.EditorActionEventArgs e) =>
            {
                e.Handled = false;

                if (e.ActionId == ImeAction.Send || e.ActionId == ImeAction.Done)
                {
                    // this.activity.requestFocus();
                    this.hideKeyboard(input);
                    input.ClearFocus();

                    /*        var container = this.view.FindViewById(Resource.Id.focusContainer);
                            if (container != null)
                                container.RequestFocus();*/

                    if (locked == false)
                    {
                        locked = true;
                        input.Text = pCB(input.Text);
                        locked = false;
                    }
                    
                    e.Handled = true;
                }
            };

            return input;
        }

        public void showKeyboard()
        {
            var imm = ((InputMethodManager)this.activity.GetSystemService(Context.InputMethodService));
            // imm.ShowSoftInput(this.FindViewById(Resource.Id.content_frame), ShowFlags.Implicit);
            imm.ToggleSoftInput(Android.Views.InputMethods.ShowFlags.Implicit, 0);
            //imm.ToggleSoftInput(InputMethodManager.ShowImplicit, 0);
        }

        public void hideKeyboard(View pView)
        {
            var imm = ((InputMethodManager)this.activity.GetSystemService(Context.InputMethodService));
            if (pView != null)
                imm.HideSoftInputFromWindow(view.WindowToken, HideSoftInputFlags.None);

            if (this.dialog.Window.CurrentFocus != null)
                imm.HideSoftInputFromWindow(this.dialog.Window.CurrentFocus.WindowToken, HideSoftInputFlags.None);
            else
                imm.HideSoftInputFromWindow(this.activity.getWindowToken(), HideSoftInputFlags.None);
        }

        public EditText configureDoubleAdjust(string pTitle, View pView, int pResourceID, Func<string, int, string> pCB)
        {

            var view = pView.FindViewById<LinearLayout>(pResourceID);
            var title = view.FindViewById<TextView>(Resource.Id.adjustHeaderTitle);
            var minusButton = view.FindViewById<Button>(Resource.Id.adjustMinus);
            var plusButton = view.FindViewById<Button>(Resource.Id.adjustPlus);
            var input = configureTextInput(view, Resource.Id.adjustInput, (pInput) =>
            {
                return pCB(pInput, 0);
            });


            title.Text = pTitle;

            minusButton.Click += (s, e) =>
              {
                  view.FindViewById<EditText>(Resource.Id.adjustInput).Text = pCB(input.Text, -1);
                  //input.Text = 
              };

            plusButton.Click += (s, e) =>
            {
                view.FindViewById<EditText>(Resource.Id.adjustInput).Text = pCB(input.Text, +1);
                //input.Text = pCB(input.Text, +1);
            };



            return input;
        }

        public void configureFlipBox(View pView, int pResource, string pTitle, string pContent = null)
        {
            setFlipBoxContent(pView, pResource, pTitle, pContent);

            var container = pView.FindViewById<LinearLayout>(pResource);
            var showButton = container.FindViewById<Button>(Resource.Id.flipboxButton);
            var detailText = container.FindViewById<TextView>(Resource.Id.flipboxDetail);

            showButton.Click += (s, e) =>
            {

                if (detailText.Visibility == ViewStates.Invisible || detailText.Visibility == ViewStates.Gone)
                {
                    detailText.Visibility = ViewStates.Visible;
                    showButton.Text = "hide";
                }
                else
                {
                    detailText.Visibility = ViewStates.Gone;
                    showButton.Text = "show";
                }
            };
        }

        protected Switch configureSwitch(View pView, int pResource, bool isChecked, Action<bool> pAction)
        {
            var cbox = pView.FindViewById<Switch>(pResource);

            cbox.Checked = isChecked;

            cbox.CheckedChange += (object sender, CompoundButton.CheckedChangeEventArgs e) =>
            {
                pAction(e.IsChecked);
            };

            return cbox;
        }

        public void setFlipBoxContent(View pView, int pResource, string pTitle, string pContent)
        {
            var container = pView.FindViewById<LinearLayout>(pResource);
            container.Visibility = pContent == null ? ViewStates.Gone : ViewStates.Visible;

            if (pContent == null)
            {
                return;
            }

            container.FindViewById<TextView>(Resource.Id.flipboxTitle).Text = pTitle;
            container.FindViewById<TextView>(Resource.Id.flipboxDetail).Text = pContent ?? "";
        }


        public View setCustomView(int pResourceID)
        {
            var view = activity.LayoutInflater.Inflate(pResourceID, null, false);
            alert.SetView(view);
            return view;
        }

        protected void setResult(T pResult)
        {
            task.SetResult(pResult);
        }

        protected virtual void createView(int pLayout = 0)
        {
        }

        public virtual Task<T> Show()
        {
            createView();
            dialog = alert.Create();
            dialog.Show();
            dialog.Window.ClearFlags(WindowManagerFlags.NotFocusable | WindowManagerFlags.AltFocusableIm);
            //   dialog.Window.SetSoftInputMode(SoftInput.AdjustResize);

            OnStart();
            locked = false;
            return task.Task;
        }

        public virtual void OnStart()
        {
            this.dialog.DismissEvent += Dialog_DismissEvent;
        }

        private void Dialog_DismissEvent(object sender, EventArgs e)
        {

            var imm = ((InputMethodManager)this.activity.GetSystemService(Context.InputMethodService));


            if (dialog.Window.CurrentFocus != null)
            {
                hideKeyboard(dialog.Window.CurrentFocus);
                dialog.Window.CurrentFocus.ClearFocus();
                this.activity.requestFocus();
            }

            //       imm.HideSoftInputFromWindow(dialog.Window.CurrentFocus.WindowToken, HideSoftInputFlags.None);           

            //this.activity.hideKeyboard();
        }


        public virtual void showOrHideFeedback(string pErrorMessage = null, ViewUtils.ATTENTION_LEVEL pAttentionLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL)
        {

            var Feedback = view.FindViewById<LinearLayout>(Resource.Id.DialogFeedback); //.Visibility = ViewStates.Gone;
            var Content = view.FindViewById<LinearLayout>(Resource.Id.DialogContent); //.Visibility = ViewStates.Visible;

            if (Feedback == null)
            {
                return;
            }

            var callout = Feedback.FindViewById<TextView>(Resource.Id.calloutText);
            callout.TextFormatted = Html.FromHtml(pErrorMessage ?? "", FromHtmlOptions.ModeLegacy);

            Feedback.setVisible(pErrorMessage != null);

            ViewUtils.updateAttentionLevel(Feedback, pAttentionLevel);

            if (Content != null)
            {
                Content.setVisible(pErrorMessage == null);
            }

            setConfirmEnabled(pErrorMessage == null);

        }

        protected void setConfirmEnabled(bool pEnabled)
        {
            (dialog as AlertDialog).GetButton((int)DialogButtonType.Positive).Enabled = pEnabled;
        }

    }
}