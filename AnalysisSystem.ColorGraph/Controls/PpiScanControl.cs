using System;
using System.Globalization;
using AnalysisSystem.ColorGraph.Series;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using OxyPlot;
using OxyPlot.Axes;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// PPI 扫描图控件（极坐标雷达扫描图）。
/// 完全照 AvaloniaTest 示例（Controls/MainWindowViewModel.cs 的 HeatMapSeries 方法）的调用方式：
///   PlotModel(PlotType=Polar)
///     + AngleAxis(0~360, 北朝上)
///     + MagnitudeAxis(0~RangeMax)
///     + LinearColorAxis(Position=Right, Jet 伪彩)
///     + AvaloniaTest.PolarHeatMapSeries
/// 注意：该配置下不给 Series 指定 XAxisKey/YAxisKey/ColorAxisKey，由 OxyPlot 按 Polar 规则自动匹配。
/// </summary>
public partial class PpiScanControl : UserControl
{
    /// <summary>距离开关数据源：double[方位角bin][距离bin]，double.NaN 表示无数据（-9999/999 已在适配器转 NaN）。</summary>
    public static readonly StyledProperty<double[][]?> DataProperty =
        AvaloniaProperty.Register<PpiScanControl, double[][]?>(nameof(Data), defaultValue: null);

    /// <summary>最大探测距离（米）。</summary>
    public static readonly StyledProperty<double> RangeMaxProperty =
        AvaloniaProperty.Register<PpiScanControl, double>(nameof(RangeMax), 2000);

    /// <summary>最小显示距离（米）。</summary>
    public static readonly StyledProperty<double> RangeMinProperty =
        AvaloniaProperty.Register<PpiScanControl, double>(nameof(RangeMin), 0);

    public static readonly StyledProperty<double> DataRangeStartProperty = AvaloniaProperty.Register<PpiScanControl, double>(nameof(DataRangeStart), 0);
    public static readonly StyledProperty<double> DataRangeEndProperty = AvaloniaProperty.Register<PpiScanControl, double>(nameof(DataRangeEnd), 2000);
    public double DataRangeStart { get => GetValue(DataRangeStartProperty); set => SetValue(DataRangeStartProperty, value); }
    public double DataRangeEnd { get => GetValue(DataRangeEndProperty); set => SetValue(DataRangeEndProperty, value); }

    /// <summary>色标下限。</summary>
    public static readonly StyledProperty<double> ValueMinProperty =
        AvaloniaProperty.Register<PpiScanControl, double>(nameof(ValueMin), 0);

    /// <summary>色标上限。</summary>
    public static readonly StyledProperty<double> ValueMaxProperty =
        AvaloniaProperty.Register<PpiScanControl, double>(nameof(ValueMax), 30);

    /// <summary>伪彩名称（Jet / Rainbow / Viridis / Hot / Cool / Turbo / Seismic）。</summary>
    public static readonly StyledProperty<string> PaletteNameProperty =
        AvaloniaProperty.Register<PpiScanControl, string>(nameof(PaletteName), "Jet");

    /// <summary>风羽（矢量图）风速数据：方形网格 [行, 列]，double.NaN 表示无数据。</summary>
    public static readonly StyledProperty<double[,]?> WindSpeedDataProperty =
        AvaloniaProperty.Register<PpiScanControl, double[,]?>(nameof(WindSpeedData), defaultValue: null);

    /// <summary>风羽（矢量图）风向数据：方形网格 [行, 列]（风的去向角度，0°=北），double.NaN 表示无数据。</summary>
    public static readonly StyledProperty<double[,]?> WindDirectionDataProperty =
        AvaloniaProperty.Register<PpiScanControl, double[,]?>(nameof(WindDirectionData), defaultValue: null);

    /// <summary>是否显示风羽（矢量图）叠加层。</summary>
    public static readonly StyledProperty<bool> ShowWindBarbsProperty =
        AvaloniaProperty.Register<PpiScanControl, bool>(nameof(ShowWindBarbs), defaultValue: false);

