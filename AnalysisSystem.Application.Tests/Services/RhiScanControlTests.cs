using AnalysisSystem.ColorGraph.Controls;
using AnalysisSystem.ColorGraph.Series;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using OxyPlot;
using OxyPlot.Axes;
using SkiaSharp;
using System.Text.RegularExpressions;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class RhiScanControlTests
{
    [AvaloniaFact]
    public void Rhi_semicircle_reserves_space_for_bottom_angle_labels()
    {
        var graph = new RhiScanControl();
        var window = new Window { Width = 1600, Height = 400, Content = graph };
        window.Show();
        window.UpdateLayout();
        var plot = graph.FindControl<Control>("Plot")!;
        Assert.True(graph.Bounds.Height > 0);
        var viewport = (Control)plot.Parent!;
        Assert.True(plot.Height <= (viewport.Bounds.Height - 24) * 2, $"应在半圆底部为角度标签预留空间：{plot.Height}, {viewport.Bounds.Height}");
        new SvgExporter { Width = (int)graph.Bounds.Width, Height = (int)plot.Height }.ExportToString(graph.Model);
        var series = Assert.Single(graph.Model.Series.OfType<PolarHeatMapSeries>());
        var center = series.Transform(new DataPoint(0, 0));
        Assert.True(center.Y <= graph.Bounds.Height - 18, $"底部角度标签空间不足：中心 {center.Y}，控件高度 {graph.Bounds.Height}");
        Assert.True(center.Y >= graph.Bounds.Height * 0.75);
        Assert.True(((Control)plot.Parent!).ClipToBounds);
        window.Close();
    }

    [AvaloniaFact]
    public void Rhi_heatmap_does_not_render_beyond_displayed_distance_but_preserves_data()
    {
        var data = new double[37, 200];
        for (var a = 0; a < 37; a++) for (var g = 0; g < 200; g++) data[a, g] = 5;
        var graph = new RhiScanControl { Data = data, DataRangeStart = 0, DataRangeEnd = 12000, RangeMin = 0, RangeMax = 5000, AngleStep = 5 };
        var svg = new SvgExporter { Width = 1000, Height = 500 }.ExportToString(graph.Model);
        Assert.DoesNotContain("OxyPlot exception", svg, StringComparison.OrdinalIgnoreCase);
        var match = Regex.Match(svg, "data:image/png;base64,([A-Za-z0-9+/=]+)");
        Assert.True(match.Success);
        using var image = SKBitmap.Decode(Convert.FromBase64String(match.Groups[1].Value));
        var series = Assert.Single(graph.Model.Series.OfType<PolarHeatMapSeries>());
        int outsidePainted = 0, insidePainted = 0;
        for (var y = 0; y < image.Height; y += 2)
        for (var x = 0; x < image.Width; x += 2)
        {
            var p = series.InverseTransform(new ScreenPoint(graph.Model.PlotArea.Left + x, graph.Model.PlotArea.Top + y));
            var angle = p.Y * 180 / Math.PI;
            if (angle < 0 || angle > 180) continue;
            if (p.X > 5100 && p.X < 11000 && image.GetPixel(x, y).Alpha > 0) outsidePainted++;
            if (p.X > 500 && p.X < 4900 && image.GetPixel(x, y).Alpha > 0) insidePainted++;
        }
        Assert.True(insidePainted > 0);
        Assert.Equal(0, outsidePainted);
        Assert.Equal(12000, series.Magnitude1);
        Assert.Same(data, series.Data);
    }

    [AvaloniaFact]
    public void Rhi_color_limit_edit_updates_axis_and_rejects_invalid_values()
    {
        var graph = new RhiScanControl { ValueMin = -30, ValueMax = 30, DataRangeStart = 0, DataRangeEnd = 12000, Data = new double[37, 200] };
        var maximum = graph.FindControl<Button>("ColorMaximumButton");
        Assert.NotNull(maximum);
        var input = graph.FindControl<TextBox>("ColorLimitInput")!;
        var confirm = graph.FindControl<Button>("ColorLimitConfirm")!;
        var before = new SvgExporter { Width = 800, Height = 400 }.ExportToString(graph.Model);
        maximum!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        input.Text = "10";
        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(10, graph.ValueMax);
        Assert.Equal(10, Assert.Single(graph.Model.Axes.OfType<LinearColorAxis>()).Maximum);
        var after = new SvgExporter { Width = 800, Height = 400 }.ExportToString(graph.Model);
        var pattern = "data:image/png;base64,[A-Za-z0-9+/=]+";
        Assert.NotEqual(Regex.Match(before, pattern).Value, Regex.Match(after, pattern).Value);
        maximum.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        input.Text = "-40";
        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(10, graph.ValueMax);
        Assert.True(graph.FindControl<Border>("ColorLimitEditor")!.IsVisible);
    }
}
