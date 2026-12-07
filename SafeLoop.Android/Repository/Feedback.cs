using Android.Views;
using Android.Views.Animations;
using Android.Widget;
using SafeLoop.BCL;
using System;

namespace SafeLoop.Droid
{
    public class Feedback
    {

        MainActivity activity;
        View View;

        TextView title;
        TextView description;
        ProgressBar progressBar;

        public Feedback(MainActivity pActivity, View pView)
        {
            /*            activity = pActivity;
                        View = pView;
                        title = View.FindViewById<TextView>(Resource.Id.feedbackTitle);
                        description = View.FindViewById<TextView>(Resource.Id.feedbackDescription);
                        progressBar = View.FindViewById<ProgressBar>(Resource.Id.progressBar);
                        View.Clickable = true;
                        View.Click += onClick;*/

        }
        public void onClick(object sender, EventArgs e)
        {
            if (View.Visibility == ViewStates.Visible)
            {
                show(false);
            }
        }

        public View getView()
        {
            return View;
        }


        public void show(bool pShow)
        {
            return;

            if (View.Visibility == ViewStates.Visible && pShow)
            {
                return;
            }

            if (!(View.Visibility == ViewStates.Visible) && !pShow)
            {
                return;
            }

            if (pShow)
            {
                View.SetY(activity.getNavigation().GetY());
                View.Visibility = ViewStates.Visible;

                AnimateBy(0, 0, 0, -1);

            }
            else
            {
                AnimateBy(0, 0, -1, 0);
            }
        }
        public void receiveUpdate(Update pUpdate)
        {
            return;
            if (pUpdate.getTag().Equals(AAPSTransactionResult.TAG))
            {
                handleTransactionResult(pUpdate as AAPSTransactionResult);
            }

            if (pUpdate.getTag().Equals(AAPSProgress.TAG))
            {
                handleProgress(pUpdate as AAPSProgress);
            }
        }

        public void handleTransactionResult(AAPSTransactionResult pResult)
        {
            if (pResult.isSuccess())
            {
                show(false);
                return;
            }

            // todo something with errors
            showProgressBar(false);
            setDescription("Error during last command");
        }

        public void handleProgress(AAPSProgress pProgress)
        {
            if (pProgress.isFinished())
            {
                return;
            }

            var progress = Convert.ToInt32(pProgress.getProgress() * 100);

            showProgressBar(true);
            setDescription(pProgress.getJobDescription());
            setTitle("Executing AAPS commands");

            show(true);
        }

        public void setTitle(string pText)
        {
            title.Text = pText;
        }
        public void setDescription(string pText)
        {
            description.Text = pText;
        }


        public void showProgressBar(bool pEnabled)
        {
            progressBar.Visibility = pEnabled ? ViewStates.Visible : ViewStates.Gone;
        }

        protected void AnimateBy(float startX, float stopX, float startY, float stopY)
        {

            TranslateAnimation anim = new TranslateAnimation(Dimension.RelativeToSelf, startX, Dimension.RelativeToSelf, stopX, Dimension.RelativeToSelf, startY, Dimension.RelativeToSelf, stopY);
            anim.Duration = 300;
            anim.FillAfter = true;
            anim.Interpolator = new DecelerateInterpolator();

            View.StartAnimation(anim);
        }
    }
}