    public static readonly StyledProperty<bool> ShowProductDataProperty =
        AvaloniaProperty.Register<PpiScanControl, bool>(nameof(ShowProductData), defaultValue: true);

    public static readonly StyledProperty<string> ScanInfoProperty =
        AvaloniaProperty.Register<PpiScanControl, string>(nameof(ScanInfo), defaultValue: "");

    public static readonly StyledProperty<double> WindGridCellSizeProperty =
        AvaloniaProperty.Register<PpiScanControl, double>(nameof(WindGridCellSize));
    public static readonly StyledProperty<double> WindGridCellHeightProperty =
        AvaloniaProperty.Register<PpiScanControl, double>(nameof(WindGridCellHeight));

    public double[][]? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public double RangeMax
    {
        get => GetValue(RangeMaxProperty);
        set => SetValue(RangeMaxProperty, value);
    }

    public double RangeMin
    {
        get => GetValue(RangeMinProperty);
        set => SetValue(RangeMinProperty, value);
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

    /// <summary>风羽风速网格 [行, 列]（m/s）。</summary>
    public double[,]? WindSpeedData
    {
        get => GetValue(WindSpeedDataProperty);
        set => SetValue(WindSpeedDataProperty, value);
    }

    /// <summary>风羽风向网格 [行, 列]（风的去向角度）。</summary>
    public double[,]? WindDirectionData
    {
        get => GetValue(WindDirectionDataProperty);
        set => SetValue(WindDirectionDataProperty, value);
    }

    /// <summary>是否显示风羽（矢量图）。</summary>
    public bool ShowWindBarbs
    {
        get => GetValue(ShowWindBarbsProperty);
        set => SetValue(ShowWindBarbsProperty, value);
    }

    public bool ShowProductData
    {
        get => GetValue(ShowProductDataProperty);
        set => SetValue(ShowProductDataProperty, value);
    }

    public string ScanInfo
    {
        get => GetValue(ScanInfoProperty);
        set => SetValue(ScanInfoProperty, value);
    }

    public double WindGridCellSize
    {
        get => GetValue(WindGridCellSizeProperty);
        set => SetValue(WindGridCellSizeProperty, value);
    }

    public double WindGridCellHeight
    {
        get => GetValue(WindGridCellHeightProperty);
        set => SetValue(WindGridCellHeightProperty, value);
    }

    // ========= 内部模型 =========

    private readonly PlotModel _plotModel;
    private readonly AngleAxis _angleAxis;
    private readonly MagnitudeAxis _magnitudeAxis;
    private readonly LinearColorAxis _colorAxis;
    private readonly PolarHeatMapSeries _heatMap;
    private readonly WindBarbSeries _barbSeries;
    private bool _editingMaximum;

    /// <summary>供 PlotView 绑定的模型。</summary>
    public PlotModel Model => _plotModel;

    /// <summary>色标步数（与示例一致：200 级）。</summary>
    private const int PaletteSteps = 200;

    static PpiScanControl()
    {
        DataProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshData());
        RangeMaxProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshRangeMax());
        RangeMinProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshRangeMax());
        DataRangeStartProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshData());
        DataRangeEndProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshData());
        ValueMinProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshValueRange());
        ValueMaxProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshValueRange());
        PaletteNameProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshPalette());
        WindSpeedDataProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshBarbs());
        WindDirectionDataProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshBarbs());
        WindGridCellSizeProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshBarbs());
        WindGridCellHeightProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshBarbs());
        ShowWindBarbsProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshBarbs());
        ShowProductDataProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshData());
        ScanInfoProperty.Changed.AddClassHandler<PpiScanControl>((x, _) => x.RefreshScanInfo());
    }

    public PpiScanControl()
    {
        InitializeComponent();
        SizeChanged += (_, _) => UpdateWindBarbColorBarHeight();
        // 不设 DataContext = this：外部 MainWindow 的 Data="{Binding PpiData}" 依赖继承的 DataContext

        // ---- PlotModel：与示例一致，只设 Polar 和边框 ----
        _plotModel = new PlotModel
        {
            PlotType = PlotType.Polar,
            PlotAreaBorderThickness = new OxyThickness(0)
        };

        // ---- 角度轴（方位角）：0~360°，北朝上 ----
        _angleAxis = new AngleAxis
        {
            StartAngle = 90,
            EndAngle = -270,
            Minimum = RangeMin,
            Maximum = 360,
            MajorStep = 30,
            MinorStep = 30,
            Layer = AxisLayer.AboveSeries,
            FormatAsFractions = true,
            FractionUnitSymbol = "°",
            Angle = 180,
            IsAxisVisible = true
        };

        // ---- 径向轴（距离）----
        _magnitudeAxis = new MagnitudeAxis
        {
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.DashDashDot,
            MajorGridlineColor = OxyColors.Gray,
            MinorGridlineColor = OxyColors.Gray,
            MinorStep = 1000,
            Layer = AxisLayer.AboveSeries,
            Maximum = RangeMax,
            Minimum = 0,
            FormatAsFractions = true,
            FractionUnitSymbol = "m"
        };

        // ---- 色轴：Position=Right（与示例一致）----
        var palette = BuildPalette();
        _colorAxis = new LinearColorAxis
        {
            Position = AxisPosition.Right,
            Palette = palette,
            LowColor = palette.Colors[0],
            HighColor = palette.Colors[palette.Colors.Count - 1],
            InvalidNumberColor = OxyColors.Transparent,
            IsAxisVisible = false,
            Maximum = ValueMax,
            Minimum = ValueMin
        };

        // ---- 极坐标热力图 Series（不设 AxisKey，交给 Polar 自动匹配）----
        _heatMap = new PolarHeatMapSeries
        {
            Data = new double[2, 2],
            IsVisible = false,
            Angle0 = 0,
            Angle1 = 360,
            Magnitude0 = RangeMin,
            Magnitude1 = RangeMax,
            Interpolate = true,
            Background = OxyColors.Transparent
        };

        // ---- 风羽（矢量图）Series：叠加在热力图之上，由 ShowWindBarbs 控制显隐 ----
        _barbSeries = new WindBarbSeries
        {
            StrokeThickness = 1,
            IsVisible = false,
            Angle0 = 0,
            Angle1 = 360,
            Magnitude0 = 0,
            Magnitude1 = RangeMax,
            HeightMax = RangeMax
        };

        _plotModel.Axes.Add(_angleAxis);
        _plotModel.Axes.Add(_magnitudeAxis);
        _plotModel.Axes.Add(_colorAxis);
        _plotModel.Series.Add(_heatMap);
        _plotModel.Series.Add(_barbSeries);

        RefreshBarbs();

        Plot.Model = _plotModel;
        RefreshScanInfo();
        UpdateWindBarbColorBarHeight();
        RefreshValueRange();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // 附加到视觉树后再绑一次并强制重绘，确保 PlotView 走的渲染管线拿到模型
        Plot.Model = _plotModel;
        RefreshData();
        RefreshBarbs();
        _plotModel.InvalidatePlot(true);
    }

    // ========= 数据刷新 =========

    private void RefreshData()
    {
        var raw = Data;
        if (raw == null || raw.Length == 0 || raw[0].Length == 0)
        {
            Console.WriteLine("[PpiScan] RefreshData: 无数据");
            _heatMap.Data = new double[2, 2];
            _heatMap.IsVisible = false;
            _plotModel.InvalidatePlot(true);
            return;
        }

        int rows = raw.Length;              // 方位角 bin
        int cols = raw[0].Length;           // 距离 bin
        var grid = new double[rows, cols];
        int valid = 0;
        for (int i = 0; i < rows; i++)
        {
            var row = raw[i];
            for (int j = 0; j < cols; j++)
            {
                double v = j < row.Length ? row[j] : double.NaN;
                // 兜底把 -9999 / 999 无效值转 NaN（适配器已处理，这里再保险一次）
                grid[i, j] = (v == -9999 || v == 999 || double.IsInfinity(v)) ? double.NaN : v;
                if (!double.IsNaN(grid[i, j])) valid++;
            }
        }

        _heatMap.Data = grid;
        _heatMap.IsVisible = ShowProductData && valid > 0;
        _heatMap.Angle0 = 0;
        _heatMap.Angle1 = 360;
        _heatMap.Magnitude0 = DataRangeStart;
        _heatMap.Magnitude1 = DataRangeEnd;
        _heatMap.Refresh();
        _plotModel.InvalidatePlot(true);

        Console.WriteLine($"[PpiScan] RefreshData: {rows}×{cols}, 有效={valid}, RangeMax={RangeMax}");
    }

    private void RefreshRangeMax()
    {
        _magnitudeAxis.Maximum = RangeMax;
        _magnitudeAxis.Minimum = Math.Min(RangeMin, RangeMax);
        RefreshBarbs();
        _plotModel.InvalidatePlot(true);
    }

    /// <summary>
    /// 刷新风羽（矢量图）叠加层：更新风速/风向数据、显隐与极坐标范围。
    /// 网格为方形 [行, 列]，中心对应雷达位置，HeightMax 取当前最大探测距离。
    /// </summary>
    private void RefreshBarbs()
    {
        _barbSeries.SpeedData = WindSpeedData;
        _barbSeries.DirectionData = WindDirectionData;
        _barbSeries.CellSizeX = WindGridCellSize;
        _barbSeries.CellSizeY = WindGridCellHeight;
        _barbSeries.IsVisible = ShowWindBarbs && WindSpeedData != null && WindDirectionData != null;
        BarbColorBar.IsVisible = _barbSeries.IsVisible;
        _barbSeries.Angle0 = 0;
        _barbSeries.Angle1 = 360;
        _barbSeries.Magnitude0 = Math.Min(RangeMin, RangeMax);
        _barbSeries.Magnitude1 = RangeMax;
        _barbSeries.HeightMax = RangeMax;
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshValueRange()
    {
        _colorAxis.Minimum = ValueMin;
        _colorAxis.Maximum = ValueMax;
        ProductColorBar.Minimum = ValueMin;
        ProductColorBar.Maximum = ValueMax;
        ColorMinimumButton.Content = ValueMin.ToString("G", CultureInfo.CurrentCulture);
        ColorMaximumButton.Content = ValueMax.ToString("G", CultureInfo.CurrentCulture);
        _heatMap.Refresh();
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshScanInfo()
    {
        if (ScanInfoPanel != null)
            ScanInfoPanel.IsVisible = !string.IsNullOrWhiteSpace(ScanInfo);
    }

    private void UpdateWindBarbColorBarHeight()
    {
        if (Bounds.Height <= 0) return;
        ProductColorBar.Height = Bounds.Height;
        BarbColorBar.BlockHeight = Math.Max(4, (Bounds.Height - 24) / 11.0);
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
    }

    private void OnColorLimitCancel(object? sender, RoutedEventArgs e) => ColorLimitEditor.IsVisible = false;

    private void OnColorLimitKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { OnColorLimitConfirm(sender, e); e.Handled = true; }
        else if (e.Key == Key.Escape) { OnColorLimitCancel(sender, e); e.Handled = true; }
    }

    private void RefreshPalette()
    {
        var palette = BuildPalette();
        ProductColorBar.PaletteName = PaletteName;
        _colorAxis.Palette = palette;
        _colorAxis.LowColor = palette.Colors[0];
        _colorAxis.HighColor = palette.Colors[palette.Colors.Count - 1];
        _plotModel.InvalidatePlot(true);
    }

    private OxyPalette BuildPalette()
    {
        var colors = Colormaps.ColorMap.Create(PaletteName).ToOxyPalette(PaletteSteps);
        return new OxyPalette(colors);
    }
}
