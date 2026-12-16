using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Winform.ViewModels;
using Moq;
using Xunit;
using Avalonia.Headless.XUnit;

namespace AnalysisSystem.Application.Tests.Services;

public class BatchExportTests
{
    [AvaloniaFact]
    public void Batch_renderer_uses_existing_clipped_host_and_keeps_it_empty_after_render()
    {
        Avalonia.Application.Current!.Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
        Avalonia.Application.Current.Styles.Add(new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://OxyPlot.AvaloniaCore/")) { Source = new Uri("avares://OxyPlot.AvaloniaCore/Themes/Default.axaml") });
        var host = new Avalonia.Controls.Canvas { ClipToBounds = true, Opacity = 0, Width = 1, Height = 1 };
        var owner = new Avalonia.Controls.Window { Content = host, Width = 500, Height = 400 };
        owner.Show(); owner.UpdateLayout();
        var model = new AnalysisMainViewModel { SelectedMode = "PPI", PpiData = [[5, 10], [5, 10], [5, 10], [5, 10]] };
        var method = typeof(BatchImageRenderer).GetMethod("RenderPlot", [typeof(AnalysisMainViewModel), typeof(Avalonia.Controls.Canvas)]);
        Assert.NotNull(method);
        var bytes = Assert.IsType<byte[]>(method!.Invoke(null, [model, host]));
        using var image = SkiaSharp.SKBitmap.Decode(bytes);
        Assert.NotNull(image);
        var colors = new HashSet<uint>();
        for (var y = 0; y < image.Height; y += 8) for (var x = 0; x < image.Width; x += 8) colors.Add((uint)image.GetPixel(x, y));
        Assert.True(colors.Count > 10);
        Assert.Empty(host.Children);
        Assert.Same(owner, Avalonia.Controls.TopLevel.GetTopLevel(host));
        owner.Close();
    }
    [AvaloniaFact]
    public void Batch_renderer_does_not_export_an_all_missing_rhi_product()
    {
        var model = new AnalysisMainViewModel { SelectedMode = "RHI", RhiData = new double[,] { { double.NaN, double.NaN }, { double.NaN, double.NaN } } };
        Assert.Null(BatchImageRenderer.RenderPlot(model, new Avalonia.Controls.Canvas()));
    }
    [AvaloniaFact]
    public async Task Real_ppi_scan_produces_a_png_through_batch_runner()
    {
        var path = Environment.GetEnvironmentVariable("WINDY_PPI_TEST_FILE");
        if (string.IsNullOrWhiteSpace(path)) return;
        Avalonia.Application.Current!.Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
        Avalonia.Application.Current.Styles.Add(new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://OxyPlot.AvaloniaCore/")) { Source = new Uri("avares://OxyPlot.AvaloniaCore/Themes/Default.axaml") });
        var host = CreateHost(out var owner);
        var imported = LocalFileImportService.Read([path]);
        var directory = Path.Combine(Path.GetTempPath(), "windy-batch-real-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var result = await BatchImageExportRunner.RunAsync([imported.Task], ["径向速度"], "PPI", directory,
            (_, _) => Task.FromResult<WindyDetectionTaskDto?>(imported.Data),
            (task, data, product, _) => Task.FromResult(BatchImageRenderer.RenderPlot(
                AnalysisMainViewModel.CreateBatchPlot("PPI", product, task, data, imported.Start, imported.End, 0, 5000), host)),
            null, CancellationToken.None);
        Assert.Equal(1, result.Succeeded);
        var file = Assert.Single(Directory.GetFiles(directory, "*.png"));
        using var image = SkiaSharp.SKBitmap.Decode(file);
        Assert.NotNull(image);
        var colors = new HashSet<uint>();
        for (var y = 0; y < image.Height; y += 8)
            for (var x = 0; x < image.Width; x += 8) colors.Add((uint)image.GetPixel(x, y));
        Assert.True(colors.Count > 10);
        owner.Close();
    }
    [AvaloniaFact]
    public void Batch_render_uses_isolated_models_for_dbs_ppi_and_rhi()
    {
        Avalonia.Application.Current!.Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
        Avalonia.Application.Current.Styles.Add(new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://OxyPlot.AvaloniaCore/")) { Source = new Uri("avares://OxyPlot.AvaloniaCore/Themes/Default.axaml") });
        var host = CreateHost(out var owner);
        var time = new DateTime(2026, 4, 9, 10, 0, 0);
        var task = new DetectionTaskDtoBase { ProcessId = "test", StartTime = time, EndTime = time.AddMinutes(1) };
        var data = new WindyDetectionTaskDto { HeightLevels = [200d, 500d],
            HorizontalSpeedSeries = new() { [time] = [3d, 4d], [time.AddMinutes(1)] = [5d, 6d] },
            HorizontalSpeed = [1d, 2d, 3d, 4d], HorizontalDirection = [10d, 20d, 30d, 40d],
            PpiGridSizeX = 2, PpiGridSizeY = 2, PpiGridXResolution = 50, PpiGridYResolution = 50 };
        data.WindyRawDatas.Add(new WindyRawDataDto { detect_time = time, product_data =
            "{\"Range\":{\"Start\":0,\"GateResolution\":100,\"GatesNum\":2},\"RadialDataList\":[" +
            "{\"RadialInfo\":{\"Azimuth\":0,\"Elevation\":0,\"AngularResolution\":90},\"RadialSpeed\":[1,2]}," +
            "{\"RadialInfo\":{\"Azimuth\":90,\"Elevation\":90,\"AngularResolution\":90},\"RadialSpeed\":[3,4]}]}" });
        foreach (var (mode, product) in new[] { ("DBS", "水平风速"), ("PPI", "径向速度"), ("PPI", "水平风速"), ("RHI", "径向速度") })
        {
            var model = AnalysisMainViewModel.CreateBatchPlot(mode, product, task, data, time, time.AddMinutes(1), 0, 2000);
            var png = BatchImageRenderer.RenderPlot(model, host);
            Assert.NotNull(png);
            using var image = SkiaSharp.SKBitmap.Decode(png);
            Assert.NotNull(image);
            var colors = new HashSet<uint>();
            var colored = 0;
            for (var y = 0; y < image.Height; y += 8)
                for (var x = 0; x < image.Width; x += 8)
                {
                    var pixel = image.GetPixel(x, y);
                    colors.Add((uint)pixel);
                    if (Math.Max(pixel.Red, Math.Max(pixel.Green, pixel.Blue)) - Math.Min(pixel.Red, Math.Min(pixel.Green, pixel.Blue)) > 40) colored++;
                }
            Assert.True(colors.Count > 10, $"{mode}/{product} 图片缺少图形内容");
            Assert.True(colored > 20, $"{mode}/{product} 图片缺少伪彩内容");
        }
        owner.Close();
    }
    [AvaloniaFact]
    public void Batch_renderer_produces_real_nonblank_png_for_ppi()
    {
        Avalonia.Application.Current!.Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
        Avalonia.Application.Current.Styles.Add(new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://OxyPlot.AvaloniaCore/")) { Source = new Uri("avares://OxyPlot.AvaloniaCore/Themes/Default.axaml") });
        var host = CreateHost(out var owner);
        var data = new double[][] { [5, 10], [5, 10], [5, 10], [5, 10] };
        var model = new AnalysisMainViewModel { SelectedMode = "PPI", PpiData = data, DisplayDistanceMin = 0, DisplayDistanceMax = 2000, PpiValueMin = 0, PpiValueMax = 30 };
        var bytes = Assert.IsType<byte[]>(BatchImageRenderer.RenderPlot(model, host));
        using var image = SkiaSharp.SKBitmap.Decode(bytes);
        Assert.NotNull(image);
        Assert.True(image.Width >= 600 && image.Height >= 400);
        var distinct = new HashSet<uint>();
        for (var y = 0; y < image.Height; y += 8)
            for (var x = 0; x < image.Width; x += 8) distinct.Add((uint)image.GetPixel(x, y));
        Assert.True(distinct.Count > 10, "图片没有有效图表内容");
        owner.Close();
    }
    private static Avalonia.Controls.Canvas CreateHost(out Avalonia.Controls.Window owner)
    {
        var host = new Avalonia.Controls.Canvas { ClipToBounds = true, Opacity = 0, Width = 1, Height = 1 };
        owner = new Avalonia.Controls.Window { Content = host, Width = 500, Height = 400 };
        owner.Show(); owner.UpdateLayout();
        return host;
    }
    [Fact]
    public async Task Batch_runner_keeps_other_products_running_after_one_render_failure()
    {
        var directory = Path.Combine(Path.GetTempPath(), "windy-batch-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var tasks = new List<DetectionTaskDtoBase> { new() { ProcessId = "task", StartTime = DateTime.Today } };
        var loadCount = 0;
        var result = await BatchImageExportRunner.RunAsync(tasks, ["失败", "成功"], "PPI", directory,
            (_, _) => { loadCount++; return Task.FromResult<WindyDetectionTaskDto?>(new WindyDetectionTaskDto()); },
            (_, _, product, _) => product == "失败" ? throw new InvalidOperationException("没有数据") : Task.FromResult<byte[]?>([1, 2, 3]),
            null, CancellationToken.None);
        Assert.Equal(1, loadCount);
        Assert.Equal(1, result.Succeeded);
        Assert.Equal(1, result.Failed);
        Assert.Single(result.Errors);
        Assert.Single(Directory.GetFiles(directory));
    }
    [Fact]
    public async Task Batch_runner_renders_products_once_per_task_and_never_overwrites()
    {
        var type = typeof(AnalysisMainViewModel).Assembly.GetType("AnalysisSystem.Winform.Services.BatchImageExportRunner");
        Assert.NotNull(type);
        var method = type!.GetMethod("RunAsync");
        Assert.NotNull(method);
        var dir = Path.Combine(Path.GetTempPath(), "windy-batch-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var tasks = new List<DetectionTaskDtoBase> { new() { ProcessId = "task-a", StartTime = new DateTime(2025, 1, 1) } };
        Func<DetectionTaskDtoBase, CancellationToken, Task<WindyDetectionTaskDto?>> load = (_, _) => Task.FromResult<WindyDetectionTaskDto?>(new WindyDetectionTaskDto());
        var calls = new List<string>();
        Func<DetectionTaskDtoBase, WindyDetectionTaskDto, string, CancellationToken, Task<byte[]?>> render = (_, _, product, _) => { calls.Add(product); return Task.FromResult<byte[]?>([1, 2, 3]); };
        var initial = Path.Combine(dir, "PPI_20250101000000_task-a_径向速度.png");
        await File.WriteAllTextAsync(initial, "existing");
        var result = (Task)method!.Invoke(null, [tasks, new[] { "径向速度", "谱宽" }, "PPI", dir, load, render, null, CancellationToken.None])!;
        await result;
        Assert.Equal(new[] { "径向速度", "谱宽" }, calls);
        Assert.Equal("existing", await File.ReadAllTextAsync(initial));
        Assert.Equal(3, Directory.GetFiles(dir).Length);
    }
    [Fact]
    public async Task Batch_export_reader_propagates_cancellation_before_fetching()
    {
        var api = new Mock<IAnalysisApiClient>(MockBehavior.Strict);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => BatchExportTaskReader.ReadAllAsync(api.Object, "PPI", DateTime.Today, DateTime.Today, cancellation.Token));
        api.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Batch_export_reader_reports_incomplete_pages()
    {
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync(It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [], TotalCount = 2 });
        await Assert.ThrowsAsync<InvalidOperationException>(() => BatchExportTaskReader.ReadAllAsync(api.Object, "DBS", DateTime.Today, DateTime.Today, CancellationToken.None));
    }
    [Fact]
    public async Task Batch_export_reads_all_history_pages_without_duplicates()
    {
        var start = new DateTime(2025, 1, 1);
        var api = new Mock<IAnalysisApiClient>();
        var records = Enumerable.Range(0, 205).Select(i => new DetectionTaskDtoBase { ProcessId = $"task-{i}", DetectMode = "PPI", StartTime = start.AddMinutes(i) }).ToList();
        api.Setup(x => x.GetTasksAsync("PPI", start, start.AddDays(1), It.IsAny<int>(), 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync((string? _, DateTime? _, DateTime? _, int page, int size, CancellationToken _) =>
                new PagedResult<DetectionTaskDtoBase> { Items = records.Skip((page - 1) * size).Take(size).ToList(), TotalCount = records.Count });
        var type = typeof(AnalysisMainViewModel).Assembly.GetType("AnalysisSystem.Winform.Services.BatchExportTaskReader");
        Assert.NotNull(type);
        var method = type!.GetMethod("ReadAllAsync");
        Assert.NotNull(method);
        var result = await (Task<List<DetectionTaskDtoBase>>)method!.Invoke(null, [api.Object, "PPI", start, start.AddDays(1), CancellationToken.None])!;
        Assert.Equal(205, result.Count);
        Assert.Equal(205, result.Select(x => x.ProcessId).Distinct().Count());
        api.Verify(x => x.GetTasksAsync("PPI", start, start.AddDays(1), It.IsAny<int>(), 100, It.IsAny<CancellationToken>()), Times.Exactly(3));
    }
}
