using Android.Animation;
using System;

namespace SafeLoop.Droid
{
    class AnimationListener : Java.Lang.Object, Android.Animation.Animator.IAnimatorListener
    {

        Action cb;

        public AnimationListener(Action pCB)
        {
            cb = pCB;
        }


        void Animator.IAnimatorListener.OnAnimationCancel(Animator animation)
        {
        }

        void Animator.IAnimatorListener.OnAnimationEnd(Animator animation)
        {
            cb();
        }

        void Animator.IAnimatorListener.OnAnimationRepeat(Animator animation)
        {

        }

        void Animator.IAnimatorListener.OnAnimationStart(Animator animation)
        {

        }
    }
}