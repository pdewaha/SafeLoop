using Android.Content;
//using Android.Support.Design.Widget;
using Android.Text;
using Android.Views;
using Android.Views.Animations;
using Android.Views.InputMethods;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using static Android.Widget.CompoundButton;
using static SafeLoop.Droid.ViewUtils;
 
using Android.Media;
using Android.App;
using System.Threading.Tasks;
using SafeLoop.Droid.Dialogs;
using SafeLoop.Common;
using Google.Android.Material.TextField;

namespace SafeLoop.Droid
{
    public class viewController
    {
        protected SLFragment fragment;
        protected View view;
        protected int alerts;
        protected MainActivity Activity;
        protected bool dialogLocked;
        /// protected Context Context;

        public viewController()
        {
            alerts = 0;
            dialogLocked = false;
        }

        public void think(bool pThink)
        {
            (this.fragment as SLFragment).think(pThink);
        }

        public virtual void OnResume()
        {

        }

        protected void lockDialog()
        {
            dialogLocked = true;
        }

        public virtual void refresh()
        {

        }
        public async Task<bool> showDialog(Dialog<bool> pDialog)
        {
            return await this.fragment.showDialog(pDialog);
        }
        public void setComplexTitle(int pID, string pTitle)
        {
            var tree = this.view.FindViewById<LinearLayout>(pID);
            if (tree!=null)
            {
                var v = tree.FindViewById<TextView>(Resource.Id.complexBubbleLabel);
                if (v != null)
                    v.Text = pTitle;
                
            }        
        }

        public void setComplexValue(int pID, string pValue, ATTENTION_LEVEL? pLevel)
        {
            var tree = this.view.FindViewById<LinearLayout>(pID);
            if (tree != null)
            {
                var v = tree.FindViewById<TextView>(Resource.Id.complexBubbleValue);
                if (v != null)
                    v.setHTMLWithFading(pValue, null);

                var l = tree.FindViewById<TextView>(Resource.Id.complexBubbleLabel);
                if (l != null)
                {
                    var warning = pLevel.HasValue && pLevel.Equals(ATTENTION_LEVEL.WARNING);
                    l.Background = Application.Context.GetDrawable(warning ? Resource.Drawable.RoundEditTextLeftHL : Resource.Drawable.RoundEditTextLeft);
                    updateChildTextViews(l, ViewUtils.getColor(warning? Resource.Color.TextBGWarning : Resource.Color.TextBGOk));
                }
                
            }
        }


        protected void unlockDialog()
        {
            dialogLocked = false;
        }

        public virtual void timerUpdate()
        {

        }

        protected bool isDialogLocked()
        {
            return dialogLocked;
        }
        public BCL.ifContext getContext()
        {
            return (ifContext)(this.Activity as MainActivity);
        }
        public Status getStatus()
        {
            return fragment.getStatus();
        }

        public CloudSettings getCloudSettings()
        {
            return fragment.getCloudSettings();
        }


        public void setContext(SLFragment pFragment, View pView)
        {
            fragment = pFragment;
            view = pView;
            Activity = (MainActivity)pFragment.Activity;

            OnCreate();
        }

        public bool isInstructionSystemAvailable(bool pInformUser = false)
        {
            return fragment.isInstructionSystemAvailable(pInformUser);
        }

        public virtual void OnCreate()
        {

        }


        public void setBackground(int pResource, int pBackground)
        {
            var view = this.view.FindViewById<View>(pResource);
            if (view != null)
            {
                ViewUtils.setBackground(view, pBackground);
            }
        }

        public void resetAlerts()
        {
            alerts = 0;
        }

        public virtual void dataUpdate(Status pMng)
        {

        }


        public virtual void eventUpdate(Event pEvent)
        {

        }

        public virtual void eventUpdates(List<Event> pEvent)
        {

        }

        public void setCallout(string pContent, ViewUtils.ATTENTION_LEVEL pLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL)
        {
            var callout = view.FindViewById<LinearLayout>(Resource.Id.callout);
            var calloutText = view.FindViewById<TextView>(Resource.Id.calloutText);

            if (pContent != null)
            {
                calloutText.TextFormatted = Html.FromHtml(pContent, FromHtmlOptions.ModeLegacy);
            }

            callout.Visibility = (pContent == null) ? ViewStates.Gone : ViewStates.Visible;

            callout.updateAttentionLevel(pLevel);
        }

        protected void showToast(string pMessage, ViewUtils.ATTENTION_LEVEL pLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL)
        {
            fragment.showToast(pMessage, pLevel);
        }

        protected void informAboutUnavailability()
        {
            showToast("There is a treatment in progress, please wait", ViewUtils.ATTENTION_LEVEL.ALERT);
        }

        protected string getTextInputFor(int pResourceID)
        {
            var textInput = view.FindViewById<EditText>(pResourceID);
            if (textInput == null)
            {
                throw new Exception("Input not found");
            }

            return textInput.Text;
        }

