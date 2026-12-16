using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 垂直伪彩图（OxyPlot LinearColorAxis 纯颜色轴）。
/// 右侧色条 + 刻度。
/// </summary>
public partial class VerticalColorBarControl : UserControl
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<VerticalColorBarControl, double>(nameof(Minimum), 0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<VerticalColorBarControl, double>(nameof(Maximum), 20);

    public static readonly StyledProperty<string> PaletteNameProperty =
        AvaloniaProperty.Register<VerticalColorBarControl, string>(nameof(PaletteName), "Jet");

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<VerticalColorBarControl, string>(nameof(Title), "m/s");

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public string PaletteName
    {
        get => GetValue(PaletteNameProperty);
        set => SetValue(PaletteNameProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    private readonly PlotModel _plotModel;
    private readonly LinearColorAxis _colorAxis;

    /// <summary>给 PlotView 绑定用的 PlotModel。</summary>
    public PlotModel Model => _plotModel;

    static VerticalColorBarControl()
    {
        MinimumProperty.Changed.AddClassHandler<VerticalColorBarControl>((x, _) => x.RefreshAxis());
        MaximumProperty.Changed.AddClassHandler<VerticalColorBarControl>((x, _) => x.RefreshAxis());
        PaletteNameProperty.Changed.AddClassHandler<VerticalColorBarControl>((x, _) => x.RefreshPalette());
        TitleProperty.Changed.AddClassHandler<VerticalColorBarControl>((x, _) => x.RefreshAxis());
    }

    public VerticalColorBarControl()
    {
        InitializeComponent();
        DataContext = this;

        _plotModel = new PlotModel
        {
            Background = OxyColors.Transparent,
            PlotAreaBackground = OxyColors.Transparent,
            PlotAreaBorderThickness = new OxyThickness(0),
            Padding = new OxyThickness(4, 4, 4, 4),
            Title = null!,
            TitlePadding = 0
        };

        _colorAxis = new LinearColorAxis
        {
            Position = AxisPosition.Right,
            Key = "color",
            Minimum = Minimum,
            Maximum = Maximum,
            IsAxisVisible = true,
            Title = Title,
            HighColor = OxyColors.Black,
            LowColor = OxyColors.White
        };

        _plotModel.Axes.Add(new LinearAxis
        {
            Key = "x",
            Position = AxisPosition.Bottom,
            Minimum = 0,
            Maximum = 1,
            IsAxisVisible = false,
            IsZoomEnabled = false,
            IsPanEnabled = false
        });
        _plotModel.Axes.Add(new LinearAxis
        {
            Key = "y",
            Position = AxisPosition.Left,
            Minimum = 0,
            Maximum = 1,
            IsAxisVisible = false,
            IsZoomEnabled = false,
            IsPanEnabled = false
        });
        _plotModel.Axes.Add(_colorAxis);

        // 占位 HeatMapSeries 让 ColorAxis 能正确渲染
        var placeholder = new HeatMapSeries
        {
            X0 = 0, X1 = 1, Y0 = 0, Y1 = 1,
            XAxisKey = "x",
            YAxisKey = "y",
            ColorAxisKey = "color",
            Data = new double[2, 2],
            IsVisible = false
        };
        _plotModel.Series.Add(placeholder);

        RefreshPalette();
        RefreshAxis();
        // Model is a regular property, not observable; assign after construction so the view is never left unbound.
        Plot.Model = _plotModel;
    }

    private void RefreshPalette()
    {
        var colors = Colormaps.ColorMap.Create(PaletteName).ToOxyPalette(256);
        _colorAxis.Palette = new OxyPalette(colors);
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshAxis()
    {
        _colorAxis.Minimum = Minimum;
        _colorAxis.Maximum = Maximum;
        _colorAxis.Title = Title;
        _plotModel.InvalidatePlot(true);
    }
}
