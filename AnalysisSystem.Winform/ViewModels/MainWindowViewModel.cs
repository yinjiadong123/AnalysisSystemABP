using System.Collections.ObjectModel;
using System.Windows.Input;
using AnalysisSystem.Winform.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AnalysisSystem.Winform.ViewModels;

/// <summary>
/// 主窗口视图模型：工具栏状态 + 图表数据占位。
/// 所有后续实现的页面（任务列表/配置/参数）暂不参与本原型版。
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    // ============= 连接/状态栏 =============

    [ObservableProperty] private string _softwareVersion = "V1.1.0.25";
    [ObservableProperty] private string _currentMode = "DBS";
    [ObservableProperty] private bool _isConnected;

    // ============= 工具栏第一行 =============

    [ObservableProperty] private int _refreshCount = 51;
    [ObservableProperty] private bool _isRealtime = true;

    [ObservableProperty] private bool _isSingleView = true; // 单画面
    [ObservableProperty] private bool _isDualView;            // 双面面

    [ObservableProperty] private int _displayDistanceMin;
    [ObservableProperty] private int _displayDistanceMax = 2000;
    [ObservableProperty] private bool _integralEnabled;
    [ObservableProperty] private string _integralInterval = "1分钟";

    // ============= 工具栏第二行 =============

    [ObservableProperty] private string _monitorMode = "DBS";
    [ObservableProperty] private string _dataPresentation = "";
    [ObservableProperty] private string _dataSource = "EnLidarData 测风雷达 v2";
    [ObservableProperty] private bool _overlayWindBarbs = true;
    // 栅格矢量箭头独立控制，默认关闭；不与 PPI 风羽开关联动。
    [ObservableProperty] private bool _showGridDirectionArrows;

    public ObservableCollection<string> MonitorModes { get; } = new() { "DBS", "VAD", "FFT", "RHI" };
    public ObservableCollection<string> DataTypes { get; } = new() { "风场数据", "数据产品", "谱宽" };
    public ObservableCollection<string> OverlayModes { get; } = new() { "", "叠加风羽图" };

    [ObservableProperty] private string _selectedDataType = "风场数据";
    [ObservableProperty] private string _selectedDataType2 = "数据产品";
    [ObservableProperty] private string _selectedDataType3 = "谱宽";

    // ============= 图表（示例数据） =============

    /// <summary>主绘图区左上角显示的时间（示例）。</summary>
    [ObservableProperty] private string _chartMainTime = "0001年1月1日 00:00:00";
    /// <summary>右上次图的时间（示例）。</summary>
    [ObservableProperty] private string _chartTopRightTime = "0001年1月1日 00:00:00";
    /// <summary>底部风场图的时间（示例）。</summary>
    [ObservableProperty] private string _chartBottomTime = "0001年1月1日 00:00";

    // ============= PPI 扫描图数据 =============

    /// <summary>PPI 扫描图数据：[方位角 bin, 距离 bin]，double.NaN = 无数据。</summary>
    [ObservableProperty] private double[][]? _ppiData;
    [ObservableProperty] private int _ppiAzimuthBins = 60;
    [ObservableProperty] private double _ppiRangeMax = 2000;
    [ObservableProperty] private double _ppiRangeStep = 100;
    [ObservableProperty] private double _ppiValueMin;
    [ObservableProperty] private double _ppiValueMax = 30;
    [ObservableProperty] private bool _ppiShowGrid = true;
    [ObservableProperty] private bool _ppiAutoRotate = true;

    /// <summary>风羽风速数据（方形网格，m/s）。</summary>
    [ObservableProperty] private double[,]? _windSpeedData;
    /// <summary>风羽风向数据（方形网格，度）。</summary>
    [ObservableProperty] private double[,]? _windDirectionData;
    [ObservableProperty] private double _windGridCellSize = 30;
    [ObservableProperty] private double _windGridCellHeight = 30;

    // ============= 垂直伪彩图（时间 × 高度） =============

    /// <summary>垂直伪彩图数据：[时间索引][高度索引]，double.NaN = 无数据。</summary>
    [ObservableProperty] private double[][]? _timeHeightData;
    /// <summary>垂直伪彩图时间轴。</summary>
    [ObservableProperty] private DateTime[]? _timeHeightTimes;
    /// <summary>垂直伪彩图高度轴（米）。</summary>
    [ObservableProperty] private double[]? _timeHeightHeights;
    /// <summary>垂直伪彩图色标下限。</summary>
    [ObservableProperty] private double _timeHeightValueMin;
    /// <summary>垂直伪彩图色标上限。</summary>
    [ObservableProperty] private double _timeHeightValueMax = 30;
    /// <summary>伪彩图叠加风羽的水平风向：[时间索引][高度索引]（度，0 = 北）。</summary>
    [ObservableProperty] private double[][]? _timeHeightDirectionData;
    /// <summary>是否在伪彩图上叠加风羽。</summary>
    [ObservableProperty] private bool _showWindBarbs = true;

    // ============= 真实雷达数据 =============

    /// <summary>PPI 显示的径向数据类型。</summary>
    [ObservableProperty] private string _radialDataType = "径向速度";
    public ObservableCollection<string> RadialDataTypes { get; } = new() { "径向速度", "载噪比", "带宽" };

    /// <summary>数据加载状态提示。</summary>
    [ObservableProperty] private string _dataLoadStatus = "示例数据";

    /// <summary>当前加载的任务 ProcessId（加载真实数据后显示）。</summary>
    [ObservableProperty] private string _loadedProcessId = "";

    // ============= 命令（占位） =============

    public ICommand ConnectCommand { get; }
    public ICommand SettingsCommand { get; }
    public ICommand RefreshOnceCommand { get; }
    public ICommand OpenFileCommand { get; }
    public ICommand SaveDataCommand { get; }
    public ICommand BatchExportCommand { get; }
    public ICommand LoadRealDataCommand { get; }

    private readonly IAnalysisApiClient? _apiClient;
    /// <summary>缓存最近一次任务数据，切换径向数据类型时不必重新请求。</summary>
    private Application.Contracts.Dtos.WindyDetectionTaskDto? _lastTaskData;

    public MainWindowViewModel(IAnalysisApiClient? apiClient = null)
    {
        _apiClient = apiClient;

        ConnectCommand = new RelayCommand(() => IsConnected = !IsConnected);
        SettingsCommand = new RelayCommand(() => { /* TODO: 打开设置对话框 */ });
        RefreshOnceCommand = new RelayCommand(() => RefreshCount++);
        OpenFileCommand = new RelayCommand(() => { /* TODO */ });
        SaveDataCommand = new RelayCommand(() => { /* TODO */ });
        BatchExportCommand = new RelayCommand(() => { /* TODO */ });
        LoadRealDataCommand = new AsyncRelayCommand(LoadRealDataAsync);

        // 启动后加载真实 PPI 数据（最新任务 → product_data → 栅格化）
        _ = LoadRealDataAsync();

        // 生成模拟风羽数据（11×11 方形网格）
        (WindSpeedData, WindDirectionData) = GenerateMockWindBarbData(11);
    }

    /// <summary>
    /// 从后端加载最新任务的真实雷达数据，刷新 PPI 显示。
    /// 流程：最新任务 → api/v1/tasks/{processId}/data → 最新一条 WindyRawData.product_data
    /// → RadarDataAdapter 栅格化（-9999/999 → NaN）。
    /// </summary>
    private async Task LoadRealDataAsync()
    {
        if (_apiClient == null)
        {
            DataLoadStatus = "[ERR] API 客户端未配置";
            return;
        }

        try
        {
            DataLoadStatus = "① 获取任务列表…";

            // 缓存有效且只是切换数据类型时直接用缓存
            if (_lastTaskData == null)
            {
                var page = await _apiClient.GetTasksAsync(pageIndex: 1, pageSize: 1);
                DataLoadStatus = $"② 取任务列表 totalCount={page?.TotalCount ?? -1} items={page?.Items?.Count ?? -1}";
                var latest = page?.Items?.FirstOrDefault();
                if (latest == null)
                {
                    DataLoadStatus = "❌ 无可用任务";
                    return;
                }

                DataLoadStatus = $"③ 加载任务 {latest.ProcessId}…";
                _lastTaskData = await _apiClient.GetTaskDataAsync(latest.ProcessId);
                if (_lastTaskData == null)
                {
                    DataLoadStatus = $"❌ 任务 {latest.ProcessId} 返回 null";
                    return;
                }
                LoadedProcessId = latest.ProcessId;
                DataLoadStatus = $"④ 任务已载入, WindyRawDatas={_lastTaskData.WindyRawDatas?.Count ?? -1}";
            }

            // ==== PPI 模式：从最新一条有 product_data 的 WindyRawData 取基数据栅格化 ====
            if (string.Equals(_lastTaskData.DetectMode, "ppi", StringComparison.OrdinalIgnoreCase))
            {
                var raw = _lastTaskData.WindyRawDatas?
                    .OrderByDescending(r => r.detect_time)
                    .FirstOrDefault(r => !string.IsNullOrWhiteSpace(r.product_data));
                if (raw == null)
                {
                    DataLoadStatus = $"❌ PPI 无基数据（共 {_lastTaskData.WindyRawDatas?.Count ?? -1} 条）";
                    PpiData = null;
                    return;
                }
                DataLoadStatus = $"⑤ 取到 PPI 基数据 pd_len={raw.product_data.Length}";

                var kind = RadialDataType switch
                {
                    "载噪比" => RadarDataAdapter.RadialDataKind.Cnr,
                    "带宽" => RadarDataAdapter.RadialDataKind.BandWidth,
                    _ => RadarDataAdapter.RadialDataKind.RadialSpeed
                };

                var grid = RadarDataAdapter.ToPpiGrid(raw.product_data, kind);
                if (grid == null)
                {
                    DataLoadStatus = "❌ Adapter 返回 null";
                    PpiData = null;
                    return;
                }

                int azimuths = grid.Data.Length;
                int ranges = azimuths > 0 ? grid.Data[0].Length : 0;
                int validCells = 0;
                double valueMin = double.MaxValue, valueMax = double.MinValue;
                for (int i = 0; i < azimuths; i++)
                for (int j = 0; j < ranges; j++)
                {
                    double v = grid.Data[i][j];
                    if (double.IsNaN(v)) continue;
                    validCells++;
                    if (v < valueMin) valueMin = v;
                    if (v > valueMax) valueMax = v;
                }

                if (validCells > 0)
                {
                    if (kind == RadarDataAdapter.RadialDataKind.RadialSpeed && valueMin < 0)
                    {
                        double bound = Math.Max(Math.Abs(valueMin), Math.Abs(valueMax));
                        PpiValueMin = Math.Round(-bound, 1);
                        PpiValueMax = Math.Round(bound, 1);
                    }
                    else
                    {
                        PpiValueMin = Math.Round(valueMin, 1);
                        PpiValueMax = Math.Round(valueMax, 1);
                    }
                }

                PpiAutoRotate = false;
                PpiRangeMax = grid.RangeMax;
                PpiRangeStep = grid.RangeStep;
                PpiData = grid.Data;

                // 从 092 / 093 栅格产品（后端 HorizontalSpeed / HorizontalDirection）
                // 解析 PPI 方形风场栅格，供 PpiScanControl 叠加风羽 / WindScanGridControl 绘制
                var hws = RadarDataAdapter.ToPpiGrid2D(_lastTaskData.HorizontalSpeed,
                    _lastTaskData.PpiGridSizeX, _lastTaskData.PpiGridSizeY);
                var hwd = RadarDataAdapter.ToPpiGrid2D(_lastTaskData.HorizontalDirection,
                    _lastTaskData.PpiGridSizeX, _lastTaskData.PpiGridSizeY);
                WindGridCellSize = _lastTaskData.PpiGridXResolution > 0 ? _lastTaskData.PpiGridXResolution : 30;
                WindGridCellHeight = _lastTaskData.PpiGridYResolution > 0 ? _lastTaskData.PpiGridYResolution : WindGridCellSize;
                WindSpeedData = hws;
                WindDirectionData = hwd;

                DataLoadStatus = $"[PPI] {raw.detect_time:HH:mm:ss} | {azimuths}×{ranges} | {RadialDataType} | "
                    + $"风场 {_lastTaskData.PpiGridSizeX}×{_lastTaskData.PpiGridSizeY} "
                    + $"(风速:{(hws == null ? "缺失/无效" : "已载入")},风向:{(hwd == null ? "缺失/无效" : "已载入")})";
            }
            else
            {
                // ==== DBS / RHI 等非 PPI 模式：不渲染 PPI 极坐标图 ====
                PpiData = null;
                PpiValueMin = 0;
                PpiValueMax = 30;
                // 风场栅格也清掉，避免残留旧任务的 092/093 数据
                WindSpeedData = null;
                WindDirectionData = null;
                DataLoadStatus = $"⚠️ [{_lastTaskData.DetectMode}] 非 PPI 模式，跳过 PPI 渲染";
            }

            // ==== 垂直伪彩图：所有模式都尝试从抽稀后的水平风速时间序列填充 ====
            LoadTimeHeightFromTask();
        }
        catch (Exception ex)
        {
            _lastTaskData = null;
            DataLoadStatus = $"❌ 加载失败: {ex.GetType().Name}: {ex.Message}";
        }
    }

    /// <summary>用抽稀后的水平风速时间序列刷新垂直伪彩图（时间 × 高度）。</summary>
    private void LoadTimeHeightFromTask()
    {
        var th = RadarDataAdapter.ToTimeHeight(
            _lastTaskData?.HorizontalSpeedSeries,
            _lastTaskData?.HeightLevels,
            _lastTaskData?.HorizontalDirectionSeries);
        if (th == null)
        {
            TimeHeightData = null;
            TimeHeightDirectionData = null;
            return;
        }

        TimeHeightTimes = th.Times;
        TimeHeightHeights = th.Heights;
        TimeHeightData = th.Data;
        TimeHeightDirectionData = th.DirectionData;
        // 水平风速非负：色标 0 ~ 最大值
        TimeHeightValueMin = 0;
        TimeHeightValueMax = th.ValueMax <= 0 ? 30 : th.ValueMax;
        Console.WriteLine($"[ViewModel.LoadTimeHeightFromTask] {th.Times.Length} 帧 × {th.Heights.Length} 高度档, 有效={th.ValidCells}, 范围 0~{th.ValueMax}, 风向={(th.DirectionData != null ? "有" : "无")}");
    }

    /// <summary>切换径向数据类型时用缓存数据重绘。</summary>
    partial void OnRadialDataTypeChanged(string value)
    {
        if (_lastTaskData != null)
            _ = LoadRealDataAsync();
    }

    /// <summary>
    /// 生成模拟风羽数据：方形网格 [size, size]，中心 = 雷达位置。
    /// 风向沿方位旋转（模拟气旋式流场），风速随离中心距离增大。
    /// </summary>
    private static (double[,] speed, double[,] direction) GenerateMockWindBarbData(int size)
    {
        var rng = new Random(7);
        var speed = new double[size, size];
        var direction = new double[size, size];
        double center = (size + 1) / 2.0;

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                double dx = i - center;
                double dy = center - j;

                // 中心点无意义，设 NaN
                if (Math.Abs(dx) < 1e-6 && Math.Abs(dy) < 1e-6)
                {
                    speed[i, j] = double.NaN;
                    direction[i, j] = double.NaN;
                    continue;
                }

                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist > center - 0.5)
                {
                    // 网格外圈超出 PPI 半径，无数据
                    speed[i, j] = double.NaN;
                    direction[i, j] = double.NaN;
                    continue;
                }

                // 方位角（0=N，顺时针）
                double azimuth = Math.Atan2(dx, dy) * 180.0 / Math.PI;
                if (azimuth < 0) azimuth += 360;

                // 气旋式流场：风向 = 方位角 + 90°（切向）+ 少量噪声
                direction[i, j] = Math.Round((azimuth + 90 + rng.NextDouble() * 20 - 10) % 360, 1);
                // 风速随距离增大 2~14 m/s
                speed[i, j] = Math.Round(2 + dist / center * 12 + rng.NextDouble() * 2, 1);
            }
        }
        return (speed, direction);
    }

}
