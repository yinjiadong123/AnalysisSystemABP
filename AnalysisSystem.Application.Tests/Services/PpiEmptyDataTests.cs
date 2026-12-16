using System;
using System.Linq;
using AnalysisSystem.ColorGraph.Controls;
using AnalysisSystem.ColorGraph.Series;
using Avalonia.Headless.XUnit;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class PpiEmptyDataTests
{
    [AvaloniaFact]
    public void Ppi_heatmap_does_not_draw_beyond_display_circle()
    {
        var graph = new PpiScanControl { DataRangeEnd = 5000, RangeMax = 2000, Data = [[1d, 2d], [3d, 4d]] };
        var svg = new OxyPlot.SvgExporter { Width = 600, Height = 600 }.ExportToString(graph.Model);
        var matches = System.Text.RegularExpressions.Regex.Matches(svg, "data:image/png;base64,([^\"]+)");
        Assert.True(matches.Count > 0);
        using var bitmap = SkiaSharp.SKBitmap.Decode(Convert.FromBase64String(matches[matches.Count - 1].Groups[1].Value));
        Assert.Equal(0, bitmap.GetPixel((int)(bitmap.Width * .9), (int)(bitmap.Height * .9)).Alpha);
    }

    [AvaloniaFact]
    public void Changing_display_distance_changes_rendered_heatmap_size()
    {
        var graph = new PpiScanControl { DataRangeStart = 0, DataRangeEnd = 2000, RangeMax = 5000, Data = [[1d, 2d], [3d, 4d]] };
        var export = new OxyPlot.SvgExporter { Width = 600, Height = 600 };
        var before = export.ExportToString(graph.Model);
        graph.RangeMax = 3000;
        var after = export.ExportToString(graph.Model);
        static byte Alpha(string svg) {
            var matches = System.Text.RegularExpressions.Regex.Matches(svg, "data:image/png;base64,([^\"]+)");
            Assert.True(matches.Count > 0, "图像未绘制");
            using var bitmap = SkiaSharp.SKBitmap.Decode(Convert.FromBase64String(matches[matches.Count - 1].Groups[1].Value));
            return bitmap.GetPixel((int)(bitmap.Width * .75), bitmap.Height / 2).Alpha;
        }
        Assert.Equal(0, Alpha(before));
        Assert.True(Alpha(after) > 0);
    }

    [AvaloniaFact]
    public void Display_range_changes_axis_but_preserves_data_distance()
    {
        var graph = new PpiScanControl();
        var start = typeof(PpiScanControl).GetProperty("DataRangeStart");
        var end = typeof(PpiScanControl).GetProperty("DataRangeEnd");
        Assert.NotNull(start);
        Assert.NotNull(end);
        start!.SetValue(graph, 200d);
        end!.SetValue(graph, 4000d);
        graph.Data = [[1d, 2d], [3d, 4d]];
        graph.RangeMax = 2000;
        var series = Assert.Single(graph.Model.Series.OfType<AnalysisSystem.ColorGraph.PolarHeatMapSeries>());
        Assert.Equal(200d, series.Magnitude0);
        Assert.Equal(4000d, series.Magnitude1);
        graph.RangeMax = 5000;
        Assert.Equal(4000d, series.Magnitude1);
        Assert.Equal(5000d, Assert.Single(graph.Model.Axes.OfType<OxyPlot.Axes.MagnitudeAxis>()).Maximum);
    }

    [AvaloniaFact]
    public void Empty_ppi_is_clear_and_real_zero_values_are_visible()
    {
        var graph = new PpiScanControl();
        var series = Assert.Single(graph.Model.Series.OfType<AnalysisSystem.ColorGraph.PolarHeatMapSeries>());
        Assert.False(series.IsVisible);
        graph.Data = [[0d, 0d], [0d, 0d]];
        Assert.True(series.IsVisible);
        Assert.Equal(0d, series.Data[0, 0]);
        graph.Data = null;
        Assert.False(series.IsVisible);
        graph.Data = [[double.NaN, -9999d], [999d, double.PositiveInfinity]];
        Assert.False(series.IsVisible);
    }
}
