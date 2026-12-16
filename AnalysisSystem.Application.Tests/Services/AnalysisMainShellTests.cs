using Avalonia.Headless.XUnit;
using Avalonia.Headless;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using AnalysisSystem.Winform.ViewModels;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.ColorGraph.Controls;
using AnalysisSystem.ColorGraph.Series;
using Moq;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class AnalysisMainShellTests
{
    [Theory]
    [InlineData("消光系数", "ExtinctionSeries", "km⁻¹")]
    [InlineData("后向散射系数", "BackscatterSeries", "km⁻¹·sr⁻¹")]
    [InlineData("PM10", "Pm10Series", "μg/m³")]
    [InlineData("PM2.5", "Pm25Series", "μg/m³")]
    [InlineData("能见度", "VisibilitySeries", "km")]
    public void Dbs_aerosol_uses_returned_profiles_and_native_range_axis(string product, string field, string unit)
    {
        var time = new DateTime(2026, 4, 9, 12, 0, 0);
        var task = new DetectionTaskDtoBase { ProcessId = "aerosol", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = System.Text.Json.JsonSerializer.Deserialize<WindyDetectionTaskDto>(
            $$$"""
              {"HeightLevels":[100,200],"AerosolHeightLevels":[30,60,90],"{{{field}}}":{"2026-04-09T12:00:00":[0.12,-9999,0.34]}}
              """)!;
        var model = AnalysisMainViewModel.CreateBatchPlot("DBS", product, task, data, time.AddMinutes(-1), time.AddMinutes(1), 0, 500);

        Assert.NotNull(model.TimeHeightData);
        Assert.Equal(new[] { 30d, 60d, 90d }, model.TimeHeightHeights);
        Assert.Equal(0.12, model.TimeHeightData![0][0]);
        Assert.True(double.IsNaN(model.TimeHeightData[0][1]));
        Assert.Equal(0.34, model.TimeHeightData[0][2]);
        Assert.Equal(unit, model.TimeHeightUnit);
    }

    [AvaloniaFact]
    public void Wind_shear_alarm_rows_are_compact_with_fluent_theme()
    {
        var theme = new Avalonia.Themes.Fluent.FluentTheme();
        Avalonia.Application.Current!.Styles.Add(theme);
        try
        {
            var time = DateTime.Now.AddMinutes(-1);
            var task = new DetectionTaskDtoBase { ProcessId = "shear-layout", DetectMode = "DBS", StartTime = time, EndTime = time };
            var data = new WindyDetectionTaskDto { HeightLevels = [100d, 200d, 300d], HWind_Shear = new() { [time] = [0.04d, 0.08d, 0.15d] } };
            var model = AnalysisMainViewModel.CreateBatchPlot("DBS", "风切变", task, data, time.AddMinutes(-1), time.AddMinutes(1), 0, 1000);
            var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
            window.Show();
            window.UpdateLayout();
            var list = window.FindControl<ListBox>("WindShearAlarmList")!;
            var rows = list.GetVisualDescendants().OfType<ListBoxItem>().ToArray();
            Assert.Equal(3, rows.Length);
            Assert.All(rows, row => Assert.InRange(row.Bounds.Height, 1, 24));
            window.Close();
        }
        finally { Avalonia.Application.Current!.Styles.Remove(theme); }
    }

    [AvaloniaFact]
    public void Dbs_wind_shear_shows_filterable_alarm_panel_only_for_selected_product()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "shear", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto { HeightLevels = [100d, 200d, 300d, 400d, 500d],
            HWind_Shear = new() { [time] = [0.03d, 0.07d, 0.14d, 0.2d, 0.21d] } };
        var model = AnalysisMainViewModel.CreateBatchPlot("DBS", "风切变", task, data, time.AddMinutes(-1), time.AddMinutes(1), 0, 1000);
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var panel = window.FindControl<Control>("WindShearPanel");
        Assert.NotNull(panel);
        Assert.True(panel!.IsEffectivelyVisible);
        var list = window.FindControl<ItemsControl>("WindShearAlarmList");
        Assert.NotNull(list);
        Assert.Equal(4, list!.ItemCount);
        window.FindControl<CheckBox>("WindShearMildCheckBox")!.IsChecked = false;
        Assert.Equal(3, list.ItemCount);
        model.SelectedProduct = "水平风速";
        Assert.False(panel.IsEffectivelyVisible);
        window.Close();
    }

    [AvaloniaFact]
    public async Task Ppi_dual_view_switches_independent_radial_and_wind_grid_products()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "ppi-dual", DetectMode = "PPI", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto { ProcessId = task.ProcessId, DetectMode = "PPI",
            HorizontalSpeed = [1d, 2d, 3d, 4d], HorizontalDirection = [10d, 20d, 30d, 40d],
            PpiGridSizeX = 2, PpiGridSizeY = 2, PpiGridXResolution = 240, PpiGridYResolution = 120 };
        data.WindyRawDatas.Add(new WindyRawDataDto { detect_time = time,
            product_data = "{\"Range\":{\"Start\":0,\"GateResolution\":100,\"GatesNum\":1},\"RadialDataList\":[{\"RadialInfo\":{\"Azimuth\":0},\"RadialSpeed\":[1],\"CNR\":[12],\"BandWidth\":[3]}]}" });
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("PPI", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { SelectedMode = "PPI", IsDualView = true };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        await model.RefreshAsync();
        var radial = window.FindControl<PpiScanControl>("SecondPpiGraph");
        var grid = window.FindControl<WindScanGridControl>("SecondPpiWindGrid");
        Assert.NotNull(radial);
        Assert.NotNull(grid);
        Assert.True(radial!.IsEffectivelyVisible);
        Assert.Equal(1, radial.Data![0][0]);
        model.SecondSelectedDataCategory = "气溶胶";
        model.SecondSelectedProduct = "载噪比";
        Assert.Equal(12, radial.Data![0][0]);
        Assert.Equal(1, model.PpiData![0][0]);
        radial.FindControl<Button>("ColorMaximumButton")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        radial.FindControl<TextBox>("ColorLimitInput")!.Text = "20";
        radial.FindControl<Button>("ColorLimitConfirm")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(20, model.SecondPpiValueMax);
        Assert.Equal(30, model.PpiValueMax);
        model.SelectedProduct = "谱宽";
        Assert.Equal(20, model.SecondPpiValueMax);
        model.SelectedProduct = "径向速度";
        model.SecondSelectedDataCategory = "风场数据";
        model.SecondSelectedProduct = "水平风向";
        Assert.True(grid!.IsEffectivelyVisible);
        Assert.False(radial.IsEffectivelyVisible);
        Assert.Equal(40, grid.SpeedData![1, 1]);
        model.SecondSelectedProduct = "水平风速";
        Assert.Equal(4, grid.SpeedData![1, 1]);
        model.SecondIsProductVisible = false;
        Assert.False(grid.IsEffectivelyVisible);
        model.SecondIsProductVisible = true;
        model.SecondSelectedProduct = "径向速度";
        model.SecondShowWindBarbs = true;
        Assert.True(radial.ShowWindBarbs);
        Assert.False(model.ShowWindBarbs);
        Assert.NotNull(radial.WindSpeedData);
        model.IsDualView = false;
        Assert.False(radial.IsEffectivelyVisible);
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>()), Times.Once);
        window.Close();
    }

    [AvaloniaFact]
    public void Single_ppi_and_rhi_fill_the_chart_area_while_dbs_and_dual_stay_split()
    {
        var model = new AnalysisMainViewModel();
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model, Width = 1300, Height = 900 };
        window.Show();
        var primary = window.FindControl<Control>("PrimaryChart")!;
        var grid = Assert.IsType<Grid>(primary.Parent);
        void Check(bool full)
        {
            window.UpdateLayout();
            var available = grid.RowDefinitions[1].ActualHeight + grid.RowDefinitions[2].ActualHeight;
            Assert.True(available > 0);
            if (full) Assert.True(primary.Bounds.Height >= available - 1, $"单画面高度 {primary.Bounds.Height}，可用高度 {available}");
            else Assert.InRange(primary.Bounds.Height / available, 0.45, 0.55);
        }
        Check(false); // DBS 的第二行用于水平廓线。
        model.SelectedMode = "PPI";
        Check(true);
        model.SelectedProduct = "水平风速"; // 栅格图与扇形图共用布局。
        Check(true);
        model.IsDualView = true;
        Check(false);
        model.SelectedMode = "RHI";
        Check(false);
        model.IsDualView = false;
        Check(true);
        model.SelectedMode = "DBS";
        Check(false);
        window.Close();
    }

    [AvaloniaFact]
    public async Task Rhi_dual_view_displays_independent_products_from_same_task()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "rhi-dual", DetectMode = "RHI", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto { ProcessId = task.ProcessId, DetectMode = "RHI" };
        data.WindyRawDatas.Add(new WindyRawDataDto { detect_time = time, product_data =
            "{\"Range\":{\"Start\":100,\"GateResolution\":50,\"GatesNum\":2},\"RadialDataList\":[" +
            "{\"RadialInfo\":{\"Azimuth\":120,\"Elevation\":0,\"AngularResolution\":3},\"RadialSpeed\":[1,2],\"CNR\":[10,11]}," +
            "{\"RadialInfo\":{\"Azimuth\":120,\"Elevation\":6,\"AngularResolution\":3},\"RadialSpeed\":[3,4],\"CNR\":[12,13]}]}" });
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("RHI", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { SelectedMode = "RHI", IsDualView = true };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        await model.RefreshAsync();
        var primary = window.FindControl<RhiScanControl>("RhiGraph")!;
        var second = window.FindControl<RhiScanControl>("SecondRhiGraph");
        Assert.NotNull(second);
        Assert.True(second!.IsEffectivelyVisible);
        Assert.Equal(1, primary.Data![0, 0]);
        model.SecondSelectedDataCategory = "气溶胶";
        model.SecondSelectedProduct = "载噪比";
        Assert.Equal(10, second.Data![0, 0]);
        Assert.Equal(1, primary.Data![0, 0]);
        Assert.Equal(-40, second.ValueMin);
        second.FindControl<Button>("ColorMaximumButton")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        second.FindControl<TextBox>("ColorLimitInput")!.Text = "20";
        second.FindControl<Button>("ColorLimitConfirm")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(20, model.SecondRhiValueMax);
        Assert.Equal(30, primary.ValueMax);
        model.SelectedProduct = "谱宽";
        Assert.Equal(20, second.ValueMax);
        model.SelectedProduct = "径向速度";
        model.DisplayDistanceMax = 2000;
        Assert.Equal(2000, second.RangeMax);
        model.SecondIsProductVisible = false;
        Assert.False(second.IsEffectivelyVisible);
        model.SecondIsProductVisible = true;
        model.SecondSelectedProduct = "PM10";
        Assert.Null(second.Data);
        Assert.Equal(1, primary.Data![0, 0]);
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>()), Times.Once);
        model.SelectedMode = "PPI";
        Assert.False(second.IsEffectivelyVisible);
        Assert.Null(second.Data);
        window.Close();
    }

    [AvaloniaFact]
    public async Task Rhi_actual_api_task_loads_and_renders_in_main_window()
    {
        var baseUrl = Environment.GetEnvironmentVariable("WINDY_RHI_API_URL");
        if (string.IsNullOrWhiteSpace(baseUrl)) return; // Opt-in: requires a running, configured API.
        using var http = new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromSeconds(30) };
        var api = new AnalysisApiClient(http);
        var model = new AnalysisMainViewModel(api)
        {
            SelectedMode = "RHI", IsHistory = true,
            HistoryStartText = "2026-05-13 17:20", HistoryEndText = "2026-05-13 17:30"
        };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        await model.QueryHistoryAsync();
        var task = Assert.Single(model.HistoryTasks.Where(x => x.ProcessId == "1778693203"));
        await model.LoadSelectedTaskAsync(task);
        var graph = window.FindControl<RhiScanControl>("RhiGraph")!;
        Assert.True(graph.IsEffectivelyVisible);
        Assert.NotNull(graph.Data);
        Assert.Equal(37, graph.Data!.GetLength(0));
        Assert.Equal(200, graph.Data.GetLength(1));
        Assert.Equal(2273, graph.Data.Cast<double>().Count(double.IsFinite));
        var svg = new SvgExporter { Width = 1000, Height = 500 }.ExportToString(graph.Model);
        Assert.DoesNotContain("OxyPlot exception", svg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("data:image/png;base64,", svg);
        var outputImage = Environment.GetEnvironmentVariable("WINDY_RHI_RENDER_IMAGE");
        if (!string.IsNullOrWhiteSpace(outputImage))
        {
            var png = System.Text.RegularExpressions.Regex.Match(svg, "data:image/png;base64,([A-Za-z0-9+/=]+)").Groups[1].Value;
            await File.WriteAllBytesAsync(outputImage, Convert.FromBase64String(png));
        }
        model.SelectedDataCategory = "气溶胶";
        model.SelectedProduct = "载噪比";
        Assert.NotNull(graph.Data);
        Assert.Contains(graph.Data!.Cast<double>(), double.IsFinite);
        window.Close();
    }

    [AvaloniaFact]
    public async Task Rhi_task_displays_elevation_scan_and_switches_products_without_refetch()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "rhi-test", DetectMode = "RHI", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto { ProcessId = task.ProcessId, DetectMode = "RHI" };
        data.WindyRawDatas.Add(new WindyRawDataDto { detect_time = time, product_data =
            "{\"Range\":{\"Start\":100,\"GateResolution\":50,\"GatesNum\":2},\"RadialDataList\":[" +
            "{\"RadialInfo\":{\"Azimuth\":120,\"Elevation\":0,\"AngularResolution\":3},\"RadialSpeed\":[1,2],\"CNR\":[10,11]}," +
            "{\"RadialInfo\":{\"Azimuth\":120,\"Elevation\":6,\"AngularResolution\":3},\"RadialSpeed\":[3,-9999],\"CNR\":[12,13]}]}" });
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("RHI", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { SelectedMode = "RHI" };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        await model.RefreshAsync();
        var control = window.FindControl<Control>("RhiGraph");
        Assert.NotNull(control);
        Assert.True(control!.IsEffectivelyVisible);
        var graphModel = Assert.IsType<PlotModel>(control.GetType().GetProperty("Model")!.GetValue(control));
        var angle = Assert.Single(graphModel.Axes.OfType<AngleAxis>());
        Assert.Equal(0, angle.Minimum);
        Assert.Equal(180, angle.Maximum);
        var heatmap = Assert.Single(graphModel.Series.OfType<PolarHeatMapSeries>());
        Assert.Equal(100, heatmap.Magnitude0);
        Assert.Equal(200, heatmap.Magnitude1);
        Assert.Equal(1d, heatmap.Data![0, 0]);
        Assert.True(double.IsNaN(heatmap.Data[1, 0]));
        Assert.Equal(3d, heatmap.Data[2, 0]);
        Assert.True(double.IsNaN(heatmap.Data[2, 1]));
        var svg = new SvgExporter { Width = 800, Height = 400 }.ExportToString(graphModel);
        Assert.DoesNotContain("OxyPlot exception", svg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("data:image/png;base64,", svg);
        var png = System.Text.RegularExpressions.Regex.Match(svg, "data:image/png;base64,([A-Za-z0-9+/=]+)").Groups[1].Value;
        using var bitmap = SkiaSharp.SKBitmap.Decode(Convert.FromBase64String(png));
        var gap = heatmap.Transform(new DataPoint(150, 4.5 * Math.PI / 180));
        var gapX = Math.Clamp((int)(gap.X - graphModel.PlotArea.Left), 0, bitmap.Width - 1);
        var gapY = Math.Clamp((int)(gap.Y - graphModel.PlotArea.Top), 0, bitmap.Height - 1);
        Assert.Equal(0, bitmap.GetPixel(gapX, gapY).Alpha);
        model.DisplayDistanceMax = 2000;
        Assert.Equal(100, heatmap.Magnitude0);
        Assert.Equal(200, heatmap.Magnitude1);
        Assert.Equal(3d, heatmap.Data[2, 0]);
        model.SelectedDataCategory = "气溶胶";
        model.SelectedProduct = "载噪比";
        Assert.Equal(10d, heatmap.Data![0, 0]);
        Assert.Equal(13d, heatmap.Data[2, 1]);
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>()), Times.Once);
        window.Close();
    }

    [AvaloniaFact]
    public async Task Dbs_dual_view_applies_integration_to_both_products_without_another_request()
    {
        var now = DateTime.Now;
        var time = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute / 5 * 5, 0).AddMinutes(-5);
        var task = new DetectionTaskDtoBase { ProcessId = "dual-integral", DetectMode = "DBS", StartTime = time, EndTime = time.AddMinutes(1) };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId, DetectMode = "DBS", HeightLevels = [200d],
            HorizontalSpeedSeries = new() { [time] = [2d], [time.AddMinutes(1)] = [6d] },
            HorizontalDirectionSeries = new() { [time] = [80d], [time.AddMinutes(1)] = [100d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { IsDualView = true };
        await model.RefreshAsync();
        Assert.Equal(2, model.TimeHeightData!.Length);
        Assert.Equal(2, model.SecondTimeHeightData!.Length);
        model.SelectedIntegrationInterval = "5分钟";
        model.IsIntegral = true;
        Assert.Single(model.TimeHeightData!);
        Assert.Single(model.SecondTimeHeightData!);
        Assert.Equal(4d, model.TimeHeightData![0][0]);
        Assert.Equal(90d, model.SecondTimeHeightData![0][0]);
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [AvaloniaFact]
    public void Dbs_dual_view_synchronizes_time_and_height_zoom_in_both_directions()
    {
        var model = new AnalysisMainViewModel { IsDualView = true };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var first = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var second = window.FindControl<TimeHeightHeatMapControl>("SecondDbsGraph");
        Assert.NotNull(second);
        var firstX = Assert.Single(first.Model.Axes.Where(x => x.Key == "thx"));
        var secondX = Assert.Single(second!.Model.Axes.Where(x => x.Key == "thx"));
        var firstY = Assert.Single(first.Model.Axes.Where(x => x.Key == "thy"));
        var secondY = Assert.Single(second.Model.Axes.Where(x => x.Key == "thy"));
        firstX.Zoom(100, 200);
        Assert.Equal(100, secondX.ActualMinimum, 6);
        Assert.Equal(200, secondX.ActualMaximum, 6);
        secondY.Zoom(500, 1200);
        Assert.Equal(500, firstY.ActualMinimum, 6);
        Assert.Equal(1200, firstY.ActualMaximum, 6);
        model.IsDualView = false;
        firstX.Zoom(120, 180);
        Assert.Equal(100, secondX.ActualMinimum, 6);
        window.Close();
    }

    [AvaloniaFact]
    public async Task Dbs_dual_view_loads_independent_second_product_from_same_task()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "dual-dbs", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId, DetectMode = "DBS", HeightLevels = [100d, 200d],
            HorizontalSpeedSeries = new() { [time] = [2d, 4d] },
            HorizontalDirectionSeries = new() { [time] = [90d, 180d] },
            VerticalSpeed = new() { [time] = [0.3d, 0.7d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object);
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        await model.RefreshAsync();
        model.IsDualView = true;
        var first = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var second = window.FindControl<TimeHeightHeatMapControl>("SecondDbsGraph");
        Assert.NotNull(second);
        Assert.True(second!.IsEffectivelyVisible);
        var selector = window.FindControl<ComboBox>("SecondProductSelector");
        Assert.NotNull(selector);
        selector!.SelectedItem = "垂直风速";
        Assert.Equal("水平风速", model.SelectedProduct);
        Assert.Equal(2d, first.Data![0][0]);
        Assert.Equal(0.3d, second.Data![0][0]);
        Assert.Single(second.Model.Axes.OfType<RangeColorAxis>());
        model.SecondIsProductVisible = false;
        model.SecondShowWindBarbs = true;
        Assert.False(second.ShowHeatMap);
        Assert.True(Assert.Single(second.Model.Series.OfType<TimeHeightWindBarbSeries>()).IsVisible);
        Assert.True(first.ShowHeatMap);
        model.SecondIsProductVisible = true;
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Once);
        selector.SelectedItem = "谱宽";
        Assert.Null(second.Data);
        Assert.Equal(2d, first.Data![0][0]);
        Assert.Contains("没有可显示的谱宽数据", model.SecondStatusMessage);
        selector.SelectedItem = "垂直风速";
        model.SelectedProduct = "谱宽";
        Assert.Null(first.Data);
        Assert.Equal(0.3d, second.Data![0][0]);
        model.SelectedProduct = "水平风速";
        model.IsDualView = false;
        Assert.False(second.IsEffectivelyVisible);
        model.IsDualView = true;
        Assert.Equal(0.3d, second.Data![0][0]);
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_profile_highlights_share_orange_color()
    {
        var graph = new TimeHeightHeatMapControl();
        var lines = graph.Model.Series.OfType<LineSeries>().ToArray();
        var horizontal = Assert.Single(lines.Where(line => line.LineStyle == LineStyle.Dash));
        var vertical = Assert.Single(lines.Where(line => line.StrokeThickness == 2));
        Assert.Equal(OxyColors.Orange, vertical.Color);
        Assert.Equal(vertical.Color, horizontal.Color);
    }

    [AvaloniaFact]
    public void Dbs_horizontal_profile_cursor_and_curve_clear_when_data_is_removed()
    {
        var time = new DateTime(2026, 4, 9, 10, 0, 0);
        var model = new AnalysisMainViewModel
        {
            TimeHeightTimes = [time, time.AddMinutes(1)],
            TimeHeightHeights = [200, 300],
            TimeHeightData = [[1, 2], [3, 4]]
        };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var marker = Assert.Single(graph.Model.Series.OfType<LineSeries>().Where(x => x.LineStyle == LineStyle.Dash));
        Assert.True(marker.IsVisible);
        Assert.Equal(model.HorizontalProfileHeight, marker.Points[0].Y);
        model.TimeHeightData = null;
        Assert.False(marker.IsVisible);
        Assert.Empty(Assert.Single(model.HorizontalProfileModel.Series.OfType<LineSeries>()).Points);
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_horizontal_profile_tracks_click_on_heatmap_at_nearest_height()
    {
        var theme = new Avalonia.Themes.Fluent.FluentTheme();
        Avalonia.Application.Current!.Styles.Add(theme);
        var oxyTheme = new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://OxyPlot.AvaloniaCore/"))
        { Source = new Uri("avares://OxyPlot.AvaloniaCore/Themes/Default.axaml") };
        Avalonia.Application.Current.Styles.Add(oxyTheme);
        var time = new DateTime(2026, 4, 9, 10, 0, 0);
        var model = new AnalysisMainViewModel
        {
            TimeHeightTimes = [time, time.AddMinutes(1)],
            TimeHeightHeights = [100, 300, 600],
            TimeHeightData = [[1, 2, 3], [4, 5, 6]]
        };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model, Width = 1100, Height = 700 };
        window.Show();
        window.UpdateLayout();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var plot = graph.FindControl<Control>("Plot")!;
        new SvgExporter { Width = plot.Bounds.Width, Height = plot.Bounds.Height }.ExportToString(graph.Model);
        var yAxis = Assert.Single(graph.Model.Axes.OfType<LinearAxis>().Where(x => x.Key == "thy"));
        var xAxis = Assert.Single(graph.Model.Axes.OfType<DateTimeAxis>().Where(x => x.Key == "thx"));
        var pointInPlot = new Point(xAxis.Transform(DateTimeAxis.ToDouble(time.AddMinutes(1))), yAxis.Transform(590));
        var point = plot.TranslatePoint(pointInPlot, window);
        Assert.NotNull(point);
        window.MouseDown(point.Value, MouseButton.Left);
        window.MouseUp(point.Value, MouseButton.Left);
        Assert.True(model.HorizontalProfileHeight == 600, $"height={model.HorizontalProfileHeight}, plot={plot.Bounds}, point={point}, hit={window.InputHitTest(point!.Value)}, area={graph.Model.PlotArea}, selected={graph.SelectedProfileHeight}");
        Assert.Equal(3, Assert.Single(model.HorizontalProfileModel.Series.OfType<LineSeries>()).Points[0].Y);
        var profile = graph.FindControl<OxyPlot.Avalonia.PlotView>("ProfilePlot")!;
        var vertical = Assert.Single(profile.Model!.Series.OfType<LineSeries>());
        var points = Assert.IsAssignableFrom<IEnumerable<DataPoint>>(vertical.ItemsSource).ToArray();
        Assert.Equal(3, points.Length);
        Assert.Equal(new DataPoint(4, 100), points[0]);
        Assert.Equal(new DataPoint(6, 600), points[2]);
        Assert.Equal("10:01:00", vertical.Title);
        var dragStart = plot.TranslatePoint(new Point(graph.Model.PlotArea.Center.X, graph.Model.PlotArea.Center.Y), window)!.Value;
        var dragEnd = new Point(dragStart.X + 50, dragStart.Y + 30);
        window.MouseDown(dragStart, MouseButton.Left);
        window.MouseMove(dragEnd);
        window.MouseUp(dragEnd, MouseButton.Left);
        Assert.Equal("10:01:00", vertical.Title);
        Assert.Equal(600, model.HorizontalProfileHeight);
        window.Close();
        Avalonia.Application.Current.Styles.Remove(theme);
        Avalonia.Application.Current.Styles.Remove(oxyTheme);
    }

    [AvaloniaFact]
    public void Dbs_dual_view_single_left_click_selects_vertical_profile_but_right_click_does_not()
    {
        var theme = new Avalonia.Themes.Fluent.FluentTheme();
        var oxyTheme = new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://OxyPlot.AvaloniaCore/"))
        { Source = new Uri("avares://OxyPlot.AvaloniaCore/Themes/Default.axaml") };
        Avalonia.Application.Current!.Styles.Add(theme);
        Avalonia.Application.Current.Styles.Add(oxyTheme);
        var time = new DateTime(2026, 4, 9, 10, 0, 0);
        var graph = new TimeHeightHeatMapControl { ShowHorizontalProfile = false,
            Times = [time, time.AddMinutes(1)], Heights = [200, 500], Data = [[1, 2], [3, 4]] };
        var window = new Window { Content = graph, Width = 1000, Height = 600 };
        window.Show(); window.UpdateLayout();
        var plot = graph.FindControl<Control>("Plot")!;
        new SvgExporter { Width = plot.Bounds.Width, Height = plot.Bounds.Height }.ExportToString(graph.Model);
        var x = Assert.Single(graph.Model.Axes.OfType<DateTimeAxis>().Where(a => a.Key == "thx"));
        var atFirst = plot.TranslatePoint(new Point(x.Transform(DateTimeAxis.ToDouble(time)), graph.Model.PlotArea.Center.Y), window)!.Value;
        var profile = graph.FindControl<OxyPlot.Avalonia.PlotView>("ProfilePlot")!;
        var line = Assert.Single(profile.Model!.Series.OfType<LineSeries>());
        Assert.Null(line.ItemsSource);
        window.MouseDown(atFirst, MouseButton.Left); window.MouseUp(atFirst, MouseButton.Left);
        Assert.True(line.Title == "10:00:00", $"title={line.Title}, point={atFirst}, hit={window.InputHitTest(atFirst)}, plot={plot.Bounds}, area={graph.Model.PlotArea}");
        Assert.Equal(1, Assert.IsAssignableFrom<IEnumerable<DataPoint>>(line.ItemsSource).First().X);
        var atSecond = plot.TranslatePoint(new Point(x.Transform(DateTimeAxis.ToDouble(time.AddMinutes(1))), graph.Model.PlotArea.Center.Y), window)!.Value;
        window.MouseDown(atSecond, MouseButton.Right); window.MouseUp(atSecond, MouseButton.Right);
        Assert.Equal("10:00:00", line.Title);
        window.Close();
        Avalonia.Application.Current.Styles.Remove(theme);
        Avalonia.Application.Current.Styles.Remove(oxyTheme);
    }

    [AvaloniaFact]
    public void Dbs_horizontal_profile_displays_selected_height_as_time_series_and_hides_for_other_views()
    {
        var time = new DateTime(2026, 4, 9, 10, 0, 0);
        var model = new AnalysisMainViewModel
        {
            TimeHeightTimes = [time, time.AddMinutes(1), time.AddMinutes(2)],
            TimeHeightHeights = [100, 300, 600],
            TimeHeightData = [[1, 2, 3], [4, double.NaN, 6], [7, 8, 9]]
        };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var plot = window.FindControl<OxyPlot.Avalonia.PlotView>("HorizontalProfilePlot");
        Assert.NotNull(plot);
        Assert.True(plot!.IsEffectivelyVisible);
        var property = typeof(AnalysisMainViewModel).GetProperty("HorizontalProfileHeight");
        Assert.NotNull(property);
        property!.SetValue(model, 280d);
        var series = Assert.Single(plot.Model!.Series.OfType<LineSeries>());
        Assert.Equal(3, series.Points.Count);
        Assert.Equal(2, series.Points[0].Y);
        Assert.True(double.IsNaN(series.Points[1].Y));
        Assert.Equal(8, series.Points[2].Y);
        Assert.Equal(DateTimeAxis.ToDouble(time), series.Points[0].X);
        model.IsDualView = true;
        Assert.False(plot.IsEffectivelyVisible);
        model.IsDualView = false;
        model.SelectedMode = "PPI";
        Assert.False(plot.IsEffectivelyVisible);
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_color_limit_buttons_are_reachable_by_real_pointer_clicks()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "水平风速" };
        var theme = new Avalonia.Themes.Fluent.FluentTheme();
        Avalonia.Application.Current!.Styles.Add(theme);
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model, Width = 1100, Height = 700 };
        window.Show();
        window.UpdateLayout();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var button = graph.FindControl<Button>("ColorMaximumButton")!;
        var plot = graph.FindControl<Control>("Plot")!;
        var container = graph.FindControl<Grid>("ColorLimitButtons")!;
        Assert.True(button.IsEffectivelyVisible);
        Assert.True(container.ZIndex > plot.ZIndex);
        Assert.Equal(Avalonia.Media.Colors.White, Assert.IsAssignableFrom<Avalonia.Media.ISolidColorBrush>(button.Background).Color);
        Assert.True(button.Bounds.Width >= 24 && button.Bounds.Height >= 20);
        var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window);
        Assert.NotNull(point);
        window.MouseDown(point.Value, Avalonia.Input.MouseButton.Left);
        window.MouseUp(point.Value, Avalonia.Input.MouseButton.Left);
        var hit = window.InputHitTest(point.Value) as Visual;
        Assert.True(graph.FindControl<Border>("ColorLimitEditor")!.IsVisible, $"point={point}, hit={hit}; ancestors={string.Join(" > ", hit?.GetVisualAncestors().Select(x => x.ToString()) ?? [])}; button={button.Bounds}; graph={graph.Bounds}");
        window.Close();
        Avalonia.Application.Current.Styles.Remove(theme);
    }

    [AvaloniaFact]
    public void Dbs_color_limit_buttons_follow_selected_product_and_heatmap_visibility()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "水平风速" };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var buttons = graph.FindControl<Grid>("ColorLimitButtons")!;
        Assert.True(buttons.IsVisible);
        model.SelectedProduct = "垂直风速";
        Assert.False(buttons.IsVisible);
        model.SelectedProduct = "水平风向";
        Assert.False(buttons.IsVisible);
        model.SelectedProduct = "水平风速";
        Assert.True(buttons.IsVisible);
        model.IsProductVisible = false;
        model.ShowWindBarbs = true;
        Assert.False(buttons.IsVisible);
        model.IsProductVisible = true;
        model.SelectedProduct = "径向速度";
        Assert.True(buttons.IsVisible);
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_color_limit_buttons_are_in_the_plot_at_the_top_and_bottom_of_the_color_bar()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "水平风速" };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model, Width = 1100, Height = 700 };
        window.Show();
        window.UpdateLayout();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var plot = graph.FindControl<Control>("Plot")!;
        var maximum = graph.FindControl<Button>("ColorMaximumButton")!;
        var minimum = graph.FindControl<Button>("ColorMinimumButton")!;
        Assert.Same(plot.Parent, graph.FindControl<Grid>("ColorLimitButtons")!.Parent);
        var top = maximum.TranslatePoint(new Avalonia.Point(0, 0), plot);
        var bottom = minimum.TranslatePoint(new Avalonia.Point(0, 0), plot);
        Assert.NotNull(top);
        Assert.NotNull(bottom);
        Assert.True(top.Value.X >= plot.Bounds.Width * 0.8);
        Assert.True(top.Value.Y < plot.Bounds.Height * 0.15);
        Assert.True(bottom.Value.Y > plot.Bounds.Height * 0.75);
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_horizontal_direction_uses_legacy_color_gradient_and_restores_other_products()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "水平风向" };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        Assert.Equal("WindDirection", graph.PaletteName);
        var axis = Assert.Single(graph.Model.Axes.OfType<LinearColorAxis>());
        var expected = new[] { OxyColors.Red, OxyColors.Yellow, OxyColor.FromRgb(3, 255, 8),
            OxyColor.FromRgb(0, 255, 251), OxyColors.Blue, OxyColor.FromRgb(255, 0, 210),
            OxyColor.FromRgb(255, 15, 36) };
        Assert.Equal(253, axis.Palette.Colors.Count);
        for (var i = 0; i < expected.Length; i++)
            Assert.Equal(expected[i], axis.Palette.Colors[i * 42]);
        Assert.Equal(OxyColor.FromRgb(255, 127, 0), axis.Palette.Colors[21]);
        Assert.Equal(expected[0], axis.LowColor);
        Assert.Equal(expected[^1], axis.HighColor);
        model.SelectedProduct = "垂直风速";
        Assert.Single(graph.Model.Axes.OfType<RangeColorAxis>());
        model.SelectedProduct = "水平风速";
        Assert.Equal("Jet", graph.PaletteName);
        Assert.NotEqual(expected[0], Assert.Single(graph.Model.Axes.OfType<LinearColorAxis>()).Palette.Colors[0]);
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_vertical_speed_uses_legacy_nonuniform_palette_and_restores_standard_palette()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "垂直风速" };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var axis = Assert.Single(graph.Model.Axes.OfType<RangeColorAxis>());
        Assert.Equal(OxyColor.FromRgb(237, 34, 38), axis.GetColor(axis.GetPaletteIndex(-1)));
        Assert.Equal(OxyColor.FromRgb(255, 255, 224), axis.GetColor(axis.GetPaletteIndex(0)));
        Assert.Equal(OxyColor.FromRgb(64, 106, 185), axis.GetColor(axis.GetPaletteIndex(1)));
        Assert.Equal(OxyColor.FromRgb(136, 117, 48), axis.GetColor(axis.GetPaletteIndex(10)));
        var svg = new SvgExporter { Width = 800, Height = 400 }.ExportToString(graph.Model);
        Assert.DoesNotContain("OxyPlot exception", svg, StringComparison.OrdinalIgnoreCase);
        model.SelectedProduct = "水平风速";
        Assert.Empty(graph.Model.Axes.OfType<RangeColorAxis>());
        Assert.Single(graph.Model.Axes.OfType<LinearColorAxis>());
        window.Close();
    }

    [AvaloniaFact]
    public void Dbs_vertical_speed_color_bar_uses_equal_height_blocks_for_nonuniform_thresholds()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "垂直风速" };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();

        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var colorBar = graph.FindControl<Control>("VerticalWindColorBar");
        Assert.NotNull(colorBar);
        Assert.True(colorBar!.IsVisible);

        var items = colorBar.FindControl<StackPanel>("ItemsPanel");
        Assert.NotNull(items);
        var blocks = items!.Children.OfType<Border>().ToArray();
        Assert.Equal(30, blocks.Length);
        Assert.All(blocks, block => Assert.Equal(blocks[0].Height, block.Height));
        Assert.False(Assert.Single(graph.Model.Axes.OfType<RangeColorAxis>()).IsAxisVisible);

        window.Close();
    }

    [AvaloniaFact]
    public void Ppi_wind_color_bar_follows_available_vector_overlay()
    {
        var graph = new PpiScanControl();
        var colorBar = graph.FindControl<WindBarbColorBarControl>("BarbColorBar");
        Assert.NotNull(colorBar);
        Assert.False(colorBar!.IsVisible);
        graph.ShowWindBarbs = true;
        Assert.False(colorBar.IsVisible);
        graph.WindSpeedData = new double[,] { { 5 } };
        graph.WindDirectionData = new double[,] { { 90 } };
        Assert.True(colorBar.IsVisible);
        Assert.Equal("m/s", colorBar.Title);
        graph.ShowWindBarbs = false;
        Assert.False(colorBar.IsVisible);
        graph.ShowWindBarbs = true;
        graph.WindDirectionData = null;
        Assert.False(colorBar.IsVisible);
    }

    [AvaloniaFact]
    public void Ppi_overlay_toggle_draws_valid_wind_vectors()
    {
        var speeds = new double[3, 3];
        var directions = new double[3, 3];
        for (int x = 0; x < 3; x++)
        for (int y = 0; y < 3; y++)
        {
            speeds[x, y] = double.NaN;
            directions[x, y] = double.NaN;
        }
        speeds[0, 1] = 5;
        directions[0, 1] = 90;
        var graph = new PpiScanControl
        {
            Data = [[1d, 1d], [1d, 1d]], RangeMin = 200, RangeMax = 5000,
            WindSpeedData = speeds, WindDirectionData = directions
        };
        var exporter = new SvgExporter { Width = 600, Height = 600 };
        var without = exporter.ExportToString(graph.Model);
        graph.ShowWindBarbs = true;
        var with = exporter.ExportToString(graph.Model);
        Assert.NotEqual(without, with);
        var barb = Assert.IsType<WindBarbSeries>(graph.Model.Series[1]);
        var lines = new List<IList<ScreenPoint>>();
        var context = new Mock<IRenderContext>();
        OxyColor lineColor = default;
        context.Setup(x => x.DrawLineSegments(It.IsAny<IList<ScreenPoint>>(), It.IsAny<OxyColor>(), It.IsAny<double>(),
                It.IsAny<EdgeRenderingMode>(), It.IsAny<double[]>(), It.IsAny<LineJoin>()))
            .Callback<IList<ScreenPoint>, OxyColor, double, EdgeRenderingMode, double[], LineJoin>(
                (points, color, _, _, _, _) => { lines.Add(points); lineColor = color; });
        barb.Render(context.Object);
        Assert.NotEmpty(lines);
        Assert.Contains(lines, line => line.Any(p => graph.Model.PlotArea.Contains(p)));
        var arrow = Assert.Single(lines);
        Assert.Equal(6, arrow.Count);
        Assert.Equal(arrow[1], arrow[2]);
        Assert.Equal(arrow[1], arrow[4]);
        Assert.True(arrow[1].X < arrow[0].X); // 90° 来向：箭头向西
        Assert.Equal(OxyColor.FromRgb(4, 82, 175), lineColor);
    }

    [AvaloniaFact]
    public void Ppi_hiding_product_keeps_polar_axes_and_allows_wind_barbs_only()
    {
        var speeds = new double[,] { { 5, 5 }, { 5, 5 } };
        var directions = new double[,] { { 90, 90 }, { 90, 90 } };
        var model = new AnalysisMainViewModel
        {
            SelectedMode = "PPI",
            SelectedProduct = "径向速度",
            IsProductVisible = false,
            ShowWindBarbs = true,
            PpiData = [[1d, 1d], [1d, 1d]],
            PpiWindSpeedData = speeds,
            PpiWindDirectionData = directions
        };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<PpiScanControl>("PpiGraph")!;

        Assert.True(graph.IsVisible);
        Assert.False(graph.ShowProductData);
        Assert.False(graph.Model.Series[0].IsVisible);
        Assert.True(Assert.IsType<WindBarbSeries>(graph.Model.Series[1]).IsVisible);
        window.Close();
    }

    [AvaloniaFact]
    public void Hiding_data_product_keeps_the_chart_and_wind_barbs_visible()
    {
        var time = new DateTime(2026, 4, 13, 6, 0, 0);
        var model = new AnalysisMainViewModel
        {
            TimeHeightData = [[5d]],
            TimeHeightWindSpeedData = [[5d]],
            TimeHeightDirectionData = [[90d]],
            TimeHeightTimes = [time],
            TimeHeightHeights = [600d],
            IsProductVisible = false,
            ShowWindBarbs = true
        };
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph");

        Assert.NotNull(graph);
        Assert.True(graph!.IsVisible);
        Assert.False(graph.ShowHeatMap);
        Assert.True(graph.ShowWindBarbs);
        Assert.False(Assert.IsType<HeatMapSeries>(graph.Model.Series[0]).IsVisible);
        Assert.True(Assert.IsType<TimeHeightWindBarbSeries>(graph.Model.Series[1]).IsVisible);
        window.Close();
    }

    [AvaloniaFact]
    public void Chart_toolbar_removes_scan_selector_and_enables_plot_parameters()
    {
        var model = new AnalysisMainViewModel();
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();

        Assert.Null(window.FindControl<ComboBox>("ScanModeSelector"));
        Assert.True(window.FindControl<TextBox>("DistanceMinTextBox")?.IsEnabled);
        Assert.True(window.FindControl<TextBox>("DistanceMaxTextBox")?.IsEnabled);
        Assert.True(window.FindControl<CheckBox>("IntegralCheckBox")?.IsEnabled);
        Assert.False(window.FindControl<ComboBox>("IntegralIntervalComboBox")?.IsEnabled);

        window.FindControl<CheckBox>("IntegralCheckBox")!.IsChecked = true;
        Assert.True(window.FindControl<ComboBox>("IntegralIntervalComboBox")!.IsEnabled);
        window.Close();
    }

    [AvaloniaFact]
    public void Display_distance_is_applied_to_time_height_chart()
    {
        var model = new AnalysisMainViewModel();
        var minProperty = typeof(AnalysisMainViewModel).GetProperty("DisplayDistanceMin");
        var maxProperty = typeof(AnalysisMainViewModel).GetProperty("DisplayDistanceMax");
        Assert.NotNull(minProperty);
        Assert.NotNull(maxProperty);
        minProperty!.SetValue(model, 300d);
        maxProperty!.SetValue(model, 4200d);

        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph");
        Assert.NotNull(graph);
        Assert.Equal(300d, graph!.HeightMin);
        Assert.Equal(4200d, graph.HeightMax);
        var ppi = window.FindControl<PpiScanControl>("PpiGraph");
        var rangeMinProperty = typeof(PpiScanControl).GetProperty("RangeMin");
        Assert.NotNull(ppi);
        Assert.NotNull(rangeMinProperty);
        Assert.Equal(300d, rangeMinProperty!.GetValue(ppi));
        Assert.Equal(4200d, ppi!.RangeMax);
        window.Close();
    }

    [Fact]
    public void Data_product_selector_exposes_categories_and_multiple_products()
    {
        var model = new AnalysisMainViewModel();
        var categoriesProperty = typeof(AnalysisMainViewModel).GetProperty("DataCategories");
        var selectedCategoryProperty = typeof(AnalysisMainViewModel).GetProperty("SelectedDataCategory");

        Assert.NotNull(categoriesProperty);
        Assert.NotNull(selectedCategoryProperty);
        var categories = Assert.IsAssignableFrom<IEnumerable<string>>(categoriesProperty!.GetValue(model));
        Assert.Equal(new[] { "风场数据", "气溶胶" }, categories);
        Assert.Contains("水平风速", model.ProductTypes);
        Assert.Contains("水平风向", model.ProductTypes);
        Assert.Contains("垂直风速", model.ProductTypes);

        selectedCategoryProperty!.SetValue(model, "气溶胶");
        Assert.Contains("载噪比", model.ProductTypes);
        Assert.Contains("消光系数", model.ProductTypes);
        Assert.DoesNotContain("水平风速", model.ProductTypes);
    }

    [AvaloniaFact]
    public void Product_toolbar_has_category_visibility_and_enabled_wind_barb_controls()
    {
        var model = new AnalysisMainViewModel();
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();

        var category = window.FindControl<ComboBox>("DataCategorySelector");
        var productVisibility = window.FindControl<CheckBox>("ProductVisibilityCheckBox");
        var product = window.FindControl<ComboBox>("ProductSelector");
        var windBarbs = window.FindControl<CheckBox>("WindBarbCheckBox");

        Assert.NotNull(category);
        Assert.NotNull(productVisibility);
        Assert.NotNull(product);
        Assert.NotNull(windBarbs);
        Assert.True(productVisibility!.IsChecked);
        Assert.True(product!.IsEnabled);
        Assert.True(windBarbs!.IsEnabled);

        productVisibility.IsChecked = false;
        Assert.False(product.IsEnabled);
        window.Close();
    }

    [Fact]
    public void Formal_viewmodel_starts_in_realtime_single_dbs_mode_without_fake_data()
    {
        var model = new AnalysisMainViewModel();
        Assert.True(model.IsRealtime);
        Assert.True(model.IsSingleView);
        Assert.Equal("DBS", model.SelectedMode);
        Assert.Null(model.TimeHeightData);
    }

    [AvaloniaFact]
    public void Formal_window_is_distinct_from_graph_test_window()
    {
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow();
        Assert.IsNotType<AnalysisSystem.Winform.Views.MainWindow>(window);
        Assert.NotNull(window.FindControl<Control>("HistoryPanel"));
        Assert.NotNull(window.FindControl<Control>("PrimaryChart"));
    }

    [AvaloniaFact]
    public void Window_bindings_follow_history_mode_scan_and_layout_selection()
    {
        var model = new AnalysisMainViewModel();
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var history = window.FindControl<Border>("HistoryPanel");
        var ppi = window.FindControl<Control>("PpiGraph");
        var second = window.FindControl<TextBlock>("SecondViewPlaceholder");
        var refresh = window.FindControl<Button>("RefreshButton");
        Assert.NotNull(history);
        Assert.NotNull(ppi);
        Assert.NotNull(second);
        Assert.NotNull(refresh);
        Assert.True(refresh.IsEnabled);
        Assert.False(history.IsVisible);
        Assert.False(ppi.IsVisible);
        Assert.False(second.IsVisible);
        model.IsHistory = true;
        model.SelectedMode = "PPI";
        model.IsDualView = true;
        Assert.True(history.IsVisible);
        Assert.True(ppi.IsVisible);
        Assert.True(second.IsVisible);
        Assert.False(refresh.IsEnabled);
        window.Close();
    }

    [Fact]
    public void Switching_modes_and_layouts_is_mutually_exclusive_and_clears_previous_plot()
    {
        var model = new AnalysisMainViewModel { TimeHeightData = [[1d]], PpiData = [[2d]] };
        model.IsHistory = true;
        model.IsDualView = true;
        Assert.False(model.IsRealtime);
        Assert.False(model.IsSingleView);
        model.IsRealtime = true;
        model.IsSingleView = true;
        Assert.False(model.IsHistory);
        Assert.False(model.IsDualView);
        model.SelectedMode = "PPI";
        Assert.True(model.IsPpi);
        Assert.False(model.IsDbs);
        Assert.Equal("径向速度", model.SelectedProduct);
        Assert.Contains("径向速度", model.ProductTypes);
        Assert.Null(model.TimeHeightData);
        Assert.Null(model.PpiData);
    }

    [Fact]
    public async Task Refresh_queries_real_dbs_task_and_populates_time_height_data()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "dbs-test", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId, DetectMode = "DBS", HeightLevels = [100d, 200d],
            HorizontalSpeedSeries = new() { [time] = [2d, 4d] },
            HorizontalDirectionSeries = new() { [time] = [90d, 180d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object);
        await model.RefreshAsync();
        Assert.NotNull(model.TimeHeightData);
        Assert.Equal(4d, model.TimeHeightData[0][1]);
        Assert.Equal(200d, model.TimeHeightHeights![1]);
        Assert.Contains("dbs-test", model.StatusMessage);
    }

    [Fact]
    public async Task Changing_dbs_product_redraws_the_loaded_task_without_another_request()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "dbs-products", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId,
            DetectMode = "DBS",
            HeightLevels = [100d],
            HorizontalSpeedSeries = new() { [time] = [2d] },
            VerticalSpeed = new() { [time] = [9d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object);

        await model.RefreshAsync();
        model.SelectedProduct = "垂直风速";

        Assert.Equal(9d, model.TimeHeightData![0][0]);
        Assert.Contains("垂直风速", model.StatusMessage);
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Dbs_horizontal_direction_uses_full_circle_range_when_selected_and_refreshed()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "direction-range", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId, DetectMode = "DBS", HeightLevels = [100d, 200d],
            HorizontalSpeedSeries = new() { [time] = [2d, 4d] },
            HorizontalDirectionSeries = new() { [time] = [90d, 180d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object);
        await model.RefreshAsync();
        model.SelectedProduct = "水平风向";
        Assert.Equal(0, model.TimeHeightValueMin);
        Assert.Equal(360, model.TimeHeightValueMax);
        Assert.Equal(90, model.TimeHeightData![0][0]);
        model.TimeHeightValueMin = 40;
        model.TimeHeightValueMax = 200;
        await model.RefreshAsync();
        Assert.Equal(0, model.TimeHeightValueMin);
        Assert.Equal(360, model.TimeHeightValueMax);
        model.SelectedProduct = "水平风速";
        Assert.Equal(0, model.TimeHeightValueMin);
        Assert.NotEqual(360, model.TimeHeightValueMax);
    }

    [Fact]
    public void Selecting_dbs_horizontal_direction_sets_full_range_before_data_is_loaded()
    {
        var model = new AnalysisMainViewModel { SelectedProduct = "水平风向" };
        Assert.Equal(0, model.TimeHeightValueMin);
        Assert.Equal(360, model.TimeHeightValueMax);
    }

    [AvaloniaFact]
    public void Selecting_dbs_horizontal_direction_updates_the_displayed_color_axis_range()
    {
        var model = new AnalysisMainViewModel();
        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        model.SelectedProduct = "水平风向";
        var graph = window.FindControl<TimeHeightHeatMapControl>("DbsGraph")!;
        var axis = Assert.Single(graph.Model.Axes.OfType<LinearColorAxis>());
        Assert.Equal(0, axis.Minimum);
        Assert.Equal(360, axis.Maximum);
        window.Close();
    }

    [Fact]
    public async Task Changing_ppi_product_redraws_cnr_from_the_loaded_task()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "ppi-products", DetectMode = "PPI", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto { ProcessId = task.ProcessId, DetectMode = "PPI" };
        data.WindyRawDatas.Add(new WindyRawDataDto
        {
            detect_time = time,
            product_data = "{\"Range\":{\"Start\":0,\"GateResolution\":100,\"GatesNum\":1},\"RadialDataList\":[{\"RadialInfo\":{\"Azimuth\":0},\"RadialSpeed\":[1],\"CNR\":[12],\"BandWidth\":[3]}]}"
        });
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("PPI", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { SelectedMode = "PPI" };

        await model.RefreshAsync();
        model.SelectedDataCategory = "气溶胶";
        model.SelectedProduct = "载噪比";

        Assert.Equal(12d, model.PpiData![0][0]);
        Assert.Contains("载噪比", model.StatusMessage);
        api.Verify(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [AvaloniaFact]
    public async Task Changing_ppi_wind_product_converts_speed_and_direction_to_matching_cartesian_grids()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase
        {
            ProcessId = "ppi-horizontal-speed", DetectMode = "PPI", StartTime = time, EndTime = time
        };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId,
            DetectMode = "PPI",
            HorizontalSpeed = [1d, 2d, 3d, 4d, 5d, 6d],
            HorizontalDirection = [10d, 20d, 30d, 40d, 50d, 60d],
            PpiGridSizeX = 2,
            PpiGridSizeY = 3,
            PpiGridXResolution = 240,
            PpiGridYResolution = 120
        };
        data.WindyRawDatas.Add(new WindyRawDataDto
        {
            detect_time = time,
            product_data = "{\"Range\":{\"Start\":0,\"GateResolution\":100,\"GatesNum\":1},\"RadialDataList\":[{\"RadialInfo\":{\"Azimuth\":0},\"RadialSpeed\":[1]}]}"
        });
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("PPI", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { SelectedMode = "PPI" };

        await model.RefreshAsync();
        model.SelectedProduct = "水平风速";

        var speed = Assert.IsType<double[,]>(model.PpiWindSpeedData);
        var direction = Assert.IsType<double[,]>(model.PpiWindDirectionData);
        var display = Assert.IsType<double[,]>(model.PpiWindDisplayData);
        Assert.Equal(2, speed.GetLength(0));
        Assert.Equal(3, speed.GetLength(1));
        Assert.Equal(6d, speed[1, 2]);
        Assert.Equal(60d, direction[1, 2]);
        Assert.Same(speed, display);
        Assert.Null(model.PpiData);

        var window = new AnalysisSystem.Winform.Views.AnalysisMainWindow { DataContext = model };
        window.Show();
        var radialGraph = window.FindControl<PpiScanControl>("PpiGraph");
        var windGrid = window.FindControl<WindScanGridControl>("PpiWindGrid");
        Assert.NotNull(radialGraph);
        Assert.NotNull(windGrid);
        Assert.False(radialGraph!.IsVisible);
        Assert.True(windGrid!.IsVisible);
        Assert.Same(speed, radialGraph.WindSpeedData);
        Assert.Same(direction, radialGraph.WindDirectionData);
        Assert.Equal(240d, radialGraph.WindGridCellSize);
        Assert.Equal(120d, radialGraph.WindGridCellHeight);
        Assert.Same(display, windGrid.SpeedData);
        Assert.Same(direction, windGrid.DirectionData);

        model.SelectedProduct = "水平风向";

        var directionDisplay = Assert.IsType<double[,]>(model.PpiWindDisplayData);
        Assert.Equal(60d, directionDisplay[1, 2]);
        Assert.Equal(0d, model.PpiValueMin);
        Assert.Equal(360d, model.PpiValueMax);
        window.Close();
    }

    [Fact]
    public async Task Enabling_integration_rebuilds_loaded_dbs_data_by_selected_interval()
    {
        var first = new DateTime(2026, 10, 27, 10, 1, 0);
        var task = new DetectionTaskDtoBase { ProcessId = "dbs-integral", DetectMode = "DBS", StartTime = first, EndTime = first.AddMinutes(1) };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId,
            DetectMode = "DBS",
            HeightLevels = [100d],
            HorizontalSpeedSeries = new() { [first] = [2d], [first.AddMinutes(1)] = [4d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync(task.ProcessId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object);
        await model.RefreshAsync();
        var intervalProperty = typeof(AnalysisMainViewModel).GetProperty("SelectedIntegrationInterval");
        var integralProperty = typeof(AnalysisMainViewModel).GetProperty("IsIntegral");
        Assert.NotNull(intervalProperty);
        Assert.NotNull(integralProperty);

        intervalProperty!.SetValue(model, "5分钟");
        integralProperty!.SetValue(model, true);

        Assert.Single(model.TimeHeightData!);
        Assert.Equal(3d, model.TimeHeightData[0][0]);
    }

    [Fact]
    public async Task Refresh_reports_connection_errors_and_does_not_leave_previous_data_visible()
    {
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync(It.IsAny<string?>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("服务不可用"));
        var model = new AnalysisMainViewModel(api.Object) { TimeHeightData = [[1d]] };
        await model.RefreshAsync();
        Assert.Null(model.TimeHeightData);
        Assert.Contains("服务不可用", model.StatusMessage);
    }

    [Fact]
    public async Task History_query_rejects_invalid_dates_and_clears_old_data()
    {
        var model = new AnalysisMainViewModel { IsHistory = true, HistoryStartText = "无效", TimeHeightData = [[1d]] };
        await model.QueryHistoryAsync();
        Assert.Null(model.TimeHeightData);
        Assert.Contains("时间范围无效", model.StatusMessage);
    }

    [Fact]
    public async Task History_query_lists_tasks_and_loads_selected_task()
    {
        var time = new DateTime(2026, 10, 27, 10, 0, 0);
        var task = new DetectionTaskDtoBase { ProcessId = "historical", DetectMode = "DBS", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto
        {
            ProcessId = task.ProcessId, DetectMode = "DBS", HeightLevels = [100d],
            HorizontalSpeedSeries = new() { [time] = [3d] }
        };
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync("historical", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { IsHistory = true, HistoryStartText = "2026-10-27 09:00", HistoryEndText = "2026-10-27 11:00" };
        await model.QueryHistoryAsync();
        Assert.Single(model.HistoryTasks);
        await model.LoadSelectedTaskAsync(task);
        Assert.Equal(3d, model.TimeHeightData![0][0]);
    }

    [Fact]
    public async Task Slow_response_from_previous_mode_cannot_replace_the_current_plot()
    {
        var pending = new TaskCompletionSource<PagedResult<DetectionTaskDtoBase>>();
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, 100, It.IsAny<CancellationToken>())).Returns(pending.Task);
        var model = new AnalysisMainViewModel(api.Object);
        var request = model.RefreshAsync();
        model.SelectedMode = "PPI";
        pending.SetResult(new PagedResult<DetectionTaskDtoBase> { Items = [new DetectionTaskDtoBase { ProcessId = "old", DetectMode = "DBS" }] });
        await request;
        Assert.True(model.IsPpi);
        Assert.Empty(model.HistoryTasks);
        Assert.Null(model.TimeHeightData);
        Assert.Contains("模式已切换", model.StatusMessage);
    }

    [Fact]
    public async Task Ppi_refresh_uses_real_radial_data_instead_of_a_demo_grid()
    {
        var time = DateTime.Now.AddMinutes(-1);
        var task = new DetectionTaskDtoBase { ProcessId = "ppi-test", DetectMode = "PPI", StartTime = time, EndTime = time };
        var data = new WindyDetectionTaskDto { ProcessId = task.ProcessId, DetectMode = "PPI" };
        data.WindyRawDatas.Add(new WindyRawDataDto
        {
            detect_time = time,
            product_data = "{\"Range\":{\"Start\":0,\"GateResolution\":100,\"GatesNum\":2},\"RadialDataList\":[{\"RadialInfo\":{\"Azimuth\":0},\"RadialSpeed\":[1,2]}]}"
        });
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("PPI", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase> { Items = [task], TotalCount = 1 });
        api.Setup(x => x.GetTaskDataAsync("ppi-test", It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var model = new AnalysisMainViewModel(api.Object) { SelectedMode = "PPI" };
        await model.RefreshAsync();
        Assert.NotNull(model.PpiData);
        Assert.Equal(1d, model.PpiData[0][0]);
        Assert.Null(model.TimeHeightData);
    }
}
