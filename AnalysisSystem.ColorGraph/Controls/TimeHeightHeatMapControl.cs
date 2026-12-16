using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using AnalysisSystem.ColorGraph.Series;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 垂直伪彩图控件（图1效果）：X 轴为时间，Y 轴为高度，颜色表示数值。
/// 数据输入：
///   Data     double[][]，Data[时间索引][高度索引]，double.NaN 表示无数据
///   Times    DateTime[]，每个时间索引对应的时间
///   Heights  double[]，每个高度索引对应的高度（米）；为空时用 HeightMin/HeightMax
/// 高度范围：HeightMin / HeightMax 可用于前端绑定绘图显示范围。
///   不设置（保持默认 0 / 2000）时Y 轴跟随 Heights 数据的上下界；
///   显式设置后与数据范围求交集，范围外的高度层不参与着色，风羽同步隐藏。
/// 右侧色标由 LinearColorAxis 绘制，单位通过 Unit 属性显示在右上方。
/// </summary>
public partial class TimeHeightHeatMapControl : UserControl
{
    // ========= StyledProperty =========

    /// <summary>伪彩数据 [时间索引][高度索引]。</summary>
    public static readonly StyledProperty<double[][]?> DataProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double[][]?>(nameof(Data), defaultValue: null);

    /// <summary>时间轴采样时间（与 Data 的时间维一一对应）。</summary>
    public static readonly StyledProperty<DateTime[]?> TimesProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, DateTime[]?>(nameof(Times), defaultValue: null);

    /// <summary>高度轴采样高度（米，与 Data 的高度维一一对应）。</summary>
    public static readonly StyledProperty<double[]?> HeightsProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double[]?>(nameof(Heights), defaultValue: null);

    /// <summary>
    /// 绘图最小高度（米）。
    /// 未显式设置（保持默认 0）时，Y 轴范围跟随 Heights 数据的上下界；
    /// 设置为大于 0 的值后，将与数据范围求交集，用于限制显示的高度下限。
    /// </summary>
    public static readonly StyledProperty<double> HeightMinProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double>(nameof(HeightMin), 0.0);

    /// <summary>
    /// 绘图最大高度（米）。
    /// 未显式设置（保持默认 <see cref="DefaultHeightMax"/>）时，Y 轴范围跟随 Heights 数据的上下界；
    /// 设置为其它值后，将与数据范围求交集，用于限制显示的高度上限。
    /// </summary>
    public static readonly StyledProperty<double> HeightMaxProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double>(nameof(HeightMax), DefaultHeightMax);

    /// <summary>HeightMax 的默认值，用于判断该属性是否被显式设置。</summary>
    public const double DefaultHeightMax = 2000.0;

    /// <summary>色标下限。</summary>
    public static readonly StyledProperty<double> ValueMinProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double>(nameof(ValueMin), 0.0);

    /// <summary>色标上限。</summary>
    public static readonly StyledProperty<double> ValueMaxProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double>(nameof(ValueMax), 30.0);

    /// <summary>伪彩名称（Jet / Rainbow / Viridis / Hot / Cool / Turbo / Seismic）。</summary>
    public static readonly StyledProperty<string> PaletteNameProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, string>(nameof(PaletteName), "Jet");

