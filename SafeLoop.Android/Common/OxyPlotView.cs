using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;
using System;
using System.Collections.Generic;
using OxyPlot;

namespace OxyPlot.Xamarin.Android
{
    /// <summary>
    /// Native Android View implementing OxyPlot.IPlotView over OxyPlot.Core 2.0.
    /// Registered under the historical XML tag name OxyPlot.Xamarin.Android.PlotView.
    /// </summary>
    [Register("OxyPlot.Xamarin.Android.PlotView")]
    public class PlotView : View, IPlotView
    {
        private readonly object _invalidateLock = new object();
        private readonly object _modelLock = new object();
        private PlotModel _model;
        private IPlotController _controller;
        private IPlotController _defaultController;
        private AndroidCanvasRenderContext _renderContext;
        private bool _isModelInvalidated;
        private bool _updateDataFlag = true;
        private float _scale = 1f;
        private OxyRect? _zoomRectangle;

        private ScreenPoint[] _previousTouchPoints;
        private float _downX;
        private float _downY;
        private bool _movedBeyondSlop;
        private int _touchSlop;

        public PlotView(Context context) : base(context) => Initialize(context);

        public PlotView(Context context, IAttributeSet attrs) : base(context, attrs) => Initialize(context);

        public PlotView(Context context, IAttributeSet attrs, int defStyleAttr)
            : base(context, attrs, defStyleAttr) => Initialize(context);

        protected PlotView(IntPtr javaReference, JniHandleOwnership transfer)
            : base(javaReference, transfer) => Initialize(Context);

        private void Initialize(Context context)
        {
            _scale = Math.Max(1f, context?.Resources?.DisplayMetrics?.Density ?? 1f);
            _touchSlop = context != null ? ViewConfiguration.Get(context).ScaledTouchSlop : 16;
            Clickable = true;
        }

        public PlotModel Model
        {
            get => _model;
            set
            {
                if (ReferenceEquals(_model, value))
                    return;

                if (_model != null)
                {
                    ((IPlotModel)_model).AttachPlotView(null);
                }

                _model = value;

                if (_model != null)
                {
                    ((IPlotModel)_model).AttachPlotView(this);
                }

                InvalidatePlot(true);
            }
        }

        public IPlotController Controller
        {
            get => _controller;
            set => _controller = value;
        }

        PlotModel IPlotView.ActualModel => _model;

        Model IView.ActualModel => _model;

        public IController ActualController =>
            _controller ?? (_defaultController ??= new PlotController());

        public OxyRect ClientArea => new OxyRect(0, 0, Width / (double)_scale, Height / (double)_scale);

        public void InvalidatePlot(bool updateData = true)
        {
            lock (_invalidateLock)
            {
                _isModelInvalidated = true;
                _updateDataFlag = _updateDataFlag || updateData;
            }

            if (Looper.MainLooper?.IsCurrentThread == true)
                Invalidate();
            else
                PostInvalidate();
        }

        public void HideTracker() { }

        public void ShowTracker(TrackerHitResult trackerHitResult) { }

        public void SetClipboardText(string text)
        {
            var clipboard = Context?.GetSystemService(Context.ClipboardService) as ClipboardManager;
            if (clipboard != null)
                clipboard.PrimaryClip = ClipData.NewPlainText("OxyPlot", text ?? string.Empty);
        }

        public void SetCursorType(CursorType cursorType) { }

        public void HideZoomRectangle()
        {
            _zoomRectangle = null;
            Invalidate();
        }

        public void ShowZoomRectangle(OxyRect rectangle)
        {
            _zoomRectangle = rectangle;
            Invalidate();
        }

