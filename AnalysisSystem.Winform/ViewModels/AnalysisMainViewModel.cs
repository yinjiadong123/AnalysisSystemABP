using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Application.Contracts.Dtos;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace AnalysisSystem.Winform.ViewModels;

/// <summary>正式业务主窗体状态；与绘图控件测试宿主的 ViewModel 分离。</summary>
public partial class AnalysisMainViewModel : ObservableObject
{
    private static readonly string[] WindFieldProducts =
    [
        "水平风速", "水平风向", "垂直风速", "径向速度", "谱宽",
        "风切变", "湍流强度", "湍流动能耗散率", "湍流动能", "垂直阵风", "EDR"
    ];

    private static readonly string[] AerosolProducts =
    [
        "回波强度", "载噪比", "消光系数", "后向散射系数", "PM10", "PM2.5", "能见度"
    ];

    private readonly IAnalysisApiClient? _apiClient;
    private const int RefreshIntervalSeconds = 90;
    [ObservableProperty] private int _refreshSecondsRemaining = RefreshIntervalSeconds;

    public async Task AdvanceRefreshCountdownAsync()
    {
        if (IsHistory || _apiClient == null || IsBusy) return;
        if (RefreshSecondsRemaining > 1) { RefreshSecondsRemaining--; return; }
        RefreshSecondsRemaining = RefreshIntervalSeconds;
        await RefreshAsync();
    }
    private FilePathSettingsDto? _fileSettings;
    public FilePathSettingsDto? FileSettings => _fileSettings;

    public async Task LoadFileSettingsAsync()
    {
        if (_apiClient == null) return;
        _fileSettings = await _apiClient.GetFilePathSettingsAsync() ?? throw new InvalidOperationException("后端未返回文件配置。");
        DataSource = _fileSettings.RawDataDirectory;
    }