    /// <summary>是否对色块做双线性插值（图1为插值后的平滑效果）。</summary>
    public static readonly StyledProperty<bool> InterpolateProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(Interpolate), true);

    /// <summary>是否显示右侧色标。</summary>
    public static readonly StyledProperty<bool> ShowColorBarProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(ShowColorBar), true);

    public static readonly StyledProperty<bool> CanEditColorLimitsProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(CanEditColorLimits), true);

    /// <summary>色标标题（显示在色条左侧，竖排）。</summary>
    public static readonly StyledProperty<string> ColorAxisTitleProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, string>(nameof(ColorAxisTitle), "距离");

    /// <summary>数值单位（显示在控件右上方）。</summary>
    public static readonly StyledProperty<string> UnitProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, string>(nameof(Unit), "m/s");

    /// <summary>Y 轴标题。</summary>
    public static readonly StyledProperty<string> YAxisTitleProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, string>(nameof(YAxisTitle), "距离");

    /// <summary>Y 轴刻度是否按 km 显示（图1：0.2km ~ 2.0km）。</summary>
    public static readonly StyledProperty<bool> HeightInKmProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(HeightInKm), true);

    /// <summary>时间轴刻度格式；为空时根据时间跨度自动选择。</summary>
    public static readonly StyledProperty<string> TimeAxisFormatProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, string>(nameof(TimeAxisFormat), "");

    // ========= 风羽叠加层（图2） =========

    /// <summary>风速数据 [时间索引][高度索引]，double.NaN = 无数据。</summary>
    public static readonly StyledProperty<double[][]?> WindSpeedDataProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double[][]?>(nameof(WindSpeedData), defaultValue: null);

    /// <summary>风向数据 [时间索引][高度索引]（度，0 = 北，顺时针）。</summary>
    public static readonly StyledProperty<double[][]?> WindDirectionDataProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double[][]?>(nameof(WindDirectionData), defaultValue: null);

    /// <summary>是否在伪彩图上叠加风羽。</summary>
    public static readonly StyledProperty<bool> ShowWindBarbsProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(ShowWindBarbs), false);

    /// <summary>风羽基准长度（像素）。</summary>
    public static readonly StyledProperty<double> BarbLengthProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double>(nameof(BarbLength), 20.0);

    /// <summary>风羽高度抽稀间隔（每 N 个高度层绘制一次）。</summary>
    public static readonly StyledProperty<int> BarbHeightSkipProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, int>(nameof(BarbHeightSkip), 1);

    /// <summary>风羽时间抽稀间隔（每 N 个时刻绘制一次）。</summary>
    public static readonly StyledProperty<int> BarbTimeSkipProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, int>(nameof(BarbTimeSkip), 1);

    // ========= 伪彩图显隐 =========

    /// <summary>是否显示伪彩背景（false 时只画风羽，图1 效果）。</summary>
    public static readonly StyledProperty<bool> ShowHeatMapProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(ShowHeatMap), true);

    public static readonly StyledProperty<double> SelectedProfileHeightProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, double>(nameof(SelectedProfileHeight), double.NaN,
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowHorizontalProfileProperty =
        AvaloniaProperty.Register<TimeHeightHeatMapControl, bool>(nameof(ShowHorizontalProfile), false);

    // ========= CLR 包装 =========

    /// <summary>伪彩数据 [时间索引][高度索引]，double.NaN = 无数据。</summary>
    public double[][]? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    /// <summary>时间轴采样时间。</summary>
    public DateTime[]? Times
    {
        get => GetValue(TimesProperty);
        set => SetValue(TimesProperty, value);
    }

    /// <summary>高度轴采样高度（米）。</summary>
    public double[]? Heights
    {
        get => GetValue(HeightsProperty);
        set => SetValue(HeightsProperty, value);
    }

    public double HeightMin
    {
        get => GetValue(HeightMinProperty);
        set => SetValue(HeightMinProperty, value);
    }

    public double HeightMax
    {
        get => GetValue(HeightMaxProperty);
        set => SetValue(HeightMaxProperty, value);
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

    public bool Interpolate
    {
        get => GetValue(InterpolateProperty);
        set => SetValue(InterpolateProperty, value);
    }

    public bool ShowColorBar
    {
        get => GetValue(ShowColorBarProperty);
        set => SetValue(ShowColorBarProperty, value);
    }

    public bool CanEditColorLimits
    {
        get => GetValue(CanEditColorLimitsProperty);
        set => SetValue(CanEditColorLimitsProperty, value);
    }

    public string ColorAxisTitle
    {
        get => GetValue(ColorAxisTitleProperty);
        set => SetValue(ColorAxisTitleProperty, value);
    }

    public string Unit
    {
        get => GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public string YAxisTitle
    {
        get => GetValue(YAxisTitleProperty);
        set => SetValue(YAxisTitleProperty, value);
    }

    public bool HeightInKm
    {
        get => GetValue(HeightInKmProperty);
        set => SetValue(HeightInKmProperty, value);
    }

    public string TimeAxisFormat
    {
        get => GetValue(TimeAxisFormatProperty);
        set => SetValue(TimeAxisFormatProperty, value);
    }

    public double[][]? WindSpeedData
    {
        get => GetValue(WindSpeedDataProperty);
        set => SetValue(WindSpeedDataProperty, value);
    }

    public double[][]? WindDirectionData
    {
        get => GetValue(WindDirectionDataProperty);
        set => SetValue(WindDirectionDataProperty, value);
    }

    public bool ShowWindBarbs
    {
        get => GetValue(ShowWindBarbsProperty);
        set => SetValue(ShowWindBarbsProperty, value);
    }

    public double BarbLength
    {
        get => GetValue(BarbLengthProperty);
        set => SetValue(BarbLengthProperty, value);
    }

    public int BarbHeightSkip
    {
        get => GetValue(BarbHeightSkipProperty);
        set => SetValue(BarbHeightSkipProperty, value);
    }

    public int BarbTimeSkip
    {
        get => GetValue(BarbTimeSkipProperty);
        set => SetValue(BarbTimeSkipProperty, value);
    }

    /// <summary>是否显示伪彩背景（false 时只画风羽）。</summary>
    public bool ShowHeatMap
    {
        get => GetValue(ShowHeatMapProperty);
        set => SetValue(ShowHeatMapProperty, value);
    }

    public double SelectedProfileHeight
    {
        get => GetValue(SelectedProfileHeightProperty);
        set => SetValue(SelectedProfileHeightProperty, value);
    }

    public bool ShowHorizontalProfile
    {
        get => GetValue(ShowHorizontalProfileProperty);
        set => SetValue(ShowHorizontalProfileProperty, value);
    }

    // ========= OxyPlot 内部模型 =========

    private readonly PlotModel _plotModel;
    private readonly HeatMapSeries _heatMap;
    private readonly List<HeatMapSeries> _additionalHeatMaps = new();
    private readonly DateTimeAxis _xAxis;
    private readonly LinearAxis _yAxis;
    private readonly LinearColorAxis _colorAxis;
    private RangeColorAxis? _verticalWindColorAxis;

    /// <summary>风羽叠加层 Series（图2）。</summary>
    private readonly TimeHeightWindBarbSeries _windBarbs;

    /// <summary>当前廓线对应时刻的高亮标记线（单击后显示）。</summary>
    private readonly LineSeries _cursorLine;
    private readonly LineSeries _horizontalProfileCursor;

    /// <summary>廓线图内部模型。</summary>
    private readonly PlotModel _profileModel;
    /// <summary>廓线 Y 轴（高度，与主图 Y 轴同步）。</summary>
    private readonly LinearAxis _profileYAxis;
    /// <summary>廓线 X 轴（数值，自动范围）。</summary>
    private readonly LinearAxis _profileXAxis;
    /// <summary>廓线数据线。</summary>
    private readonly LineSeries _profileLine;

    /// <summary>默认视图（未缩放前）的轴范围，用于"默认视图"菜单复位。</summary>
    private double _defaultXMin, _defaultXMax, _defaultYMin, _defaultYMax;

    /// <summary>
    /// 与当前热力网格高度维严格对齐的高度数组（Heights 截断到网格实际行数）。
    /// 风羽叠加层复用此数组，保证两者逐格对齐。null 表示尚未加载有效数据。
    /// </summary>
    private double[]? _alignedHeights;

    /// <summary>当前是否已加载有效伪彩数据（供 ShowHeatMap 显隐判定）。</summary>
    private bool _hasData;
    private bool _editingColorMaximum;

    /// <summary>给 PlotView 绑定用的 PlotModel。</summary>
    public PlotModel Model => _plotModel;

    static TimeHeightHeatMapControl()
    {
        DataProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());
        TimesProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());
        HeightsProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());
        HeightMinProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());
        HeightMaxProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());
        ValueMinProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshValueRange());
        ValueMaxProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshValueRange());
        PaletteNameProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshPalette());
        InterpolateProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());
        ShowColorBarProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshColorAxis());
        CanEditColorLimitsProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshColorLimitButtons());
        ColorAxisTitleProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshColorAxis());
        UnitProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshUnitText());
        YAxisTitleProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshYAxisStyle());
        HeightInKmProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshYAxisStyle());
        TimeAxisFormatProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshData());

        // 风羽相关属性变化时重绘
        WindSpeedDataProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshWindBarbs());
        WindDirectionDataProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshWindBarbs());
        ShowWindBarbsProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshWindBarbs());
        BarbLengthProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshWindBarbs());
        BarbHeightSkipProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshWindBarbs());
        BarbTimeSkipProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshWindBarbs());

        // 伪彩背景显隐
        ShowHeatMapProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshHeatMapVisibility());
        SelectedProfileHeightProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshHorizontalProfileCursor());
        ShowHorizontalProfileProperty.Changed.AddClassHandler<TimeHeightHeatMapControl>((x, _) => x.RefreshHorizontalProfileCursor());
    }

    /// <summary>根据 ShowHeatMap 切换伪彩背景与色标显隐。</summary>
    private void RefreshHeatMapVisibility()
    {
        if (_heatMap != null)
            _heatMap.IsVisible = ShowHeatMap && _hasData;
        foreach (var heatMap in _additionalHeatMaps)
            heatMap.IsVisible = ShowHeatMap && _hasData;

        // 伪彩隐藏时色标无意义，一并隐藏
        if (_colorAxis != null)
            _colorAxis.IsAxisVisible = ShowColorBar && ShowHeatMap;
        if (_verticalWindColorAxis != null)
            _verticalWindColorAxis.IsAxisVisible = false;
        if (VerticalWindColorBar != null)
            VerticalWindColorBar.IsVisible = PaletteName == "VerticalWindSpeed" && ShowColorBar && ShowHeatMap;

        RefreshColorLimitButtons();

        _plotModel.InvalidatePlot(true);
    }

    public TimeHeightHeatMapControl()
    {
        InitializeComponent();
        // 不设 DataContext = this：外部 Data="{Binding ...}" 依赖继承的 DataContext

        _plotModel = new PlotModel
        {
            Background = OxyColors.Transparent,
            PlotAreaBackground = OxyColors.Transparent,
            Padding = new OxyThickness(50, 8, 8, 24),
            Title = null!,
            TitlePadding = 0
        };

        _xAxis = new DateTimeAxis
        {
            Position = AxisPosition.Bottom,
            Key = "thx",
            StringFormat = "HH:mm",
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None
        };

        _yAxis = new LinearAxis
        {
            Position = AxisPosition.Left,
            Key = "thy",
            Minimum = HeightMin,
            Maximum = HeightMax,
            Title = YAxisTitle,
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None
        };

        _colorAxis = new LinearColorAxis
        {
            Position = AxisPosition.Right,
            Key = "thcolor",
            Minimum = ValueMin,
            Maximum = ValueMax,
            IsAxisVisible = ShowColorBar,
            Title = ColorAxisTitle,
            InvalidNumberColor = OxyColors.Transparent
        };

        _heatMap = new HeatMapSeries
        {
            XAxisKey = "thx",
            YAxisKey = "thy",
            ColorAxisKey = "thcolor",
            X0 = 0,
            X1 = 1,
            Y0 = HeightMin,
            Y1 = HeightMax,
            Interpolate = Interpolate,
            Background = OxyColors.Transparent,
            IsVisible = false,
            // 悬停拾取内容：时间 + 高度 + 数值
            // 注意：必须使用索引占位符 {n}，不能用属性占位符 {x}/{y}
            // HeatMapSeries 传 item=null，StringHelper 对属性占位符会空引用
            TrackerFormatString = "时间: {2:yyyy-MM-dd HH:mm:ss}\n高度: {4:0.0} m\n值: {6:0.00}",
            Data = new double[2, 2]
        };

        _plotModel.Axes.Add(_xAxis);
        _plotModel.Axes.Add(_yAxis);
        _plotModel.Axes.Add(_colorAxis);
        _plotModel.Series.Add(_heatMap);

        // ========= 风羽叠加层（绘制在伪彩图之上） =========
        _windBarbs = new TimeHeightWindBarbSeries
        {
            XAxisKey = _xAxis.Key,
            YAxisKey = _yAxis.Key,
            IsVisible = false
        };
        _plotModel.Series.Add(_windBarbs);

        // ========= 廓线位置高亮标记线（最后加入 → 绘制在最上层） =========
        _cursorLine = new LineSeries
        {
            XAxisKey = _xAxis.Key,
            YAxisKey = _yAxis.Key,
            Color = OxyColors.Orange,
            StrokeThickness = 2,
            IsVisible = false,
            RenderInLegend = false,
            // 标记线不参与拾取
            TrackerKey = null
        };
        _plotModel.Series.Add(_cursorLine);

        _horizontalProfileCursor = new LineSeries
        {
            XAxisKey = _xAxis.Key, YAxisKey = _yAxis.Key,
            Color = OxyColors.Orange, StrokeThickness = 2, 
            IsVisible = false, RenderInLegend = false, TrackerKey = null
        };
        _plotModel.Series.Add(_horizontalProfileCursor);

        // ========= 廓线图初始化（必须在 Refresh*() 调用之前，否则 RefreshYAxisStyle/RefreshUnitText 会空引用） =========
        _profileModel = new PlotModel
        {
            Background = OxyColors.Transparent,
            PlotAreaBackground = OxyColors.Transparent,
            Padding = new OxyThickness(8, 8, 8, 24),
            Title = null!,
            TitlePadding = 0
        };

        _profileYAxis = new LinearAxis
        {
            Position = AxisPosition.Left,
            Minimum = HeightMin,
            Maximum = HeightMax,
            Title = YAxisTitle,
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.None,
            LabelFormatter = FormatHeight
        };

        _profileXAxis = new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Title = Unit,
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.None
        };

        _profileLine = new LineSeries
        {
            Color = OxyColor.FromRgb(0x41, 0xF5, 0xE0),
            StrokeThickness = 2,
            MarkerType = MarkerType.Circle,
            MarkerSize = 3,
            MarkerStroke = OxyColor.FromRgb(0x41, 0xF5, 0xE0),
            // 廓线图悬停拾取内容：高度 + 该高度的风速值
            // 同样必须用索引占位符；LineSeries 传 result.Item 时 item 也可能是 null
            TrackerFormatString = "{3}: {4:0.0} m\n{1}: {2:0.00} m/s"
        };

        _profileModel.Axes.Add(_profileYAxis);
        _profileModel.Axes.Add(_profileXAxis);
        _profileModel.Series.Add(_profileLine);

        RefreshPalette();
        RefreshValueRange();
        RefreshColorAxis();
        RefreshYAxisStyle();
        RefreshUnitText();
        RefreshWindBarbs();

        Plot.Model = _plotModel;
        ProfilePlot.Model = _profileModel;

        // 平移交互改为左键拖动，右键留给右键菜单
        Plot.Controller = new LeftButtonPlotController();
        ProfilePlot.Controller = new LeftButtonPlotController();

        // 单击同一位置同步选择时间和高度；拖动仍用于平移。
        Plot.Tapped += Plot_TappedForProfiles;

        // 注册快捷键（MenuItem.HotKey 只负责显示，必须用 KeyBinding 才会真正触发）
        RegisterHotKeys();
    }

    /// <summary>注册 Home / F11 / Ctrl+S / F1 快捷键。</summary>
    private void RegisterHotKeys()
    {
        void Add(Key key, KeyModifiers modifiers, Action action)
        {
            KeyBindings.Add(new KeyBinding
            {
                Gesture = new KeyGesture(key, modifiers),
                Command = new RelayCommand(action)
            });
        }

        Add(Key.Home, KeyModifiers.None, () => OnResetViewClick(this, null!));
        Add(Key.F11, KeyModifiers.None, () => OnCopyScreenshotClick(this, null!));
        Add(Key.S, KeyModifiers.Control, () => OnSaveScreenshotClick(this, null!));
        Add(Key.F1, KeyModifiers.None, () => OnHelpClick(this, null!));
    }

    /// <summary>轻量命令实现，供 KeyBinding 使用。</summary>
    private sealed class RelayCommand : System.Windows.Input.ICommand
    {
        private readonly Action _action;
        public RelayCommand(Action action) => _action = action;
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _action();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // 附加到视觉树后再绑一次并强制重绘
        Plot.Model = _plotModel;
        ProfilePlot.Model = _profileModel;
        RefreshData();
    }

    // ========= 属性变更处理 =========

    private void RefreshPalette()
    {
        if (PaletteName == "VerticalWindSpeed")
        {
            _verticalWindColorAxis ??= CreateVerticalWindColorAxis();
            _verticalWindColorAxis.IsAxisVisible = false;
            _verticalWindColorAxis.Title = ColorAxisTitle;
            _plotModel.Axes.Remove(_colorAxis);
            if (!_plotModel.Axes.Contains(_verticalWindColorAxis)) _plotModel.Axes.Add(_verticalWindColorAxis);
            VerticalWindColorBar.IsVisible = ShowColorBar && ShowHeatMap;
            UnitText.IsVisible = false;
            RefreshColorLimitButtons();
            _plotModel.InvalidatePlot(true);
            return;
        }
        if (_verticalWindColorAxis != null) _plotModel.Axes.Remove(_verticalWindColorAxis);
        if (!_plotModel.Axes.Contains(_colorAxis)) _plotModel.Axes.Add(_colorAxis);
        VerticalWindColorBar.IsVisible = false;
        UnitText.IsVisible = true;
        var colors = PaletteName == "WindDirection"
            ? CreateWindDirectionPalette()
            : Colormaps.ColorMap.Create(PaletteName).ToOxyPalette(256);
        _colorAxis.Palette = new OxyPalette(colors);
        _colorAxis.LowColor = colors[0];
        _colorAxis.HighColor = colors[colors.Length - 1];
        RefreshColorLimitButtons();
        _plotModel.InvalidatePlot(true);
    }

    private static RangeColorAxis CreateVerticalWindColorAxis()
    {
        return VerticalWindSpeedPalette.CreateDataAxis();
    }

    private static OxyColor[] CreateWindDirectionPalette()
    {
        OxyColor[] stops = [OxyColors.Red, OxyColors.Yellow, OxyColor.FromRgb(3, 255, 8),
            OxyColor.FromRgb(0, 255, 251), OxyColors.Blue, OxyColor.FromRgb(255, 0, 210),
            OxyColor.FromRgb(255, 15, 36)];
        const int stepsPerSegment = 42;
        var colors = new OxyColor[(stops.Length - 1) * stepsPerSegment + 1];
        for (var segment = 0; segment < stops.Length - 1; segment++)
        {
            var from = stops[segment];
            var to = stops[segment + 1];
            for (var step = 0; step < stepsPerSegment; step++)
            {
                var ratio = (double)step / stepsPerSegment;
                colors[segment * stepsPerSegment + step] = OxyColor.FromRgb(
                    (byte)(from.R + (to.R - from.R) * ratio),
                    (byte)(from.G + (to.G - from.G) * ratio),
                    (byte)(from.B + (to.B - from.B) * ratio));
            }
        }
        colors[^1] = stops[^1];
        return colors;
    }

    private void RefreshValueRange()
    {
        _colorAxis.Minimum = ValueMin;
        _colorAxis.Maximum = ValueMax > ValueMin ? ValueMax : ValueMin + 1;
        RefreshColorLimitButtons();
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshColorAxis()
    {
        // 伪彩隐藏时色标无意义，一并隐藏
        _colorAxis.IsAxisVisible = ShowColorBar && ShowHeatMap;
        _colorAxis.Title = ColorAxisTitle;
        if (_verticalWindColorAxis != null)
        {
            _verticalWindColorAxis.IsAxisVisible = false;
            _verticalWindColorAxis.Title = ColorAxisTitle;
        }
        VerticalWindColorBar.IsVisible = PaletteName == "VerticalWindSpeed" && ShowColorBar && ShowHeatMap;
        RefreshColorLimitButtons();
        _plotModel.InvalidatePlot(true);
    }

    private void RefreshColorLimitButtons()
    {
        if (ColorLimitButtons == null) return;
        ColorLimitButtons.IsVisible = CanEditColorLimits && PaletteName != "VerticalWindSpeed" && ShowColorBar && ShowHeatMap;
        if (!ColorLimitButtons.IsVisible) ColorLimitEditor.IsVisible = false;
        ColorMinimumButton.Content = ValueMin.ToString("G", CultureInfo.CurrentCulture);
        ColorMaximumButton.Content = ValueMax.ToString("G", CultureInfo.CurrentCulture);
    }

    private void OnColorMinimumClick(object? sender, RoutedEventArgs e) => BeginColorLimitEdit(false);
    private void OnColorMaximumClick(object? sender, RoutedEventArgs e) => BeginColorLimitEdit(true);

    private void BeginColorLimitEdit(bool maximum)
    {
        _editingColorMaximum = maximum;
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
            !double.IsFinite(value) || (_editingColorMaximum ? value <= ValueMin : value >= ValueMax))
        {
            ColorLimitError.Text = "请输入有效数字，且上限必须大于下限。";
            return;
        }
        if (_editingColorMaximum) SetCurrentValue(ValueMaxProperty, value);
        else SetCurrentValue(ValueMinProperty, value);
        ColorLimitEditor.IsVisible = false;
        RefreshColorLimitButtons();
        RefreshData();
        _plotModel.InvalidatePlot(true);
    }

    private void OnColorLimitCancel(object? sender, RoutedEventArgs e) => ColorLimitEditor.IsVisible = false;

    private void OnColorLimitKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { OnColorLimitConfirm(sender, e); e.Handled = true; }
        else if (e.Key == Key.Escape) { ColorLimitEditor.IsVisible = false; e.Handled = true; }
    }

    private void RefreshUnitText()
    {
        UnitText.Text = Unit;
    }

    /// <summary>
    /// 刷新风羽叠加层：显隐、风速/风向数据、时间与高度轴、羽片尺寸与抽稀。
    /// 风羽数据缺省时退化为使用伪彩数据（风速）与默认 90° 风向。
    /// </summary>
    private void RefreshWindBarbs()
    {
        if (_windBarbs == null) return;

        var speeds = WindSpeedData ?? Data;
        var dirs = WindDirectionData;
        var times = Times;

        _windBarbs.SpeedData = speeds;
        _windBarbs.DirectionData = dirs;
        _windBarbs.Times = times;

        // 高度轴直接复用 RefreshData 缓存的、与热力网格逐格对齐的高度数组
        _windBarbs.Heights = _alignedHeights ?? Heights;

        _windBarbs.BarbLength = BarbLength;
        _windBarbs.BarbThickness = 1.0;
        _windBarbs.HeightSkip = Math.Max(1, BarbHeightSkip);
        _windBarbs.TimeSkip = Math.Max(1, BarbTimeSkip);

        // 高度范围限制：范围外的风羽不绘制（与伪彩裁剪保持一致）
        bool hasRange = HasExplicitHeightRange();
        _windBarbs.HeightMin = hasRange ? HeightMin : double.NegativeInfinity;
        _windBarbs.HeightMax = hasRange ? HeightMax : double.PositiveInfinity;

        // 无风向数据时不绘制（避免全部按默认方向渲染出误导性风羽）
        _windBarbs.IsVisible = ShowWindBarbs && speeds != null && dirs != null && _windBarbs.Heights != null;

        // 色标跟随风羽显隐
        if (BarbColorBar != null)
            BarbColorBar.IsVisible = _windBarbs.IsVisible;

        _plotModel.InvalidatePlot(true);
    }

    private void RefreshYAxisStyle()
    {
        _yAxis.Title = YAxisTitle;
        _yAxis.LabelFormatter = FormatHeight;
        if (_profileYAxis != null)
        {
            _profileYAxis.Title = YAxisTitle;
            _profileYAxis.LabelFormatter = FormatHeight;
        }
        _plotModel.InvalidatePlot(true);
        _profileModel?.InvalidatePlot(true);
    }

    /// <summary>Y 轴刻度：高度按 km 显示（0.2km ~ 2.0km），或按 m 显示。</summary>
    private string FormatHeight(double value)
    {
        if (!HeightInKm) return value.ToString("F0", CultureInfo.InvariantCulture);
        return (value / 1000.0).ToString("F1", CultureInfo.InvariantCulture) + "km";
    }

    // ========= 数据刷新 =========

    /// <summary>
    /// 把 Data/Times/Heights 转成 HeatMapSeries 需要的 [时间, 高度] 网格，
    /// 并同步 X（时间）/Y（高度）轴范围与刻度格式。
    /// </summary>
    private void RefreshData()
    {
        foreach (var old in _additionalHeatMaps) _plotModel.Series.Remove(old);
        _additionalHeatMaps.Clear();
        var data = Data;
        var times = Times;

        // 数据已变化：清除旧的廓线标记线与廓线曲线
        ClearCursorLine();

        if (data == null || data.Length == 0 || times == null || times.Length == 0)
        {
            _hasData = false;
            _heatMap.IsVisible = false;
            RefreshHorizontalProfileCursor();
            _plotModel.InvalidatePlot(true);
            return;
        }

        int timeCount = Math.Min(data.Length, times.Length);

        // 取所有时间行中最小的高度长度，避免越界
        int heightCount = int.MaxValue;
        for (int i = 0; i < timeCount; i++)
        {
            if (data[i] != null)
                heightCount = Math.Min(heightCount, data[i].Length);
        }
        if (heightCount == int.MaxValue || heightCount == 0)
        {
            _hasData = false;
            _heatMap.IsVisible = false;
            _plotModel.InvalidatePlot(true);
            return;
        }

        // HeatMapSeries 使用中心坐标时，任一维只有一个单元会在计算像素尺寸时除以 0，
        // 最终向 Avalonia 传入 Infinity 宽度/高度。仅扩展渲染矩阵并复制边界值，
        // Times/Heights 仍保留真实数据，避免改变查询和风羽定位语义。
        int renderTimeCount = Math.Max(2, timeCount);
        int renderHeightCount = Math.Max(2, heightCount);
        var grid = new double[renderTimeCount, renderHeightCount];
        for (int i = 0; i < renderTimeCount; i++)
        {
            var row = data[Math.Min(i, timeCount - 1)];
            for (int j = 0; j < renderHeightCount; j++)
            {
                int sourceHeightIndex = Math.Min(j, heightCount - 1);
                grid[i, j] = row == null ? double.NaN : row[sourceHeightIndex];
            }
        }

        // ---- X 轴：时间范围（每个采样列以采样时刻为中心，外扩半个采样间隔） ----
        double stepSeconds = GetTimeStepSeconds(times, timeCount);
        DateTime tStart = times[0];
        DateTime tEnd = times[timeCount - 1];
        if (tEnd <= tStart) tEnd = tStart.AddSeconds(stepSeconds);

        double x0 = DateTimeAxis.ToDouble(tStart.AddSeconds(-stepSeconds / 2));
        double x1 = DateTimeAxis.ToDouble(tEnd.AddSeconds(stepSeconds / 2));

        // ---- Y 轴：数据坐标范围与显示窗口必须分离 ----
        // 热力图始终保持 Heights 对应的原始高度坐标；HeightMin/HeightMax 只调整轴窗口。
        // 如果把完整矩阵重新映射到显示窗口，缩小上限时会把全部高度层压缩到低空区域。
        double dataY0 = HeightMin;
        double dataY1 = HeightMax;
        double viewY0 = HeightMin;
        double viewY1 = HeightMax;
        var heights = Heights;

        bool hasHeightRange = HasExplicitHeightRange();

        if (heights != null && heights.Length > 0)
        {
            int last = Math.Min(heightCount, heights.Length) - 1;
            double dataMin = Math.Min(heights[0], heights[last]);
            double dataMax = Math.Max(heights[0], heights[last]);
            if (dataMax <= dataMin) dataMax = dataMin + 1;
            dataY0 = dataMin;
            dataY1 = dataMax;

            if (hasHeightRange)
            {
                viewY0 = Math.Min(HeightMin, HeightMax);
                viewY1 = Math.Max(HeightMin, HeightMax);
            }
            else
            {
                viewY0 = dataMin;
                viewY1 = dataMax;
            }

            // 缓存与网格对齐的高度数组，供风羽叠加层复用
            if (last + 1 >= heights.Length)
            {
                _alignedHeights = heights;
            }
            else
            {
                var aligned = new double[last + 1];
                Array.Copy(heights, aligned, last + 1);
                _alignedHeights = aligned;
            }
        }
        else
        {
            _alignedHeights = null;
        }
        if (dataY1 <= dataY0) dataY1 = dataY0 + 1;
        if (viewY1 <= viewY0) viewY1 = viewY0 + 1;

        _heatMap.Data = grid;
        _heatMap.X0 = x0;
        _heatMap.X1 = x1;
        _heatMap.Y0 = dataY0;
        _heatMap.Y1 = dataY1;
        _heatMap.Interpolate = Interpolate;
        // 不把长时间断档当作相邻数据列连接；每个连续段独立使用真实时间坐标。
        var segments = new List<(int Start, int End)>();
        var segmentStart = 0;
        for (var i = 1; i < timeCount; i++)
        {
            if ((times[i] - times[i - 1]).TotalSeconds > 1800)
            {
                segments.Add((segmentStart, i));
                segmentStart = i;
            }
        }
        segments.Add((segmentStart, timeCount));
        if (segments.Count > 1)
        {
            for (var segmentIndex = 0; segmentIndex < segments.Count; segmentIndex++)
            {
                var (first, end) = segments[segmentIndex];
                var count = end - first;
                var sectionTimes = new DateTime[count];
                Array.Copy(times, first, sectionTimes, 0, count);
                var step = GetTimeStepSeconds(sectionTimes, count);
                var sectionData = new double[Math.Max(2, count), renderHeightCount];
                for (var i = 0; i < sectionData.GetLength(0); i++)
                    for (var j = 0; j < renderHeightCount; j++)
                        sectionData[i, j] = grid[first + Math.Min(i, count - 1), j];
                var section = segmentIndex == 0 ? _heatMap : new HeatMapSeries
                {
                    XAxisKey = _heatMap.XAxisKey, YAxisKey = _heatMap.YAxisKey,
                    ColorAxisKey = _heatMap.ColorAxisKey, CoordinateDefinition = _heatMap.CoordinateDefinition,
                    TrackerFormatString = _heatMap.TrackerFormatString
                };
                section.Data = sectionData;
                section.X0 = DateTimeAxis.ToDouble(sectionTimes[0].AddSeconds(-step / 2));
                section.X1 = DateTimeAxis.ToDouble(sectionTimes[^1].AddSeconds(step / 2));
                section.Y0 = dataY0;
                section.Y1 = dataY1;
                section.Interpolate = Interpolate;
                section.IsVisible = ShowHeatMap;
                if (segmentIndex > 0)
                {
                    _additionalHeatMaps.Add(section);
                    _plotModel.Series.Insert(segmentIndex, section);
                }
            }
        }
        _hasData = true;
        _heatMap.IsVisible = ShowHeatMap;

        _xAxis.Minimum = x0;
        _xAxis.Maximum = x1;
        _yAxis.Minimum = viewY0;
        _yAxis.Maximum = viewY1;

        // 记录默认视图范围（供"默认视图"菜单复位）
        _defaultXMin = x0; _defaultXMax = x1;
        _defaultYMin = viewY0; _defaultYMax = viewY1;
        RefreshHorizontalProfileCursor();

        // 廓线 Y 轴同步高度范围
        if (_profileYAxis != null)
        {
            _profileYAxis.Minimum = viewY0;
            _profileYAxis.Maximum = viewY1;
        }

        // 刻度格式：未显式指定时按时间跨度自动选择
        var span = tEnd - tStart;
        _xAxis.StringFormat = string.IsNullOrWhiteSpace(TimeAxisFormat)
            ? GetAutoTimeFormat(span)
            : TimeAxisFormat;

        // X 轴标题显示日期（图1：时间刻度下方居中显示日期）
        _xAxis.Title = tStart.Date == tEnd.Date
            ? tStart.ToString("yyyy年M月d日", CultureInfo.InvariantCulture)
            : $"{tStart:yyyy年M月d日} ~ {tEnd:yyyy年M月d日}";

        // 风羽叠加层同步时间与高度轴
        RefreshWindBarbs();

        _plotModel.InvalidatePlot(true);
    }

    /// <summary>取相邻采样时间的最小正间隔（秒），无法获取时按 60 秒处理。</summary>
    private static double GetTimeStepSeconds(DateTime[] times, int count)
    {
        double min = double.MaxValue;
        for (int i = 1; i < count; i++)
        {
            double diff = (times[i] - times[i - 1]).TotalSeconds;
            if (diff > 0 && diff < min) min = diff;
        }
        return min == double.MaxValue ? 60 : min;
    }

    /// <summary>
    /// 是否显式设置了绘图高度范围。
    /// 未设置时（等于默认值 0 / 2000）表示"跟随数据自身高度范围"，由 Heights 决定。
    /// </summary>
    private bool HasExplicitHeightRange()
        => HeightMin > 0 || Math.Abs(HeightMax - DefaultHeightMax) > 1e-6;

    /// <summary>
    /// 根据时间跨度自动选择时间刻度格式。
    /// </summary>
    private static string GetAutoTimeFormat(TimeSpan span)
    {
        if (span.TotalHours <= 2) return "HH:mm:ss";
        if (span.TotalDays <= 1) return "HH:mm";
        if (span.TotalDays <= 7) return "MM-dd HH:mm";
        return "MM-dd";
    }

    // ========= 伪彩图单击 → 水平、垂直廓线 =========

    private void Plot_TappedForProfiles(object? sender, TappedEventArgs e)
    {
        if (!_hasData) return;
        var point = e.GetPosition(Plot);
        if (!_plotModel.PlotArea.Contains(point.X, point.Y)) return;
        DrawProfileAtScreenPoint(point);
        if (!ShowHorizontalProfile || Heights == null || Heights.Length == 0) return;
        var requestedHeight = _yAxis.InverseTransform(point.Y);
        var closest = double.NaN;
        var distance = double.PositiveInfinity;
        foreach (var height in Heights)
        {
            if (!double.IsFinite(height)) continue;
            var candidate = Math.Abs(height - requestedHeight);
            if (candidate < distance) { distance = candidate; closest = height; }
        }
        if (double.IsFinite(closest)) SetCurrentValue(SelectedProfileHeightProperty, closest);
    }

    private void RefreshHorizontalProfileCursor()
    {
        if (_horizontalProfileCursor == null) return;
        _horizontalProfileCursor.Points.Clear();
        _horizontalProfileCursor.IsVisible = ShowHorizontalProfile && _hasData && double.IsFinite(SelectedProfileHeight);
        if (_horizontalProfileCursor.IsVisible)
        {
            _horizontalProfileCursor.Points.Add(new DataPoint(_xAxis.Minimum, SelectedProfileHeight));
            _horizontalProfileCursor.Points.Add(new DataPoint(_xAxis.Maximum, SelectedProfileHeight));
        }
        _plotModel.InvalidatePlot(true);
    }

    /// <summary>
    /// 根据伪彩图上的屏幕坐标绘制该时间点的垂直廓线。
    /// </summary>
    private void DrawProfileAtScreenPoint(Avalonia.Point screenPoint)
    {
        var data = Data;
        var times = Times;
        var heights = Heights;
        if (data == null || times == null || data.Length == 0 || times.Length == 0) return;

        // 将 Avalonia 屏幕坐标传给 OxyPlot 的各轴做逆变换
        double sx = screenPoint.X;
        double sy = screenPoint.Y;

        // Axis.InverseTransform(double screenCoord) 返回对应数据坐标值
        double clickedTimeValue;
        try
        {
            clickedTimeValue = _xAxis.InverseTransform(sx);
        }
        catch
        {
            return;
        }

        // 边界检查
        if (clickedTimeValue < _xAxis.Minimum || clickedTimeValue > _xAxis.Maximum) return;

        // 找最近的时间索引
        int nearestIndex = FindNearestTimeIndex(times, clickedTimeValue);
        if (nearestIndex < 0 || nearestIndex >= data.Length) return;

        var row = data[nearestIndex];
        if (row == null || row.Length == 0) return;

        // 构造廓线点：X = 数值，Y = 高度
        // 高度来源：优先用 Heights，否则按高度轴范围均分
        int heightCount = row.Length;
        double hMin = _profileYAxis.Minimum;
        double hMax = _profileYAxis.Maximum;

        var points = new List<DataPoint>(heightCount);
        for (int j = 0; j < heightCount; j++)
        {
            double value = row[j];
            if (double.IsNaN(value)) continue;

            double h;
            if (heights != null && j < heights.Length)
                h = heights[j];
            else
                h = hMin + (hMax - hMin) * j / Math.Max(1, heightCount - 1);

            points.Add(new DataPoint(value, h));
        }

        _profileLine.ItemsSource = points;
        _profileLine.Title = times[nearestIndex].ToString("HH:mm:ss", CultureInfo.InvariantCulture);

        // 在伪彩图上高亮标出当前廓线对应的时刻
        ShowCursorLine(times[nearestIndex]);

        _profileModel.InvalidatePlot(true);
    }

    /// <summary>
    /// 在伪彩图上绘制一条黄色竖线，标示当前廓线所对应的时间位置。
    /// </summary>
    private void ShowCursorLine(DateTime time)
    {
        double x = DateTimeAxis.ToDouble(time);

        // 覆盖整个高度轴范围，保证竖线贯通绘图区
        double yBottom = _yAxis.Minimum;
        double yTop = _yAxis.Maximum;

        _cursorLine.Points.Clear();
        _cursorLine.Points.Add(new DataPoint(x, yBottom));
        _cursorLine.Points.Add(new DataPoint(x, yTop));
        _cursorLine.IsVisible = true;

        _plotModel.InvalidatePlot(true);
    }

    /// <summary>清除廓线位置标记线（数据刷新时调用，避免残留旧位置）。</summary>
    private void ClearCursorLine()
    {
        if (_cursorLine == null) return;

        _cursorLine.Points.Clear();
        _cursorLine.IsVisible = false;
    }

    /// <summary>
    /// 在时间数组中找到与给定 DateTimeAxis double 值最接近的索引。
    /// </summary>
    private static int FindNearestTimeIndex(DateTime[] times, double timeValue)
    {
        int bestIdx = -1;
        double bestDiff = double.MaxValue;
        for (int i = 0; i < times.Length; i++)
        {
            double v = DateTimeAxis.ToDouble(times[i]);
            double diff = Math.Abs(v - timeValue);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestIdx = i;
            }
        }
        return bestIdx;
    }

    // ========= 右键菜单 =========

    /// <summary>默认视图：把主图轴范围复位到数据初始范围。</summary>
    private void OnResetViewClick(object? sender, RoutedEventArgs e)
    {
        // OxyPlot 的缩放/平移会改写轴的 Minimum/Maximum，手动赋值不可靠，
        // 必须先走官方的 ResetAllAxes() 让轴回到数据初始范围
        Plot.ResetAllAxes();

        // ResetAllAxes 会清掉 RefreshData 中设置的 Minimum/Maximum，这里显式恢复
        if (_defaultXMax > _defaultXMin)
        {
            _xAxis.Minimum = _defaultXMin;
            _xAxis.Maximum = _defaultXMax;
        }
        if (_defaultYMax > _defaultYMin)
        {
            _yAxis.Minimum = _defaultYMin;
            _yAxis.Maximum = _defaultYMax;
        }

        _plotModel.InvalidatePlot(true);

        // 廓线图同样复位（先走官方 API，再恢复高度轴范围）
        ProfilePlot.ResetAllAxes();
        if (_profileYAxis != null && _defaultYMax > _defaultYMin)
        {
            _profileYAxis.Minimum = _defaultYMin;
            _profileYAxis.Maximum = _defaultYMax;
        }
        _profileModel?.InvalidatePlot(true);
    }

    /// <summary>拷贝截图：渲染整个控件到剪贴板。</summary>
    private async void OnCopyScreenshotClick(object? sender, RoutedEventArgs e)
    {
        var bmp = TryRenderControl();
        if (bmp == null) return;

        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard == null) return;

        try
        {
            // Avalonia 剪贴板通过 IDataObject 传递数据，用 PNG 编码的字节流作为标准格式
            using var ms = new MemoryStream();
            bmp.Save(ms);
            var png = ms.ToArray();

            var dataObject = new DataObject();
            // Avalonia 剪贴板通过 DataFormats 常量传递数据；位图以 PNG 字节流 + data URI 形式提供
            dataObject.Set("image/png", png);
            dataObject.Set(DataFormats.Text, $"data:image/png;base64,{Convert.ToBase64String(png)}");

            await clipboard.SetDataObjectAsync(dataObject);
        }
        catch
        {
            // 剪贴板不可用时静默忽略（如无 X11 剪贴板支持）
        }
    }

    /// <summary>保存截图：渲染整个控件并保存为 PNG。</summary>
    private async void OnSaveScreenshotClick(object? sender, RoutedEventArgs e)
    {
        var bmp = TryRenderControl();
        if (bmp == null) return;

        var top = TopLevel.GetTopLevel(this);
        if (top?.StorageProvider == null) return;

        try
        {
            var file = await top.StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
            {
                SuggestedFileName = $"伪彩图_{DateTime.Now:yyyyMMdd_HHmmss}.png",
                DefaultExtension = "png"
            });
            if (file == null) return;

            await using var stream = await file.OpenWriteAsync();
            bmp.Save(stream);
        }
        catch
        {
            // 用户取消或写入失败时忽略
        }
    }

    /// <summary>帮助：显示快捷键说明。</summary>
    private void OnHelpClick(object? sender, RoutedEventArgs e)
    {
        var msg = "快捷键说明：\n" +
                  "Home    默认视图\n" +
                  "F11     拷贝截图\n" +
                  "Ctrl+S  保存截图\n" +
                  "F1      帮助\n" +
                  "鼠标操作：\n" +
                  "左键拖动      平移伪彩图\n" +
                  "单击左键      查看对应时间的垂直廓线和高度的水平廓线\n" +
                  "Ctrl+左键拖动 框选放大\n" +
                  "滚轮          缩放（Shift+滚轮为精细缩放）\n" +
                  "右键          打开菜单";
        Console.WriteLine(msg);
    }

    /// <summary>把当前控件渲染为 PNG 位图；控件未布局时返回 null。</summary>
    private RenderTargetBitmap? TryRenderControl()
    {
        try
        {
            var width = (int)Math.Ceiling(Bounds.Width);
            var height = (int)Math.Ceiling(Bounds.Height);
            if (width <= 0 || height <= 0) return null;

            var rtb = new RenderTargetBitmap(
                new PixelSize(width, height),
                new Vector(96, 96));

            rtb.Render(this);
            return rtb;
        }
        catch
        {
            return null;
        }
    }
}
