using AnalysisSystem.ColorGraph.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Controls;
using Avalonia.Interactivity;
using OxyPlot.Axes;
using OxyPlot.Series;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class TimeHeightDisplayRangeTests
{
    [AvaloniaFact]
    public void Irregular_times_keep_long_gaps_empty_on_real_time_axis()
    {
        var start = new DateTime(2026, 4, 9);
        var control = new TimeHeightHeatMapControl
        {
            Times = [start, start.AddMinutes(1), start.AddDays(10), start.AddDays(10).AddMinutes(1)],
            Heights = [200, 500], Data = [[1, 1], [2, 2], [3, 3], [4, 4]]
        };
        var segments = control.Model.Series.OfType<HeatMapSeries>().Where(x => x.IsVisible).ToArray();
        Assert.Equal(2, segments.Length);
        Assert.True(segments[0].X1 < DateTimeAxis.ToDouble(start.AddDays(1)));
        Assert.True(segments[1].X0 > DateTimeAxis.ToDouble(start.AddDays(9)));
        Assert.Equal(1, segments[0].Data[0, 0]);
        Assert.Equal(2, segments[0].Data[1, 0]);
        Assert.Equal(3, segments[1].Data[0, 0]);
        Assert.Equal(4, segments[1].Data[1, 0]);
        control.ShowHeatMap = false;
        Assert.All(segments, x => Assert.False(x.IsVisible));
        control.ShowHeatMap = true;
        Assert.All(segments, x => Assert.True(x.IsVisible));
        control.Data = null;
        Assert.Single(control.Model.Series.OfType<HeatMapSeries>());
    }
    [AvaloniaFact]
    public void Color_limit_editor_updates_mapping_and_rejects_invalid_limits_without_changing_data()
    {
        var control = new TimeHeightHeatMapControl
        {
            ValueMin = 0, ValueMax = 20,
            Times = [new DateTime(2026, 4, 9, 10, 0, 0), new DateTime(2026, 4, 9, 10, 1, 0)],
            Heights = [200, 500], Data = [[3d, 4d], [5d, 6d]]
        };
        var max = control.FindControl<Button>("ColorMaximumButton");
        Assert.NotNull(max);
        var input = control.FindControl<TextBox>("ColorLimitInput")!;
        var confirm = control.FindControl<Button>("ColorLimitConfirm")!;
        var before = new OxyPlot.SvgExporter { Width = 800, Height = 400 }.ExportToString(control.Model);
        max!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.True(input.IsVisible);
        input.Text = "10";
        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(10, control.ValueMax);
        Assert.Equal(10, Assert.Single(control.Model.Axes.OfType<LinearColorAxis>()).Maximum);
        Assert.Equal(6d, Assert.IsType<HeatMapSeries>(control.Model.Series[0]).Data[1, 1]);
        var after = new OxyPlot.SvgExporter { Width = 800, Height = 400 }.ExportToString(control.Model);
        var imagePattern = "data:image/png;base64,[A-Za-z0-9+/=]+";
        var beforeImage = System.Text.RegularExpressions.Regex.Match(before, imagePattern).Value;
        var afterImage = System.Text.RegularExpressions.Regex.Match(after, imagePattern).Value;
        Assert.NotEmpty(beforeImage);
        Assert.NotEqual(beforeImage, afterImage);
        max.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        input.Text = "-1";
        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(10, control.ValueMax);
        Assert.True(input.IsVisible);
    }

    [AvaloniaFact]
    public void Vertical_wind_color_scale_does_not_show_limit_edit_buttons()
    {
        var control = new TimeHeightHeatMapControl { PaletteName = "VerticalWindSpeed" };
        var buttons = control.FindControl<Grid>("ColorLimitButtons");
        Assert.NotNull(buttons);
        Assert.False(buttons!.IsVisible);
        var axis = Assert.Single(control.Model.Axes.OfType<RangeColorAxis>());
        Assert.Equal(-10, axis.Minimum);
        Assert.Equal(10, axis.Maximum);
    }

    [AvaloniaFact]
    public void Single_timestamp_is_expanded_to_a_renderable_heatmap_grid()
    {
        var time = new DateTime(2026, 4, 9, 10, 26, 0);
        var control = new TimeHeightHeatMapControl
        {
            Times = [time],
            Heights = [200d, 500d, 1000d],
            Data = [[3d, 4d, 5d]]
        };
        var heatmap = Assert.IsType<HeatMapSeries>(control.Model.Series[0]);

        Assert.Equal(2, heatmap.Data.GetLength(0));
        Assert.Equal(3d, heatmap.Data[0, 0]);
        Assert.Equal(3d, heatmap.Data[1, 0]);
        Assert.True(double.IsFinite(heatmap.X0));
        Assert.True(double.IsFinite(heatmap.X1));
        Assert.True(heatmap.X1 > heatmap.X0);
    }

    [AvaloniaFact]
    public void Single_height_level_is_expanded_to_a_renderable_heatmap_grid()
    {
        var control = new TimeHeightHeatMapControl
        {
            Times =
            [
                new DateTime(2026, 4, 9, 10, 26, 0),
                new DateTime(2026, 4, 9, 10, 27, 0)
            ],
            Heights = [500d],
            Data = [[3d], [4d]]
        };
        var heatmap = Assert.IsType<HeatMapSeries>(control.Model.Series[0]);

        Assert.Equal(2, heatmap.Data.GetLength(1));
        Assert.Equal(3d, heatmap.Data[0, 0]);
        Assert.Equal(3d, heatmap.Data[0, 1]);
        Assert.True(double.IsFinite(heatmap.Y0));
        Assert.True(double.IsFinite(heatmap.Y1));
        Assert.True(heatmap.Y1 > heatmap.Y0);
    }

    [AvaloniaFact]
    public void Changing_display_height_only_changes_axis_view_and_preserves_heatmap_coordinates()
    {
        var control = new TimeHeightHeatMapControl
        {
            Times = [new DateTime(2026, 4, 9, 10, 0, 0), new DateTime(2026, 4, 9, 10, 1, 0)],
            Heights = [200d, 500d, 1000d, 1500d, 2000d, 2500d],
            Data =
            [
                [1d, 2d, 3d, 4d, 5d, 6d],
                [7d, 8d, 9d, 10d, 11d, 12d]
            ],
            HeightMin = 200,
            HeightMax = 5000
        };
        var heatmap = Assert.IsType<HeatMapSeries>(control.Model.Series[0]);

        control.HeightMax = 2000;

        Assert.Equal(2, heatmap.Data.GetLength(0));
        Assert.Equal(6, heatmap.Data.GetLength(1));
        Assert.Equal(6d, heatmap.Data[0, 5]);
        Assert.Equal(12d, heatmap.Data[1, 5]);
        Assert.Equal(200d, heatmap.Y0);
        Assert.Equal(2500d, heatmap.Y1);
        var heightAxis = Assert.Single(control.Model.Axes.OfType<LinearAxis>().Where(x => x.Key == "thy"));
        Assert.Equal(200d, heightAxis.Minimum);
        Assert.Equal(2000d, heightAxis.Maximum);
    }
}
