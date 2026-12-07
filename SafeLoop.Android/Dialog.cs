using Android.App;
using Android.Content;
using Android.Support.Design.Widget;
using Android.Text;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using System;
using System.Threading.Tasks;
using static Android.Views.View;


//https://stuff.mit.edu/afs/sipb/project/android/docs/guide/topics/ui/dialogs.html
namespace SafeLoop.Droid.Dialogs
{
    public abstract class Dialog<T>
    {


        protected Activity activity;
        //protected View customView;
        protected TaskCompletionSource<T> task;
        protected Dialog dialog;
        protected Android.App.AlertDialog.Builder alert;
        protected View view;

        public Dialog(Activity pActivity, string pTitle)
        {
            activity = pActivity;
            task = new TaskCompletionSource<T>();
            alert = new Android.App.AlertDialog.Builder(pActivity);
            alert.SetTitle(pTitle);
        }

        public TextInputEditText configureDoubleAdjust(string pTitle, View pView, int pResourceID, Func<string, int, string> pCB)
        {

            var view = pView.FindViewById<LinearLayout>(pResourceID);
            var title = view.FindViewById<TextView>(Resource.Id.adjustHeaderTitle);
            var minusButton = view.FindViewById<Button>(Resource.Id.adjustMinus);
            var plusButton = view.FindViewById<Button>(Resource.Id.adjustPlus);
            var input = view.FindViewById<TextInputEditText>(Resource.Id.adjustInput);


            title.Text = pTitle;

            minusButton.Click += (s, e) =>
              {
                  input.Text = pCB(input.Text, -1);
              };

            plusButton.Click += (s, e) =>
            {
                input.Text = pCB(input.Text, +1);
            };

            input.FocusChange += (object sender, FocusChangeEventArgs e) =>
            {
                if (e.HasFocus)
                {
                    setConfirmEnabled(false);
                }

                input.Text = (e.HasFocus == false) ? pCB(input.Text, 0) : "";
            };

            input.EditorAction += (object sender, TextView.EditorActionEventArgs e) =>
            {

                e.Handled = false;
                if (e.ActionId == ImeAction.Send || e.ActionId == ImeAction.Done)
                {
                    //view.RequestFocus();
                    e.Handled = true;
                    InputMethodManager inputManager = (InputMethodManager)activity.GetSystemService(Context.InputMethodService);
                    inputManager.HideSoftInputFromWindow(input.WindowToken, HideSoftInputFlags.None);
                    input.ClearFocus();
                }
            };

            return input;
        }

        public void configureFlipBox(View pView, int pResource, string pTitle, string pContent = "")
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

        public void setFlipBoxContent(View pView, int pResource, string pTitle, string pContent)
        {
            var container = pView.FindViewById<LinearLayout>(pResource);
            container.Visibility = pContent == null ? ViewStates.Gone : container.Visibility;

            if (pContent == null)
            {
                return;
            }

            container.FindViewById<TextView>(Resource.Id.flipboxTitle).Text = pTitle;
            container.FindViewById<TextView>(Resource.Id.flipboxDetail).Text = pContent;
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
            OnStart();
            return task.Task;
        }

        public virtual void OnStart()
        {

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