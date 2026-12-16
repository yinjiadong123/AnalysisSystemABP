namespace AnalysisSystem.Winform.Services;

/// <summary>
/// 后端 API 连接配置（对应 appsettings.json 中的 Api 节）。
/// </summary>
public class ApiOptions
{
    public string BaseUrl { get; set; } = "http://localhost:5000";

    public int TimeoutSeconds { get; set; } = 30;
}
