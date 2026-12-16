using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AnalysisSystem.Application.Contracts.Dtos;

namespace AnalysisSystem.Winform.Services;

/// <inheritdoc />
public class AnalysisApiClient : IAnalysisApiClient
{
    private const string TasksRoute = "api/v1/tasks";
    private const string ConfigurationRoute = "api/v1/configuration";
    private const string AlgorithmParametersRoute = "api/v1/configuration/algorithm-parameters";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        // 服务端序列化 ProductsData 时使用 AllowNamedFloatingPointLiterals，可能含 NaN/Infinity 字面量
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    private readonly HttpClient _httpClient;

    public AnalysisApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<PagedResult<DetectionTaskDtoBase>> GetTasksAsync(
        string? detectMode = null,
        DateTime? startTime = null,
        DateTime? endTime = null,
        int pageIndex = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"pageIndex={pageIndex}",
            $"pageSize={pageSize}"
        };
        if (!string.IsNullOrWhiteSpace(detectMode))
            query.Add($"detectMode={Uri.EscapeDataString(detectMode)}");
        if (startTime.HasValue)
            query.Add($"startTime={Uri.EscapeDataString(startTime.Value.ToString("O"))}");
        if (endTime.HasValue)
            query.Add($"endTime={Uri.EscapeDataString(endTime.Value.ToString("O"))}");

        var result = await _httpClient.GetFromJsonAsync<PagedResult<DetectionTaskDtoBase>>(
            $"{TasksRoute}?{string.Join("&", query)}", JsonOptions, cancellationToken);

        return result ?? new PagedResult<DetectionTaskDtoBase>();
    }

    /// <inheritdoc />
    public Task<DetectionTaskDtoBase?> GetTaskAsync(string processId, CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<DetectionTaskDtoBase>(
            $"{TasksRoute}/{Uri.EscapeDataString(processId)}", JsonOptions, cancellationToken);

    /// <inheritdoc />
    public Task<WindyDetectionTaskDto?> GetTaskDataAsync(string processId, CancellationToken cancellationToken = default)
        => GetTaskDataAsync(processId, null, null, cancellationToken);

    /// <inheritdoc />
    public Task<WindyDetectionTaskDto?> GetTaskDataAsync(string processId, DateTime? startTime, DateTime? endTime,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (startTime.HasValue)
            query.Add($"startTime={Uri.EscapeDataString(startTime.Value.ToString("O"))}");
        if (endTime.HasValue)
            query.Add($"endTime={Uri.EscapeDataString(endTime.Value.ToString("O"))}");
        var suffix = query.Count == 0 ? string.Empty : "?" + string.Join("&", query);
        return _httpClient.GetFromJsonAsync<WindyDetectionTaskDto>(
            $"{TasksRoute}/{Uri.EscapeDataString(processId)}/data{suffix}", JsonOptions, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AppSettingDto?> GetAppSettingsAsync(CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<AppSettingDto>(ConfigurationRoute, JsonOptions, cancellationToken);

    /// <inheritdoc />
    public async Task<AppSettingDto?> UpdateAppSettingsAsync(AppSettingDto settings, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PutAsJsonAsync(ConfigurationRoute, settings, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AppSettingDto>(JsonOptions, cancellationToken);
    }

    /// <inheritdoc />
    public Task<FilePathSettingsDto?> GetFilePathSettingsAsync(CancellationToken cancellationToken = default)
        => _httpClient.GetFromJsonAsync<FilePathSettingsDto>($"{ConfigurationRoute}/file-paths", JsonOptions, cancellationToken);

    /// <inheritdoc />
    public async Task<FilePathSettingsDto?> UpdateFilePathSettingsAsync(FilePathSettingsDto settings, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"{ConfigurationRoute}/file-paths", settings, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<FilePathSettingsDto>(JsonOptions, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AppSettingDto?> ResetConfigurationAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsync($"{ConfigurationRoute}/reset", null, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AppSettingDto>(JsonOptions, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<string> GetAlgorithmParametersAsync(CancellationToken cancellationToken = default)
        => await _httpClient.GetStringAsync(AlgorithmParametersRoute, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> UpdateAlgorithmParametersAsync(string parameters, CancellationToken cancellationToken = default)
    {
        using var content = new StringContent(parameters ?? string.Empty, Encoding.UTF8, "text/plain");
        var response = await _httpClient.PutAsync(AlgorithmParametersRoute, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return string.Equals(body.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }
}
