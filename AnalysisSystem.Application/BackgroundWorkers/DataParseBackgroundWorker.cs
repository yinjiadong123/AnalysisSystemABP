

using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Events;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus;
using Volo.Abp.Threading;

namespace AnalysisSystem.Application.BackgroundWorkers
{
    // Infrastructure/BackgroundWorkers/DataParseBackgroundWorker.cs
    [ExposeServices(typeof(DataParseBackgroundWorker))]
    public class DataParseBackgroundWorker : AsyncPeriodicBackgroundWorkerBase, IBackgroundWorker
    {
        private readonly ILogger<DataParseBackgroundWorker> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ConcurrentDictionary<Guid, Timer> _runningTasks = new();
        private readonly IConfigurationService _configuration;
        private FileSystemWatcher _fileWatcher;
        private readonly ConcurrentDictionary<string, DateTime> _lastChangeTime = new();
        private readonly ConcurrentQueue<string> AddedFiles = new();
        private bool _fileWatcherInitialized = false;
        public event Func<double> HistoryCompletedRateChanged;

        public AppSettings AppConfig
        {
            get
            {
                lock (this)
                {
                    if (appSettings == null)
                        appSettings = _configuration.GetAppSettingsAsync().Result;
                    return appSettings;
                }

            }
        }
        private AppSettings appSettings;

        public DataParseBackgroundWorker(
        AbpAsyncTimer timer,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<DataParseBackgroundWorker> logger,
        IConfigurationService configuration
        )
        : base(timer, serviceScopeFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _serviceScopeFactory = serviceScopeFactory;

            // 设置执行间隔（毫秒）
            Timer.Period = 30000;

            // 设置任务名称（可选）
            Timer.RunOnStart = true;

            // 订阅配置变更事件，路径变更时重启文件监控
            _configuration.ConfigurationChanged += OnConfigurationChanged;

            _logger.LogInformation("DataParseBackgroundWorker 初始化完成，轮询间隔: {Period}ms", Timer.Period);
        }

