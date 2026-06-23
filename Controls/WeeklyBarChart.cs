using FitnessTracker.Models;
using System.Collections.ObjectModel;

namespace FitnessTracker.Controls;

/// <summary>
/// Custom weekly bar chart built entirely with MAUI GraphicsView.
/// No Syncfusion. No DevExpress. No LiveCharts.
/// Pure .NET MAUI IDrawable — full creative control.
/// 
/// VIDEO TEACHING POINT: This demonstrates how to build chart controls
/// from scratch using IDrawable and ICanvas — a key MAUI skill.
/// </summary>
public class WeeklyBarChart : GraphicsView
{
    public static readonly BindableProperty DataProperty =
        BindableProperty.Create(nameof(Data), typeof(ObservableCollection<WeeklyBarData>),
            typeof(WeeklyBarChart), null, propertyChanged: OnDataChanged);

    public static readonly BindableProperty ActiveColorProperty =
        BindableProperty.Create(nameof(ActiveColor), typeof(Color), typeof(WeeklyBarChart),
            Color.FromArgb("#00F5A0"), propertyChanged: OnVisualChanged);

    public static readonly BindableProperty TodayColorProperty =
        BindableProperty.Create(nameof(TodayColor), typeof(Color), typeof(WeeklyBarChart),
            Color.FromArgb("#7B5CF5"), propertyChanged: OnVisualChanged);

    public static readonly BindableProperty InactiveColorProperty =
        BindableProperty.Create(nameof(InactiveColor), typeof(Color), typeof(WeeklyBarChart),
            Color.FromArgb("#1F1F38"), propertyChanged: OnVisualChanged);

    public ObservableCollection<WeeklyBarData>? Data
    {
        get => (ObservableCollection<WeeklyBarData>?)GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public Color ActiveColor
    {
        get => (Color)GetValue(ActiveColorProperty);
        set => SetValue(ActiveColorProperty, value);
    }

    public Color TodayColor
    {
        get => (Color)GetValue(TodayColorProperty);
        set => SetValue(TodayColorProperty, value);
    }

    public Color InactiveColor
    {
        get => (Color)GetValue(InactiveColorProperty);
        set => SetValue(InactiveColorProperty, value);
    }

    public WeeklyBarChart()
    {
        Drawable = new BarChartDrawable(this);
        HeightRequest = 140;
    }

    private static void OnDataChanged(BindableObject b, object o, object n)
    {
        var chart = (WeeklyBarChart)b;
        if (n is ObservableCollection<WeeklyBarData> col)
            col.CollectionChanged += (_, _) => chart.Invalidate();
        chart.Invalidate();
    }

    private static void OnVisualChanged(BindableObject b, object o, object n)
        => ((WeeklyBarChart)b).Invalidate();

    private class BarChartDrawable : IDrawable
    {
        private readonly WeeklyBarChart _owner;

        public BarChartDrawable(WeeklyBarChart owner) => _owner = owner;

        public void Draw(ICanvas canvas, RectF rect)
        {
            var data = _owner.Data;
            if (data == null || data.Count == 0) return;

            canvas.Antialias = true;

            var count = data.Count;
            var padding = 8f;
            var labelH = 20f;
            var chartH = rect.Height - labelH - padding;
            var barW = (rect.Width - padding * (count + 1)) / count;
            var cornerR = Math.Min(barW * 0.3f, 6f);

            for (int i = 0; i < count; i++)
            {
                var item = data[i];
                var x = padding + i * (barW + padding);
                var barH = Math.Max((float)(item.NormalizedHeight * chartH), 4f);
                var y = chartH - barH + padding;

                // Choose bar color
                Color barColor;
                if (item.IsToday)
                    barColor = _owner.TodayColor;
                else if (item.Steps == 0)
                    barColor = _owner.InactiveColor;
                else
                    barColor = _owner.ActiveColor;

                // Draw bar with rounded top corners
                canvas.FillColor = barColor;
                var barRect = new RectF(x, y, barW, barH);
                canvas.FillRoundedRectangle(barRect, cornerR);

                // Day label
                canvas.FontColor = item.IsToday
                    ? _owner.TodayColor
                    : Color.FromArgb("#8888BB");
                canvas.FontSize = 10f;
                canvas.DrawString(item.DayLabel,
                    x, rect.Height - labelH, barW, labelH,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }
    }
}
