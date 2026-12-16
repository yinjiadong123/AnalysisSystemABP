using AnalysisSystem.ColorGraph.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AnalysisSystem.Winform.ViewModels;

namespace AnalysisSystem.Winform.Services;

public static class BatchImageRenderer
{
    public static byte[]? RenderPlot(AnalysisMainViewModel model, Canvas host)
    {
        if (!model.CanExportCurrentData) return null;
        var hasFiniteData = model.IsDbs ? model.TimeHeightData!.SelectMany(row => row).Any(double.IsFinite)
            : model.IsRhi ? model.RhiData!.Cast<double>().Any(double.IsFinite)
            : model.SelectedProduct is "水平风速" or "水平风向" ? model.PpiWindDisplayData!.Cast<double>().Any(double.IsFinite)
            : model.PpiData!.SelectMany(row => row).Any(double.IsFinite);
        if (!hasFiniteData) return null;
        if (model.IsDbs)
            return Render(new TimeHeightHeatMapControl { Data = model.TimeHeightData, Times = model.TimeHeightTimes,
                Heights = model.TimeHeightHeights, HeightMin = model.DisplayDistanceMin, HeightMax = model.DisplayDistanceMax,
                ValueMin = model.TimeHeightValueMin, ValueMax = model.TimeHeightValueMax, PaletteName = model.TimeHeightPaletteName,
                Unit = model.TimeHeightUnit, CanEditColorLimits = false }, host);
        if (model.IsRhi)
        {
            var graph = new RhiScanControl { Data = model.RhiData, DataRangeStart = model.RhiDataRangeStart, DataRangeEnd = model.RhiDataRangeEnd,
                AngleStep = model.RhiAngleStep, RangeMin = model.DisplayDistanceMin, RangeMax = model.DisplayDistanceMax,
                ValueMin = model.RhiValueMin, ValueMax = model.RhiValueMax };
            graph.FindControl<Button>("ColorMaximumButton")!.IsVisible = false;
            graph.FindControl<Button>("ColorMinimumButton")!.IsVisible = false;
            return Render(graph, host);
        }
        if (model.SelectedProduct is "水平风速" or "水平风向")
            return Render(new WindScanGridControl { SpeedData = model.PpiWindDisplayData, DirectionData = model.PpiWindDirectionData,
                CellSize = model.PpiWindGridCellSize, CellHeight = model.PpiWindGridCellHeight,
                ValueMin = model.PpiValueMin, ValueMax = model.PpiValueMax, ShowDirectionArrows = false }, host);
        var ppi = new PpiScanControl { Data = model.PpiData, DataRangeStart = model.PpiRangeStart, DataRangeEnd = model.PpiRangeMax, RangeMin = model.DisplayDistanceMin, RangeMax = model.DisplayDistanceMax,
            ValueMin = model.PpiValueMin, ValueMax = model.PpiValueMax };
        ppi.FindControl<Button>("ColorMaximumButton")!.IsVisible = false;
        ppi.FindControl<Button>("ColorMinimumButton")!.IsVisible = false;
        return Render(ppi, host);
    }

    private static byte[] Render(Control control, Canvas host)
    {
        const int width = 1200, height = 700;
        if (TopLevel.GetTopLevel(host) == null) throw new InvalidOperationException("离屏绘图区域尚未附加到窗口。");
        var border = new Border { Width = width, Height = height, Background = Brushes.White, Child = control };
        Canvas.SetLeft(border, -width - 10);
        Canvas.SetTop(border, -height - 10);
        host.Children.Add(border);
        try
        {
            host.UpdateLayout();
            border.Measure(new Size(width, height));
            border.Arrange(new Rect(0, 0, width, height));
            border.UpdateLayout();
            using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
            bitmap.Render(border);
            using var output = new MemoryStream();
            bitmap.Save(output);
            return output.ToArray();
        }
        finally { host.Children.Remove(border); }
    }
}
