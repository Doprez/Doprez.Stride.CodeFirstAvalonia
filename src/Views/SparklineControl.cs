using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace CodeFirstAvalonia.Views;

public class SparklineControl : Control
{
    public static readonly StyledProperty<ObservableCollection<double>?> DataProperty =
        AvaloniaProperty.Register<SparklineControl, ObservableCollection<double>?>(nameof(Data));

    public static readonly StyledProperty<IBrush> LineBrushProperty =
        AvaloniaProperty.Register<SparklineControl, IBrush>(nameof(LineBrush), Brushes.LimeGreen);

    public static readonly StyledProperty<double> LineThicknessProperty =
        AvaloniaProperty.Register<SparklineControl, double>(nameof(LineThickness), 1.5);

    public static readonly StyledProperty<bool> ShowAxisValuesProperty =
        AvaloniaProperty.Register<SparklineControl, bool>(nameof(ShowAxisValues), false);

    public static readonly StyledProperty<string> ValueFormatProperty =
        AvaloniaProperty.Register<SparklineControl, string>(nameof(ValueFormat), "F1");

    public static readonly StyledProperty<IBrush> AxisForegroundProperty =
        AvaloniaProperty.Register<SparklineControl, IBrush>(nameof(AxisForeground), Brushes.Gray);

    public ObservableCollection<double>? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public IBrush LineBrush
    {
        get => GetValue(LineBrushProperty);
        set => SetValue(LineBrushProperty, value);
    }

    public double LineThickness
    {
        get => GetValue(LineThicknessProperty);
        set => SetValue(LineThicknessProperty, value);
    }

    public bool ShowAxisValues
    {
        get => GetValue(ShowAxisValuesProperty);
        set => SetValue(ShowAxisValuesProperty, value);
    }

    public string ValueFormat
    {
        get => GetValue(ValueFormatProperty);
        set => SetValue(ValueFormatProperty, value);
    }

    public IBrush AxisForeground
    {
        get => GetValue(AxisForegroundProperty);
        set => SetValue(AxisForegroundProperty, value);
    }

    private bool _isPointerOver;
    private Point _pointerPosition;

    private static readonly Typeface AxisTypeface = new("Consolas, Courier New, monospace");
    private const double AxisFontSize = 10;
    private const double TooltipFontSize = 11;

    static SparklineControl()
    {
        AffectsRender<SparklineControl>(
            DataProperty, LineBrushProperty, LineThicknessProperty,
            ShowAxisValuesProperty, ValueFormatProperty, AxisForegroundProperty);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DataProperty)
        {
            if (change.OldValue is ObservableCollection<double> old)
                old.CollectionChanged -= OnDataChanged;
            if (change.NewValue is ObservableCollection<double> @new)
                @new.CollectionChanged += OnDataChanged;
            InvalidateVisual();
        }
    }

    private void OnDataChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        InvalidateVisual();
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        _pointerPosition = e.GetPosition(this);
        InvalidateVisual();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        InvalidateVisual();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        _pointerPosition = e.GetPosition(this);
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        // Transparent fill so the entire control area is hit-testable for pointer events
        context.DrawRectangle(Brushes.Transparent, null, new Rect(Bounds.Size));

        var data = Data;
        if (data is null || data.Count < 2) return;

        var totalW = Bounds.Width;
        var totalH = Bounds.Height;
        if (totalW <= 0 || totalH <= 0) return;

        // Compute min/max
        var min = double.MaxValue;
        var max = double.MinValue;
        foreach (var v in data)
        {
            if (v < min) min = v;
            if (v > max) max = v;
        }

        var range = max - min;
        if (range <= 0) range = 1;

        var padding = range * 0.05;
        var paddedMin = min - padding;
        var paddedRange = range + padding * 2;

        var format = ValueFormat;

        // Calculate chart area (with optional Y-axis labels)
        double chartLeft = 0;
        double chartTop = 0;
        double chartWidth = totalW;
        double chartHeight = totalH;

        if (ShowAxisValues)
        {
            var maxLabel = new FormattedText(
                max.ToString(format, CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                AxisTypeface, AxisFontSize, AxisForeground);
            var minLabel = new FormattedText(
                min.ToString(format, CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                AxisTypeface, AxisFontSize, AxisForeground);

            var labelWidth = Math.Max(maxLabel.Width, minLabel.Width) + 4;

            chartLeft = labelWidth;
            chartWidth = totalW - labelWidth;
            chartTop = AxisFontSize / 2;
            chartHeight = totalH - AxisFontSize;

            // Draw Y-axis min/max labels
            context.DrawText(maxLabel, new Point(labelWidth - maxLabel.Width - 2, chartTop - maxLabel.Height / 2));
            context.DrawText(minLabel, new Point(labelWidth - minLabel.Width - 2, chartTop + chartHeight - minLabel.Height / 2));
        }

        if (chartWidth <= 0 || chartHeight <= 0) return;

        // Draw sparkline
        var pen = new Pen(LineBrush, LineThickness);
        var stepX = chartWidth / (data.Count - 1);

        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            var startY = chartTop + chartHeight - (data[0] - paddedMin) / paddedRange * chartHeight;
            ctx.BeginFigure(new Point(chartLeft, startY), false);

            for (int i = 1; i < data.Count; i++)
            {
                var x = chartLeft + i * stepX;
                var y = chartTop + chartHeight - (data[i] - paddedMin) / paddedRange * chartHeight;
                ctx.LineTo(new Point(x, y));
            }

            ctx.EndFigure(false);
        }

        context.DrawGeometry(null, pen, geometry);

        // Draw hover indicator
        if (_isPointerOver && data.Count > 0)
        {
            var relativeX = _pointerPosition.X - chartLeft;
            var index = (int)Math.Round(relativeX / stepX);
            index = Math.Clamp(index, 0, data.Count - 1);

            var pointX = chartLeft + index * stepX;
            var pointY = chartTop + chartHeight - (data[index] - paddedMin) / paddedRange * chartHeight;

            // Vertical guide line
            var hoverLinePen = new Pen(Brushes.White, 0.5, DashStyle.Dash);
            context.DrawLine(hoverLinePen, new Point(pointX, chartTop), new Point(pointX, chartTop + chartHeight));

            // Highlighted point
            context.DrawEllipse(LineBrush, new Pen(Brushes.White, 1), new Point(pointX, pointY), 3, 3);

            // Tooltip
            var tooltipStr = $"X: {index}  Y: {data[index].ToString(format, CultureInfo.InvariantCulture)}";
            var tooltip = new FormattedText(
                tooltipStr, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                AxisTypeface, TooltipFontSize, Brushes.White);

            const double pad = 4;
            var tipW = tooltip.Width + pad * 2;
            var tipH = tooltip.Height + pad * 2;

            // Position tooltip near the point, flip if it would overflow
            var tipX = pointX + 8;
            if (tipX + tipW > totalW)
                tipX = pointX - tipW - 8;

            var tipY = pointY - tipH - 4;
            if (tipY < 0)
                tipY = pointY + 8;

            var tipRect = new Rect(tipX, tipY, tipW, tipH);
            context.DrawRectangle(
                new SolidColorBrush(Color.FromArgb(200, 0, 0, 0)),
                new Pen(Brushes.Gray, 0.5),
                new RoundedRect(tipRect, 3));
            context.DrawText(tooltip, new Point(tipX + pad, tipY + pad));
        }
    }
}
