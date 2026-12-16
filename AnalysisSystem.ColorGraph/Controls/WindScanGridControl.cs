using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 风场栅格图控件（矩形网格热力图 + 风向箭头叠加）。
/// 数据源：
///   SpeedData     double[,] 水平风速 [行i, 列j]（m/s），NaN = 无数据
///   DirectionData double[,] 水平风向 [行i, 列j]（度），NaN = 无数据
///     角度语义：风的**去向**角度，0° = 北，90° = 东（与风羽箭头指向一致）。
///     如果只有"来向"，调用方先 +180° 转成去向再传入。
/// 格子 X/Y 尺寸由 CellSize/CellHeight（米）决定；未设置 CellHeight 时使用 CellSize。
///
/// 坐标语义：
///   输入矩阵 SpeedData[i, j] / DirectionData[i, j] 中：
///     i → X 正方向，j → Y 正方向，与后端 PPIArray[x,y]、OxyPlot HeatMapSeries 一致。
///   对应物理坐标：cell(i, j) 中心 = ((i + 0.5)*CellSize, (j + 0.5)*有效CellHeight)。
///   默认仅在显示层顺时针旋转 90°：显示索引为 [j, sizeX-1-i]，X/Y 尺寸及分辨率随之交换。
/// </summary>
public partial class WindScanGridControl : UserControl
{
    // ========= StyledProperty =========

    public static readonly StyledProperty<double[,]?> SpeedDataProperty =
        AvaloniaProperty.Register<WindScanGridControl, double[,]?>(nameof(SpeedData), defaultValue: null);

    public static readonly StyledProperty<double[,]?> DirectionDataProperty =
        AvaloniaProperty.Register<WindScanGridControl, double[,]?>(nameof(DirectionData), defaultValue: null);

    public static readonly StyledProperty<bool> ShowDirectionArrowsProperty =
        AvaloniaProperty.Register<WindScanGridControl, bool>(nameof(ShowDirectionArrows), defaultValue: false);

    public static readonly StyledProperty<bool> RotateClockwise90Property =
        AvaloniaProperty.Register<WindScanGridControl, bool>(nameof(RotateClockwise90), defaultValue: true);

    public static readonly StyledProperty<double> CellSizeProperty =
        AvaloniaProperty.Register<WindScanGridControl, double>(nameof(CellSize), 30.0);

    public static readonly StyledProperty<double> CellHeightProperty =
        AvaloniaProperty.Register<WindScanGridControl, double>(nameof(CellHeight), double.NaN);

    public static readonly StyledProperty<double> ValueMinProperty =
        AvaloniaProperty.Register<WindScanGridControl, double>(nameof(ValueMin), 0);

    public static readonly StyledProperty<double> ValueMaxProperty =
        AvaloniaProperty.Register<WindScanGridControl, double>(nameof(ValueMax), 20);

    public static readonly StyledProperty<string> PaletteNameProperty =
        AvaloniaProperty.Register<WindScanGridControl, string>(nameof(PaletteName), "Jet");

    public static readonly StyledProperty<bool> ShowAxesProperty =
        AvaloniaProperty.Register<WindScanGridControl, bool>(nameof(ShowAxes), true);

    public static readonly StyledProperty<string> XAxisTitleProperty =
        AvaloniaProperty.Register<WindScanGridControl, string>(nameof(XAxisTitle), "X/m");

    public static readonly StyledProperty<string> YAxisTitleProperty =
        AvaloniaProperty.Register<WindScanGridControl, string>(nameof(YAxisTitle), "Y/m");

    // ========= CLR 包装 =========

    /// <summary>风速网格 [行i, 列j]（m/s），double.NaN = 无数据。</summary>
    public double[,]? SpeedData
    {
        get => GetValue(SpeedDataProperty);
        set => SetValue(SpeedDataProperty, value);
    }

    /// <summary>风向网格 [行i, 列j]（度，风的去向），double.NaN = 无数据。</summary>
    public double[,]? DirectionData
    {
        get => GetValue(DirectionDataProperty);
        set => SetValue(DirectionDataProperty, value);
    }

    /// <summary>是否在热力图上叠加风向箭头。</summary>
    public bool ShowDirectionArrows
    {
        get => GetValue(ShowDirectionArrowsProperty);
        set => SetValue(ShowDirectionArrowsProperty, value);
    }