        protected EditText addTextInputHandler(int pResourceID, EventHandler<AfterTextChangedEventArgs> pHandler)
        {
            var textInput = view.FindViewById<EditText>(pResourceID);
            textInput.AfterTextChanged += pHandler;

            return textInput;
        }

        protected EditText addTextEntryFinished(int pResourceID, Action<string> pCB)
        {
            var textInput = view.FindViewById<EditText>(pResourceID);
            textInput.FocusChange += (object sender, View.FocusChangeEventArgs e) =>
            {
                if (e.HasFocus == false)
                {
                    pCB(textInput.Text);
                }
            };

            return textInput;
        }

        protected EditText addTextEntryDone(int pResourceID, Action<string> pCB)
        {
            var input = view.FindViewById<EditText>(pResourceID);
            input.EditorAction += async (object sender, TextView.EditorActionEventArgs e) =>
            {

                e.Handled = false;
                if (e.ActionId == ImeAction.Send || e.ActionId == ImeAction.Done)
                {
                    //view.RequestFocus();
                    e.Handled = true;
                    InputMethodManager inputManager = (InputMethodManager)fragment.Activity.GetSystemService(Android.Content.Context.InputMethodService);


                    pCB(input.Text);

                    inputManager.HideSoftInputFromWindow(input.WindowToken, HideSoftInputFlags.None);
                    input.ClearFocus();
                }
            };

            return input;
        }

        protected void enableButtons(bool pEnabled, int pB1, int? pB2 = null, int? pB3 = null, int? pB4 = null)
        {
            enableButton(pB1, pEnabled);
            if (pB2.HasValue)
            {
                enableButton(pB2.Value, pEnabled);
            }

            if (pB3.HasValue)
            {
                enableButton(pB3.Value, pEnabled);
            }

            if (pB4.HasValue)
            {
                enableButton(pB4.Value, pEnabled);
            }
        }

        private void enableButton(int pID, bool pEnabled)
        {
            var btn = view.FindViewById<Button>(pID);

            if (btn == null)
            {
                return;
            }

            btn.Enabled = pEnabled;

            btn.SetBackgroundResource(pEnabled ? Resource.Drawable.RoundEditTextHL : Resource.Drawable.RoundEditText);
        }

        protected void AnimateBy(View pView, float startX, float stopX, float startY, float stopY)
        {

            TranslateAnimation anim = new TranslateAnimation(Dimension.RelativeToSelf, startX, Dimension.RelativeToSelf, stopX, Dimension.RelativeToSelf, startY, Dimension.RelativeToSelf, stopY);
            anim.Duration = 300;
            anim.FillAfter = true;
            anim.Interpolator = new DecelerateInterpolator();

            pView.StartAnimation(anim);
        }

        protected void hideKeyboard()
        {
            InputMethodManager inputManager = (InputMethodManager)fragment.Activity.GetSystemService(Android.Content.Context.InputMethodService);

            if (inputManager != null && fragment.Activity.CurrentFocus != null)
            {
                inputManager.HideSoftInputFromWindow(fragment.Activity.CurrentFocus.WindowToken, HideSoftInputFlags.NotAlways);
            }
        }

        protected void showKeyboard()
        {
            (this.Activity as MainActivity).showKeyboard();
        }

        public void setVisible(int pResource, bool pVisible)
        {
            var v = view.FindViewById<View>(pResource);
            if (v == null)
                v = this.Activity.FindViewById<View>(pResource);

            if (v != null)
            {
                v.Visibility = pVisible ? ViewStates.Visible : ViewStates.Gone;
            }
        }

        protected Button addButtonHandler(int pResource, EventHandler pHandler, bool pButtonAlreadyEnabled = false)
        {
            var button = view.FindViewById<Button>(pResource);
            if (button == null)
                button = this.Activity.FindViewById<Button>(pResource);

            button.Enabled = pButtonAlreadyEnabled;

            button.Click += (s, e) =>
            {
                if ((s as Button).Enabled)
                {
                    pHandler(s, e);
                }
            };

            return button;
        }

        protected void addClickHandler(int pResource, Action pAction)
        {
            var view = this.view.FindViewById<View>(pResource);
            if (view == null)
                view =  this.Activity.FindViewById<View>(pResource);

            view.Click += (s, e) =>
            {
                pAction();
            };
        }

        protected void addLongClickHandler(int pResource, Action pAction, bool pPlaySound=true)
        {
            var view = this.view.FindViewById<View>(pResource);
            if (view == null)
                view = this.Activity.FindViewById<View>(pResource);

            view.LongClick += (s, e) =>
            {
                pAction();

                if (pPlaySound)
                   MediaPlayer.Create(this.Activity, Resource.Raw.accepted).Start();
            };
        }