        protected override void OnDraw(Canvas canvas)
        {
            base.OnDraw(canvas);
            if (canvas == null || Width <= 0 || Height <= 0)
                return;

            var model = _model;
            if (model == null)
                return;

            try
            {
                lock (_modelLock)
                {
                    lock (model.SyncRoot)
                    {
                        bool doUpdate;
                        bool updateData;
                        lock (_invalidateLock)
                        {
                            doUpdate = _isModelInvalidated;
                            updateData = _updateDataFlag;
                            _isModelInvalidated = false;
                            _updateDataFlag = false;
                        }

                        if (doUpdate)
                        {
                            ((IPlotModel)model).Update(updateData);
                        }

                        if (model.Background.IsVisible())
                        {
                            canvas.DrawColor(ToAndroidColor(model.Background));
                        }

                        int saveCount = canvas.Save();
                        try
                        {
                            canvas.Scale(_scale, _scale);
                            _renderContext ??= new AndroidCanvasRenderContext();
                            _renderContext.Reset(canvas);
                            ((IPlotModel)model).Render(_renderContext, Width / (double)_scale, Height / (double)_scale);

                            if (_zoomRectangle.HasValue)
                            {
                                _renderContext.DrawRectangle(
                                    _zoomRectangle.Value,
                                    OxyColor.FromArgb(64, 0, 120, 215),
                                    OxyColor.FromRgb(0, 120, 215),
                                    1.0);
                            }
                        }
                        finally
                        {
                            _renderContext?.CleanUp();
                            canvas.RestoreToCount(saveCount);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                SafeLoop.Droid.Log.w("OxyPlotView", "Render failed: " + ex.Message);
            }
        }

        public override bool OnTouchEvent(MotionEvent e)
        {
            if (e == null || !Enabled)
                return base.OnTouchEvent(e);

            var currentPoints = GetTouchPoints(e);
            bool handled = false;

            switch (e.ActionMasked)
            {
                case MotionEventActions.Down:
                    _downX = e.GetX();
                    _downY = e.GetY();
                    _movedBeyondSlop = false;
                    _previousTouchPoints = currentPoints;
                    handled = ActualController.HandleTouchStarted(this, new OxyTouchEventArgs(currentPoints, currentPoints));
                    break;

                case MotionEventActions.PointerDown:
                    _movedBeyondSlop = true;
                    _previousTouchPoints = currentPoints;
                    handled = ActualController.HandleTouchStarted(this, new OxyTouchEventArgs(currentPoints, currentPoints));
                    break;

                case MotionEventActions.Move:
                    if (Math.Abs(e.GetX() - _downX) > _touchSlop || Math.Abs(e.GetY() - _downY) > _touchSlop || e.PointerCount > 1)
                        _movedBeyondSlop = true;

                    var prev = _previousTouchPoints != null && _previousTouchPoints.Length == currentPoints.Length
                        ? _previousTouchPoints
                        : currentPoints;
                    handled = ActualController.HandleTouchDelta(this, new OxyTouchEventArgs(currentPoints, prev));
                    _previousTouchPoints = currentPoints;
                    break;

                case MotionEventActions.PointerUp:
                    handled = ActualController.HandleTouchCompleted(this, new OxyTouchEventArgs(currentPoints, _previousTouchPoints ?? currentPoints));
                    _previousTouchPoints = null;
                    break;

                case MotionEventActions.Up:
                    handled = ActualController.HandleTouchCompleted(this, new OxyTouchEventArgs(currentPoints, _previousTouchPoints ?? currentPoints));
                    _previousTouchPoints = null;
                    if (!_movedBeyondSlop && currentPoints.Length > 0)
                    {
                        var mouseArgs = new OxyMouseDownEventArgs
                        {
                            ChangedButton = OxyMouseButton.Left,
                            ClickCount = 1,
                            Position = currentPoints[0]
                        };
                        ((IPlotModel)_model)?.AttachPlotView(this);
                        _model?.HandleMouseDown(this, mouseArgs);
                        PerformClick();
                        handled = true;
                    }
                    break;

                case MotionEventActions.Cancel:
                    handled = ActualController.HandleTouchCompleted(this, new OxyTouchEventArgs(currentPoints, _previousTouchPoints ?? currentPoints));
                    _previousTouchPoints = null;
                    break;
            }

            return handled || base.OnTouchEvent(e);
        }

        private ScreenPoint[] GetTouchPoints(MotionEvent e)
        {
            int count = e.PointerCount;
            var points = new ScreenPoint[count];
            for (int i = 0; i < count; i++)
            {
                points[i] = new ScreenPoint(e.GetX(i) / _scale, e.GetY(i) / _scale);
            }
            return points;
        }

        internal static Color ToAndroidColor(OxyColor color) =>
            new Color(color.R, color.G, color.B, color.A);
    }

    internal sealed class AndroidCanvasRenderContext : RenderContextBase
    {
        private Canvas _canvas;
        private readonly Paint _paint;
        private readonly Path _path;
        private readonly Stack<int> _clipStack = new Stack<int>();
        private readonly Dictionary<string, Typeface> _typefaceCache = new Dictionary<string, Typeface>();

        public AndroidCanvasRenderContext()
        {
            RendersToScreen = true;
            _paint = new Paint(PaintFlags.AntiAlias | PaintFlags.SubpixelText);
            _path = new Path();
        }

        public void Reset(Canvas canvas)
        {
            _canvas = canvas;
            _clipStack.Clear();
        }

        public override void CleanUp()
        {
            while (_clipStack.Count > 0 && _canvas != null)
            {
                _canvas.RestoreToCount(_clipStack.Pop());
            }
            _clipStack.Clear();
            _canvas = null;
        }

        public override void DrawEllipse(OxyRect rect, OxyColor fill, OxyColor stroke, double thickness)
        {
            if (_canvas == null) return;
            var r = ToRectF(rect);
            if (fill.IsVisible())
            {
                ConfigureFill(fill);
                _canvas.DrawOval(r, _paint);
            }
            if (stroke.IsVisible() && thickness > 0)
            {
                ConfigureStroke(stroke, thickness, null, LineJoin.Miter);
                _canvas.DrawOval(r, _paint);
            }
        }

        public override void DrawRectangle(OxyRect rect, OxyColor fill, OxyColor stroke, double thickness)
        {
            if (_canvas == null) return;
            var r = ToRectF(rect);
            if (fill.IsVisible())
            {
                ConfigureFill(fill);
                _canvas.DrawRect(r, _paint);
            }
            if (stroke.IsVisible() && thickness > 0)
            {
                ConfigureStroke(stroke, thickness, null, LineJoin.Miter);
                _canvas.DrawRect(r, _paint);
            }
        }

        public override void DrawLine(
            IList<ScreenPoint> points,
            OxyColor stroke,
            double thickness,
            double[] dashArray,
            LineJoin lineJoin,
            bool aliased)
        {
            if (_canvas == null || points == null || points.Count < 2 || !stroke.IsVisible() || thickness <= 0)
                return;

            ConfigureStroke(stroke, thickness, dashArray, lineJoin, aliased);
            _path.Reset();
            _path.MoveTo((float)points[0].X, (float)points[0].Y);
            for (int i = 1; i < points.Count; i++)
            {
                _path.LineTo((float)points[i].X, (float)points[i].Y);
            }
            _canvas.DrawPath(_path, _paint);
            _paint.SetPathEffect(null);
        }

        public override void DrawLineSegments(
            IList<ScreenPoint> points,
            OxyColor stroke,
            double thickness,
            double[] dashArray,
            LineJoin lineJoin,
            bool aliased)
        {
            if (_canvas == null || points == null || points.Count < 2 || !stroke.IsVisible() || thickness <= 0)
                return;

            ConfigureStroke(stroke, thickness, dashArray, lineJoin, aliased);
            _path.Reset();
            for (int i = 0; i + 1 < points.Count; i += 2)
            {
                _path.MoveTo((float)points[i].X, (float)points[i].Y);
                _path.LineTo((float)points[i + 1].X, (float)points[i + 1].Y);
            }
            _canvas.DrawPath(_path, _paint);
            _paint.SetPathEffect(null);
        }

        public override void DrawPolygon(
            IList<ScreenPoint> points,
            OxyColor fill,
            OxyColor stroke,
            double thickness,
            double[] dashArray,
            LineJoin lineJoin,
            bool aliased)
        {
            if (_canvas == null || points == null || points.Count < 2)
                return;

            _path.Reset();
            _path.MoveTo((float)points[0].X, (float)points[0].Y);
            for (int i = 1; i < points.Count; i++)
            {
                _path.LineTo((float)points[i].X, (float)points[i].Y);
            }
            _path.Close();

            if (fill.IsVisible())
            {
                ConfigureFill(fill);
                _canvas.DrawPath(_path, _paint);
            }

            if (stroke.IsVisible() && thickness > 0)
            {
                ConfigureStroke(stroke, thickness, dashArray, lineJoin, aliased);
                _canvas.DrawPath(_path, _paint);
                _paint.SetPathEffect(null);
            }
        }

        public override void DrawText(
            ScreenPoint p,
            string text,
            OxyColor fill,
            string fontFamily,
            double fontSize,
            double fontWeight,
            double rotate,
            HorizontalAlignment halign,
            VerticalAlignment valign,
            OxySize? maxSize)
        {
            if (_canvas == null || string.IsNullOrEmpty(text) || !fill.IsVisible())
                return;

            ConfigureTextPaint(fill, fontFamily, fontSize, fontWeight, halign);
            var lines = text.Split('\n');
            var fm = _paint.GetFontMetrics();
            float lineHeight = fm.Descent - fm.Ascent;
            float totalHeight = lineHeight * lines.Length;

            float yOffset = valign switch
            {
                VerticalAlignment.Top => 0f,
                VerticalAlignment.Bottom => -totalHeight,
                _ => -totalHeight / 2f
            };

            int saveCount = _canvas.Save();
            try
            {
                _canvas.Translate((float)p.X, (float)p.Y);
                if (Math.Abs(rotate) > 1e-6)
                    _canvas.Rotate((float)rotate);

                if (maxSize.HasValue && maxSize.Value.Width > 0 && maxSize.Value.Height > 0)
                {
                    float w = (float)maxSize.Value.Width;
                    float h = (float)maxSize.Value.Height;
                    float left = halign switch
                    {
                        HorizontalAlignment.Left => 0f,
                        HorizontalAlignment.Right => -w,
                        _ => -w / 2f
                    };
                    float top = valign switch
                    {
                        VerticalAlignment.Top => 0f,
                        VerticalAlignment.Bottom => -h,
                        _ => -h / 2f
                    };
                    _canvas.ClipRect(left, top, left + w, top + h);
                }

                for (int i = 0; i < lines.Length; i++)
                {
                    float baseline = yOffset + i * lineHeight - fm.Ascent;
                    _canvas.DrawText(lines[i], 0f, baseline, _paint);
                }
            }
            finally
            {
                _canvas.RestoreToCount(saveCount);
            }
        }

        public override OxySize MeasureText(string text, string fontFamily, double fontSize, double fontWeight)
        {
            if (string.IsNullOrEmpty(text))
                return new OxySize(0, 0);

            ConfigureTextPaint(OxyColors.Black, fontFamily, fontSize, fontWeight, HorizontalAlignment.Left);
            var lines = text.Split('\n');
            var fm = _paint.GetFontMetrics();
            float lineHeight = fm.Descent - fm.Ascent;
            float maxWidth = 0f;
            foreach (var line in lines)
            {
                float w = _paint.MeasureText(line);
                if (w > maxWidth)
                    maxWidth = w;
            }
            return new OxySize(maxWidth, lineHeight * lines.Length);
        }

        public override void DrawImage(
            OxyImage source,
            double srcX,
            double srcY,
            double srcWidth,
            double srcHeight,
            double destX,
            double destY,
            double destWidth,
            double destHeight,
            double opacity,
            bool interpolate)
        {
            if (_canvas == null || source == null) return;
            var data = source.GetData();
            if (data == null || data.Length == 0) return;

            using var bitmap = BitmapFactory.DecodeByteArray(data, 0, data.Length);
            if (bitmap == null) return;

            using var srcRect = new Rect((int)srcX, (int)srcY, (int)(srcX + srcWidth), (int)(srcY + srcHeight));
            using var dstRect = new RectF((float)destX, (float)destY, (float)(destX + destWidth), (float)(destY + destHeight));
            _paint.Reset();
            _paint.AntiAlias = true;
            _paint.FilterBitmap = interpolate;
            _paint.Alpha = (int)Math.Clamp(opacity * 255.0, 0.0, 255.0);
            _canvas.DrawBitmap(bitmap, srcRect, dstRect, _paint);
        }

        public override bool SetClip(OxyRect clippingRectangle)
        {
            if (_canvas == null) return false;
            _clipStack.Push(_canvas.Save());
            _canvas.ClipRect(
                (float)clippingRectangle.Left,
                (float)clippingRectangle.Top,
                (float)clippingRectangle.Right,
                (float)clippingRectangle.Bottom);
            return true;
        }

        public override void ResetClip()
        {
            if (_canvas != null && _clipStack.Count > 0)
                _canvas.RestoreToCount(_clipStack.Pop());
        }

        private void ConfigureFill(OxyColor fill)
        {
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = PlotView.ToAndroidColor(fill);
            _paint.SetPathEffect(null);
            _paint.AntiAlias = true;
        }

        private void ConfigureStroke(OxyColor stroke, double thickness, double[] dashArray, LineJoin lineJoin, bool aliased = false)
        {
            _paint.SetStyle(Paint.Style.Stroke);
            _paint.Color = PlotView.ToAndroidColor(stroke);
            _paint.StrokeWidth = (float)thickness;
            _paint.AntiAlias = !aliased;
            _paint.StrokeJoin = lineJoin switch
            {
                LineJoin.Round => Paint.Join.Round,
                LineJoin.Bevel => Paint.Join.Bevel,
                _ => Paint.Join.Miter
            };

            if (dashArray != null && dashArray.Length > 0)
            {
                var intervals = new float[dashArray.Length % 2 == 0 ? dashArray.Length : dashArray.Length * 2];
                for (int i = 0; i < intervals.Length; i++)
                {
                    intervals[i] = Math.Max(0.5f, (float)(dashArray[i % dashArray.Length] * thickness));
                }
                _paint.SetPathEffect(new DashPathEffect(intervals, 0f));
            }
            else
            {
                _paint.SetPathEffect(null);
            }
        }

        private void ConfigureTextPaint(
            OxyColor fill,
            string fontFamily,
            double fontSize,
            double fontWeight,
            HorizontalAlignment halign)
        {
            _paint.SetStyle(Paint.Style.Fill);
            _paint.Color = PlotView.ToAndroidColor(fill);
            _paint.TextSize = fontSize > 0 ? (float)fontSize : 12f;
            _paint.AntiAlias = true;
            _paint.SubpixelText = true;
            _paint.SetPathEffect(null);
            _paint.TextAlign = halign switch
            {
                HorizontalAlignment.Center => Paint.Align.Center,
                HorizontalAlignment.Right => Paint.Align.Right,
                _ => Paint.Align.Left
            };

            bool isBold = fontWeight >= FontWeights.Bold - 100;
            string key = (fontFamily ?? string.Empty) + "|" + (isBold ? "B" : "N");
            if (!_typefaceCache.TryGetValue(key, out var tf))
            {
                var style = isBold ? TypefaceStyle.Bold : TypefaceStyle.Normal;
                tf = string.IsNullOrEmpty(fontFamily)
                    ? Typeface.Create(Typeface.SansSerif, style)
                    : Typeface.Create(fontFamily, style);
                _typefaceCache[key] = tf;
            }
            _paint.SetTypeface(tf);
        }

        private static RectF ToRectF(OxyRect rect) =>
            new RectF((float)rect.Left, (float)rect.Top, (float)rect.Right, (float)rect.Bottom);
    }
}
