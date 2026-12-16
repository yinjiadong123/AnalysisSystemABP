using OxyPlot;
using OxyPlot.Axes;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>DBS 垂直风速的非均匀分级及配色。</summary>
internal static class VerticalWindSpeedPalette
{
    internal static readonly double[] Thresholds =
    [
        -10, -1, -0.9, -0.8, -0.7, -0.6, -0.5, -0.4, -0.3, -0.2, -0.1,
        0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10
    ];

    internal static readonly OxyColor[] Colors =
    [
        OxyColor.FromRgb(128, 0, 128), OxyColor.FromRgb(237, 34, 38),
        OxyColor.FromRgb(235, 62, 34), OxyColor.FromRgb(239, 106, 38), OxyColor.FromRgb(245, 131, 36),
        OxyColors.Orange, OxyColor.FromRgb(253, 181, 42), OxyColor.FromRgb(230, 220, 0),
        OxyColor.FromRgb(243, 233, 2), OxyColor.FromRgb(248, 242, 119), OxyColor.FromRgb(255, 255, 224),
        OxyColor.FromRgb(217, 233, 241), OxyColor.FromRgb(199, 215, 241), OxyColor.FromRgb(177, 199, 235),
        OxyColor.FromRgb(153, 181, 231), OxyColor.FromRgb(131, 165, 221), OxyColor.FromRgb(110, 147, 211),
        OxyColor.FromRgb(96, 137, 203), OxyColor.FromRgb(77, 125, 195), OxyColor.FromRgb(72, 112, 187),
        OxyColor.FromRgb(64, 106, 185), OxyColor.FromRgb(36, 38, 129), OxyColor.FromRgb(34, 32, 106),
        OxyColor.FromRgb(28, 98, 44), OxyColor.FromRgb(6, 126, 66), OxyColor.FromRgb(12, 139, 66),
        OxyColor.FromRgb(50, 189, 77), OxyColor.FromRgb(78, 193, 74), OxyColor.FromRgb(88, 197, 70),
        OxyColor.FromRgb(136, 117, 48)
    ];

    internal static double ScaleThreshold(double threshold, double minimum, double maximum) =>
        minimum + (threshold + 10) / 20 * (maximum - minimum);

    internal static RangeColorAxis CreateDataAxis(double minimum = -10, double maximum = 10)
    {
        var axis = new RangeColorAxis
        {
            Key = "thcolor",
            Position = AxisPosition.Right,
            Minimum = minimum,
            Maximum = maximum,
            LowColor = Colors[0],
            HighColor = Colors[^1],
            InvalidNumberColor = OxyColors.Transparent,
            // OxyPlot 的数值轴会按区间跨度分配色块；这里只负责数据着色，色标另行等高绘制。
            IsAxisVisible = false
        };

        for (var i = 0; i < Thresholds.Length; i++)
            axis.AddRange(ScaleThreshold(Thresholds[i], minimum, maximum),
                i + 1 < Thresholds.Length ? ScaleThreshold(Thresholds[i + 1], minimum, maximum) : double.MaxValue, Colors[i]);

        return axis;
    }
}
