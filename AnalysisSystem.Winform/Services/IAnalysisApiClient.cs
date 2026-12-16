using AnalysisSystem.Application.Contracts.Dtos;

namespace AnalysisSystem.Winform.Services;

/// <summary>
/// 后端 AnalysisSystem.HttpApi.Host 的 REST 客户端封装。
/// </summary>
public interface IAnalysisApiClient
{
    /// <summary>获取任务列表（api/v1/tasks）。</summary>
    Task<PagedResult<DetectionTaskDtoBase>> GetTasksAsync(
        string? detectMode = null,
        DateTime? startTime = null,
        DateTime? endTime = null,
        int pageIndex = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>获取单个任务详情（api/v1/tasks/{processId}）。</summary>
    Task<DetectionTaskDtoBase?> GetTaskAsync(string processId, CancellationToken cancellationToken = default);

    /// <summary>获取任务数据（api/v1/tasks/{processId}/data），Windy 雷达返回 WindyDetectionTaskDto（含 WindyRawDatas.product_data）。</summary>
    Task<WindyDetectionTaskDto?> GetTaskDataAsync(string processId, CancellationToken cancellationToken = default);

    /// <summary>按时间范围获取任务数据；边界为空时不限制对应方向。</summary>
    Task<WindyDetectionTaskDto?> GetTaskDataAsync(string processId, DateTime? startTime, DateTime? endTime,
        CancellationToken cancellationToken = default);

    /// <summary>获取全部应用配置（api/v1/configuration）。</summary>
    Task<AppSettingDto?> GetAppSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>更新全部应用配置（api/v1/configuration）。</summary>
    Task<AppSettingDto?> UpdateAppSettingsAsync(AppSettingDto settings, CancellationToken cancellationToken = default);

    /// <summary>获取文件监控配置（api/v1/configuration/file-paths）。</summary>
    Task<FilePathSettingsDto?> GetFilePathSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>更新文件监控配置（api/v1/configuration/file-paths）。</summary>
    Task<FilePathSettingsDto?> UpdateFilePathSettingsAsync(FilePathSettingsDto settings, CancellationToken cancellationToken = default);

    /// <summary>重置为默认配置（api/v1/configuration/reset）。</summary>
    Task<AppSettingDto?> ResetConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>获取算法参数（api/v1/configuration/algorithm-parameters，text/plain）。</summary>
    Task<string> GetAlgorithmParametersAsync(CancellationToken cancellationToken = default);

    /// <summary>更新算法参数（api/v1/configuration/algorithm-parameters，text/plain）。</summary>
    Task<bool> UpdateAlgorithmParametersAsync(string parameters, CancellationToken cancellationToken = default);
}
