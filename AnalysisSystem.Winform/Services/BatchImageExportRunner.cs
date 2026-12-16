using AnalysisSystem.Application.Contracts.Dtos;

namespace AnalysisSystem.Winform.Services;

public static class BatchImageExportRunner
{
    public sealed record Progress(int Completed, int Total, int Succeeded, int Failed, string Message);
    public sealed record Result(int Succeeded, int Failed, IReadOnlyList<string> Errors);

    public static async Task<Result> RunAsync(
        IReadOnlyList<DetectionTaskDtoBase> tasks, IReadOnlyList<string> products, string mode, string directory,
        Func<DetectionTaskDtoBase, CancellationToken, Task<WindyDetectionTaskDto?>> load,
        Func<DetectionTaskDtoBase, WindyDetectionTaskDto, string, CancellationToken, Task<byte[]?>> render,
        IProgress<Progress>? progress, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(directory)) throw new DirectoryNotFoundException("导出目录不存在。");
        if (products.Count == 0) throw new ArgumentException("请选择至少一种数据产品。");
        var total = checked(tasks.Count * products.Count);
        var done = 0;
        var succeeded = 0;
        var errors = new List<string>();
        foreach (var task in tasks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            WindyDetectionTaskDto? data = null;
            string? loadError = null;
            try { data = await load(task, cancellationToken); if (data == null) loadError = "没有数据"; }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception ex) { loadError = ex.Message; }
            foreach (var product in products)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    if (loadError != null) throw new InvalidOperationException(loadError);
                    var bytes = await render(task, data!, product, cancellationToken);
                    if (bytes == null || bytes.Length == 0) throw new InvalidOperationException("没有可绘制的数据");
                    cancellationToken.ThrowIfCancellationRequested();
                    var stem = $"{Safe(mode)}_{task.StartTime:yyyyMMddHHmmss}_{Safe(task.ProcessId)}_{Safe(product)}";
                    await WriteUniqueAsync(directory, stem, bytes, cancellationToken);
                    succeeded++;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
                catch (Exception ex) { errors.Add($"{task.ProcessId} {product}: {ex.Message}"); }
                done++;
                progress?.Report(new Progress(done, total, succeeded, errors.Count, $"{task.ProcessId} {product}"));
            }
        }
        return new Result(succeeded, errors.Count, errors);
    }

    private static string Safe(string? value)
    {
        var invalid = Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\' }).ToHashSet();
        var text = new string((value ?? "").Select(c => invalid.Contains(c) || char.IsControl(c) ? '_' : c).ToArray()).Trim().TrimEnd('.');
        if (text.Length > 80) text = text[..80];
        return string.IsNullOrWhiteSpace(text) || text is "." or ".." ? "unnamed" : text;
    }

    private static async Task WriteUniqueAsync(string directory, string stem, byte[] bytes, CancellationToken token)
    {
        for (var index = 0; ; index++)
        {
            token.ThrowIfCancellationRequested();
            var path = Path.Combine(directory, stem + (index == 0 ? "" : $"_{index}") + ".png");
            FileStream stream;
            try { stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true); }
            catch (IOException) when (File.Exists(path)) { continue; }
            // 一旦创建目标文件，先写完整张图片；取消在下一张图片前生效。
            await using (stream) { await stream.WriteAsync(bytes, CancellationToken.None); }
            return;
        }
    }
}