        /// <summary>
        /// 配置变更处理 - 当监控路径变更时重启文件监控
        /// </summary>
        private void OnConfigurationChanged(object sender, ConfigurationChangedEventArgs e)
        {
            try
            {
                _logger.LogInformation("检测到配置变更: {Section}", e.SectionName);

                // 刷新内存中的配置
                lock (this)
                {
                    appSettings = null;
                }

                // 重启文件监控
                Task.Run(async () =>
                {
                    try
                    {
                        StopFileWatcher();
                        _fileWatcherInitialized = false;

                        // 重新启动文件监控（如果启用）
                        var settings = _configuration.GetAppSettingsAsync().GetAwaiter().GetResult();
                        if (settings.FilePaths.IsStartup)
                        {
                            await StartFileWatcherAsync();
                            _fileWatcherInitialized = true;
                            _logger.LogInformation("文件监控已根据新配置重启");
                        }
                        else
                        {
                            _logger.LogInformation("文件监控已关闭（IsStartup=false）");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "重启文件监控失败");
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理配置变更失败");
            }
        }

        private void StopFileWatcher()
        {
            if (_fileWatcher != null)
            {
                _fileWatcher.EnableRaisingEvents = false;
                _fileWatcher.Changed -= OnConfigFileChanged;
                _fileWatcher.Created -= OnConfigFileChanged;
                _fileWatcher.Renamed -= OnConfigFileChanged;
                _fileWatcher.Dispose();
                _fileWatcher = null;
                _logger.LogInformation("文件监控已停止");
            }
        }
        protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
        {
            try
            {
                // 兜底：FilePathSettings 可能在 appsettings.json / appsettings.custom.json 都没配置；
                // 此时 AppConfig.FilePaths 为空对象，下面所有业务路径都要走 null-safe。
                var filePaths = AppConfig?.FilePaths;
                if (filePaths == null || !filePaths.IsStartup)
                    return;

                // 兜底：IntervalTime 为 0/负 会导致 ABP 定时器立即重新触发，行为退化为"死循环"，
                // 这里强制保底 30s。
                if (filePaths.IntervalTime <= 0)
                {
                    _logger.LogWarning("FilePaths.IntervalTime 配置无效（{Value}），回退为默认 30s", filePaths.IntervalTime);
                    filePaths.IntervalTime = 30;
                }
                // 首次执行时启动文件监控
                if (!_fileWatcherInitialized)
                {
                    _logger.LogInformation("首次执行，启动文件监控...");
                    await StartFileWatcherAsync();
                    _fileWatcherInitialized = true;
                }

                //var configuration = workerContext.Services.GetConfiguration();
                _logger.LogDebug("开始执行数据解析后台任务");
                //appSettings = appSettings?? await _configuration.GetAppSettingsAsync();
                // 动态更新定时器周期（如果需要）
                //var intervalTime = _configuration?.GetSection("FilePaths")?.Get<FilePathSettings>()?.IntervalTime ?? 30;
                var intervalTime = AppConfig.FilePaths.IntervalTime;
                if (Timer.Period != intervalTime * 1000)
                {
                    Timer.Period = intervalTime * 1000;
                    _logger.LogInformation("更新轮询间隔为: {Interval}秒", intervalTime);
                }
                //await MakeupHistoryFilesByPathAsync(config.FilePaths.RawDataDirectory, config.FilePaths.FileType, config.FilePaths.LastAnalysisTime);
                // 1. 获取配置
                //var config = GetConfiguration();

                // 2. 查找需要处理的数据文件
                //var filesToProcess = await FindFilesToProcessAsync(config);

                //if (filesToProcess.Any())
                //{
                //    _logger.LogInformation("发现 {FileCount} 个待处理文件", filesToProcess.Count);

                //    // 3. 处理文件
                //    await ProcessFilesAsync(filesToProcess, config);
                //}
                //else
                //{
                //    _logger.LogDebug("没有发现待处理文件");
                //}
                if (AddedFiles.Count > 0)
                {
                    // 从队列中取出所有待处理的文件
                    var filesToProcess = new List<string>();
                    while (AddedFiles.TryDequeue(out var filePath))
                    {
                        filesToProcess.Add(filePath);
                    }

                    if (filesToProcess.Count > 0)
                    {
                        _logger.LogInformation("开始处理 {FileCount} 个文件", filesToProcess.Count);
                        
                        using var scope = _serviceScopeFactory.CreateScope();
                        var radarType = _configuration.GetRadarType();
                        var appServiceFactory = scope.ServiceProvider.GetRequiredService<IDetectionTaskAppServiceFactory>();
                        var appService = appServiceFactory.GetAppService(radarType);
                        await appService.AnalysisAndSaveFilesAsync(filesToProcess);
                        
                        _logger.LogInformation("已完成处理 {FileCount} 个文件", filesToProcess.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据解析后台任务执行失败");
                // 清空队列中的所有文件
                while (AddedFiles.TryDequeue(out _)) { }
            }
        }

        // 监听文件变更
        private async Task StartFileWatcherAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(AppConfig.FilePaths.RawDataDirectory))
                {
                    _logger.LogWarning("文件监控路径为空，跳过启动");
                    return;
                }

                if (!Directory.Exists(AppConfig.FilePaths.RawDataDirectory))
                {
                    _logger.LogWarning("文件监控路径不存在: {Path}", AppConfig.FilePaths.RawDataDirectory);
                    return;
                }

                // 加载历史文件
                await MakeupHistoryFilesByPathAsync(
                    AppConfig.FilePaths.RawDataDirectory,
                    AppConfig.FilePaths.FileType,
                    AppConfig.FilePaths.LastAnalysisTime,DateTime.MaxValue);

                // 创建文件监控器
                _fileWatcher = new FileSystemWatcher(AppConfig.FilePaths.RawDataDirectory)
                {
                    // 使用空字符串匹配所有文件（*.* 在 FileSystemWatcher 中行为异常）
                    Filter = string.IsNullOrEmpty(AppConfig.FilePaths.FileType) ? "" : AppConfig.FilePaths.FileType,
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime | NotifyFilters.Size,
                    IncludeSubdirectories = true,
                    EnableRaisingEvents = true
                };

                //_fileWatcher.Changed += OnConfigFileChanged;
                _fileWatcher.Created += OnConfigFileChanged;
                //_fileWatcher.Renamed += OnConfigFileChanged;
                _fileWatcher.Error += OnFileWatcherError;

                // 启用事件
                _fileWatcher.EnableRaisingEvents = true;

                _logger.LogInformation("文件监控已启动: {Path}, 过滤器: {Filter}",
                    AppConfig.FilePaths.RawDataDirectory,
                    AppConfig.FilePaths.FileType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "启动文件监控失败");
            }
        }

        private void OnFileWatcherError(object sender, ErrorEventArgs e)
        {
            _logger.LogError(e.GetException(), "文件监控发生错误");
        }

        private void OnConfigFileChanged(object sender, FileSystemEventArgs e)
        {
            // 过滤掉目录事件（IncludeSubdirectories=true 时会触发子目录事件）
            // 使用 FileAttributes 检查而非 Directory.Exists，因为新文件刚创建时可能尚未完全可见
            try
            {
                if ((File.GetAttributes(e.FullPath) & FileAttributes.Directory) == FileAttributes.Directory)
                {
                    return;
                }
            }
            catch
            {
                // 文件可能尚未完全写入，忽略异常
                return;
            }

            // 防抖处理：同一文件1秒内只处理一次变更
            var now = DateTime.Now;
            if (_lastChangeTime.TryGetValue(e.FullPath, out var lastChange) &&
                (now - lastChange).TotalSeconds < 1)
            {
                return;
            }

            _lastChangeTime[e.FullPath] = now;

            _logger.LogInformation("检测到配置文件变更: {Path}, 变更类型: {ChangeType}",
                e.FullPath, e.ChangeType);

            // 重新加载配置
            _ = Task.Run(async () =>
            {
                try
                {
                    // 等待文件写入完成
                    await Task.Delay(500);
                    // 检查文件是否存在且可访问
                    if (File.Exists(e.FullPath))
                    {
                        // ConcurrentQueue 是线程安全的，无需 lock
                        AddedFiles.Enqueue(e.FullPath);
                        _logger.LogDebug("文件已添加到处理队列: {Path}", e.FullPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "添加文件到队列失败: {Path}", e.FullPath);
                }
            });
        }

        private async Task<bool> MakeupHistoryFilesByPathAsync(string path, string regex, DateTime lastTime,DateTime endTime)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    _logger.LogDebug("目录不存在，跳过: {Path}", path);
                    return false;
                }

                // 递归处理子目录
                var subDirectories = Directory.GetDirectories(path);
                foreach (var subDir in subDirectories)
                {
                    await MakeupHistoryFilesByPathAsync(subDir, regex, lastTime, endTime);
                }

                // 检查当前目录是否需要处理
                var dirInfo = new DirectoryInfo(path);
                //if (dirInfo.CreationTime <= lastTime|| dirInfo.CreationTime>endTime)
                //{
                //    if(dirInfo.CreationTime <= lastTime)
                //        _logger.LogDebug("目录创建时间早于最后分析时间，跳过: {Path}", path);
                //    else
                //        _logger.LogDebug("目录创建时间超过结束时间，跳过: {Path}", path);
                //    return false;
                //}

                // 查找需要处理的文件
                var files = Directory.GetFiles(path, regex)
                    //.Select(f=>new { FileTxt=f,TimeOnly= GetFileTime(f) })
                    //.Where(f => f.TimeOnly > lastTime&& f.TimeOnly<endTime)
                    //.Select(f=>f.FileTxt)
                    .ToArray();

                if (files.Length == 0)
                {
                    _logger.LogDebug("目录 {Path} 中没有需要处理的文件", path);
                    return false;
                }

                _logger.LogInformation("发现 {FileCount} 个待处理文件: {Path}", files.Length, path);

                // 处理文件
                using var scope = _serviceScopeFactory.CreateScope();
                var radarType = _configuration.GetRadarType();
                var appServiceFactory = scope.ServiceProvider.GetRequiredService<IDetectionTaskAppServiceFactory>();
                var appService = appServiceFactory.GetAppService(radarType);

                var taskResult = await appService.AnalysisAndSaveFilesAsync(files.ToList());

                // 更新最后分析时间
                if (taskResult !=null&& taskResult.Items.Count > 0)
                {
                    var firstResult = taskResult.Items.FirstOrDefault();
                    if (firstResult is DetectionTaskDto detectionTask)
                    {
                        AppConfig.FilePaths.LastAnalysisTime = detectionTask.EndTime;
                        await _configuration.UpdateAppSettingsAsync(AppConfig);
                        _logger.LogInformation("更新最后分析时间: {Time}", detectionTask.EndTime);
                    }
                    else if (firstResult is WindyDetectionTaskDto windyTask)
                    {
                        AppConfig.FilePaths.LastAnalysisTime = windyTask.EndTime;
                        await _configuration.UpdateAppSettingsAsync(AppConfig);
                        
                        _logger.LogInformation("更新最后分析时间: {Time}", windyTask.EndTime);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理历史数据路径失败: {Path}", path);
                return false;
            }
        }

        private DateTime GetFileTime(string filename)
        {
            try
            {
                string timeString = Path.GetFileName(filename);
                if (appSettings.FilePaths.RadarType == AlgorithmEx.Model.LIDARTYPE.Windy)
                {
                    timeString = timeString.Split('_')[4];

                }
                else if (appSettings.FilePaths.RadarType == AlgorithmEx.Model.LIDARTYPE.MPL || appSettings.FilePaths.RadarType == AlgorithmEx.Model.LIDARTYPE.VIS)
                {
                    timeString = timeString.Replace(".", "");
                    if (timeString.Contains('2'))
                    {
                        timeString = timeString.Substring(timeString.IndexOf('2'), 14);
                    }
                }
                return DateTime.ParseExact(timeString, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
            }
            catch (Exception e)
            {
                _logger.LogWarning(e, "解析文件时间失败: {Filename}", filename);
                return DateTime.MinValue;
            }
        }

        //private async Task<int> GetPollingInterval()
        //{
        //    // 从配置获取轮询间隔，默认30秒
        //    AppSettings settings = await _configuration.GetAppSettingsAsync();
        //    return settings.Database.CommandTimeout;
        //    //return _configuration.GetValue("DataProcessing:PollingInterval", 30000);
        //}
        //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        //{
        //    _logger.LogInformation("数据解析后台工作者已启动");
        //    // 延迟启动，让其他服务先初始化
        //    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        //    // 启动时加载所有启用的任务
        //    //await LoadEnabledTasksAsync();
        //    // 创建定时器
        //    var interval = 5000; //_configuration.GetValue("DataProcessing:PollingInterval", 30000);
        //    _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(interval));

        //    while (!stoppingToken.IsCancellationRequested)
        //    {
        //        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        //    }

        //    // 停止所有任务
        //    StopAllTasks();
        //}
        private async void DoWork(object state)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            {
                try
                {
                    //var dataParseService = scope.ServiceProvider.GetRequiredService<IDataParseService>();
                    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                    // 执行数据处理逻辑
                    //await dataParseService.ProcessNewFilesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "执行数据处理任务时发生错误");
                }
            }
        }
        public async Task StartTaskAsync(Guid taskId)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var parseTaskRepository = scope.ServiceProvider.GetRequiredService<IDetectionTaskAppService>();

            //var task = await parseTaskRepository.GetAsync(taskId);
            //if (task.IsEnabled && !_runningTasks.ContainsKey(taskId))
            //{
            //    var timer = new Timer(
            //        async _ => await ExecuteParseTaskAsync(taskId),
            //        null,
            //        TimeSpan.Zero,
            //        TimeSpan.FromSeconds(task.PollingInterval)
            //    );

            //    _runningTasks[taskId] = timer;
            //    _logger.LogInformation("启动数据解析任务: {TaskName} (ID: {TaskId})", task.TaskName, taskId);
            //}
        }

        public Task StopTaskAsync(Guid taskId)
        {
            if (_runningTasks.TryRemove(taskId, out var timer))
            {
                timer?.Dispose();
                _logger.LogInformation("停止数据解析任务: {TaskId}", taskId);
            }
            return Task.CompletedTask;
        }

        private async Task LoadEnabledTasksAsync()
        {
            //using var scope = _serviceScopeFactory.CreateScope();
            //var parseTaskRepository = scope.ServiceProvider.GetRequiredService<IRepository<DataParseTask, Guid>>();

            //var enabledTasks = await parseTaskRepository.GetListAsync(x => x.IsEnabled);

            //foreach (var task in enabledTasks)
            //{
            //    await StartTaskAsync(task.Id);
            //}

            //_logger.LogInformation("已加载 {Count} 个启用的数据解析任务", enabledTasks.Count);
        }

        private void StopAllTasks()
        {
            foreach (var (taskId, timer) in _runningTasks)
            {
                timer?.Dispose();
            }
            _runningTasks.Clear();
            _logger.LogInformation("已停止所有数据解析任务");
        }

        private async Task ExecuteParseTaskAsync(Guid taskId)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            try
            {
                var parseService = scope.ServiceProvider.GetRequiredService<IDataParseOrchestrationService>();
                await parseService.ExecuteParseTaskAsync(taskId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行数据解析任务失败: {TaskId}", taskId);
            }
        }



    }

    // 编排服务
    public interface IDataParseOrchestrationService
    {
        Task ExecuteParseTaskAsync(Guid taskId);
    }

    //public class DataParseOrchestrationService : IDataParseOrchestrationService
    //{
    //    private readonly IRepository<DataParseTask, Guid> _parseTaskRepository;
    //    private readonly IRepository<ParseTaskExecution, Guid> _executionRepository;
    //    private readonly IDataParseService _dataParseService;
    //    private readonly ILidarDataProcessingService _dataProcessingService;
    //    private readonly ILogger<DataParseOrchestrationService> _logger;

    //    public DataParseOrchestrationService(
    //        IRepository<DataParseTask, Guid> parseTaskRepository,
    //        IRepository<ParseTaskExecution, Guid> executionRepository,
    //        IDataParseService dataParseService,
    //        ILidarDataProcessingService dataProcessingService,
    //        ILogger<DataParseOrchestrationService> logger)
    //    {
    //        _parseTaskRepository = parseTaskRepository;
    //        _executionRepository = executionRepository;
    //        _dataParseService = dataParseService;
    //        _dataProcessingService = dataProcessingService;
    //        _logger = logger;
    //    }

    //    public async Task ExecuteParseTaskAsync(Guid taskId)
    //    {
    //        var task = await _parseTaskRepository.GetAsync(taskId);
    //        if (!task.IsEnabled) return;

    //        var execution = new ParseTaskExecution(taskId);
    //        await _executionRepository.InsertAsync(execution);

    //        try
    //        {
    //            task.MarkAsRunning();
    //            await _parseTaskRepository.UpdateAsync(task);

    //            _logger.LogInformation("开始执行数据解析任务: {TaskName}", task.TaskName);

    //            // 1. 扫描数据目录
    //            var dataFiles = await ScanDataFilesAsync(task.DataSourcePath, task.FilePattern);
    //            _logger.LogInformation("扫描到 {FileCount} 个数据文件", dataFiles.Count);

    //            var processedCount = 0;
    //            var productCount = 0;

    //            // 2. 处理每个文件
    //            foreach (var filePath in dataFiles)
    //            {
    //                try
    //                {
    //                    var result = await ProcessDataFileAsync(filePath, task.LidarDeviceId);
    //                    if (result)
    //                    {
    //                        processedCount++;
    //                        productCount++;
    //                    }
    //                }
    //                catch (Exception ex)
    //                {
    //                    _logger.LogWarning(ex, "处理数据文件失败: {FilePath}", filePath);
    //                }
    //            }

    //            // 3. 更新任务状态
    //            execution.MarkAsCompleted(processedCount, productCount);
    //            task.MarkAsCompleted(processedCount, productCount);

    //            await _executionRepository.UpdateAsync(execution);
    //            await _parseTaskRepository.UpdateAsync(task);

    //            _logger.LogInformation("数据解析任务完成: {TaskName}, 处理文件: {ProcessedCount}, 生成产品: {ProductCount}",
    //                task.TaskName, processedCount, productCount);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "数据解析任务执行失败: {TaskName}", task.TaskName);

    //            execution.MarkAsFailed(ex.Message);
    //            task.MarkAsFailed(ex.Message);

    //            await _executionRepository.UpdateAsync(execution);
    //            await _parseTaskRepository.UpdateAsync(task);
    //        }
    //    }

    //    private async Task<List<string>> ScanDataFilesAsync(string dataSourcePath, string filePattern)
    //    {
    //        if (!Directory.Exists(dataSourcePath))
    //        {
    //            throw new DirectoryNotFoundException($"数据目录不存在: {dataSourcePath}");
    //        }

    //        var files = Directory.GetFiles(dataSourcePath, filePattern)
    //            .Where(f => !f.EndsWith(".processed")) // 排除已处理的文件
    //            .ToList();

    //        return await Task.FromResult(files);
    //    }

    //    private async Task<bool> ProcessDataFileAsync(string filePath, Guid deviceId)
    //    {
    //        try
    //        {
    //            // 1. 读取原始数据文件
    //            var rawDataFile = await _dataParseService.ReadRawDataFileAsync(filePath);

    //            // 2. 解析数据（这里需要确定使用哪个算法，可以根据设备配置或文件名等）
    //            var algorithmId = await DetermineAlgorithmIdAsync(deviceId, rawDataFile);
    //            var processedData = await _dataParseService.ParseRawDataAsync(rawDataFile, algorithmId);

    //            // 3. 创建数据产品
    //            await _dataProcessingService.AddProcessedDataAsync(
    //                await GetOrCreateDetectionTaskAsync(deviceId),
    //                rawDataFile.CreationTime,
    //                processedData
    //            );

    //            // 4. 标记文件为已处理
    //            await MarkFileAsProcessedAsync(filePath);

    //            return true;
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "处理数据文件失败: {FilePath}", filePath);
    //            return false;
    //        }
    //    }

    //    private async Task<Guid> DetermineAlgorithmIdAsync(Guid deviceId, RawDataFile rawDataFile)
    //    {
    //        // 根据设备配置或文件特征确定使用的算法
    //        // 这里简化处理，返回默认算法ID
    //        using var scope = _serviceScopeFactory.CreateScope();
    //        var algorithmRepository = scope.ServiceProvider.GetRequiredService<IRepository<Algorithm, Guid>>();

    //        var defaultAlgorithm = await algorithmRepository.FirstOrDefaultAsync(x => x.IsActive);
    //        return defaultAlgorithm?.Id ?? throw new Exception("没有找到可用的算法");
    //    }

    //    private async Task<string> GetOrCreateDetectionTaskAsync(Guid deviceId)
    //    {
    //        // 获取或创建检测任务
    //        // 这里简化处理，创建一个新的任务ID
    //        return $"AUTO_{deviceId}_{DateTime.Now:yyyyMMddHHmmss}";
    //    }

    //    private async Task MarkFileAsProcessedAsync(string filePath)
    //    {
    //        var processedPath = filePath + ".processed";
    //        File.Move(filePath, processedPath);
    //    }
}

