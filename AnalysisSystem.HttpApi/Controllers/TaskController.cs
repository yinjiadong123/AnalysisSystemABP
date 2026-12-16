using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;

namespace AnalysisSystem.HttpApi.Controllers
{
    /// <summary>
    /// 任务管理API控制器
    /// </summary>
    [Route("api/v1/tasks")]
    [ApiController]
    [Produces("application/json")]
    public class TaskController : AbpController
    {
        private readonly IConfigurationService _configuration;
        private readonly IDetectionTaskAppServiceFactory _appServiceFactory;
        public TaskController(IConfigurationService configuration, IDetectionTaskAppServiceFactory appServiceFactory)
        {
            _configuration = configuration;
            _appServiceFactory = appServiceFactory;
        }

        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="lidarCode">设备代码</param>
        /// <param name="lidarType">雷达类型</param>
        /// <param name="detectMode">探测模式</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="includeProcessedDatas">是否包含处理数据</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns>任务列表</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<DetectionTaskDtoBase>), StatusCodes.Status200OK)]
        public async Task<PagedResultDto<DetectionTaskDtoBase>> GetListAsync(
            [FromQuery] string? lidarCode = null,
            [FromQuery] string? lidarType = null,
            [FromQuery] string? detectMode = null,
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] bool includeProcessedDatas = false,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            var radarType = _configuration.GetRadarType();
            var appService = _appServiceFactory.GetAppService(radarType);

            var result = await appService.GetListAsync(
                startTime ?? DateTime.MinValue,
                endTime ?? DateTime.MaxValue,
                includeProcessedDatas);

            // 应用过滤条件
            var filteredItems = result.Items.AsEnumerable();

            if (!string.IsNullOrEmpty(detectMode))
                filteredItems = string.Equals(detectMode, "DBS", StringComparison.OrdinalIgnoreCase)
                    ? filteredItems.Where(t => string.Equals(t.DetectMode, detectMode, StringComparison.OrdinalIgnoreCase))
                    : filteredItems.Where(t => t.DetectMode == detectMode);

            // LidarCode 和 LidarType 过滤需要 DetectionTaskDto 类型的对象
            // 由于 DetectionTaskDtoBase 不包含 LidarCode，此处跳过该过滤
            // 如需按雷达代码过滤，可通过 ProcessId 或其他可用字段实现

            var filteredList = filteredItems.ToList();
            var totalCount = filteredList.Count;
            var pagedItems = filteredList
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResultDto<DetectionTaskDtoBase>
            {
                TotalCount = totalCount,
                Items = pagedItems
            };
        }

