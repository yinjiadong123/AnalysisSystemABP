using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Logging;
using AlgorithmEx;
using AlgorithmEx.Algorithm;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Models;
using AnalysisSystem.Application.Tools;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic.FileIO;
using Nito.AsyncEx;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Text;
using Volo.Abp.Domain.Repositories;
using WindyDataStandardFormatLib;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace AnalysisSystem.Application.Services
{
    [RadarType(LIDARTYPE.Windy)]
    public class WindyDetectionTaskAppService : DetectionTaskAppServiceBase<WindyDetectionTask, WindyDetectionTaskDto>, IWindyDetectionTaskAppService
    {
        private readonly IConfigurationService _configuration;
        private readonly ILogger<WindyDetectionTaskAppService> _logger;
        private readonly IAlgorithmService<WindyDetectionTask> _algorithmService;
        private readonly IAlgorithmService<WindyDeviceStatus> _deviceService;
        private readonly IDetectionTaskRepository<WindyDetectionTask> _detectionTaskRepository;
        private readonly IDetectionTaskRepository<WindyDeviceStatus> _windyDeviceRepository;
        private readonly IMapper _mapper;

        // ProductsData 中存在 NaN/Infinity 的 float/double 字段，需放宽序列化，否则会抛 ArgumentException
        private static readonly JsonSerializerOptions ProductDataJsonOptions = new()
        {
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            Converters = { new Object2DArrayJsonConverter() }
        };

        public WindyDetectionTaskAppService(IConfigurationService configuration,
        IDetectionTaskRepository<WindyDetectionTask> detectionTaskRepository,
        IAlgorithmService<WindyDetectionTask> algorithmService,
        IDetectionTaskRepository<WindyDeviceStatus> windyDeviceRepository,
            ILogger<WindyDetectionTaskAppService> logger,
            IMapper mapper)
            : base(detectionTaskRepository, mapper, logger)
        {
            _configuration = configuration;
            _logger = logger;
            _algorithmService = algorithmService;
            _detectionTaskRepository = detectionTaskRepository;
            _windyDeviceRepository = windyDeviceRepository;
            _mapper = mapper;

        }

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

        private static IMapper CreateMapper()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<WindyDetectionTask, WindyDetectionTaskDto>()
                    .ForMember(dest => dest.ProcessId,
                              opt => opt.MapFrom(src => src.ProcessId))
                    .ForMember(dest => dest.DetectMode,
                              opt => opt.MapFrom(src => src.DetectMode))
                    .ForMember(dest => dest.StartTime,
                              opt => opt.MapFrom(src => src.StartTime))
                    .ForMember(dest => dest.EndTime,
                              opt => opt.MapFrom(src => src.EndTime))
                    .ForMember(dest => dest.StartAngle,
                              opt => opt.MapFrom(src => src.StartAngle))
                    .ForMember(dest => dest.EndAngle,
                              opt => opt.MapFrom(src => src.EndAngle))
                    .ForMember(dest => dest.StepAngle,
                              opt => opt.MapFrom(src => src.StepAngle))
                    .ForMember(dest => dest.Remark,
                              opt => opt.MapFrom(src => src.Remark));

                cfg.CreateMap<WindyDetectionTask, DetectionTaskDtoBase>();
                cfg.CreateMap<WindyRawData, WindyRawDataDto>();
            });
            return configuration.CreateMapper();
        }

        public async Task<ListResultDto<DetectionTaskDtoBase>> AnalysisAndSaveFilesAsync(List<string> files)
        {
            if (files == null || files.Count == 0)
            {
                return new ListResultDto<DetectionTaskDtoBase>(new List<DetectionTaskDtoBase>());
            }

            // 分批处理：每 200 个文件为一组，"解析 → 批量入库"完成后再处理下一组，
            // 避免一次性解析全部文件导致内存溢出（每组只持有 200 个文件的实体）
            const int batchSize = 200;
            var results = new List<DetectionTaskDtoBase>(files.Count);

            for (int offset = 0; offset < files.Count; offset += batchSize)
            {
                var batch = files.Skip(offset).Take(batchSize).ToList();

                // ① 解析阶段：逐个文件解析（算法服务对文件加锁且共享状态，串行执行），只构建实体并搬移文件
                var analyzedTasks = new List<WindyDetectionTask>(batch.Count);
                foreach (var file in batch)
                {
                    analyzedTasks.Add(await AnalyzeFileAsync(file));
                }

                // ② 入库阶段：本批一次性批量写入，替代逐条 InsertAsync，显著减少数据库往返
                var tasksToSave = analyzedTasks.Where(t => t != null).ToList();
                if (tasksToSave.Count > 0)
                {
                    await _detectionTaskRepository.InsertBatchAsync(tasksToSave);
                }

                // ③ 映射本批结果（解析失败的位置为 null），随后本批实体即可被 GC 回收
                results.AddRange(analyzedTasks
                    .Select(t => (DetectionTaskDtoBase)_mapper.Map<WindyDetectionTaskDto>(t)));
            }

            return new ListResultDto<DetectionTaskDtoBase>(results);
        }

        /// <summary>
        /// 解析单个文件：算法分析 + 备份文件搬移，不写数据库（入库统一由 InsertBatchAsync 批量完成）。
        /// </summary>
        private async Task<WindyDetectionTask> AnalyzeFileAsync(string file)
        {
            // 状态文件（STA）已在算法服务中解析并入库，此处只处理基数据/数据产品文件
            var task = await _algorithmService.AnalyzeFileAsync(file);
            if (task == null) return null;

            //TODO 已完成入库的文件备份至备份目录，并按照
            foreach (FileType type in Enum.GetValues(typeof(FileType)))
            {
                if (file.ToUpper().Contains(type.ToString()))
                {
                    string movePath = BuildBakPath(type, file);
                    if (FileHelper.CutFile(file, movePath, true))
                    {
                        FileInfo fileInfo = new FileInfo(file);
                        string newFileName = string.Empty;
                        if (fileInfo.Name.Contains(Common.FlagStr))
                        {
                            newFileName = Path.Combine(movePath, fileInfo.Name.Replace(Common.FlagStr, string.Empty));
                            File.Move(Path.Combine(movePath, fileInfo.Name), newFileName);
                        }
                        else
                        {
                            newFileName = Path.Combine(movePath, fileInfo.Name);
                        }
                        if (task.WindyRawDatas?.Count > 0)
                        {
                            task.WindyRawDatas.First().data_path = Path.GetRelativePath(AppConfig.FilePaths.RawDataBackupDirectory, newFileName);
                        }
                    }
                }
            }

            // 关键点：task 是 new 出来的实体，不会被 DI 注入 LocalEventBus；
            // 事件发布由仓储在批量入库后统一完成。
            return task;
        }
        private string BuildBakPath(FileType type, string file)
        {
            string temp = type.ToString();
            if (type == FileType._B_)
            {
                temp = "Base";
            }
            else if (type == FileType._P_)
            {
                if (file.Contains(Common.FlagStr))
                {
                    temp = "Product" + Common.FlagStr;
                }
                else
                {
                    temp = "Product";
                }
            }

            DateTime time = FileHelper.GetDateStringByFilename(file).AddHours(8);
            string movePath = Path.Combine(AppConfig.FilePaths.RawDataBackupDirectory, temp, time.Year.ToString(), time.Month.ToString(), time.Day.ToString());
            return movePath;
        }

        public override async Task<DetectionTaskDtoBase> GetTaskDataByTaskIdAsync(string taskId, DateTime? startTime = null, DateTime? endTime = null, bool includeProcessedDatas = false)
        {
            try
            {
                var task = await _detectionTaskRepository.GetTaskByProcessIdAsync(
                        taskId,
                        startTime ?? DateTime.MinValue,
                        endTime ?? DateTime.MaxValue,
                        includeProcessedDatas);

                if (task == null)
                {
                    return null;
                }

                var detectionTaskDto = _mapper.Map<WindyDetectionTaskDto>(task);
                if (string.Equals(task.DetectMode?.Trim(), "PPI", StringComparison.OrdinalIgnoreCase))
                {
                    PopulatePpiTaskData(task, detectionTaskDto);
                    return detectionTaskDto;
                }
                if (string.Equals(task.DetectMode?.Trim(), "RHI", StringComparison.OrdinalIgnoreCase))
                {
                    PopulateRhiTaskData(task, detectionTaskDto);
                    return detectionTaskDto;
                }
                // 解析产品数据并以 JSON 字符串挂到对应的 WindyRawDataDto 上返回
                if (task.WindyRawDatas != null && detectionTaskDto.WindyRawDatas != null)
                {
                    var windyDataFormat = new WindyDataFormat();
                    var rawDatas = task.WindyRawDatas.ToList();
                    // PPI / DBS 任务的基数据、产品文件格式一致，均需读取并填充 product_data
                    var mode = task.DetectMode?.Trim().ToLowerInvariant() ?? "";
                    if (mode == "ppi" || mode == "dbs")
                    {
                        var settings = AppConfig.FilePaths;
                        var targetCount = settings.DbsTargetColumnCount > 0 ? settings.DbsTargetColumnCount : 800;
                        var gap = TimeSpan.FromMinutes(30);
                        bool IsBaseRecord(WindyRawData raw) => Path.GetFileName(raw.data_path?.Replace('\\', '/'))
                            ?.Contains("_B_", StringComparison.OrdinalIgnoreCase) == true;
                        ProductsData? ReadSample(WindyRawData raw)
                        {
                            var relative = (raw.data_path ?? "").TrimStart('\\', '/').Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
                            var path = Path.Combine(settings.RawDataBackupDirectory, relative);
                            if (!File.Exists(path)) return null;
                            try
                            {
                                var result = windyDataFormat.Read(path, out var success);
                                return success && result != null &&
                                    ((result.RawResolutionProducts?.Count ?? 0) > 0 || (result.RadialDataList?.Count ?? 0) > 0)
                                    ? result : null;
                            }
                            catch (Exception ex) { _logger.LogWarning(ex, "DBS 文件解析失败: {Path}", path); return null; }
                        }
                        // 两类文件的采集时刻并非总是相同。基数据独立分桶，避免风廓线代表点挤掉可反演的扫描周期。
                        var profiles = mode == "dbs" ? rawDatas.Where(raw => !IsBaseRecord(raw)) : rawDatas;
                        var bins = DbsDataDilutionPolicy.CreateSamplingBins(profiles.Select(x => x.detect_time), targetCount, gap);
                        var samples = DbsDataDilutionPolicy.SelectUsableSamples(rawDatas, bins,
                            raw => mode == "dbs" && IsBaseRecord(raw) ? null : ReadSample(raw));
                        if (mode == "dbs")
                        {
                            var baseBins = DbsDataDilutionPolicy.CreateSamplingBins(rawDatas.Where(IsBaseRecord).Select(x => x.detect_time), targetCount, gap);
                            samples = samples.Concat(DbsDataDilutionPolicy.SelectUsableSamples(rawDatas, baseBins,
                                raw => IsBaseRecord(raw) ? ReadSample(raw) : null));
                        }
                        bool aerosolEnabled = IsAerosolPlatformSupported();
                        bool aerosolNativeUnavailable = false;
                        bool sawDbsBase = false;
                        int lastBaseRawIndex = -1;      // 最新一条基数据在 WindyRawDatas 中的索引
                        ProductsData? lastBaseProduct = null; // 只序列化最新基数据，所有反演结果仅保存廓线
                        foreach (var sample in samples)
                        {
                            int i = sample.Key;
                            if (i >= detectionTaskDto.WindyRawDatas.Count) continue;
                            var rawData = rawDatas[i];
                            var productsData = sample.Value;
                            string filename = rawData.data_path ?? "";
                            string stem = Path.GetFileNameWithoutExtension(filename.Replace('\\', '/'));
                            bool isBase = IsBaseRecord(rawData);
                                         if (!isBase && stem.Contains("092"))//水平风速
                                        {
                                            detectionTaskDto.HorizontalSpeed = productsData.HorizontalSpeed;
                                            // 累积抽稀时间序列（时间 → 高度廓线），供前端垂直伪彩图
                                            if (productsData.HorizontalSpeed != null)
                                            {
                                                detectionTaskDto.HorizontalSpeedSeries[rawData.detect_time] = productsData.HorizontalSpeed;
                                                // 高度轴取自产品文件的 Range 参数（Start + i*GateResolution）
                                                if (detectionTaskDto.HeightLevels == null && productsData.Range != null && productsData.Range.GatesNum > 0)
                                                {
                                                    var heights = new object[productsData.Range.GatesNum];
                                                    for (int k = 0; k < productsData.Range.GatesNum; k++)
                                                        heights[k] = (double)(productsData.Range.Start + k * productsData.Range.GateResolution);
                                                    detectionTaskDto.HeightLevels = heights;
                                                }
                                            }
                                        }
                                         else if (!isBase && stem.Contains("093"))//水平风向
                                        {
                                            detectionTaskDto.HorizontalDirection = productsData.HorizontalDirection;
                                            // 累积抽稀时间序列（时间 → 高度廓线），供前端垂直伪彩图
                                            if (productsData.HorizontalDirection != null)
                                            {
                                                detectionTaskDto.HorizontalDirectionSeries[rawData.detect_time] = productsData.HorizontalDirection;
                                            }
                                        }
                                        else if (!isBase && stem.Contains("095"))//DBS 实时风廓线（列表格式：高度/HWD/HWS/VWS）
                                        {
                                            // 廓线数据：按高度索引的一维数组，与 HeightLevels 一一对应
                                            detectionTaskDto.HorizontalSpeed = productsData.HorizontalSpeed;
                                            detectionTaskDto.HorizontalDirection = productsData.HorizontalDirection;

                                            // 累积抽稀时间序列（时间 → 高度廓线），供前端垂直伪彩图
                                            if (productsData.HorizontalSpeed != null)
                                            {
                                                detectionTaskDto.HorizontalSpeedSeries[rawData.detect_time] = productsData.HorizontalSpeed;
                                            }
                                            if (productsData.HorizontalDirection != null)
                                            {
                                                detectionTaskDto.HorizontalDirectionSeries[rawData.detect_time] = productsData.HorizontalDirection;
                                            }
                                            if (productsData.VerticalSpeed != null && !detectionTaskDto.VerticalSpeed.ContainsKey(rawData.detect_time))
                                            {
                                                detectionTaskDto.VerticalSpeed.Add(rawData.detect_time, productsData.VerticalSpeed);
                                            }

                                            // 高度轴：列表格式解析后 Range.Value 即实际高度数组（GatesNum 未设置，不能用 Start+k*Resolution）
                                            if (detectionTaskDto.HeightLevels == null && productsData.Range?.Value != null && productsData.Range.Value.Length > 0)
                                            {
                                                //var heights = new object[productsData.Range.Value.Length];
                                                //for (int k = 0; k < heights.Length; k++)
                                                //    heights[k] = (double)productsData.Range.Value[k];
                                                detectionTaskDto.HeightLevels = productsData.Range.Value.Select(o => (object)o).ToArray();
                                            }
                                        }
                                        else//基数据
                                         {
                                             if (mode == "dbs" && productsData.RadialDataList.Count > 0)
                                             {
                                                 sawDbsBase = true;
                                                 if (aerosolEnabled && !aerosolNativeUnavailable)
                                                 {
                                                     try
                                                     {
                                                         productsData.DataAnalsis();
                                                         AddDbsAerosolProfile(detectionTaskDto, productsData, rawData.detect_time);
                                                     }
                                                     catch (Exception ex)
                                                     {
                                                         aerosolNativeUnavailable = ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException;
                                                         if (detectionTaskDto.AerosolCalculationWarning == null || aerosolNativeUnavailable)
                                                         {
                                                             detectionTaskDto.AerosolCalculationWarning = $"气溶胶反演失败：{ex.Message}";
                                                             _logger.LogWarning(ex, "DBS 气溶胶反演失败，任务 {TaskId}，文件 {File}", taskId, filename);
                                                         }
                                                     }
                                                 }
                                             }

                                             // 完整基数据只保留最新一条的 product_data：
                                            // 全量序列化（每条数 MB）会使响应体膨胀到数百 MB 导致 OOM
                                            if (productsData.RadialDataList.Count > 0 &&
                                                (lastBaseRawIndex < 0 || rawData.detect_time >= rawDatas[lastBaseRawIndex].detect_time))
                                            {
                                                lastBaseProduct = productsData;
                                                lastBaseRawIndex = i;
                                            }

                                            for (int j = 0; j < productsData.RadialDataList.Count; j++)
                                            {
                                                var time = productsData.EndTime;
                                                if (!detectionTaskDto.Bandwidth.ContainsKey(time))
                                                {
                                                    detectionTaskDto.Bandwidth.Add(time, productsData.RadialDataList[j].BandWidth);
                                                }
                                                if (!detectionTaskDto.CNR.ContainsKey(time))
                                                {
                                                    detectionTaskDto.CNR.Add(time, productsData.RadialDataList[j].CNR);
                                                }
                                                if (!detectionTaskDto.RadialSpeed.ContainsKey(time))
                                                {
                                                    detectionTaskDto.RadialSpeed.Add(time, productsData.RadialDataList[j].RadialSpeed);
                                                }
                                                // SpectralData 谱数据体积过大（每径向数百点 × 全部基数据），
                                                // 前端未使用，不填充以避免 OOM
                                                if (!detectionTaskDto.H_Angles.ContainsKey(time))
                                                {
                                                    detectionTaskDto.H_Angles.Add(time, productsData.RadialDataList[j].RadialInfo.Azimuth);
                                                }
                                                if (!detectionTaskDto.V_Angles.ContainsKey(time))
                                                {
                                                    detectionTaskDto.V_Angles.Add(time, productsData.RadialDataList[j].RadialInfo.Elevation);
                                                }

                                            }
                                        }
                        }
                        // 循环结束后把最新一条基数据的 product_data 挂到对应 raw 上（只保留一条）
                        if (lastBaseRawIndex >= 0 && lastBaseProduct != null)
                        {
                            detectionTaskDto.WindyRawDatas[lastBaseRawIndex].product_data = mode == "dbs"
                                ? JsonSerializer.Serialize(lastBaseProduct, ProductDataJsonOptions)
                                : SerializeBaseProduct(lastBaseProduct, taskId);
                        }
                        if (mode == "dbs" && detectionTaskDto.AerosolHeightLevels == null && detectionTaskDto.AerosolCalculationWarning == null)
                            detectionTaskDto.AerosolCalculationWarning = !sawDbsBase ? "所选任务没有可读取的 DBS 基数据，无法反演气溶胶产品。"
                                : !aerosolEnabled ? "未找到气溶胶算法库。" : "DBS 基数据没有生成气溶胶廓线，请检查扫描模式和径向数是否为 4 的整数倍。";
                        if (mode == "dbs" && detectionTaskDto.HorizontalSpeedSeries.Count > 0)
                        {
                            try { DbsWindProductsCalculator.CalculateWithNativeLibrary(detectionTaskDto); }
                            catch (Exception ex)
                            {
                                detectionTaskDto.WindCalculationWarning = $"风切变和湍流计算失败：{ex.Message}";
                                _logger.LogWarning(ex, "DBS 风切变和湍流计算失败，任务 {TaskId}", taskId);
                            }
                        }
                    }

                }

                return detectionTaskDto;
            }
            catch (Exception e)
            {

                throw;
            }
        }

        private static void AddDbsAerosolProfile(WindyDetectionTaskDto dto, ProductsData scan, DateTime time)
        {
            var product = scan.RawResolutionProducts?.FirstOrDefault();
            var ranges = scan.Range?.Value;
            if (product?.EXT == null || ranges == null || product.EXT.Length != ranges.Length) return;

            // 单张伪彩图只能使用同一套距离库；不同分辨率不直接按索引拼接。
            if (dto.AerosolHeightLevels == null)
                dto.AerosolHeightLevels = ranges.Select(value => (object)value).ToArray();
            else if (dto.AerosolHeightLevels.Length != ranges.Length || !dto.AerosolHeightLevels.Cast<float>().SequenceEqual(ranges))
                return;

            Add(dto.ExtinctionSeries, product.EXT);
            Add(dto.BackscatterSeries, product.BCS);
            Add(dto.Pm10Series, product.PM10);
            Add(dto.Pm25Series, product.PM25);
            Add(dto.VisibilitySeries, product.Visibilities);

            void Add(Dictionary<DateTime, object[]> series, object[]? values)
            {
                if (values?.Length == ranges.Length) series.TryAdd(time, values);
            }
        }

        private static bool IsAerosolPlatformSupported() => OperatingSystem.IsLinux() || (OperatingSystem.IsWindows() &&
            File.Exists(Path.Combine(AppContext.BaseDirectory, "Dll", "WindAerosolAnalysis.dll")));

        private string SerializeBaseProduct(ProductsData product, string taskId)
        {
            if (IsAerosolPlatformSupported())
            {
                try { product.DataAnalsis(); }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "测风气溶胶反演失败，任务 {TaskId}，保留基数据", taskId);
                }
            }
            return JsonSerializer.Serialize(product, ProductDataJsonOptions);
        }

        private void PopulateRhiTaskData(WindyDetectionTask task, WindyDetectionTaskDto dto)
        {
            if (task.WindyRawDatas == null || dto.WindyRawDatas == null) return;
            var raws = task.WindyRawDatas.ToList();
            var format = new WindyDataFormat();
            foreach (var entry in raws.Select((raw, index) => new { Raw = raw, Index = index })
                         .Where(x => x.Index < dto.WindyRawDatas.Count &&
                             Path.GetFileName(x.Raw.data_path ?? "").Contains("_B_", StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(x => x.Raw.detect_time))
            {
                var relative = (entry.Raw.data_path ?? "").TrimStart('\\', '/')
                    .Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
                var path = Path.Combine(AppConfig.FilePaths.RawDataBackupDirectory, relative);
                if (!File.Exists(path))
                {
                    _logger.LogWarning("RHI 基数据文件不存在: {Path}", path);
                    continue;
                }
                try
                {
                    var product = format.Read(path, out var success);
                    if (!success || product?.RadialDataList == null || product.RadialDataList.Count == 0)
                    {
                        _logger.LogWarning("RHI 基数据文件解析失败或无径向: {Path}", path);
                        continue;
                    }
                    dto.WindyRawDatas[entry.Index].product_data = SerializeBaseProduct(product, task.ProcessId);
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "RHI 基数据文件读取失败: {Path}", path);
                }
            }
        }

        // PPI 是单次扫描的平面栅格，不能复用 DBS 的 300 秒抽稀/高度廓线处理。
        private void PopulatePpiTaskData(WindyDetectionTask task, WindyDetectionTaskDto dto)
        {
            if (task.WindyRawDatas == null || dto.WindyRawDatas == null) return;
            var candidates = task.WindyRawDatas
                .Select((raw, index) => new
                {
                    Raw = raw, Index = index,
                    Name = Path.GetFileNameWithoutExtension((raw.data_path ?? "").Replace('\\', '/'))
                })
                .Where(r => r.Name.Length >= 29)
                // 文件中的扫描时间是同批 B/092/093 的共同标识，数据库入库时间可能相差数秒。
                .GroupBy(r => new { Stamp = r.Name.Substring(15, 14), r.Raw.lidar_code, r.Raw.source_type })
                .OrderByDescending(g => g.Key.Stamp, StringComparer.Ordinal)
                .ThenBy(g => g.Key.source_type);
            var format = new WindyDataFormat();
            foreach (var scan in candidates)
            {
                ProductsInfo? speed = null, direction = null;
                bool hasData = false;
                foreach (var entry in scan)
                {
                    bool isBase = entry.Name.Contains("_B_", StringComparison.OrdinalIgnoreCase);
                    bool isSpeed = entry.Name.EndsWith("_092", StringComparison.Ordinal);
                    bool isDirection = entry.Name.EndsWith("_093", StringComparison.Ordinal);
                    if (!isBase && !isSpeed && !isDirection) continue;
                    string relative = (entry.Raw.data_path ?? "").TrimStart('\\', '/')
                        .Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
                    string path = Path.Combine(AppConfig.FilePaths.RawDataBackupDirectory, relative);
                    if (!File.Exists(path))
                    {
                        _logger.LogWarning("PPI 文件不存在: {Path}", path);
                        continue;
                    }
                    var product = format.Read(path, out bool success);
                    if (!success || product == null)
                    {
                        _logger.LogWarning("PPI 文件解析失败: {Path}", path);
                        continue;
                    }
                    hasData = true;
                    if (isBase && entry.Index < dto.WindyRawDatas.Count)
                        dto.WindyRawDatas[entry.Index].product_data = SerializeBaseProduct(product, task.ProcessId);
                    else if (isSpeed) speed = product.RawResolutionProducts.FirstOrDefault();
                    else if (isDirection) direction = product.RawResolutionProducts.FirstOrDefault();
                    dto.PpiScanTime = entry.Raw.detect_time;
                }
                if (!hasData) continue;
                var metadata = speed?.PPIArray != null ? speed : direction;
                if (metadata?.PPIArray != null)
                {
                    dto.PpiGridSizeX = metadata.PPIArray.GetLength(0);
                    dto.PpiGridSizeY = metadata.PPIArray.GetLength(1);
                    dto.PpiGridXResolution = metadata.PpiXResolution;
                    dto.PpiGridYResolution = metadata.PpiYResolution;
                    dto.HorizontalSpeed = FlattenPpiRaster(speed, metadata);
                    dto.HorizontalDirection = FlattenPpiRaster(direction, metadata);
                }
                // 最新扫描缺某产品时保持 null，绝不混入旧扫描的风速/风向。
                break;
            }
        }

        private static object[]? FlattenPpiRaster(ProductsInfo? product, ProductsInfo metadata)
        {
            var matrix = product?.PPIArray;
            if (matrix == null || matrix.GetLength(0) != metadata.PPIArray.GetLength(0)
                || matrix.GetLength(1) != metadata.PPIArray.GetLength(1)
                || product!.PpiXResolution != metadata.PpiXResolution
                || product.PpiYResolution != metadata.PpiYResolution) return null;
            var flat = new object[matrix.Length];
            for (int x = 0; x < matrix.GetLength(0); x++)
                for (int y = 0; y < matrix.GetLength(1); y++)
                    flat[x * matrix.GetLength(1) + y] = matrix[x, y];
            return flat;
        }

        // 将 data1 中“有值”的属性合并到 data 对应属性上（data1 覆盖 data）
        private static ProductsData AppendProductsData(ProductsData data, ProductsData data1)
        {
            if (data == null) return data1;
            if (data1 == null) return data;

            foreach (var property in typeof(ProductsData).GetProperties())
            {
                // 只处理可读写属性，跳过 HorizontalSpeed/SpectralData 等只读计算属性
                if (!property.CanRead || !property.CanWrite) continue;

                var value = property.GetValue(data);
                if (value == null)
                {
                    var value1 = property.GetValue(data1);
                    if (HasValue(value1))
                    {
                        property.SetValue(data, value1);
                    }
                }
                
            }

            return data;
        }

        private static bool HasValue(object value)
        {
            if (value == null) return false;

            if (value is string s) return s.Length > 0;

            // 集合按“非空集合”判断
            if (value is System.Collections.ICollection collection) return collection.Count > 0;
            if (value is System.Collections.IEnumerable enumerable)
                return enumerable.GetEnumerator().MoveNext();

            // 值类型按“非默认值”判断
            var type = value.GetType();
            if (type.IsValueType)
                return !value.Equals(Activator.CreateInstance(type));

            // 其它引用类型：非 null 即视为有值
            return true;
        }

        /// <summary>
        /// 将 object[,] 序列化为 [["a","b"],["c","d"]]，反序列化同理。
        /// System.Text.Json 原生不支持多维数组，所以这里走自定义转换器。
        /// </summary>
        private sealed class Object2DArrayJsonConverter : JsonConverter<object[,]>
        {
            public override object[,] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    throw new JsonException("Expected array for object[,]");

                var rows = new List<object[]>();
                foreach (var row in doc.RootElement.EnumerateArray())
                {
                    var rowArr = JsonSerializer.Deserialize<object[]>(row.GetRawText(), options);
                    rows.Add(rowArr ?? Array.Empty<object>());
                }

                if (rows.Count == 0)
                    return new object[0, 0];

                int width = rows[0].Length;
                var result = new object[rows.Count, width];
                for (int r = 0; r < rows.Count; r++)
                {
                    var rowArr = rows[r];
                    for (int c = 0; c < width && c < rowArr.Length; c++)
                    {
                        result[r, c] = rowArr[c];
                    }
                }
                return result;
            }

            public override void Write(Utf8JsonWriter writer, object[,] value, JsonSerializerOptions options)
            {
                writer.WriteStartArray();
                int rows = value.GetLength(0);
                int cols = value.GetLength(1);
                for (int r = 0; r < rows; r++)
                {
                    var rowArr = new object[cols];
                    for (int c = 0; c < cols; c++)
                    {
                        rowArr[c] = value[r, c];
                    }
                    JsonSerializer.Serialize(writer, rowArr, options);
                }
                writer.WriteEndArray();
            }
        }

        public async Task<ListResultDto<WindyDeviceStatusRoot>> GetDeviceStatusList(DateTime start, DateTime end)
        {
            var status=await _windyDeviceRepository.GetListAsync(start, end);
            var statusDto = _mapper.Map<List<WindyDeviceStatusDto>>(status);
            var tasks = statusDto.Select(s => ParseWindyStatus(s.StatusInfo));
            var statusList = await Task.WhenAll(tasks);
            return new ListResultDto<WindyDeviceStatusRoot>(statusList);
        }

        private async Task<WindyDeviceStatusRoot> ParseWindyStatus(string statusString)
        {
            var str = ZipHelper.GZipDecompress(statusString);
            WindyDeviceStatusRoot windyDeviceStatusRoot= XmlHelper.XMLDeserialize<WindyDeviceStatusRoot>(str);
            return windyDeviceStatusRoot;
        }
    }


}
