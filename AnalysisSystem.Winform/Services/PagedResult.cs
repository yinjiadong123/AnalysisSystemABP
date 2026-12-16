namespace AnalysisSystem.Winform.Services;

/// <summary>
/// 分页结果（对应后端 Volo.Abp.Application.Dtos.PagedResultDto 的 JSON 结构）。
/// </summary>
public class PagedResult<T>
{
    public int TotalCount { get; set; }

    public List<T> Items { get; set; } = new();
}
