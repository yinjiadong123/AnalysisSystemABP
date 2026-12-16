using AnalysisSystem.ColorGraph.Controls;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using OxyPlot.Annotations;
using OxyPlot.Series;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(AnalysisSystem.Application.Tests.Services.PpiTestAppBuilder))]

namespace AnalysisSystem.Application.Tests.Services;

public static class PpiTestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<Avalonia.Application>()
        .UseSkia()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

public class PpiGridControlTests
{
    [AvaloniaFact]
    public void Heatmap_bounds_follow_xy_dimensions_not_swapped_rows_and_columns()
    {
        var control = UnrotatedControl();
        control.CellSize = 240;
        control.SpeedData = new double[2, 3];
        var heatmap = Assert.IsType<HeatMapSeries>(control.Model.Series[0]);
        Assert.Equal(HeatMapCoordinateDefinition.Edge, heatmap.CoordinateDefinition);
        Assert.Equal(480, heatmap.X1);
        Assert.Equal(720, heatmap.Y1);
    }

    [AvaloniaFact]
    public void Direction_arrow_is_at_the_same_xy_cell_as_the_heatmap_value()
    {
        var speed = new double[,] { { double.NaN, 2 }, { double.NaN, double.NaN } };
        var direction = new double[,] { { double.NaN, 90 }, { double.NaN, double.NaN } };
        var control = UnrotatedControl();
        control.CellSize = 240;
        control.SpeedData = speed;
        control.DirectionData = direction;
        control.ShowDirectionArrows = true;
        var arrow = Assert.IsType<ArrowAnnotation>(Assert.Single(control.Model.Annotations));
        Assert.Equal(120, (arrow.StartPoint.X + arrow.EndPoint.X) / 2);
        Assert.Equal(360, (arrow.StartPoint.Y + arrow.EndPoint.Y) / 2);
    }

    [AvaloniaFact]
    public void Rectangular_cells_use_the_y_resolution_from_the_product()
    {
        var control = UnrotatedControl();
        control.CellSize = 240;
        control.CellHeight = 120;
        control.SpeedData = new double[2, 3];
        var heatmap = Assert.IsType<HeatMapSeries>(control.Model.Series[0]);
        Assert.Equal(480, heatmap.X1);
        Assert.Equal(360, heatmap.Y1);
    }

    [AvaloniaFact]
    public void Missing_speed_clears_arrows_from_the_previous_scan()
    {
        var control = new WindScanGridControl
        {
            SpeedData = new double[,] { { 2 } }, DirectionData = new double[,] { { 90 } },
            ShowDirectionArrows = true
        };
        Assert.Single(control.Model.Annotations);
        control.SpeedData = null;
        Assert.Empty(control.Model.Annotations);
    }

    [AvaloniaFact]
    public void Default_display_rotates_clockwise_without_modifying_source()
    {
        var source = new double[,] { { 1, 2, 3 }, { 4, 5, double.NaN } };
        var control = new WindScanGridControl { CellSize = 240, CellHeight = 120, SpeedData = source };
        var map = Assert.IsType<HeatMapSeries>(control.Model.Series[0]);
        Assert.Equal(3, map.Data.GetLength(0));
        Assert.Equal(2, map.Data.GetLength(1));
        Assert.Equal(4, map.Data[0, 0]);
        Assert.Equal(1, map.Data[0, 1]);
        Assert.Equal(3, map.Data[2, 1]);
        Assert.True(double.IsNaN(map.Data[2, 0]));
        Assert.Equal(360, map.X1);
        Assert.Equal(480, map.Y1);
        Assert.Equal(1, source[0, 0]);
        Assert.False(control.ShowDirectionArrows);
        Assert.Empty(control.Model.Annotations);
    }

    [AvaloniaFact]
    public void Enabled_arrows_follow_rotated_cells_but_preserve_wind_bearing()
    {
        var control = new WindScanGridControl
        {
            CellSize = 240, CellHeight = 120,
            SpeedData = new double[,] { { double.NaN, 2 }, { double.NaN, double.NaN } },
            DirectionData = new double[,] { { double.NaN, 90 }, { double.NaN, double.NaN } },
            ShowDirectionArrows = true
        };
        var arrow = Assert.IsType<ArrowAnnotation>(Assert.Single(control.Model.Annotations));
        Assert.Equal(180, (arrow.StartPoint.X + arrow.EndPoint.X) / 2);
        Assert.Equal(360, (arrow.StartPoint.Y + arrow.EndPoint.Y) / 2);
        Assert.True(arrow.EndPoint.X > arrow.StartPoint.X); // 90 degrees still means east.
    }

    [Fact]
    public void Test_window_grid_arrow_toggle_defaults_off_independently_of_ppi_barbs()
    {
        var model = new AnalysisSystem.Winform.ViewModels.MainWindowViewModel();
        Assert.False(model.ShowGridDirectionArrows);
        Assert.True(model.OverlayWindBarbs); // Existing PPI wind-barb default is unchanged.
    }

    private static WindScanGridControl UnrotatedControl()
    {
        return new WindScanGridControl { RotateClockwise90 = false };
    }
}
