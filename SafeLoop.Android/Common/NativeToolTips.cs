using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Util;
using Android.Views;
using Android.Widget;
using System;

namespace SafeLoop.Droid
{
    public static class NativeToolTip
    {
        public const int AlignCenter = 0;
        public const int AlignLeft = 1;
        public const int AlignRight = 2;
        public const int PositionBelow = 1;

        public sealed class Builder
        {
            public Context Context { get; }
            public View AnchorView { get; }
            public ViewGroup RootView { get; }
            public string Text { get; }
            public int Position { get; }
            public int Align { get; private set; } = AlignCenter;
            public int BackgroundColor { get; private set; } = Color.ParseColor("#3333AA");
            public int TextColor { get; private set; } = Color.ParseColor("#EEEEEE");
            public float TextSizeSp { get; private set; } = 16f;

            public Builder(Context context, View anchorView, ViewGroup rootView, string text, int position)
            {
                Context = context;
                AnchorView = anchorView;
                RootView = rootView;
                Text = text ?? string.Empty;
                Position = position;
            }

            public Builder SetAlign(int align)
            {
                Align = align;
                return this;
            }

            public Builder SetBackgroundColor(int color)
            {
                BackgroundColor = color;
                return this;
            }

            public Builder SetTextColor(int color)
            {
                TextColor = color;
                return this;
            }

            public Builder SetTextSize(float size)
            {
                TextSizeSp = size;
                return this;
            }

            public NativeToolTipSpec Build() => new NativeToolTipSpec(this);
        }
    }

    public sealed class NativeToolTipSpec
    {
        public Context Context { get; }
        public View AnchorView { get; }
        public ViewGroup RootView { get; }
        public string Text { get; }
        public int Position { get; }
        public int Align { get; }
        public int BackgroundColor { get; }
        public int TextColor { get; }
        public float TextSizeSp { get; }

        internal NativeToolTipSpec(NativeToolTip.Builder builder)
        {
            Context = builder.Context;
            AnchorView = builder.AnchorView;
            RootView = builder.RootView;
            Text = builder.Text;
            Position = builder.Position;
            Align = builder.Align;
            BackgroundColor = builder.BackgroundColor;
            TextColor = builder.TextColor;
            TextSizeSp = builder.TextSizeSp;
        }
    }

    public class NativeToolTipsManager
    {
        public interface ITipListener
        {
            void OnTipDismissed(View p0, int pAnchor, bool pByUser);
        }

        private readonly ITipListener _listener;
        private PopupWindow _activePopup;
        private View _activeAnchor;
        private bool _dismissingProgrammatically;

        public NativeToolTipsManager(ITipListener listener)
        {
            _listener = listener;
        }

        public void Show(NativeToolTipSpec tip)
        {
            ClearInternal(notifyListener: false);

            if (tip?.AnchorView == null || tip.Context == null)
                return;

            var anchor = tip.AnchorView;
            var context = tip.Context;
            float density = context.Resources?.DisplayMetrics?.Density ?? 1f;
            int padH = (int)(12 * density);
            int padV = (int)(8 * density);

            var label = new TextView(context)
            {
                Text = tip.Text
            };
            label.SetTextColor(new Color(tip.TextColor));
            label.SetTextSize(ComplexUnitType.Sp, tip.TextSizeSp);
            label.SetPadding(padH, padV, padH, padV);
            label.SetMaxWidth((int)(260 * density));

            var bg = new GradientDrawable();
            bg.SetColor(tip.BackgroundColor);
            bg.SetCornerRadius(8f * density);
            label.Background = bg;

            label.Measure(
                View.MeasureSpec.MakeMeasureSpec((int)(280 * density), MeasureSpecMode.AtMost),
                View.MeasureSpec.MakeMeasureSpec((int)(200 * density), MeasureSpecMode.AtMost));

            var popup = new PopupWindow(label, ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent, false)
            {
                OutsideTouchable = true,
                Focusable = false
            };
            popup.SetBackgroundDrawable(new ColorDrawable(Color.Transparent));
            popup.Elevation = 6f * density;

            label.Click += (s, e) => popup.Dismiss();
            popup.DismissEvent += (s, e) =>
            {
                var dismissedAnchor = _activeAnchor;
                bool byUser = !_dismissingProgrammatically;
                if (ReferenceEquals(_activePopup, popup))
                {
                    _activePopup = null;
                    _activeAnchor = null;
                }
                _dismissingProgrammatically = false;
                if (dismissedAnchor != null)
                    _listener?.OnTipDismissed(dismissedAnchor, dismissedAnchor.Id, byUser);
            };

            _activePopup = popup;
            _activeAnchor = anchor;

            int tipWidth = label.MeasuredWidth;
            int anchorWidth = anchor.Width;
            int xOff = tip.Align switch
            {
                NativeToolTip.AlignLeft => 0,
                NativeToolTip.AlignRight => anchorWidth - tipWidth,
                _ => (anchorWidth - tipWidth) / 2
            };
            int yOff = (int)(4 * density);

            try
            {
                if (anchor.IsAttachedToWindow)
                    popup.ShowAsDropDown(anchor, xOff, yOff);
                else
                    ClearInternal(notifyListener: false);
            }
            catch
            {
                ClearInternal(notifyListener: false);
            }
        }

        public void Clear()
        {
            ClearInternal(notifyListener: false);
        }

        private void ClearInternal(bool notifyListener)
        {
            if (_activePopup == null)
                return;

            var popup = _activePopup;
            if (!notifyListener)
            {
                _dismissingProgrammatically = true;
                _activePopup = null;
                _activeAnchor = null;
            }

            try
            {
                if (popup.IsShowing)
                    popup.Dismiss();
            }
            catch
            {
                _dismissingProgrammatically = false;
            }
        }
    }
}
