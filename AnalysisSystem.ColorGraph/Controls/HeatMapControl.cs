using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 热力图控件（主绘图区：Y=距离/km，X=时间，颜色=数值）。
/// 基于 OxyPlot HeatMapSeries + LinearAxis + LinearColorAxis。
/// Palette 配在 LinearColorAxis 上，HeatMapSeries 通过 ColorAxisKey 关联。
/// </summary>
public partial class HeatMapControl : UserControl
{
    // ========= 依赖属性 =========

    public static readonly StyledProperty<double[][]?> DataProperty =
        AvaloniaProperty.Register<HeatMapControl, double[][]?>(nameof(Data), defaultValue: null);

    public static readonly StyledProperty<double> X0Property =
        AvaloniaProperty.Register<HeatMapControl, double>(nameof(X0), 0);

    public static readonly StyledProperty<double> X1Property =
        AvaloniaProperty.Register<HeatMapControl, double>(nameof(X1), 16);

    public static readonly StyledProperty<double> Y0Property =
        AvaloniaProperty.Register<HeatMapControl, double>(nameof(Y0), 0);

    public static readonly StyledProperty<double> Y1Property =
        AvaloniaProperty.Register<HeatMapControl, double>(nameof(Y1), 2);

    public static readonly StyledProperty<double> ValueMinProperty =
        AvaloniaProperty.Register<HeatMapControl, double>(nameof(ValueMin), 0);

    public static readonly StyledProperty<double> ValueMaxProperty =
        AvaloniaProperty.Register<HeatMapControl, double>(nameof(ValueMax), 20);

    public static readonly StyledProperty<string> PaletteNameProperty =
        AvaloniaProperty.Register<HeatMapControl, string>(nameof(PaletteName), "Jet");

    public static readonly StyledProperty<string> XAxisTitleProperty =
        AvaloniaProperty.Register<HeatMapControl, string>(nameof(XAxisTitle), "时间");

    public static readonly StyledProperty<string> YAxisTitleProperty =
        AvaloniaProperty.Register<HeatMapControl, string>(nameof(YAxisTitle), "距离/km");

    // ========= CLR 属性 =========

    /// <summary>二维数据 [y][x]。</summary>
    public double[][]? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public double X0
    {
        get => GetValue(X0Property);
        set => SetValue(X0Property, value);
    }

    public double X1
    {
        get => GetValue(X1Property);
        set => SetValue(X1Property, value);
    }

    public double Y0
    {
        get => GetValue(Y0Property);
        set => SetValue(Y0Property, value);
    }

    public double Y1
    {
        get => GetValue(Y1Property);
        set => SetValue(Y1Property, value);
    }

    public double ValueMin
    {
        get => GetValue(ValueMinProperty);
        set => SetValue(ValueMinProperty, value);
    }

    public double ValueMax
    {
        get => GetValue(ValueMaxProperty);
        set => SetValue(ValueMaxProperty, value);
    }

    public string PaletteName
    {
        get => GetValue(PaletteNameProperty);
        set => SetValue(PaletteNameProperty, value);
    }

    public string XAxisTitle
    {
        get => GetValue(XAxisTitleProperty);
        set => SetValue(XAxisTitleProperty, value);
    }

    public string YAxisTitle
    {
        get => GetValue(YAxisTitleProperty);
        set => SetValue(YAxisTitleProperty, value);
    }

    // ========= 内部 OxyPlot 模型 =========

    private readonly PlotModel _plotModel;
    private readonly HeatMapSeries _heatMap;
    private readonly LinearAxis _xAxis;
    private readonly LinearAxis _yAxis;
    private readonly LinearColorAxis _colorAxis;

    /// <summary>给 PlotView 绑定用的 PlotModel。</summary>
    public PlotModel Model => _plotModel;

    static HeatMapControl()
    {
        DataProperty.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshData());
        X0Property.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshBounds());
        X1Property.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshBounds());
        Y0Property.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshBounds());
        Y1Property.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshBounds());
        ValueMinProperty.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshValueRange());
        ValueMaxProperty.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshValueRange());
        PaletteNameProperty.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshPalette());
        XAxisTitleProperty.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshAxisTitles());
        YAxisTitleProperty.Changed.AddClassHandler<HeatMapControl>((x, _) => x.RefreshAxisTitles());
    }

    public HeatMapControl()
    {
        InitializeComponent();
        DataContext = this;

        _plotModel = new PlotModel
        {
            Background = OxyColors.Transparent,
            PlotAreaBackground = OxyColors.Transparent,
            Padding = new OxyThickness(50, 8, 8, 24),
            Title = null!,
            TitlePadding = 0
        };

        _xAxis = new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Key = "x",
            Minimum = X0,
            Maximum = X1,
            Title = XAxisTitle,
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None
        };

        _yAxis = new LinearAxis
        {
            Position = AxisPosition.Left,
            Key = "y",
            Minimum = Y0,
            Maximum = Y1,
            Title = YAxisTitle,
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None
        };

        _colorAxis = new LinearColorAxis
        {
            Position = AxisPosition.None, // 主图里不单独显示色条，色条由 VerticalColorBarControl 单独呈现
            Key = "heatmap-color",
            Minimum = ValueMin,
            Maximum = ValueMax
        };

        _heatMap = new HeatMapSeries
        {
            X0 = X0, X1 = X1,
            Y0 = Y0, Y1 = Y1,
            Interpolate = false,
            ColorAxisKey = "heatmap-color",
            Data = new double[2, 2]
        };

        _plotModel.Axes.Add(_xAxis);
        _plotModel.Axes.Add(_yAxis);
        _plotModel.Axes.Add(_colorAxis);
        _plotModel.Series.Add(_heatMap);

        RefreshPalette();
        RefreshValueRange();
    }

    private void RefreshPalette()
    {
        var colors = Colormaps.ColorMap.Create(PaletteName).ToOxyPalette(256);
        _colorAxis.Palette = new OxyPalette(colors);
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshValueRange()
    {
        _colorAxis.Minimum = ValueMin;
        _colorAxis.Maximum = ValueMax;
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshBounds()
    {
        _heatMap.X0 = X0; _heatMap.X1 = X1;
        _heatMap.Y0 = Y0; _heatMap.Y1 = Y1;
        _xAxis.Minimum = X0; _xAxis.Maximum = X1;
        _yAxis.Minimum = Y0; _yAxis.Maximum = Y1;
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshAxisTitles()
    {
        _xAxis.Title = XAxisTitle;
        _yAxis.Title = YAxisTitle;
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshData()
    {
        var raw = Data;
        if (raw == null || raw.Length == 0 || raw[0].Length == 0)
        {
            _heatMap.Data = new double[2, 2];
            _plotModel.InvalidatePlot(true);
            return;
        }

        int rows = raw.Length;
        int cols = raw[0].Length;
        var grid = new double[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                grid[i, j] = raw[i][j];
        _heatMap.Data = grid;
        _plotModel.InvalidatePlot(true);
    }
}
