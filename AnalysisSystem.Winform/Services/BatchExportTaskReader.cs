using AnalysisSystem.Application.Contracts.Dtos;

namespace AnalysisSystem.Winform.Services;

/// <summary>读取完整历史任务列表；不依赖主界面只显示前 100 条的列表。</summary>
public static class BatchExportTaskReader
{
    public static async Task<List<DetectionTaskDtoBase>> ReadAllAsync(
        IAnalysisApiClient api, string mode, DateTime start, DateTime end, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(api);
        if (start > end) throw new ArgumentException("开始时间不能晚于结束时间。");
        const int pageSize = 100;
        var items = new List<DetectionTaskDtoBase>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        for (var pageIndex = 1; ; pageIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await api.GetTasksAsync(mode, start, end, pageIndex, pageSize, cancellationToken);
            if (page.Items.Count == 0)
            {
                if (items.Count < page.TotalCount) throw new InvalidOperationException("历史任务分页结果不完整，请重新查询。");
                break;
            }
            foreach (var task in page.Items)
            {
                if (string.IsNullOrEmpty(task.ProcessId) || !ids.Add(task.ProcessId))
                    throw new InvalidOperationException("历史任务列表存在重复或无效的任务编号，请重新查询。");
                items.Add(task);
            }
            if (items.Count >= page.TotalCount) break;
        }
        return items;
    }
}