        /// <summary>
        /// 获取任务详情
        /// </summary>
        /// <param name="processId">任务进程ID</param>
        /// <returns>任务详情</returns>
        [HttpGet("{processId}")]
        [ProducesResponseType(typeof(DetectionTaskDtoBase), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<DetectionTaskDtoBase> GetAsync(string processId)
        {
            var radarType = _configuration.GetRadarType();
            var appService = _appServiceFactory.GetAppService(radarType);

            //var result = await appService.GetListAsync(DateTime.MinValue, DateTime.MaxValue, true);
            //var task = result.Items.FirstOrDefault(t => t.ProcessId == processId);

            var task = await appService.GetTaskDataByTaskIdAsync(processId,DateTime.MinValue, DateTime.MaxValue, true);

            if (task == null)
            {
                throw new BusinessException("TASK_NOT_FOUND").WithData("processId", processId);
            }

            return task;
        }

        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="processId">任务进程ID</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="heightMin">最小高度</param>
        /// <param name="heightMax">最大高度</param>
        /// <returns>任务数据</returns>
        [HttpGet("{processId}/data")]
        [ProducesResponseType(typeof(TaskDataResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<DetectionTaskDtoBase> GetDataAsync(
            string processId,
            [FromQuery] string? dataType = "Extin532",
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] float? heightMin = null,
            [FromQuery] float? heightMax = null)
        {
            var radarType = _configuration.GetRadarType();
            var appService = _appServiceFactory.GetAppService(radarType);

            var taskData = await appService.GetTaskDataByTaskIdAsync(
                processId,
                startTime ?? DateTime.MinValue,
                endTime ?? DateTime.MaxValue,
                true);

            if (taskData == null)
            {
                throw new BusinessException("TASK_NOT_FOUND").WithData("processId", processId);
            }
            return taskData;
        }

        /// <summary>
        /// 导出任务数据
        /// </summary>
        /// <param name="processId">任务进程ID</param>
        /// <param name="format">导出格式 (JSON/CSV)</param>
        /// <param name="dataType">数据类型</param>
        /// <returns>导出的数据文件</returns>
        [HttpGet("{processId}/export")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ExportAsync(
            string processId,
            [FromQuery] string format = "JSON",
            [FromQuery] string? dataType = null)
        {
            var radarType = _configuration.GetRadarType();
            var appService = _appServiceFactory.GetAppService(radarType);

            var taskData = await appService.GetTaskDataByTaskIdAsync(
                processId,
                DateTime.MinValue,
                DateTime.MaxValue,
                true);

            if (taskData == null)
            {
                throw new BusinessException("TASK_NOT_FOUND").WithData("processId", processId);
            }

            var data = await BuildTaskDataResponseAsync(taskData, dataType ?? "Extin532", null, null, null, null);

            var content = format.ToUpperInvariant() switch
            {
                "CSV" => ConvertToCsv(data),
                _ => System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })
            };

            var contentType = format.ToUpperInvariant() == "CSV" ? "text/csv" : "application/json";
            var fileName = $"{processId}_data.{format.ToLowerInvariant()}";

            return File(System.Text.Encoding.UTF8.GetBytes(content), contentType, fileName);
        }

        private async Task<TaskDataResponse> BuildTaskDataResponseAsync(
            DetectionTaskDtoBase task,
            string dataType,
            DateTime? startTime,
            DateTime? endTime,
            float? heightMin,
            float? heightMax)
        {
            var dataPoints = new List<DataPointDto>();
            string lidarCode = string.Empty;

            // 获取原始任务的处理数据
            if (task is DetectionTaskDto detectionTask && detectionTask.ProcessedDatas != null)
            {
                lidarCode = task.ProcessId ?? string.Empty;

                foreach (var processedData in detectionTask.ProcessedDatas)
                {
                    if (startTime.HasValue && processedData.DetectTime < startTime.Value)
                        continue;
                    if (endTime.HasValue && processedData.DetectTime > endTime.Value)
                        continue;

                    var value = GetDataValue(processedData, dataType);
                    if (value.HasValue)
                    {
                        var height = processedData.DataProduct?.HeightInterval ?? 0;

                        if (heightMin.HasValue && height < heightMin.Value)
                            continue;
                        if (heightMax.HasValue && height > heightMax.Value)
                            continue;

                        dataPoints.Add(new DataPointDto
                        {
                            Time = processedData.DetectTime,
                            Height = height,
                            Value = value.Value
                        });
                    }
                }
            }
            else if (task is WindyDetectionTaskDto detectionTaskWindy && detectionTaskWindy.WindyRawDatas != null)
            {

            }
            var statistics = CalculateStatistics(dataPoints);

            return new TaskDataResponse
            {
                ProcessId = task.ProcessId,
                LidarCode = lidarCode,
                DataType = dataType,
                DataPoints = dataPoints,
                Statistics = statistics
            };
        }

        private double? GetDataValue(ProcessedDataDto processedData, string dataType)
        {
            if (processedData.DataProduct == null)
                return null;

            return dataType?.ToUpperInvariant() switch
            {
                "EXTIN532" => double.TryParse(processedData.DataProduct.Extin532, out var v1) ? v1 : null,
                "EXTIN355" => double.TryParse(processedData.DataProduct.Extin355, out var v2) ? v2 : null,
                "DEPOL" => double.TryParse(processedData.DataProduct.Depol, out var v3) ? v3 : null,
                "PM10" => double.TryParse(processedData.DataProduct.PM10, out var v4) ? v4 : null,
                "PM2DOT5" or "PM25" => double.TryParse(processedData.DataProduct.PM2dot5, out var v5) ? v5 : null,
                "PBL" => processedData.DataProduct.PBL.HasValue ? processedData.DataProduct.PBL.Value : null,
                "CLOUDBASE" => processedData.DataProduct.CloudBase.HasValue ? processedData.DataProduct.CloudBase.Value : null,
                "VISIBILITY" => processedData.DataProduct.Visibility.HasValue ? processedData.DataProduct.Visibility.Value : null,
                "AOD" => processedData.DataProduct.AOD.HasValue ? processedData.DataProduct.AOD.Value : null,
                _ => null
            };
        }

        private DataStatisticsDto CalculateStatistics(List<DataPointDto> dataPoints)
        {
            if (dataPoints.Count == 0)
            {
                return new DataStatisticsDto();
            }

            var values = dataPoints.Select(dp => dp.Value).ToList();
            var mean = values.Average();

            return new DataStatisticsDto
            {
                Min = values.Min(),
                Max = values.Max(),
                Mean = mean,
                StdDev = Math.Sqrt(values.Sum(v => Math.Pow(v - mean, 2)) / values.Count)
            };
        }

        private static string ConvertToCsv(TaskDataResponse data)
        {
            var lines = new List<string> { "Time,Height,Value" };
            foreach (var point in data.DataPoints)
            {
                lines.Add($"{point.Time:yyyy-MM-dd HH:mm:ss},{point.Height},{point.Value}");
            }
            return string.Join(Environment.NewLine, lines);
        }
    }

    #region DTOs

    /// <summary>
    /// 数据点DTO
    /// </summary>
    public class DataPointDto
    {
        public DateTime Time { get; set; }
        public float Height { get; set; }
        public double Value { get; set; }
    }

    /// <summary>
    /// 数据统计DTO
    /// </summary>
    public class DataStatisticsDto
    {
        public double Min { get; set; }
        public double Max { get; set; }
        public double Mean { get; set; }
        public double StdDev { get; set; }
    }

    /// <summary>
    /// 任务数据响应DTO
    /// </summary>
    public class TaskDataResponse
    {
        public string ProcessId { get; set; } = string.Empty;
        public string LidarCode { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        public List<DataPointDto> DataPoints { get; set; } = new();
        public DataStatisticsDto Statistics { get; set; } = new();
    }

    #endregion
}
