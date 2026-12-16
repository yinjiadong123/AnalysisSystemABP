using AnalysisSystem.Winform.ViewModels;
using Avalonia.Headless.XUnit;
using System.Reflection.PortableExecutable;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class LocalFileImportTests
{
    [Fact]
    public void AlgorithmEx_managed_assembly_is_not_restricted_to_32_bit()
    {
        using var stream = File.OpenRead(typeof(AlgorithmEx.ProductsData).Assembly.Location);
        using var pe = new PEReader(stream);
        Assert.Equal(0, (int)(pe.PEHeaders.CorHeader!.Flags & CorFlags.Requires32Bit));
    }
    [AvaloniaFact]
    public async Task Real_l1_csv_import_displays_wind_products_with_time_and_height_axes()
    {
        var path = Environment.GetEnvironmentVariable("WINDY_DBS_L1_CSV");
        if (string.IsNullOrEmpty(path)) return;
        var model = new AnalysisMainViewModel { IsHistory = true };
        await model.ImportFilesAsync([path]);
        Assert.True(model.TimeHeightData != null, model.StatusMessage);
        Assert.Equal("DBS", model.SelectedMode);
        Assert.Equal("水平风速", model.SelectedProduct);
        Assert.True(model.TimeHeightTimes!.Length > 1);
        Assert.Equal(new DateTime(2025, 4, 13, 23, 59, 58), model.TimeHeightTimes[^1]);
        Assert.Equal(30, model.TimeHeightHeights![0], 1);
        Assert.Contains(model.TimeHeightData!.SelectMany(x => x), double.IsFinite);
        using (var output = new StringWriter())
        {
            model.WriteCurrentData(output);
            Assert.Contains("高度(米)/时间,2025-04-13", output.ToString());
            Assert.Contains("\n30,", output.ToString());
        }
        model.SelectedProduct = "水平风向";
        Assert.NotNull(model.TimeHeightData);
        Assert.Contains(model.TimeHeightData!.SelectMany(x => x), double.IsFinite);
        model.SelectedProduct = "垂直风速";
        Assert.NotNull(model.TimeHeightData);
        Assert.Contains(model.TimeHeightData!.SelectMany(x => x), double.IsFinite);
    }

    [AvaloniaFact]
    public async Task Real_l0_csv_import_displays_radial_products()
    {
        var path = Environment.GetEnvironmentVariable("WINDY_DBS_L0_CSV");
        if (string.IsNullOrEmpty(path)) return;
        var model = new AnalysisMainViewModel { IsHistory = true };
        await model.ImportFilesAsync([path]);
        Assert.True(model.TimeHeightData != null, model.StatusMessage);
        Assert.Equal("DBS", model.SelectedMode);
        Assert.Equal("径向速度", model.SelectedProduct);
        Assert.True(model.TimeHeightTimes!.Length > 1);
        Assert.Equal(31.06, model.TimeHeightHeights![0], 2);
        Assert.Contains(model.TimeHeightData!.SelectMany(x => x), double.IsFinite);
    }
    [AvaloniaFact]
    public async Task Missing_local_file_reports_error_and_leaves_existing_mode_unchanged()
    {
        var model = new AnalysisMainViewModel { IsHistory = true, SelectedMode = "RHI" };
        await model.ImportFilesAsync([Path.Combine(Path.GetTempPath(), "missing-radar-file.bin")]);
        Assert.Equal("RHI", model.SelectedMode);
        Assert.Contains("文件导入失败", model.StatusMessage);
        Assert.False(model.IsBusy);
    }
    [AvaloniaFact]
    public async Task Import_real_ppi_and_dbs_base_files_loads_available_data()
    {
        var ppi = Environment.GetEnvironmentVariable("WINDY_PPI_TEST_FILE");
        var dbs = Environment.GetEnvironmentVariable("WINDY_DBS_TEST_FILE");
        if (string.IsNullOrEmpty(ppi) || string.IsNullOrEmpty(dbs)) return;
        var model = new AnalysisMainViewModel { IsHistory = true, IsDualView = true };
        await model.ImportFilesAsync([ppi]);
        Assert.Equal("PPI", model.SelectedMode);
        Assert.NotNull(model.PpiData);
        Assert.Contains(model.PpiData!.SelectMany(x => x), double.IsFinite);
        Assert.NotNull(model.SecondPpiData);
        Assert.Contains(model.SecondPpiData!.SelectMany(x => x), double.IsFinite);
        await model.ImportFilesAsync([dbs]);
        Assert.Equal("DBS", model.SelectedMode);
        Assert.NotNull(model.TimeHeightData);
        Assert.Contains(model.TimeHeightData!.SelectMany(x => x), double.IsFinite);
    }
    [AvaloniaFact]
    public async Task Import_real_rhi_file_loads_plot_without_server()
    {
        var path = Environment.GetEnvironmentVariable("WINDY_RHI_TEST_FILE");
        if (string.IsNullOrEmpty(path)) return;
        var model = new AnalysisMainViewModel { IsHistory = true };
        var method = typeof(AnalysisMainViewModel).GetMethod("ImportFilesAsync");
        Assert.NotNull(method);
        await (Task)method!.Invoke(model, new object[] { new[] { path } })!;
        Assert.Equal("RHI", model.SelectedMode);
        Assert.NotNull(model.RhiData);
        Assert.Contains(model.RhiData!.Cast<double>(), double.IsFinite);
        Assert.True(File.Exists(path));
    }
}
