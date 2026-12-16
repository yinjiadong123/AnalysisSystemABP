using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Winform.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;

namespace AnalysisSystem.Winform.Views;

/// <summary>历史数据批量图片导出；使用独立绘图模型，不改变主画面。</summary>
public sealed class BatchExportWindow : Window
{
    private readonly AnalysisMainViewModel _source;
    private readonly DateTime _start;
    private readonly DateTime _end;
    private readonly string _mode;
    private readonly double _rangeMin;
    private readonly double _rangeMax;
    private readonly List<CheckBox> _products = new();
    private readonly Button _startButton = new() { Content = "选择目录并导出", MinWidth = 140 };
    private readonly Button _cancelButton = new() { Content = "取消导出", IsEnabled = false };
    private readonly TextBlock _status = new() { Text = "请选择需要导出的数据产品。", TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly ProgressBar _progress = new() { Minimum = 0, Maximum = 100, Height = 18 };
    private readonly Canvas _renderHost = new() { Width = 1, Height = 1, ClipToBounds = true, Opacity = 0, IsHitTestVisible = false,
        HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
    private CancellationTokenSource? _cancellation;

    public BatchExportWindow(AnalysisMainViewModel source, DateTime start, DateTime end)
    {
        _source = source;
        _start = start;
        _end = end;
        _mode = source.SelectedMode;
        _rangeMin = source.DisplayDistanceMin;
        _rangeMax = source.DisplayDistanceMax;
        Title = "批量导出图片";
        Width = 510; Height = 440; MinWidth = 450; MinHeight = 380;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var names = _mode switch
        {
            "DBS" => new[] { "水平风速", "水平风向", "垂直风速", "径向速度", "谱宽", "载噪比", "风切变", "湍流强度" },
            "PPI" => new[] { "径向速度", "谱宽", "载噪比", "水平风速", "水平风向" },
            "RHI" => new[] { "径向速度", "谱宽", "载噪比", "回波强度" },
            _ => Array.Empty<string>()
        };
        var options = new WrapPanel { Orientation = Orientation.Horizontal };
        foreach (var name in names)
        {
            var check = new CheckBox { Content = name, IsChecked = name == source.SelectedProduct, Margin = new Thickness(5), MinWidth = 120 };
            _products.Add(check);
            options.Children.Add(check);
        }
        var panel = new StackPanel { Spacing = 12, Margin = new Thickness(18) };
        panel.Children.Add(new TextBlock { Text = $"模式：{_mode}　时间：{start:yyyy-MM-dd HH:mm} 至 {end:yyyy-MM-dd HH:mm}" });
        panel.Children.Add(new TextBlock { Text = "选择数据产品（逐任务导出 PNG）" });
        panel.Children.Add(options);
        panel.Children.Add(_progress);
        panel.Children.Add(_status);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        buttons.Children.Add(_startButton); buttons.Children.Add(_cancelButton);
        panel.Children.Add(buttons);
        var root = new Grid { ClipToBounds = true };
        root.Children.Add(new ScrollViewer { Content = panel });
        root.Children.Add(_renderHost);
        Content = root;
        _startButton.Click += async (_, _) => await StartAsync();
        _cancelButton.Click += (_, _) => _cancellation?.Cancel();
        Closing += (_, e) => { if (_cancellation != null) { e.Cancel = true; _cancellation.Cancel(); } };
    }

    private async Task StartAsync()
    {
        var selected = _products.Where(x => x.IsChecked == true).Select(x => x.Content!.ToString()!).ToArray();
        if (selected.Length == 0) { _status.Text = "请至少选择一种数据产品。"; return; }
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "选择图片导出目录", AllowMultiple = false });
        if (folders.Count == 0) return;
        var directory = folders[0].TryGetLocalPath();
        if (string.IsNullOrWhiteSpace(directory)) { _status.Text = "请选择本地目录。"; return; }
        var api = _source.BatchApiClient!;
        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        _startButton.IsEnabled = false; _cancelButton.IsEnabled = true;
        foreach (var check in _products) check.IsEnabled = false;
        _progress.Value = 0;
        try
        {
            _status.Text = "正在查询全部历史任务…";
            var tasks = await BatchExportTaskReader.ReadAllAsync(api, _mode, _start, _end, cancellation.Token);
            if (tasks.Count == 0) { _status.Text = "该时间范围没有可导出的任务。"; return; }
            var progress = new Progress<BatchImageExportRunner.Progress>(p =>
            {
                if (_cancellation != cancellation) return;
                _progress.Value = p.Total == 0 ? 0 : 100d * p.Completed / p.Total;
                _status.Text = $"{p.Completed}/{p.Total}，成功 {p.Succeeded}，失败 {p.Failed}：{p.Message}";
            });
            var result = await BatchImageExportRunner.RunAsync(tasks, selected, _mode, directory,
                (task, token) => _mode == "DBS" ? api.GetTaskDataAsync(task.ProcessId, _start, _end, token) : api.GetTaskDataAsync(task.ProcessId, token),
                async (task, data, product, token) =>
                {
                    // 逐张图片之间让出界面线程，以便进度显示和取消操作得到处理。
                    await Task.Yield();
                    token.ThrowIfCancellationRequested();
                    var plot = AnalysisMainViewModel.CreateBatchPlot(_mode, product, task, data, _start, _end, _rangeMin, _rangeMax);
                    return BatchImageRenderer.RenderPlot(plot, _renderHost);
                }, progress, cancellation.Token);
            _status.Text = $"导出完成：成功 {result.Succeeded}，失败 {result.Failed}。" +
                (result.Errors.Count > 0 ? "\n" + string.Join("\n", result.Errors.Take(5)) : "");
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { _status.Text = "导出已取消；已生成的文件保留。"; }
        catch (Exception ex) { _status.Text = $"导出失败：{ex.Message}"; }
        finally
        {
            _cancellation = null;
            _startButton.IsEnabled = true; _cancelButton.IsEnabled = false;
            foreach (var check in _products) check.IsEnabled = true;
            _progress.Value = 100;
        }
    }
}
