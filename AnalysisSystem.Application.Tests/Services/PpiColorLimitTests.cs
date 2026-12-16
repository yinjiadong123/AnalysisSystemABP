using AnalysisSystem.ColorGraph.Controls;
using AnalysisSystem.Winform.ViewModels;
using AnalysisSystem.Winform.Views;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using OxyPlot;
using OxyPlot.Axes;
using System.Text.RegularExpressions;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class PpiColorLimitTests
{
    [AvaloniaFact]
    public void Ppi_editor_updates_main_view_model_and_stays_beside_product_colorbar()
    {
        var model = new AnalysisMainViewModel { SelectedMode = "PPI", PpiValueMin = -30, PpiValueMax = 30 };
        var window = new AnalysisMainWindow { DataContext = model };
        window.Show();
        var graph = window.FindControl<PpiScanControl>("PpiGraph")!;
        graph.FindControl<Button>("ColorMaximumButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        graph.FindControl<TextBox>("ColorLimitInput")!.Text = "15";
        graph.FindControl<Button>("ColorLimitConfirm")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(15, model.PpiValueMax);
        model.PpiValueMax = 25;
        Assert.Equal(25, graph.ValueMax);
        Assert.Equal(25, graph.FindControl<VerticalColorBarControl>("ProductColorBar")!.Maximum);
        Assert.NotNull(graph.FindControl<VerticalColorBarControl>("ProductColorBar")!
            .FindControl<OxyPlot.Avalonia.PlotView>("Plot")!.Model);
        graph.ShowWindBarbs = true;
        graph.WindSpeedData = new double[1, 1];
        graph.WindDirectionData = new double[1, 1];
        Assert.True(graph.FindControl<WindBarbColorBarControl>("BarbColorBar")!.IsVisible);
        Assert.Equal(1, Grid.GetColumn((Control)graph.FindControl<WindBarbColorBarControl>("BarbColorBar")!));
        Assert.Equal(0, Grid.GetColumn(graph.FindControl<OxyPlot.Avalonia.PlotView>("Plot")!));
        Assert.Equal(2, Grid.GetColumn((Control)graph.FindControl<VerticalColorBarControl>("ProductColorBar")!));
        Assert.Equal(2, Grid.GetColumn((Control)graph.FindControl<Button>("ColorMaximumButton")!.Parent!));
        window.Close();
    }

    [AvaloniaFact]
    public void Ppi_limits_can_be_edited_and_recolor_the_heatmap()
    {
        var graph = new PpiScanControl { ValueMin = -30, ValueMax = 30, Data = [[0, 0], [0, 0], [0, 0], [0, 0]] };
        var maximum = graph.FindControl<Button>("ColorMaximumButton");
        var minimum = graph.FindControl<Button>("ColorMinimumButton");
        Assert.NotNull(maximum);
        Assert.NotNull(minimum);
        var input = graph.FindControl<TextBox>("ColorLimitInput")!;
        var confirm = graph.FindControl<Button>("ColorLimitConfirm")!;
        var before = new SvgExporter { Width = 800, Height = 500 }.ExportToString(graph.Model);
        maximum!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        input.Text = "10";
        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(10, graph.ValueMax);
        Assert.Equal(10, Assert.Single(graph.Model.Axes.OfType<LinearColorAxis>()).Maximum);
        var after = new SvgExporter { Width = 800, Height = 500 }.ExportToString(graph.Model);
        var pattern = "data:image/png;base64,[A-Za-z0-9+/=]+";
        Assert.NotEqual(Regex.Match(before, pattern).Value, Regex.Match(after, pattern).Value);
        minimum!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        input.Text = "20";
        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(-30, graph.ValueMin);
        Assert.True(graph.FindControl<Border>("ColorLimitEditor")!.IsVisible);
    }

    [AvaloniaFact]
    public void Ppi_product_colorbar_uses_the_available_plot_height()
    {
        var graph = new PpiScanControl();
        var window = new Window { Width = 900, Height = 600, Content = graph };
        window.Show();

        var colorbar = graph.FindControl<VerticalColorBarControl>("ProductColorBar")!;
        Assert.Equal(graph.Bounds.Height, colorbar.Height);
        window.Close();
    }

    [AvaloniaFact]
    public void Standalone_colorbar_does_not_render_default_y_axis_ticks()
    {
        var colorbar = new VerticalColorBarControl { Minimum = -30, Maximum = 30 };
        Assert.Equal(new OxyThickness(0), colorbar.Model.PlotAreaBorderThickness);
        var svg = new SvgExporter { Width = 120, Height = 500 }.ExportToString(colorbar.Model);

        Assert.DoesNotContain("data:image/png;base64", svg);
        Assert.DoesNotContain(">1.5<", svg);
        Assert.DoesNotContain(">0.5<", svg);
        Assert.Contains(">30<", svg);
        Assert.Contains(">-30<", svg);
    }
}