    public async Task SaveFileSettingsAsync(string source, string backup)
    {
        if (_apiClient == null || _fileSettings == null) throw new InvalidOperationException("尚未读取后端配置。");
        if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(backup)) throw new ArgumentException("数据来源和备份路径不能为空。");
        var updated = new FilePathSettingsDto { RawDataDirectory = source.Trim(), RawDataBackupDirectory = backup.Trim(), IsStartup = _fileSettings.IsStartup, RadarType = _fileSettings.RadarType, IntervalTime = _fileSettings.IntervalTime, FileType = _fileSettings.FileType };
        _fileSettings = await _apiClient.UpdateFilePathSettingsAsync(updated) ?? throw new InvalidOperationException("后端未返回保存结果。");
        DataSource = _fileSettings.RawDataDirectory;
    }

    private int _requestVersion;
    private WindyDetectionTaskDto? _loadedTaskData;
    private DetectionTaskDtoBase? _loadedTask;
    private DateTime _loadedStart;
    private DateTime _loadedEnd;
    private readonly LineSeries _horizontalProfileLine = new() { Color = OxyColor.FromRgb(250, 184, 86), StrokeThickness = 1.5 };
    private readonly LinearAxis _horizontalProfileValueAxis = new() { Position = AxisPosition.Left };
    public PlotModel HorizontalProfileModel { get; } = new() { Background = OxyColors.White };

    public AnalysisMainViewModel(IAnalysisApiClient? apiClient = null)
    {
        _apiClient = apiClient;
        var now = DateTime.Now;
        HistoryStartText = now.AddHours(-24).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        HistoryEndText = now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
        QueryHistoryCommand = new AsyncRelayCommand(QueryHistoryAsync);
        HorizontalProfileModel.Axes.Add(new DateTimeAxis { Position = AxisPosition.Bottom, StringFormat = "HH:mm", Title = "时间" });
        HorizontalProfileModel.Axes.Add(_horizontalProfileValueAxis);
        HorizontalProfileModel.Series.Add(_horizontalProfileLine);
    }

    public string[] ScanModes { get; } = ["DBS", "PPI", "RHI"];
    public string[] DataCategories { get; } = ["风场数据", "气溶胶"];
    public ObservableCollection<string> ProductTypes { get; } = new(WindFieldProducts);
    public ObservableCollection<string> SecondProductTypes { get; } = new(WindFieldProducts);
    public string[] IntegrationIntervals { get; } = ["1分钟", "5分钟", "10分钟", "30分钟"];
    public ObservableCollection<DetectionTaskDtoBase> HistoryTasks { get; } = new();
    public ObservableCollection<WindShearAlarm> WindShearAlarms { get; } = new();
    public sealed record WindShearAlarm(int Index, string Time, double Height, string Level, string Value, string Color);
    [ObservableProperty] private bool _windShearMild = true;
    [ObservableProperty] private bool _windShearModerate = true;
    [ObservableProperty] private bool _windShearStrong = true;
    [ObservableProperty] private bool _windShearSevere = true;
    public bool ShowWindShearPanel => IsDbs && SelectedProduct == "风切变" && IsProductVisible;
    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand QueryHistoryCommand { get; }

    [ObservableProperty] private string _selectedMode = "DBS";
    [ObservableProperty] private string _selectedDataCategory = "风场数据";
    [ObservableProperty] private string _selectedProduct = "水平风速";
    [ObservableProperty] private bool _isProductVisible = true;
    [ObservableProperty] private bool _isHistory;
    [ObservableProperty] private bool _isDualView;
    [ObservableProperty] private bool _showWindBarbs;
    [ObservableProperty] private string _secondSelectedDataCategory = "风场数据";
    [ObservableProperty] private string _secondSelectedProduct = "水平风向";
    [ObservableProperty] private bool _secondIsProductVisible = true;
    [ObservableProperty] private bool _secondShowWindBarbs;
    [ObservableProperty] private double[][]? _secondTimeHeightData;
    [ObservableProperty] private DateTime[]? _secondTimeHeightTimes;
    [ObservableProperty] private double[]? _secondTimeHeightHeights;
    [ObservableProperty] private double[][]? _secondTimeHeightWindSpeedData;
    [ObservableProperty] private double[][]? _secondTimeHeightDirectionData;
    [ObservableProperty] private double _secondTimeHeightValueMin;
    [ObservableProperty] private double _secondTimeHeightValueMax = 360;
    [ObservableProperty] private string _secondTimeHeightUnit = "°";
    [ObservableProperty] private string _secondStatusMessage = "请选择任务。";
    [ObservableProperty] private double _displayDistanceMin = 200;
    [ObservableProperty] private double _displayDistanceMax = 5000;
    [ObservableProperty] private bool _isIntegral;
    [ObservableProperty] private string _selectedIntegrationInterval = "1分钟";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _historyStartText = "";
    [ObservableProperty] private string _historyEndText = "";
    [ObservableProperty] private string _dataSource = "尚未读取服务端配置";
    [ObservableProperty] private string _statusMessage = "实时模式：等待自动刷新或手动刷新。";
    [ObservableProperty] private double[][]? _timeHeightData;
    [ObservableProperty] private double _horizontalProfileHeight = double.NaN;
    [ObservableProperty] private DateTime[]? _timeHeightTimes;
    [ObservableProperty] private double[]? _timeHeightHeights;
    [ObservableProperty] private double[][]? _timeHeightDirectionData;
    [ObservableProperty] private double[][]? _timeHeightWindSpeedData;
    [ObservableProperty] private double _timeHeightValueMin;
    [ObservableProperty] private double _timeHeightValueMax = 30;
    [ObservableProperty] private string _timeHeightUnit = "m/s";
    [ObservableProperty] private double[][]? _ppiData;
    [ObservableProperty] private double[,]? _rhiData;
    [ObservableProperty] private double _rhiDataRangeStart;
    [ObservableProperty] private double _rhiDataRangeEnd = 1;
    [ObservableProperty] private double _rhiAngleStep = 3;
    [ObservableProperty] private double _rhiValueMin = -30;
    [ObservableProperty] private double _rhiValueMax = 30;
    [ObservableProperty] private double[][]? _secondPpiData;
    [ObservableProperty] private double[,]? _secondPpiWindDisplayData;
    [ObservableProperty] private double[,]? _secondPpiWindSpeedData;
    [ObservableProperty] private double[,]? _secondPpiWindDirectionData;
    [ObservableProperty] private double _secondPpiGridCellSize = 30;
    [ObservableProperty] private double _secondPpiGridCellHeight = 30;
    [ObservableProperty] private double _secondPpiValueMin;
    [ObservableProperty] private double _secondPpiValueMax = 30;
    [ObservableProperty] private double[,]? _secondRhiData;
    [ObservableProperty] private double _secondRhiDataRangeStart;
    [ObservableProperty] private double _secondRhiDataRangeEnd = 1;
    [ObservableProperty] private double _secondRhiAngleStep = 3;
    [ObservableProperty] private double _secondRhiValueMin = -30;
    [ObservableProperty] private double _secondRhiValueMax = 30;
    [ObservableProperty] private double _ppiRangeMax = 2000;
    [ObservableProperty] private double _ppiRangeStart;
    [ObservableProperty] private double _secondPpiRangeStart;
    [ObservableProperty] private double _secondPpiRangeMax = 2000;
    [ObservableProperty] private double _ppiValueMin;
    [ObservableProperty] private double _ppiValueMax = 30;
    [ObservableProperty] private double[,]? _ppiWindDisplayData;
    [ObservableProperty] private double[,]? _ppiWindSpeedData;
    [ObservableProperty] private double[,]? _ppiWindDirectionData;
    [ObservableProperty] private double _ppiWindGridCellSize = 30;
    [ObservableProperty] private double _ppiWindGridCellHeight = 30;
    [ObservableProperty] private string _ppiScanInfo = "";
    [ObservableProperty] private string _secondPpiScanInfo = "";

    public static string FormatPpiScanInfo(DateTime? scanTime, RadarDataAdapter.PpiScanMetadata? metadata, WindyDetectionTaskDto? task = null)
    {
        var timeText = scanTime?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? "未知";
        var elevation = metadata?.Elevation ?? task?.StartAngle ?? 0;
        var step = metadata?.AngleStep ?? task?.StepAngle ?? 0;
        var start = metadata?.AzimuthStart ?? task?.StartAngle ?? 0;
        var end = metadata?.AzimuthEnd ?? task?.EndAngle ?? 360;
        return $"扫描参数\n时间：{timeText}\n俯仰角：{elevation:0.0}°\n步进角：{step:0.0}°\n扫描范围：{start:0.#}°-{end:0.#}°";
    }

    public bool IsRealtime { get => !IsHistory; set { if (value) IsHistory = false; } }
    public bool IsSingleView { get => !IsDualView; set { if (value) IsDualView = false; } }
    public bool IsDbs => SelectedMode == "DBS";
    public bool IsPpi => SelectedMode == "PPI";
    public bool IsRhi => SelectedMode == "RHI";
    public bool ShowDbsHorizontalProfile => IsDbs && IsSingleView;
    public bool ShowLowerChart => IsDbs || IsDualView;
    public int PrimaryChartRowSpan => ShowLowerChart ? 1 : 2;
    public bool ShowSecondDbs => IsDbs && IsDualView;
    public bool ShowSecondRhi => IsRhi && IsDualView;
    public bool ShowSecondPpi => IsPpi && IsDualView;
    public bool ShowSecondPpiGraph => ShowSecondPpi && SecondSelectedProduct is not ("水平风速" or "水平风向");
    public bool ShowSecondPpiGrid => ShowSecondPpi && SecondIsProductVisible && SecondSelectedProduct is "水平风速" or "水平风向";
    public bool ShowSecondPpiProduct => ShowSecondPpi && SecondIsProductVisible && SecondSelectedProduct is not ("水平风速" or "水平风向");
    public bool ShowSecondControls => IsDualView && (IsDbs || IsRhi || IsPpi);
    public bool ShowSecondRhiProduct => ShowSecondRhi && SecondIsProductVisible;
    public bool ShowSecondUnavailable => IsDualView && !IsDbs && !IsRhi && !IsPpi;
    public bool ShowSecondNoData => IsRhi ? SecondRhiData == null : IsPpi ? (SecondSelectedProduct is "水平风速" or "水平风向" ? SecondPpiWindDisplayData == null : SecondPpiData == null) : SecondTimeHeightData == null;
    public string SecondTimeHeightPaletteName => SecondSelectedProduct switch
    {
        "垂直风速" => "VerticalWindSpeed",
        "水平风向" => "WindDirection",
        _ => "Jet"
    };
    public bool CanEditSecondTimeHeightColorLimits => SecondSelectedProduct != "水平风向" && SecondSelectedProduct != "垂直风速";
    public string TimeHeightPaletteName => IsDbs ? SelectedProduct switch
    {
        "垂直风速" => "VerticalWindSpeed",
        "水平风向" => "WindDirection",
        _ => "Jet"
    } : "Jet";
    public bool CanEditTimeHeightColorLimits => SelectedProduct != "水平风向" && SelectedProduct != "垂直风速";
    public bool ShowDbsProduct => IsProductVisible && IsDbs;
    public bool ShowPpiProduct => IsProductVisible && IsPpi && !(SelectedProduct == "水平风速" || SelectedProduct == "水平风向");
    public bool ShowPpiGraph => IsPpi && SelectedProduct is not ("水平风速" or "水平风向");
    public bool ShowPpiWindGrid => IsProductVisible && IsPpi && (SelectedProduct == "水平风速"|| SelectedProduct == "水平风向");
    public bool ShowRhiProduct => IsProductVisible && IsRhi;
    public bool CanShowWindBarbs => !IsRhi;

    public IAnalysisApiClient? BatchApiClient => _apiClient;
    public bool TryGetBatchRange(out DateTime start, out DateTime end) => TryGetHistoryRange(out start, out end);

    public static AnalysisMainViewModel CreateBatchPlot(string mode, string product, DetectionTaskDtoBase task,
        WindyDetectionTaskDto data, DateTime start, DateTime end, double rangeMin, double rangeMax)
    {
        var model = new AnalysisMainViewModel { SelectedMode = mode, DisplayDistanceMin = rangeMin, DisplayDistanceMax = rangeMax };
        model.SelectedDataCategory = AerosolProducts.Contains(product) ? "气溶胶" : "风场数据";
        model.SelectedProduct = product;
        model._loadedTask = task;
        model._loadedTaskData = data;
        model._loadedStart = start;
        model._loadedEnd = end;
        model.RenderLoadedProduct();
        return model;
    }

    public bool CanExportCurrentData => IsDbs ? TimeHeightData != null && TimeHeightTimes != null && TimeHeightHeights != null
        : IsRhi ? RhiData != null : IsPpi && (SelectedProduct is "水平风速" or "水平风向" ? PpiWindDisplayData != null : PpiData != null);

    public void WriteCurrentData(TextWriter writer)
    {
        if (!CanExportCurrentData) throw new InvalidOperationException("当前产品没有可导出的数据。");
        if (IsDbs) DataCsvExport.WriteTimeHeight(writer, TimeHeightTimes!, TimeHeightHeights!, TimeHeightData!);
        else if (IsRhi)
        {
            var data = RhiData!;
            var rows = Enumerable.Range(0, data.GetLength(0)).Select(i => Enumerable.Range(0, data.GetLength(1)).Select(j => data[i, j]).ToArray()).ToArray();
            DataCsvExport.WritePolar(writer, "俯仰角", RhiDataRangeStart, RhiDataRangeEnd, RhiAngleStep, rows);
        }
        else if (SelectedProduct is "水平风速" or "水平风向")
            DataCsvExport.WritePpiGrid(writer, PpiWindDisplayData!, PpiWindGridCellSize, PpiWindGridCellHeight);
        else DataCsvExport.WritePolar(writer, "方位角", PpiRangeStart, PpiRangeMax, 360d / PpiData!.Length, PpiData);
    }

    partial void OnIsHistoryChanged(bool value)
    {
        RefreshSecondsRemaining = RefreshIntervalSeconds;
        OnPropertyChanged(nameof(IsRealtime));
        _requestVersion++;
        IsBusy = false;
        ClearPlots();
        StatusMessage = value ? "请输入时间范围并查询。" : "实时模式：等待自动刷新或手动刷新。";
    }
    partial void OnIsDualViewChanged(bool value)
    {
        OnPropertyChanged(nameof(IsSingleView));
        OnPropertyChanged(nameof(ShowDbsHorizontalProfile));
        OnPropertyChanged(nameof(ShowLowerChart));
        OnPropertyChanged(nameof(PrimaryChartRowSpan));
        OnPropertyChanged(nameof(ShowSecondDbs));
        OnPropertyChanged(nameof(ShowSecondRhi));
        NotifySecondPpiVisibility();
        OnPropertyChanged(nameof(ShowSecondControls));
        OnPropertyChanged(nameof(ShowSecondRhiProduct));
        OnPropertyChanged(nameof(ShowSecondUnavailable));
    }
    partial void OnTimeHeightDataChanged(double[][]? value) { RefreshHorizontalProfile(); RefreshWindShearAlarms(); }
    partial void OnTimeHeightTimesChanged(DateTime[]? value) => RefreshHorizontalProfile();
    partial void OnTimeHeightHeightsChanged(double[]? value) => RefreshHorizontalProfile();
    partial void OnTimeHeightUnitChanged(string value) => RefreshHorizontalProfile();
    partial void OnHorizontalProfileHeightChanged(double value) => RefreshHorizontalProfile();
    partial void OnSecondTimeHeightDataChanged(double[][]? value) => OnPropertyChanged(nameof(ShowSecondNoData));
    partial void OnSecondRhiDataChanged(double[,]? value) => OnPropertyChanged(nameof(ShowSecondNoData));
    partial void OnSecondPpiDataChanged(double[][]? value) => OnPropertyChanged(nameof(ShowSecondNoData));
    partial void OnSecondPpiWindDisplayDataChanged(double[,]? value) => OnPropertyChanged(nameof(ShowSecondNoData));
    partial void OnSecondIsProductVisibleChanged(bool value) { OnPropertyChanged(nameof(ShowSecondRhiProduct)); NotifySecondPpiVisibility(); }
    private void NotifySecondPpiVisibility()
    {
        OnPropertyChanged(nameof(ShowSecondPpi));
        OnPropertyChanged(nameof(ShowSecondPpiGrid));
        OnPropertyChanged(nameof(ShowSecondPpiProduct));
        OnPropertyChanged(nameof(ShowSecondPpiGraph));
        OnPropertyChanged(nameof(ShowSecondNoData));
    }
    partial void OnSecondSelectedDataCategoryChanged(string value)
    {
        var products = value == "气溶胶" ? AerosolProducts : WindFieldProducts;
        SecondProductTypes.Clear();
        foreach (var product in products) SecondProductTypes.Add(product);
        SecondSelectedProduct = products[0];
        if (value == "气溶胶") SecondShowWindBarbs = false;
    }
    partial void OnSecondSelectedProductChanged(string value)
    {
        NotifySecondPpiVisibility();
        OnPropertyChanged(nameof(SecondTimeHeightPaletteName));
        OnPropertyChanged(nameof(CanEditSecondTimeHeightColorLimits));
        if (IsDbs && _loadedTaskData != null && _loadedTask != null)
            RenderSecondDbsProduct(_loadedTaskData, _loadedStart, _loadedEnd);
        else if (IsRhi && _loadedTaskData != null && _loadedTask != null)
            RenderSecondRhiProduct(_loadedTaskData, _loadedTask);
        else if (IsPpi && _loadedTaskData != null && _loadedTask != null)
            RenderSecondPpiProduct(_loadedTaskData, _loadedTask);
    }
    partial void OnIsProductVisibleChanged(bool value) => NotifyProductVisibilityChanged();
    partial void OnSelectedProductChanged(string value)
    {
        OnPropertyChanged(nameof(ShowWindShearPanel));
        if (IsDbs && value == "水平风向")
        {
            TimeHeightValueMin = 0;
            TimeHeightValueMax = 360;
        }
        OnPropertyChanged(nameof(TimeHeightPaletteName));
        OnPropertyChanged(nameof(CanEditTimeHeightColorLimits));
        RefreshHorizontalProfile();
        NotifyProductVisibilityChanged();
        RenderLoadedProduct();
    }
    partial void OnIsIntegralChanged(bool value) => RenderLoadedProduct();
    partial void OnSelectedIntegrationIntervalChanged(string value)
    {
        if (IsIntegral) RenderLoadedProduct();
    }
    partial void OnSelectedDataCategoryChanged(string value)
    {
        var products = value == "气溶胶" ? AerosolProducts : WindFieldProducts;
        ProductTypes.Clear();
        foreach (var product in products) ProductTypes.Add(product);
        SelectedProduct = products[0];
        if (value == "气溶胶") ShowWindBarbs = false;
    }

    partial void OnSelectedModeChanged(string value)
    {
        OnPropertyChanged(nameof(ShowWindShearPanel));
        OnPropertyChanged(nameof(IsDbs));
        OnPropertyChanged(nameof(IsPpi));
        OnPropertyChanged(nameof(IsRhi));
        OnPropertyChanged(nameof(CanShowWindBarbs));
        OnPropertyChanged(nameof(ShowDbsHorizontalProfile));
        OnPropertyChanged(nameof(ShowLowerChart));
        OnPropertyChanged(nameof(PrimaryChartRowSpan));
        OnPropertyChanged(nameof(ShowSecondDbs));
        OnPropertyChanged(nameof(ShowSecondRhi));
        NotifySecondPpiVisibility();
        OnPropertyChanged(nameof(ShowSecondControls));
        OnPropertyChanged(nameof(ShowSecondRhiProduct));
        OnPropertyChanged(nameof(ShowSecondNoData));
        OnPropertyChanged(nameof(ShowSecondUnavailable));
        OnPropertyChanged(nameof(TimeHeightPaletteName));
        NotifyProductVisibilityChanged();
        var preferredProduct = value is "PPI" or "RHI" ? "径向速度" : "水平风速";
        if (SelectedDataCategory == "风场数据" && ProductTypes.Contains(preferredProduct))
            SelectedProduct = preferredProduct;
        if (value is "RHI" or "PPI" && SecondSelectedDataCategory == "风场数据" && SecondProductTypes.Contains(preferredProduct))
            SecondSelectedProduct = preferredProduct;
        _requestVersion++;
        IsBusy = false;
        ClearLoadedTask();
        HistoryTasks.Clear();
        ClearPlots();
        StatusMessage = "模式已切换，请刷新或查询。";
    }

    private void NotifyProductVisibilityChanged()
    {
        OnPropertyChanged(nameof(ShowWindShearPanel));
        OnPropertyChanged(nameof(ShowDbsProduct));
        OnPropertyChanged(nameof(ShowPpiProduct));
        OnPropertyChanged(nameof(ShowPpiGraph));
        OnPropertyChanged(nameof(ShowPpiWindGrid));
        OnPropertyChanged(nameof(ShowRhiProduct));
    }

    partial void OnWindShearMildChanged(bool value) => RefreshWindShearAlarms();
    partial void OnWindShearModerateChanged(bool value) => RefreshWindShearAlarms();
    partial void OnWindShearStrongChanged(bool value) => RefreshWindShearAlarms();
    partial void OnWindShearSevereChanged(bool value) => RefreshWindShearAlarms();

    private void RefreshWindShearAlarms()
    {
        WindShearAlarms.Clear();
        if (!IsDbs || SelectedProduct != "风切变" || TimeHeightData == null || TimeHeightTimes == null || TimeHeightHeights == null) return;
        for (int i = 0; i < Math.Min(TimeHeightData.Length, TimeHeightTimes.Length); i++)
        for (int j = 0; j < Math.Min(TimeHeightData[i].Length, TimeHeightHeights.Length); j++)
        {
            double value = TimeHeightData[i][j];
            if (!double.IsFinite(value) || !double.IsFinite(TimeHeightHeights[j])) continue;
            var (enabled, level, color) = value switch
            {
                > 0.2 => (WindShearSevere, "严重", "#B83D42"),
                > 0.14 => (WindShearStrong, "强烈", "#FF7E40"),
                > 0.07 => (WindShearModerate, "中度", "#48ECE6"),
                > 0.03 => (WindShearMild, "轻", "#A6D923"),
                _ => (false, "", "")
            };
            if (enabled) WindShearAlarms.Add(new(WindShearAlarms.Count, TimeHeightTimes[i].ToString("MM-dd HH:mm"), TimeHeightHeights[j], level, value.ToString("F4", CultureInfo.InvariantCulture), color));
        }
    }

    private void ClearPlots()
    {
        TimeHeightData = null;
        TimeHeightTimes = null;
        TimeHeightHeights = null;
        TimeHeightDirectionData = null;
        TimeHeightWindSpeedData = null;
        ClearSecondDbsPlot();
        PpiData = null;
        RhiData = null;
        SecondRhiData = null;
        ClearSecondPpiPlot();
        PpiWindDisplayData = null;
        PpiWindSpeedData = null;
        PpiWindDirectionData = null;
        ShowWindBarbs = false;
    }

    private void ClearLoadedTask()
    {
        _loadedTaskData = null;
        _loadedTask = null;
    }

    /// <summary>手动查询最近 24 小时并显示最新任务；定时刷新另行移植。</summary>
    public async Task RefreshAsync()
    {
        RefreshSecondsRemaining = RefreshIntervalSeconds;
        var end = DateTime.Now;
        await FetchTasksAsync(end.AddHours(-24), end, loadLatest: true);
    }

    public async Task QueryHistoryAsync()
    {
        if (!TryGetHistoryRange(out var start, out var end))
        {
            _requestVersion++;
            IsBusy = false;
            HistoryTasks.Clear();
            ClearPlots();
            StatusMessage = "时间范围无效，请按 yyyy-MM-dd HH:mm 输入，且开始时间不能晚于结束时间。";
            return;
        }
        await FetchTasksAsync(start, end, loadLatest: false);
    }

    public async Task ImportFilesAsync(string[] paths)
    {
        if (!IsHistory || paths == null || paths.Length == 0) return;
        var version = ++_requestVersion;
        IsBusy = true;
        StatusMessage = "正在解析本地文件…";
        try
        {
            var imported = await Task.Run(() => LocalFileImportService.Read(paths));
            if (version != _requestVersion) return;
            SelectedMode = imported.Mode;
            version = ++_requestVersion;
            HistoryTasks.Clear();
            ClearPlots();
            _loadedTask = imported.Task;
            _loadedTaskData = imported.Data;
            _loadedStart = imported.Start;
            _loadedEnd = imported.End;
            if (IsDbs && imported.Data.HorizontalSpeedSeries.Count == 0 && imported.Data.RadialSpeed.Count > 0)
            {
                SelectedDataCategory = "风场数据";
                SelectedProduct = "径向速度";
            }
            RenderLoadedProduct();
            if (IsRhi) RenderSecondRhiProduct(imported.Data, imported.Task);
            if (IsPpi) RenderSecondPpiProduct(imported.Data, imported.Task);
        }
        catch (Exception ex)
        {
            if (version == _requestVersion) StatusMessage = $"文件导入失败：{ex.Message}";
        }
        finally { if (version == _requestVersion) IsBusy = false; }
    }

    private async Task FetchTasksAsync(DateTime start, DateTime end, bool loadLatest)
    {
        int version = ++_requestVersion;
        var mode = SelectedMode;
        ClearLoadedTask();
        ClearPlots();
        HistoryTasks.Clear();
        if (_apiClient == null) { StatusMessage = "未配置后端服务。"; return; }
        IsBusy = true;
        StatusMessage = "正在查询任务…";
        try
        {
            var page = await _apiClient.GetTasksAsync(mode, start, end, 1, 100);
            if (version != _requestVersion) return;
            foreach (var item in page.Items.OrderByDescending(t => t.StartTime)) HistoryTasks.Add(item);
            if (HistoryTasks.Count == 0) { StatusMessage = "该时间范围没有任务。"; return; }
            if (!loadLatest)
            {
                StatusMessage = $"查询到 {page.TotalCount} 条任务，当前显示前 {HistoryTasks.Count} 条；选择任务查看。";
                return;
            }
            await LoadTaskCoreAsync(HistoryTasks[0], version, start, end);
        }
        catch (Exception ex)
        {
            if (version == _requestVersion) { ClearPlots(); StatusMessage = $"查询失败：{ex.Message}"; }
        }
        finally { if (version == _requestVersion) IsBusy = false; }
    }

    public async Task LoadSelectedTaskAsync(DetectionTaskDtoBase task)
    {
        if (_apiClient == null || task == null) return;
        int version = ++_requestVersion;
        ClearLoadedTask();
        ClearPlots();
        if (!TryGetHistoryRange(out var start, out var end))
        {
            IsBusy = false;
            StatusMessage = "时间范围无效，请按 yyyy-MM-dd HH:mm 输入，且开始时间不能晚于结束时间。";
            return;
        }
        IsBusy = true;
        StatusMessage = "正在加载任务…";
        try
        {
            await LoadTaskCoreAsync(task, version, start, end);
        }
        catch (Exception ex)
        {
            if (version == _requestVersion) { ClearPlots(); StatusMessage = $"加载失败：{ex.Message}"; }
        }
        finally { if (version == _requestVersion) IsBusy = false; }
    }

    private bool TryGetHistoryRange(out DateTime start, out DateTime end)
    {
        const string format = "yyyy-MM-dd HH:mm";
        bool validStart = DateTime.TryParseExact(HistoryStartText, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out start);
        bool validEnd = DateTime.TryParseExact(HistoryEndText, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out end);
        return validStart && validEnd && start <= end;
    }

    private async Task LoadTaskCoreAsync(DetectionTaskDtoBase task, int version, DateTime start, DateTime end)
    {
        var data = SelectedMode == "DBS"
            ? await _apiClient!.GetTaskDataAsync(task.ProcessId, start, end)
            : await _apiClient!.GetTaskDataAsync(task.ProcessId);
        if (version != _requestVersion) return;
        if (data == null) { StatusMessage = $"任务 {task.ProcessId} 没有数据。"; return; }
        _loadedTaskData = data;
        _loadedTask = task;
        _loadedStart = start;
        _loadedEnd = end;
        RenderLoadedProduct();
        if (IsRhi) RenderSecondRhiProduct(data, task);
        if (IsPpi) RenderSecondPpiProduct(data, task);
    }

    private void RefreshHorizontalProfile()
    {
        _horizontalProfileLine.Points.Clear();
        _horizontalProfileValueAxis.Title = string.IsNullOrWhiteSpace(TimeHeightUnit)
            ? SelectedProduct : $"{SelectedProduct} ({TimeHeightUnit})";
        var data = TimeHeightData;
        var times = TimeHeightTimes;
        var heights = TimeHeightHeights;
        if (data == null || times == null || heights == null || data.Length == 0 || times.Length == 0 || heights.Length == 0)
        {
            HorizontalProfileModel.Title = "水平廓线";
            HorizontalProfileModel.InvalidatePlot(true);
            return;
        }

        var heightIndex = -1;
        var nearestDistance = double.PositiveInfinity;
        for (var i = 0; i < heights.Length; i++)
        {
            if (!double.IsFinite(heights[i]) || !data.Any(row => row != null && i < row.Length)) continue;
            var distance = double.IsFinite(HorizontalProfileHeight) ? Math.Abs(heights[i] - HorizontalProfileHeight) : i;
            if (distance < nearestDistance) { nearestDistance = distance; heightIndex = i; }
        }
        if (heightIndex < 0) { HorizontalProfileModel.InvalidatePlot(true); return; }
        var selectedHeight = heights[heightIndex];
        if (HorizontalProfileHeight != selectedHeight)
        {
            HorizontalProfileHeight = selectedHeight;
            return;
        }

        for (var i = 0; i < Math.Min(data.Length, times.Length); i++)
        {
            var row = data[i];
            var value = row != null && heightIndex < row.Length ? row[heightIndex] : double.NaN;
            _horizontalProfileLine.Points.Add(double.IsFinite(value)
                ? new DataPoint(DateTimeAxis.ToDouble(times[i]), value) : DataPoint.Undefined);
        }
        HorizontalProfileModel.Title = $"水平廓线  {selectedHeight:0.##} m";
        HorizontalProfileModel.InvalidatePlot(true);
    }

    private void RenderLoadedProduct()
    {
        if (_loadedTaskData == null || _loadedTask == null) return;
        if (SelectedMode == "DBS")
        {
            RenderDbsProduct(_loadedTaskData, _loadedTask, _loadedStart, _loadedEnd);
            RenderSecondDbsProduct(_loadedTaskData, _loadedStart, _loadedEnd);
        }
        else if (SelectedMode == "PPI")
            RenderPpiProduct(_loadedTaskData, _loadedTask);
        else if (SelectedMode == "RHI")
            RenderRhiProduct(_loadedTaskData, _loadedTask);
    }

    private void RenderDbsProduct(WindyDetectionTaskDto data, DetectionTaskDtoBase task, DateTime start, DateTime end)
    {
        var source = GetDbsProductSeries(data, SelectedProduct);

        var filtered = FilterRange(source, start, end);
        var directions = FilterRange(data.HorizontalDirectionSeries, start, end);
        var windSpeeds = FilterRange(data.HorizontalSpeedSeries, start, end);
        if (IsIntegral)
        {
            int minutes = GetIntegrationMinutes();
            filtered = IntegrateSeries(filtered, minutes);
            directions = IntegrateSeries(directions, minutes);
            windSpeeds = IntegrateSeries(windSpeeds, minutes);
        }

        var plot = RadarDataAdapter.ToTimeHeight(filtered, GetDbsProductHeights(data, SelectedProduct),
            SelectedProduct == "水平风速" ? directions : null);
        var barbPlot = RadarDataAdapter.ToTimeHeight(windSpeeds, data.HeightLevels, directions);
        if (plot == null)
        {
            ClearPlotData();
            StatusMessage = GetDbsProductWarning(data, SelectedProduct) ?? $"任务 {task.ProcessId} 没有可显示的{SelectedProduct}数据。";
            return;
        }

        TimeHeightTimes = plot.Times;
        TimeHeightHeights = plot.Heights;
        TimeHeightDirectionData = barbPlot?.DirectionData;
        TimeHeightWindSpeedData = barbPlot?.Data;
        TimeHeightValueMin = SelectedProduct is "水平风速" or "水平风向" ? 0 : plot.ValueMin;
        TimeHeightValueMax = SelectedProduct == "水平风向"
            ? 360
            : plot.ValueMax > TimeHeightValueMin ? plot.ValueMax : TimeHeightValueMin + 1;
        TimeHeightUnit = GetProductUnit(SelectedProduct);
        TimeHeightData = plot.Data;
        PpiData = null;
        PpiWindDisplayData = null;
        PpiWindSpeedData = null;
        PpiWindDirectionData = null;
        StatusMessage = $"任务 {task.ProcessId} 已加载（{SelectedProduct}{(IsIntegral ? $"，{GetIntegrationMinutes()}分钟积分" : "")}）。";
    }

    private static IReadOnlyDictionary<DateTime, object[]>? GetDbsProductSeries(WindyDetectionTaskDto data, string product) => product switch
        {
            "水平风速" => data.HorizontalSpeedSeries,
            "水平风向" => data.HorizontalDirectionSeries,
            "垂直风速" => data.VerticalSpeed,
            "径向速度" => data.RadialSpeed,
            "谱宽" => data.Bandwidth,
            "风切变" => data.HWind_Shear,
            "湍流强度" => data.HWind_Intensity,
            "回波强度" => data.SpectralData,
            "载噪比" => data.CNR,
            "消光系数" => data.ExtinctionSeries,
            "后向散射系数" => data.BackscatterSeries,
            "PM10" => data.Pm10Series,
            "PM2.5" => data.Pm25Series,
            "能见度" => data.VisibilitySeries,
            _ => null
        };

    private static bool IsRetrievedAerosolProduct(string product) =>
        product is "消光系数" or "后向散射系数" or "PM10" or "PM2.5" or "能见度";

    private static object[]? GetDbsProductHeights(WindyDetectionTaskDto data, string product) =>
        IsRetrievedAerosolProduct(product) ? data.AerosolHeightLevels : data.HeightLevels;

    private static string? GetDbsProductWarning(WindyDetectionTaskDto data, string product)
    {
        var warning = IsRetrievedAerosolProduct(product) ? data.AerosolCalculationWarning
            : product is "风切变" or "湍流强度" ? data.WindCalculationWarning : null;
        return string.IsNullOrWhiteSpace(warning) ? null : warning;
    }

    private void RenderSecondDbsProduct(WindyDetectionTaskDto data, DateTime start, DateTime end)
    {
        var filtered = FilterRange(GetDbsProductSeries(data, SecondSelectedProduct), start, end);
        var directions = FilterRange(data.HorizontalDirectionSeries, start, end);
        var windSpeeds = FilterRange(data.HorizontalSpeedSeries, start, end);
        if (IsIntegral)
        {
            var minutes = GetIntegrationMinutes();
            filtered = IntegrateSeries(filtered, minutes);
            directions = IntegrateSeries(directions, minutes);
            windSpeeds = IntegrateSeries(windSpeeds, minutes);
        }
        var plot = RadarDataAdapter.ToTimeHeight(filtered, GetDbsProductHeights(data, SecondSelectedProduct));
        var barbs = RadarDataAdapter.ToTimeHeight(windSpeeds, data.HeightLevels, directions);
        if (plot == null)
        {
            ClearSecondDbsPlot();
            SecondStatusMessage = GetDbsProductWarning(data, SecondSelectedProduct) ?? $"没有可显示的{SecondSelectedProduct}数据。";
            return;
        }
        SecondTimeHeightTimes = plot.Times;
        SecondTimeHeightHeights = plot.Heights;
        SecondTimeHeightWindSpeedData = barbs?.Data;
        SecondTimeHeightDirectionData = barbs?.DirectionData;
        SecondTimeHeightValueMin = SecondSelectedProduct is "水平风速" or "水平风向" ? 0 : plot.ValueMin;
        SecondTimeHeightValueMax = SecondSelectedProduct == "水平风向" ? 360
            : plot.ValueMax > SecondTimeHeightValueMin ? plot.ValueMax : SecondTimeHeightValueMin + 1;
        SecondTimeHeightUnit = GetProductUnit(SecondSelectedProduct);
        SecondTimeHeightData = plot.Data;
        SecondStatusMessage = "";
    }

    private void ClearSecondDbsPlot()
    {
        SecondTimeHeightData = null;
        SecondTimeHeightTimes = null;
        SecondTimeHeightHeights = null;
        SecondTimeHeightWindSpeedData = null;
        SecondTimeHeightDirectionData = null;
        SecondStatusMessage = "请选择任务。";
    }

    private void RenderPpiProduct(WindyDetectionTaskDto data, DetectionTaskDtoBase task)
    {
        var ppiRaw = data.WindyRawDatas?.OrderByDescending(x => x.detect_time).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.product_data));
        PpiScanInfo = FormatPpiScanInfo(data.PpiScanTime ?? ppiRaw?.detect_time,
            RadarDataAdapter.GetPpiScanMetadata(ppiRaw?.product_data), data);
        var windSpeedGrid = RadarDataAdapter.ToPpiGrid2D(
            data.HorizontalSpeed, data.PpiGridSizeX, data.PpiGridSizeY);
        var windDirectionGrid = RadarDataAdapter.ToPpiGrid2D(
            data.HorizontalDirection, data.PpiGridSizeX, data.PpiGridSizeY);
        PpiWindGridCellSize = data.PpiGridXResolution > 0 ? data.PpiGridXResolution : 30;
        PpiWindGridCellHeight = data.PpiGridYResolution > 0
            ? data.PpiGridYResolution : PpiWindGridCellSize;

        if (SelectedProduct == "水平风速" || SelectedProduct == "水平风向")
        {
            var displayGrid = SelectedProduct == "水平风速" ? windSpeedGrid : windDirectionGrid;
            if (displayGrid == null)
            {
                ClearPlotData();
                StatusMessage = $"任务 {task.ProcessId} 没有可显示的 PPI {SelectedProduct}栅格数据。";
                return;
            }

            PpiValueMin = 0;
            PpiValueMax = SelectedProduct == "水平风向"
                ? 360
                : Math.Max(1, FindFiniteMaximum(displayGrid));
            PpiData = null;
            PpiWindDisplayData = displayGrid;
            PpiWindSpeedData = windSpeedGrid;
            PpiWindDirectionData = windDirectionGrid;
            TimeHeightData = null;
            TimeHeightDirectionData = null;
            TimeHeightWindSpeedData = null;
            StatusMessage = $"任务 {task.ProcessId} 已加载（PPI {SelectedProduct}）。";
            return;
        }

        var kind = SelectedProduct switch
        {
            "径向速度" => RadarDataAdapter.RadialDataKind.RadialSpeed,
            "载噪比" => RadarDataAdapter.RadialDataKind.Cnr,
            "谱宽" => RadarDataAdapter.RadialDataKind.BandWidth,
            _ => (RadarDataAdapter.RadialDataKind?)null
        };
        var raw = data.WindyRawDatas?.OrderByDescending(x => x.detect_time)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.product_data));
        var plot = raw == null || kind == null ? null : RadarDataAdapter.ToPpiGrid(raw.product_data, kind.Value);
        if (plot == null)
        {
            ClearPlotData();
            StatusMessage = $"任务 {task.ProcessId} 没有可显示的 PPI {SelectedProduct}数据。";
            return;
        }

        PpiRangeMax = plot.RangeMax;
        PpiRangeStart = plot.RangeStart;
        (PpiValueMin, PpiValueMax) = SelectedProduct switch
        {
            "径向速度" => (-30, 30),
            "载噪比" => (-40, 30),
            _ => (0, Math.Max(1, FindFiniteMaximum(plot.Data)))
        };
        PpiData = plot.Data;
        PpiWindDisplayData = null;
        PpiWindSpeedData = windSpeedGrid;
        PpiWindDirectionData = windDirectionGrid;
        TimeHeightDirectionData = null;
        TimeHeightWindSpeedData = null;
        TimeHeightData = null;
        StatusMessage = $"任务 {task.ProcessId} 已加载（PPI {SelectedProduct}）。";
    }

    private void ClearSecondPpiPlot()
    {
        SecondPpiScanInfo = "";
        SecondPpiData = null;
        SecondPpiWindDisplayData = null;
        SecondPpiWindSpeedData = null;
        SecondPpiWindDirectionData = null;
    }

    private void RenderSecondPpiProduct(WindyDetectionTaskDto data, DetectionTaskDtoBase task)
    {
        var ppiRaw = data.WindyRawDatas?.OrderByDescending(x => x.detect_time).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.product_data));
        SecondPpiScanInfo = FormatPpiScanInfo(data.PpiScanTime ?? ppiRaw?.detect_time,
            RadarDataAdapter.GetPpiScanMetadata(ppiRaw?.product_data), data);
        var speed = RadarDataAdapter.ToPpiGrid2D(data.HorizontalSpeed, data.PpiGridSizeX, data.PpiGridSizeY);
        var direction = RadarDataAdapter.ToPpiGrid2D(data.HorizontalDirection, data.PpiGridSizeX, data.PpiGridSizeY);
        SecondPpiWindSpeedData = speed;
        SecondPpiWindDirectionData = direction;
        SecondPpiGridCellSize = data.PpiGridXResolution > 0 ? data.PpiGridXResolution : 30;
        SecondPpiGridCellHeight = data.PpiGridYResolution > 0 ? data.PpiGridYResolution : SecondPpiGridCellSize;
        if (SecondSelectedProduct is "水平风速" or "水平风向")
        {
            var display = SecondSelectedProduct == "水平风速" ? speed : direction;
            SecondPpiData = null;
            SecondPpiValueMin = 0;
            SecondPpiValueMax = SecondSelectedProduct == "水平风向" ? 360 : display == null ? 1 : Math.Max(1, FindFiniteMaximum(display));
            SecondPpiWindDisplayData = display;
            SecondStatusMessage = display == null ? $"任务 {task.ProcessId} 没有可显示的 PPI {SecondSelectedProduct}栅格数据。" : "";
            return;
        }
        var kind = SecondSelectedProduct switch
        {
            "径向速度" => RadarDataAdapter.RadialDataKind.RadialSpeed,
            "载噪比" => RadarDataAdapter.RadialDataKind.Cnr,
            "谱宽" => RadarDataAdapter.RadialDataKind.BandWidth,
            _ => (RadarDataAdapter.RadialDataKind?)null
        };
        var raw = data.WindyRawDatas?.OrderByDescending(x => x.detect_time).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.product_data));
        var plot = raw == null || kind == null ? null : RadarDataAdapter.ToPpiGrid(raw.product_data, kind.Value);
        SecondPpiWindDisplayData = null;
        if (plot == null)
        {
            SecondPpiData = null;
            SecondStatusMessage = $"任务 {task.ProcessId} 没有可显示的 PPI {SecondSelectedProduct}数据。";
            return;
        }
        (SecondPpiValueMin, SecondPpiValueMax) = SecondSelectedProduct switch
        {
            "径向速度" => (-30, 30),
            "载噪比" => (-40, 30),
            _ => (0, Math.Max(1, FindFiniteMaximum(plot.Data)))
        };
        SecondPpiRangeStart = plot.RangeStart;
        SecondPpiRangeMax = plot.RangeMax;
        SecondPpiData = plot.Data;
        SecondStatusMessage = "";
    }

    private void RenderRhiProduct(WindyDetectionTaskDto data, DetectionTaskDtoBase task)
    {
        var kind = SelectedProduct switch
        {
            "径向速度" => RadarDataAdapter.RadialDataKind.RadialSpeed,
            "载噪比" => RadarDataAdapter.RadialDataKind.Cnr,
            "谱宽" => RadarDataAdapter.RadialDataKind.BandWidth,
            "回波强度" => RadarDataAdapter.RadialDataKind.SpectralData,
            _ => (RadarDataAdapter.RadialDataKind?)null
        };
        var raw = data.WindyRawDatas?.OrderByDescending(x => x.detect_time)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.product_data));
        var scan = raw == null || kind == null ? null : RadarDataAdapter.ToRhiGrid(raw.product_data, kind.Value);
        if (scan == null)
        {
            RhiData = null;
            StatusMessage = $"任务 {task.ProcessId} 没有可显示的 RHI {SelectedProduct}数据。";
            return;
        }
        RhiDataRangeStart = scan.RangeStart;
        RhiDataRangeEnd = scan.RangeEnd;
        RhiAngleStep = scan.AngleStep;
        (RhiValueMin, RhiValueMax) = SelectedProduct switch
        {
            "径向速度" => (-30, 30),
            "载噪比" => (-40, 30),
            _ => (0, Math.Max(1, FindFiniteMaximum(scan.Data)))
        };
        RhiData = scan.Data;
        StatusMessage = $"任务 {task.ProcessId} 已加载（RHI {SelectedProduct}）。";
    }

    private void RenderSecondRhiProduct(WindyDetectionTaskDto data, DetectionTaskDtoBase task)
    {
        var kind = SecondSelectedProduct switch
        {
            "径向速度" => RadarDataAdapter.RadialDataKind.RadialSpeed,
            "载噪比" => RadarDataAdapter.RadialDataKind.Cnr,
            "谱宽" => RadarDataAdapter.RadialDataKind.BandWidth,
            "回波强度" => RadarDataAdapter.RadialDataKind.SpectralData,
            _ => (RadarDataAdapter.RadialDataKind?)null
        };
        var raw = data.WindyRawDatas?.OrderByDescending(x => x.detect_time)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.product_data));
        var scan = raw == null || kind == null ? null : RadarDataAdapter.ToRhiGrid(raw.product_data, kind.Value);
        if (scan == null)
        {
            SecondRhiData = null;
            SecondStatusMessage = $"任务 {task.ProcessId} 没有可显示的 RHI {SecondSelectedProduct}数据。";
            return;
        }
        SecondRhiDataRangeStart = scan.RangeStart;
        SecondRhiDataRangeEnd = scan.RangeEnd;
        SecondRhiAngleStep = scan.AngleStep;
        (SecondRhiValueMin, SecondRhiValueMax) = SecondSelectedProduct switch
        {
            "径向速度" => (-30, 30),
            "载噪比" => (-40, 30),
            _ => (0, Math.Max(1, FindFiniteMaximum(scan.Data)))
        };
        SecondRhiData = scan.Data;
        SecondStatusMessage = "";
    }

    private void ClearPlotData()
    {
        PpiScanInfo = "";
        TimeHeightData = null;
        TimeHeightTimes = null;
        TimeHeightHeights = null;
        TimeHeightDirectionData = null;
        TimeHeightWindSpeedData = null;
        PpiData = null;
        RhiData = null;
        PpiWindDisplayData = null;
        PpiWindSpeedData = null;
        PpiWindDirectionData = null;
    }

    private static Dictionary<DateTime, object[]> FilterRange(
        IReadOnlyDictionary<DateTime, object[]>? source, DateTime start, DateTime end)
        => source?.Where(x => x.Key >= start && x.Key <= end).ToDictionary(x => x.Key, x => x.Value) ?? new();

    private static Dictionary<DateTime, object[]> IntegrateSeries(
        IReadOnlyDictionary<DateTime, object[]> source, int minutes)
    {
        if (source.Count == 0 || minutes <= 1) return source.ToDictionary(x => x.Key, x => x.Value);
        var first = source.Keys.Min();
        var anchor = new DateTime(first.Year, first.Month, first.Day, first.Hour, first.Minute / minutes * minutes, 0, first.Kind);
        return source.OrderBy(x => x.Key)
            .GroupBy(x => (int)((x.Key - anchor).TotalMinutes / minutes))
            .ToDictionary(
                group => anchor.AddMinutes(group.Key * minutes),
                group => AverageProfiles(group.Select(x => x.Value)));
    }

    private static object[] AverageProfiles(IEnumerable<object[]> profiles)
    {
        var rows = profiles.Where(x => x != null).ToList();
        int length = rows.Count == 0 ? 0 : rows.Max(x => x.Length);
        var result = new object[length];
        for (int index = 0; index < length; index++)
        {
            var values = rows.Where(x => index < x.Length)
                .Select(x => ToFiniteDouble(x[index]))
                .Where(double.IsFinite)
                .ToArray();
            result[index] = values.Length == 0 ? double.NaN : values.Average();
        }
        return result;
    }

    private static double ToFiniteDouble(object? value)
    {
        double result = value switch
        {
            JsonElement element when element.ValueKind == JsonValueKind.Number => element.GetDouble(),
            IConvertible convertible => Convert.ToDouble(convertible, CultureInfo.InvariantCulture),
            _ => double.NaN
        };
        return result is -9999 or 999 ? double.NaN : result;
    }

    private int GetIntegrationMinutes() => SelectedIntegrationInterval switch
    {
        "5分钟" => 5,
        "10分钟" => 10,
        "30分钟" => 30,
        _ => 1
    };

    private static string GetProductUnit(string product) => product switch
    {
        "水平风向" => "°",
        "载噪比" or "回波强度" => "dB",
        "风切变" => "s⁻¹",
        "湍流强度" => "%",
        "消光系数" => "km⁻¹",
        "后向散射系数" => "km⁻¹·sr⁻¹",
        "PM10" or "PM2.5" => "μg/m³",
        "能见度" => "km",
        _ => "m/s"
    };

    private static double FindFiniteMaximum(IEnumerable<double[]> data)
    {
        var values = data.SelectMany(x => x).Where(double.IsFinite).ToArray();
        return values.Length == 0 ? 1 : values.Max();
    }

    private static double FindFiniteMaximum(double[,] data)
    {
        var values = data.Cast<double>().Where(double.IsFinite).ToArray();
        return values.Length == 0 ? 1 : values.Max();
    }
}
