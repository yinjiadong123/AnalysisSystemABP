using Avalonia.Controls;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Winform.ViewModels;
using OxyPlot.Axes;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System.Text;

namespace AnalysisSystem.Winform.Views;

public partial class AnalysisMainWindow : Window
{
    private bool _synchronizingAxes;
    private readonly Avalonia.Threading.DispatcherTimer _refreshTimer = new() { Interval = TimeSpan.FromSeconds(1) };

    public AnalysisMainWindow()
    {
        InitializeComponent();
        _refreshTimer.Tick += async (_, _) => { if (DataContext is AnalysisMainViewModel model) await model.AdvanceRefreshCountdownAsync(); };
        Opened += (_, _) => _refreshTimer.Start();
        Closed += (_, _) => _refreshTimer.Stop();
        Opened += async (_, _) =>
        {
            if (DataContext is not AnalysisMainViewModel model || model.BatchApiClient == null) return;
            try { await model.LoadFileSettingsAsync(); }
            catch (Exception ex) { model.StatusMessage = $"读取后端配置失败：{ex.Message}"; }
        };
        SynchronizeAxisPair("thx");
        SynchronizeAxisPair("thy");
    }

    private async void OnSettings(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not AnalysisMainViewModel model || model.BatchApiClient == null) return;
        try
        {
            await model.LoadFileSettingsAsync();
            await new FileSettingsWindow(model).ShowDialog(this);
        }
        catch (Exception ex) { model.StatusMessage = $"读取后端配置失败：{ex.Message}"; }
    }

    private void SynchronizeAxisPair(string key)
    {
        var first = DbsGraph.Model.Axes.First(axis => axis.Key == key);
        var second = SecondDbsGraph.Model.Axes.First(axis => axis.Key == key);
        first.AxisChanged += (_, e) => SynchronizeAxis(first, second, e);
        second.AxisChanged += (_, e) => SynchronizeAxis(second, first, e);
    }

    private void SynchronizeAxis(Axis source, Axis target, AxisChangedEventArgs e)
    {
        if (_synchronizingAxes || DataContext is not AnalysisMainViewModel { ShowSecondDbs: true }) return;
        _synchronizingAxes = true;
        try
        {
            if (e.ChangeType == AxisChangeTypes.Reset) target.Reset();
            else if (double.IsFinite(source.ActualMinimum) && double.IsFinite(source.ActualMaximum) && source.ActualMaximum > source.ActualMinimum)
                target.Zoom(source.ActualMinimum, source.ActualMaximum);
            target.PlotModel?.InvalidatePlot(false);
        }
        finally { _synchronizingAxes = false; }
    }

    private async void OnHistoryTaskSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is AnalysisMainViewModel model && e.AddedItems.OfType<DetectionTaskDtoBase>().FirstOrDefault() is { } task)
            await model.LoadSelectedTaskAsync(task);
    }

    private async void OnOpenFiles(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not AnalysisMainViewModel { IsHistory: true } model) return;
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择雷达数据文件", AllowMultiple = true,
            FileTypeFilter = [new FilePickerFileType("雷达数据文件") { Patterns = ["*.bin", "*.BIN", "*.csv", "*.CSV"] }, FilePickerFileTypes.All]
        });
        if (files.Count == 0) return;
        var paths = files.Select(x => x.TryGetLocalPath()).ToArray();
        if (paths.Any(string.IsNullOrEmpty)) { model.StatusMessage = "请选择本地文件。"; return; }
        await model.ImportFilesAsync(paths!);
    }

    private async void OnSaveData(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not AnalysisMainViewModel model) return;
        if (!model.CanExportCurrentData) { model.StatusMessage = "当前产品没有可导出的数据。"; return; }
        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "保存数据", SuggestedFileName = $"{model.SelectedMode}_{model.SelectedProduct}_{DateTime.Now:yyyyMMddHHmmss}.csv",
                DefaultExtension = "csv", FileTypeChoices = [new FilePickerFileType("CSV 文件") { Patterns = ["*.csv"] }]
            });
            if (file == null) return;
            await using var stream = await file.OpenWriteAsync();
            await using var writer = new StreamWriter(stream, new UTF8Encoding(true));
            model.WriteCurrentData(writer);
            await writer.FlushAsync();
            model.StatusMessage = $"数据已保存：{file.Name}";
        }
        catch (Exception ex) { model.StatusMessage = $"保存数据失败：{ex.Message}"; }
    }

    private async void OnBatchExport(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not AnalysisMainViewModel { IsHistory: true } model) return;
        if (model.BatchApiClient == null) { model.StatusMessage = "未配置后端服务，无法批量导出。"; return; }
        if (!model.TryGetBatchRange(out var start, out var end)) { model.StatusMessage = "时间范围无效，请检查历史查询时间。"; return; }
        await new BatchExportWindow(model, start, end).ShowDialog(this);
    }
}
