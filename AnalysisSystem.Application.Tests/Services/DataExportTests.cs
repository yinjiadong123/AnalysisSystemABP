using AnalysisSystem.Winform.ViewModels;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class DataExportTests
{
    [Fact]
    public void Ppi_wind_grid_export_matches_clockwise_rotated_display()
    {
        using var writer = new StringWriter();
        var type = typeof(AnalysisMainViewModel).Assembly.GetType("AnalysisSystem.Winform.Services.DataCsvExport");
        Assert.NotNull(type);
        var method = type!.GetMethod("WritePpiGrid");
        Assert.NotNull(method);
        method!.Invoke(null, [writer, new double[,] { { 1, 2 }, { 3, 4 } }, 100d, 200d]);
        Assert.Contains("Y(米)/X(米),100,300", writer.ToString());
        Assert.Contains("50,3,4", writer.ToString());
        Assert.Contains("150,1,2", writer.ToString());
    }
    [Fact]
    public void Wind_grid_csv_uses_cell_center_coordinates()
    {
        using var writer = new StringWriter();
        var type = typeof(AnalysisMainViewModel).Assembly.GetType("AnalysisSystem.Winform.Services.DataCsvExport");
        Assert.NotNull(type);
        type!.GetMethod("WriteGrid")!.Invoke(null, [writer, new double[,] { { 1, 2 }, { 3, 4 } }, 100d, 200d]);
        Assert.Contains("Y(米)/X(米),50,150", writer.ToString());
        Assert.Contains("100,1,3", writer.ToString());
    }
    [Fact]
    public void Time_height_csv_preserves_values_axes_and_missing_data()
    {
        using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
        var type = typeof(AnalysisMainViewModel).Assembly.GetType("AnalysisSystem.Winform.Services.DataCsvExport");
        Assert.NotNull(type);
        type!.GetMethod("WriteTimeHeight")!.Invoke(null, [writer, new[] { new DateTime(2025, 1, 2, 3, 4, 5), new DateTime(2025, 1, 2, 3, 4, 6) }, new double[] { 30, 60 }, new double[][] { [1, double.NaN], [2, 3] }]);
        var text = writer.ToString();
        Assert.Contains("高度(米)/时间,2025-01-02 03:04:05,2025-01-02 03:04:06", text);
        Assert.Contains("30,1,2", text);
        Assert.Contains("60,,3", text);
    }

    [Fact]
    public void Polar_csv_uses_distance_rows_and_elevation_columns()
    {
        using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
        var type = typeof(AnalysisMainViewModel).Assembly.GetType("AnalysisSystem.Winform.Services.DataCsvExport");
        Assert.NotNull(type);
        type!.GetMethod("WritePolar")!.Invoke(null, [writer, "俯仰角", 100d, 200d, 90d, new double[][] { [1, 2], [3, 4], [5, 6] }]);
        Assert.Contains("高度(米)/俯仰角,0,90,180", writer.ToString());
        Assert.Contains("100,1,3,5", writer.ToString());
        Assert.Contains("150,2,4,6", writer.ToString());
    }
}