        protected Switch addSwitchHandler(int pResource, EventHandler<CheckedChangeEventArgs> pHandler)
        {
            var switch_ = view.FindViewById<Switch>(pResource);
            switch_.CheckedChange += pHandler;

            return switch_;
        }

        protected Switch delSwitchHandler(int pResource, EventHandler<CheckedChangeEventArgs> pHandler)
        {
            var switch_ = view.FindViewById<Switch>(pResource);
            switch_.CheckedChange -= pHandler;

            return switch_;
        }


        public async virtual void receiveUpdate(Update pUpdate)
        {
            
            if (pUpdate is StatusUpdate /*|| pUpdate is StatusRefresh*/)
            {
                if (fragment.getStatus().hasData())
                {
                   // resetAlerts();
                    dataUpdate(fragment.getStatus());
                }
            }
            /*
            if (pUpdate is DataSourceUpdate<BCL.Event>) {

                var evts = (pUpdate as DataSourceUpdate<BCL.Event>).getList();

                foreach (var item in evts)
                    this.eventUpdate(item);

                this.eventUpdates(evts);
            }*/
        }

        public int getAlerts()
        {
            return alerts;
        }

        public int setMarginAttention(int pResource, long? pValue, long pWarnLower, long pWarnUpper, long pAlertLower, long pAlertUpper, ViewUtils.ATTENTION_LEVEL pDefault = ATTENTION_LEVEL.NONE)
        {
            if (pValue.HasValue == false)
            {
                ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ViewUtils.ATTENTION_LEVEL.ALERT);
                return 1;
            }

            if (pValue.Value < pAlertLower || pValue.Value > pAlertUpper)
            {
                ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ATTENTION_LEVEL.ALERT);
                return 1;
            }

            if (pValue < pWarnLower || pValue > pWarnUpper)
            {
                ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ATTENTION_LEVEL.WARNING);
                return 1;
            }

            ViewUtils.updateAttentionLevel(view.FindViewById(pResource), pDefault);

            return 0;
        }

        public int updateAttentionLevelIfMore(int pResource, long? pValue, long pWarningLevel, long pAlertLevel, ViewUtils.ATTENTION_LEVEL pDefault = ViewUtils.ATTENTION_LEVEL.NONE)
        {
            if (pValue.HasValue)
            {
                if (pValue >= pAlertLevel)
                {
                    ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ViewUtils.ATTENTION_LEVEL.ALERT);
                    return 1;
                }

                if (pValue >= pWarningLevel)
                {
                    ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ViewUtils.ATTENTION_LEVEL.WARNING);
                    return 0;
                }

            }

            ViewUtils.updateAttentionLevel(view.FindViewById(pResource), pDefault);

            return 0;
        }

        public int updateAttentionLevelIfLess(int pResource, long? pValue, long pWarningLevel, long pAlertLevel, ViewUtils.ATTENTION_LEVEL pDefault = ViewUtils.ATTENTION_LEVEL.NONE)
        {
            if (pValue.HasValue)
            {
                if (pValue <= pAlertLevel)
                {
                    ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ViewUtils.ATTENTION_LEVEL.ALERT);
                    return 1;
                }

                if (pValue <= pWarningLevel)
                {
                    ViewUtils.updateAttentionLevel(view.FindViewById(pResource), ViewUtils.ATTENTION_LEVEL.WARNING);
                    return 0;
                }
            }

            ViewUtils.updateAttentionLevel(view.FindViewById(pResource), pDefault);
            return 0;

        }

        protected void updateText(int pID, double? pValue, string pEmptyDefault = "-", string pFormat = "{0:0.##}")
        {
            if (pValue.HasValue)
            {
                updateText(pID, string.Format(pFormat, pValue.Value));
            }
            else
            {
                if (pEmptyDefault == null)
                {
                    setVisible(pID, false);
                    return;
                }

                updateText(pID, pEmptyDefault);
            }
            setVisible(pID, true);
        }

        protected void updateText(int pID, int? pValue, string pEmptyDefault = "-", string pFormat = "{0:0}")
        {
            updateText(pID, (double?)pValue, pEmptyDefault, pFormat);
        }

        protected void updateAge(int pID, int pUnitID, TimeSpan? pValue)
        {
            if (pValue.HasValue)
            {
                updateText(pUnitID, CommonUtils.TimeSpanToStringUnit(pValue));
            }

            updateText(pID, CommonUtils.TimeSpanToStringValue(pValue));
        }

        protected void updateAge(int pID, int pUnitID, long? pMinutesAgo)
        {
            if (pMinutesAgo.HasValue) 
                updateAge(pID, pUnitID, new TimeSpan(0, ((int)pMinutesAgo.Value), 0));
        }


        protected void updateText(int pID, string pText)
        {
            var v = view.FindViewById<TextView>(pID);
            if (v != null)
            {
                v.Text = pText ?? "-";
            }
        }


    }
}