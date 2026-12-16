using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AnalysisSystem.Winform.Views;

/// <summary>
/// 颜色图例（垂直，参考原图右侧 0→30 的色阶）。
/// </summary>
public partial class ColorLegendControl : UserControl
{
    public ColorLegendControl()
    {
        InitializeComponent();
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 0, RelativeUnit.Relative)
        };
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(0, 0, 255), 0.0));
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(0, 255, 0), 0.33));
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(255, 255, 0), 0.67));
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(255, 0, 0), 1.0));
        GradientRect.Fill = brush;
    }
}