    /// <summary>仅旋转栅格显示位置，不改原数组或风向数值，默认开启。</summary>
    public bool RotateClockwise90
    {
        get => GetValue(RotateClockwise90Property);
        set => SetValue(RotateClockwise90Property, value);
    }

    /// <summary>单个网格的物理边长（米），默认 30。</summary>
    public double CellSize
    {
        get => GetValue(CellSizeProperty);
        set => SetValue(CellSizeProperty, value);
    }

    /// <summary>Y 方向分辨率（米），NaN 表示与 CellSize 相同。</summary>
    public double CellHeight
    {
        get => GetValue(CellHeightProperty);
        set => SetValue(CellHeightProperty, value);
    }

    private double EffectiveCellHeight => double.IsFinite(CellHeight) && CellHeight > 0 ? CellHeight : CellSize;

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

    public bool ShowAxes
    {
        get => GetValue(ShowAxesProperty);
        set => SetValue(ShowAxesProperty, value);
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

    // ========= OxyPlot 内部模型 =========

    private readonly PlotModel _plotModel;
    private readonly HeatMapSeries _heatMap;
    private readonly LinearAxis _xAxis;
    private readonly LinearAxis _yAxis;
    private readonly LinearColorAxis _colorAxis;

    /// <summary>给 PlotView 绑定用的 PlotModel。</summary>
    public PlotModel Model => _plotModel;

    static WindScanGridControl()
    {
        SpeedDataProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshData());
        DirectionDataProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshData());
        ShowDirectionArrowsProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshArrows());
        RotateClockwise90Property.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshData());
        CellSizeProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => { x.RefreshBounds(); x.RefreshArrows(); });
        CellHeightProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => { x.RefreshBounds(); x.RefreshArrows(); });
        ValueMinProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshValueRange());
        ValueMaxProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshValueRange());
        PaletteNameProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshPalette());
        ShowAxesProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshAxesVisibility());
        XAxisTitleProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshAxisTitles());
        YAxisTitleProperty.Changed.AddClassHandler<WindScanGridControl>((x, _) => x.RefreshAxisTitles());
    }

    public WindScanGridControl()
    {
        InitializeComponent();
        // 不设 DataContext = this：外部 MainWindow 的 Data="{Binding WindSpeedData}" 依赖继承的 DataContext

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
            Key = "wgx",
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None,
            IsAxisVisible = ShowAxes,
            Title = XAxisTitle
        };

        _yAxis = new LinearAxis
        {
            Position = AxisPosition.Left,
            Key = "wgy",
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None,
            IsAxisVisible = ShowAxes,
            Title = YAxisTitle
        };

        _colorAxis = new LinearColorAxis
        {
            Position = AxisPosition.Right,
            Minimum = ValueMin,
            Maximum = ValueMax,
            InvalidNumberColor = OxyColors.Transparent
        };

        _heatMap = new HeatMapSeries
        {
            CoordinateDefinition = HeatMapCoordinateDefinition.Edge,
            Interpolate = true,
            Background = OxyColors.Transparent,
            Data = new double[0, 0]
        };

        _plotModel.Axes.Add(_xAxis);
        _plotModel.Axes.Add(_yAxis);
        _plotModel.Axes.Add(_colorAxis);
        _plotModel.Series.Add(_heatMap);

        RefreshPalette();
        RefreshValueRange();

        Plot.Model = _plotModel;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // 附加到视觉树后再绑一次并强制重绘
        Plot.Model = _plotModel;
        RefreshData();
        _plotModel.InvalidatePlot(true);
    }

    // ========= 属性变更处理 =========

    private void RefreshPalette()
    {
        var colors = Colormaps.ColorMap.Create(PaletteName).ToOxyPalette(256);
        _colorAxis.Palette = new OxyPalette(colors);
        _colorAxis.LowColor = colors[0];
        _colorAxis.HighColor = colors[colors.Length - 1];
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshValueRange()
    {
        _colorAxis.Minimum = ValueMin;
        _colorAxis.Maximum = ValueMax;
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshAxesVisibility()
    {
        _xAxis.IsAxisVisible = ShowAxes;
        _yAxis.IsAxisVisible = ShowAxes;
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshAxisTitles()
    {
        _xAxis.Title = XAxisTitle;
        _yAxis.Title = YAxisTitle;
        _plotModel.InvalidatePlot(true);
    }

    /// <summary>根据 SpeedData 的行列数 + CellSize 计算坐标范围。</summary>
    private void RefreshBounds()
    {
        var data = SpeedData;
        if (data == null || data.Length == 0) return;

        int rows = data.GetLength(0);
        int cols = data.GetLength(1);
        double xMax = RotateClockwise90 ? cols * EffectiveCellHeight : rows * CellSize;
        double yMax = RotateClockwise90 ? rows * CellSize : cols * EffectiveCellHeight;

        _heatMap.X0 = 0; _heatMap.X1 = xMax;
        _heatMap.Y0 = 0; _heatMap.Y1 = yMax;
        _xAxis.Minimum = 0; _xAxis.Maximum = xMax;
        _yAxis.Minimum = 0; _yAxis.Maximum = yMax;

        _plotModel.InvalidatePlot(true);
    }

    private void RefreshData()
    {
        var raw = SpeedData;
        if (raw == null || raw.Length == 0 || raw.GetLength(1) == 0)
        {
            _heatMap.Data = new double[0, 0];
            RefreshArrows();
            _plotModel.InvalidatePlot(true);
            return;
        }

        int rows = raw.GetLength(0);
        int cols = raw.GetLength(1);

        // 转一份新数组，同时兜底无效值
        var grid = RotateClockwise90 ? new double[cols, rows] : new double[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                double v = raw[i, j];
                double value = IsInvalid(v) ? double.NaN : v;
                if (RotateClockwise90) grid[j, rows - 1 - i] = value;
                else grid[i, j] = value;
            }

        _heatMap.Data = grid;
        RefreshBounds();
        RefreshArrows();
        _plotModel.InvalidatePlot(true);
    }

    /// <summary>
    /// 根据 DirectionData 在 PlotModel.Annotations 中重建风向箭头。
    /// 每次先 Clear 再整批 Add，避免 Annotation 累积。
    /// </summary>
    private void RefreshArrows()
    {
        _plotModel.Annotations.Clear();

        if (!ShowDirectionArrows) return;
        if (SpeedData == null || DirectionData == null) return;

        int rows = SpeedData.GetLength(0);
        int cols = SpeedData.GetLength(1);
        if (rows == 0 || cols == 0) return;

        // DirectionData 尺寸不匹配时取交集
        int dRows = Math.Min(rows, DirectionData.GetLength(0));
        int dCols = Math.Min(cols, DirectionData.GetLength(1));

        double half = Math.Min(CellSize, EffectiveCellHeight) * 0.3;

        // 统一画黑色小箭头（后续可加风速分档染色）
        var color = OxyColors.Black;

        for (int i = 0; i < dRows; i++)
        {
            for (int j = 0; j < dCols; j++)
            {
                double dir = DirectionData[i, j];
                if (double.IsNaN(dir) || IsInvalid(dir)) continue;
                double spd = SpeedData[i, j];
                if (double.IsNaN(spd)) continue;

                // 中心坐标（cell(i,j)）
                double xCenter = RotateClockwise90 ? (j + 0.5) * EffectiveCellHeight : (i + 0.5) * CellSize;
                double yCenter = RotateClockwise90 ? (rows - i - 0.5) * CellSize : (j + 0.5) * EffectiveCellHeight;

                // 方向向量：0°→北=Y 增大，90°→东=X 增大
                double rad = dir * Math.PI / 180.0;
                double dx = Math.Sin(rad);
                double dy = Math.Cos(rad);

                var start = new DataPoint(xCenter - dx * half, yCenter - dy * half);
                var end = new DataPoint(xCenter + dx * half, yCenter + dy * half);

                var arrow = new ArrowAnnotation
                {
                    StartPoint = start,
                    EndPoint = end,
                    Color = color,
                    StrokeThickness = 1.2,
                    HeadLength = 3.0,
                    HeadWidth = 3.0,
                    Veeness = 0.0,
                    Layer = AnnotationLayer.AboveSeries
                };

                _plotModel.Annotations.Add(arrow);
            }
        }

        _plotModel.InvalidatePlot(true);
    }

    private static bool IsInvalid(double v) => v == -9999 || v == 999 || double.IsInfinity(v);
}
