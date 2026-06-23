using Microsoft.Maui.Controls.Shapes;

namespace FitnessTracker.Controls;

/// <summary>
/// Custom Arc Progress Ring built with MAUI Path + Arc Geometry.
/// NO third-party libraries — pure MAUI/XAML geometry.
/// 
/// VIDEO TEACHING POINT: This is how you build progress rings from scratch
/// using PathGeometry, ArcSegment, and BindableProperties.
/// </summary>
public class ArcProgressView : GraphicsView
{
    // ─── Bindable Properties ─────────────────────────────────────────

    public static readonly BindableProperty ProgressProperty =
        BindableProperty.Create(nameof(Progress), typeof(double), typeof(ArcProgressView),
            0.0, propertyChanged: OnProgressChanged);

    public static readonly BindableProperty TrackColorProperty =
        BindableProperty.Create(nameof(TrackColor), typeof(Color), typeof(ArcProgressView),
            Color.FromArgb("#1F1F38"), propertyChanged: OnVisualChanged);

    public static readonly BindableProperty ProgressColorProperty =
        BindableProperty.Create(nameof(ProgressColor), typeof(Color), typeof(ArcProgressView),
            Color.FromArgb("#00F5A0"), propertyChanged: OnVisualChanged);

    public static readonly BindableProperty StrokeWidthProperty =
        BindableProperty.Create(nameof(StrokeWidth), typeof(float), typeof(ArcProgressView),
            12f, propertyChanged: OnVisualChanged);

    public static readonly BindableProperty ValueLabelProperty =
        BindableProperty.Create(nameof(ValueLabel), typeof(string), typeof(ArcProgressView),
            string.Empty, propertyChanged: OnVisualChanged);

    public static readonly BindableProperty UnitLabelProperty =
        BindableProperty.Create(nameof(UnitLabel), typeof(string), typeof(ArcProgressView),
            string.Empty, propertyChanged: OnVisualChanged);

    // ─── Properties ──────────────────────────────────────────────────

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, Math.Clamp(value, 0.0, 1.0));
    }

    public Color TrackColor
    {
        get => (Color)GetValue(TrackColorProperty);
        set => SetValue(TrackColorProperty, value);
    }

    public Color ProgressColor
    {
        get => (Color)GetValue(ProgressColorProperty);
        set => SetValue(ProgressColorProperty, value);
    }

    public float StrokeWidth
    {
        get => (float)GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    public string ValueLabel
    {
        get => (string)GetValue(ValueLabelProperty);
        set => SetValue(ValueLabelProperty, value);
    }

    public string UnitLabel
    {
        get => (string)GetValue(UnitLabelProperty);
        set => SetValue(UnitLabelProperty, value);
    }

    // ─── Constructor ─────────────────────────────────────────────────

    public ArcProgressView()
    {
        Drawable = new ArcDrawable(this);
        HeightRequest = 120;
        WidthRequest = 120;
    }

    // ─── Change Handlers ─────────────────────────────────────────────

    private static void OnProgressChanged(BindableObject bindable, object oldVal, object newVal)
        => ((ArcProgressView)bindable).Invalidate();

    private static void OnVisualChanged(BindableObject bindable, object oldVal, object newVal)
        => ((ArcProgressView)bindable).Invalidate();

    // ─── Inner Drawable ──────────────────────────────────────────────

    private class ArcDrawable : IDrawable
    {
        private readonly ArcProgressView _owner;

        public ArcDrawable(ArcProgressView owner) => _owner = owner;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var cx = dirtyRect.Width / 2f;
            var cy = dirtyRect.Height / 2f;
            var stroke = _owner.StrokeWidth;
            var radius = Math.Min(cx, cy) - stroke / 2f - 2f;

            const float startAngle = 135f;
            const float sweepMax = 270f;

            canvas.Antialias = true;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeSize = stroke;

            // ── Track arc (background ring) ──────────────────────
            canvas.StrokeColor = _owner.TrackColor;
            canvas.DrawArc(cx - radius, cy - radius, radius * 2, radius * 2,
                startAngle, startAngle + sweepMax, false, false);

            // ── Progress arc ─────────────────────────────────────
            var sweepProgress = (float)(_owner.Progress * sweepMax);
            if (sweepProgress > 0.5f)
            {
                canvas.StrokeColor = _owner.ProgressColor;
                canvas.DrawArc(cx - radius, cy - radius, radius * 2, radius * 2,
                    startAngle, startAngle + sweepProgress, false, false);
            }

            // ── Center text ───────────────────────────────────────
            if (!string.IsNullOrEmpty(_owner.ValueLabel))
            {
                canvas.FontColor = Colors.White;
                canvas.FontSize = radius * 0.45f;
                canvas.DrawString(_owner.ValueLabel,
                    dirtyRect.Left, dirtyRect.Top, dirtyRect.Width, dirtyRect.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
            }

            if (!string.IsNullOrEmpty(_owner.UnitLabel))
            {
                canvas.FontColor = Color.FromArgb("#8888BB");
                canvas.FontSize = radius * 0.22f;
                canvas.DrawString(_owner.UnitLabel,
                    dirtyRect.Left, dirtyRect.Top + (cy * 0.4f),
                    dirtyRect.Width, dirtyRect.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }
    }
}
