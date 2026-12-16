using Avalonia;
using Avalonia.Controls;
using RhiPolarHeatMapSeries = AnalysisSystem.ColorGraph.Series.PolarHeatMapSeries;
using OxyPlot;
using OxyPlot.Axes;
using System.Globalization;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>RHI 垂直扫描：仰角 × 斜距，原始距离坐标与显示范围分离。</summary>
public partial class RhiScanControl : UserControl
{
    public static readonly StyledProperty<double[,]?> DataProperty = AvaloniaProperty.Register<RhiScanControl, double[,]?>(nameof(Data));
    public static readonly StyledProperty<double> DataRangeStartProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(DataRangeStart), 0);
    public static readonly StyledProperty<double> DataRangeEndProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(DataRangeEnd), 1);
    public static readonly StyledProperty<double> AngleStepProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(AngleStep), 3);
    public static readonly StyledProperty<double> RangeMinProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(RangeMin), 0);
    public static readonly StyledProperty<double> RangeMaxProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(RangeMax), 5000);
    public static readonly StyledProperty<double> ValueMinProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(ValueMin), -30);
    public static readonly StyledProperty<double> ValueMaxProperty = AvaloniaProperty.Register<RhiScanControl, double>(nameof(ValueMax), 30);

    public double[,]? Data { get => GetValue(DataProperty); set => SetValue(DataProperty, value); }
    public double DataRangeStart { get => GetValue(DataRangeStartProperty); set => SetValue(DataRangeStartProperty, value); }
    public double DataRangeEnd { get => GetValue(DataRangeEndProperty); set => SetValue(DataRangeEndProperty, value); }
    public double AngleStep { get => GetValue(AngleStepProperty); set => SetValue(AngleStepProperty, value); }
    public double RangeMin { get => GetValue(RangeMinProperty); set => SetValue(RangeMinProperty, value); }
    public double RangeMax { get => GetValue(RangeMaxProperty); set => SetValue(RangeMaxProperty, value); }
    public double ValueMin { get => GetValue(ValueMinProperty); set => SetValue(ValueMinProperty, value); }
    public double ValueMax { get => GetValue(ValueMaxProperty); set => SetValue(ValueMaxProperty, value); }

    private readonly PlotModel _model;
    private readonly MagnitudeAxis _distanceAxis;
    private readonly LinearColorAxis _colorAxis;
    private readonly RhiPolarHeatMapSeries _heatMap;
    private bool _editingMaximum;
    public PlotModel Model => _model;

    static RhiScanControl()
    {
        DataProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        DataRangeStartProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        DataRangeEndProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        AngleStepProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        RangeMinProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        RangeMaxProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        ValueMinProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
        ValueMaxProperty.Changed.AddClassHandler<RhiScanControl>((x, _) => x.Refresh());
    }

    public RhiScanControl()
    {
        InitializeComponent();
        _model = new PlotModel { PlotType = PlotType.Polar, PlotAreaBorderThickness = new OxyThickness(0) };
        _model.Axes.Add(new AngleAxis { Key = "angle", StartAngle = 0, EndAngle = 180,
            Minimum = 0, Maximum = 180, MajorStep = 30, MinorStep = 30, Angle = 90,
            FormatAsFractions = true, FractionUnitSymbol = "°", Layer = AxisLayer.AboveSeries });
        _distanceAxis = new MagnitudeAxis { Key = "distance", Minimum = 0, Maximum = 5000,
            MajorGridlineStyle = LineStyle.Solid, MajorGridlineColor = OxyColors.Gray,
            MinorGridlineStyle = LineStyle.Dash, Layer = AxisLayer.AboveSeries,
            FormatAsFractions = true, FractionUnitSymbol = "m" };
        var palette = new OxyPalette(Colormaps.ColorMap.Create("Jet").ToOxyPalette(256));
        _colorAxis = new LinearColorAxis { Key = "color", Position = AxisPosition.Right,
            Palette = palette, LowColor = palette.Colors[0], HighColor = palette.Colors[^1],
            InvalidNumberColor = OxyColors.Transparent, StartPosition = 0.5, EndPosition = 1 };
        _heatMap = new RhiPolarHeatMapSeries { XAxisKey = "distance", YAxisKey = "angle", ColorAxisKey = "color",
            Angle0 = 0, Angle1 = 180, Magnitude0 = 0, Magnitude1 = 1, Interpolate = false,
            CoordinateDefinition = OxyPlot.Series.HeatMapCoordinateDefinition.Edge };
        _model.Axes.Add(_distanceAxis);
        _model.Axes.Add(_colorAxis);
        _model.Series.Add(_heatMap);
        Plot.Model = _model;
        Refresh();
    }

    private void Refresh()
    {
        if (_model == null) return;
        _distanceAxis.Minimum = Math.Min(RangeMin, RangeMax);
        _distanceAxis.Maximum = RangeMax > _distanceAxis.Minimum ? RangeMax : _distanceAxis.Minimum + 1;
        _colorAxis.Minimum = ValueMin;
        _colorAxis.Maximum = ValueMax > ValueMin ? ValueMax : ValueMin + 1;
        _heatMap.Magnitude0 = DataRangeStart;
        _heatMap.Magnitude1 = DataRangeEnd > DataRangeStart ? DataRangeEnd : DataRangeStart + 1;
        _heatMap.ClipMagnitudeMin = _distanceAxis.Minimum;
        _heatMap.ClipMagnitudeMax = _distanceAxis.Maximum;
        var halfAngle = double.IsFinite(AngleStep) && AngleStep > 0 ? AngleStep / 2 : 1.5;
        _heatMap.Angle0 = -halfAngle;
        _heatMap.Angle1 = 180 + halfAngle;
        _heatMap.Data = Data;
        ColorMinimumButton.Content = ValueMin.ToString("G", CultureInfo.CurrentCulture);
        ColorMaximumButton.Content = ValueMax.ToString("G", CultureInfo.CurrentCulture);
        _heatMap.Refresh();
        _model.InvalidatePlot(true);
    }

    private void OnPlotViewportSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        // 半圆中心线下方仍需显示 0° / 180° 等标签，不能紧贴裁剪边界。
        if (e.NewSize.Height > 0) Plot.Height = Math.Max(1, e.NewSize.Height - 24) * 2;
    }

    private void OnColorMinimumClick(object? sender, RoutedEventArgs e) => BeginColorLimitEdit(false);
    private void OnColorMaximumClick(object? sender, RoutedEventArgs e) => BeginColorLimitEdit(true);

    private void BeginColorLimitEdit(bool maximum)
    {
        _editingMaximum = maximum;
        ColorLimitPrompt.Text = maximum ? "色标上限" : "色标下限";
        ColorLimitInput.Text = (maximum ? ValueMax : ValueMin).ToString("G", CultureInfo.CurrentCulture);
        ColorLimitError.Text = "";
        ColorLimitEditor.IsVisible = true;
        ColorLimitInput.Focus();
        ColorLimitInput.SelectAll();
    }

    private void OnColorLimitConfirm(object? sender, RoutedEventArgs e)
    {
        if (!double.TryParse(ColorLimitInput.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var value) ||
            !double.IsFinite(value) || (_editingMaximum ? value <= ValueMin : value >= ValueMax))
        {
            ColorLimitError.Text = "请输入有效数字，且上限必须大于下限。";
            return;
        }
        if (_editingMaximum) SetCurrentValue(ValueMaxProperty, value);
        else SetCurrentValue(ValueMinProperty, value);
        ColorLimitEditor.IsVisible = false;
        Refresh();
    }

    private void OnColorLimitCancel(object? sender, RoutedEventArgs e) => ColorLimitEditor.IsVisible = false;

    private void OnColorLimitKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { OnColorLimitConfirm(sender, e); e.Handled = true; }
        else if (e.Key == Key.Escape) { ColorLimitEditor.IsVisible = false; e.Handled = true; }
    }
}
