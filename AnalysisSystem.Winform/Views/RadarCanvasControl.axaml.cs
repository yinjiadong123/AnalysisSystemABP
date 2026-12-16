using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace AnalysisSystem.Winform.Views;

/// <summary>
/// 雷达绘图区：Y=距离/km (0~2.0)，X=时间 (0~16)。
/// </summary>
public partial class RadarCanvasControl : UserControl
{
    public RadarCanvasControl()
    {
        InitializeComponent();
        Loaded += (_, _) => DrawAxes();
        SizeChanged += (_, _) => DrawAxes();
    }

    private void DrawAxes()
    {
        RootCanvas.Children.Clear();
        double w = Bounds.Width > 0 ? Bounds.Width : 800;
        double h = Bounds.Height > 0 ? Bounds.Height : 400;

        const double yMax = 2.0;
        const int ySteps = 10;
        const int xSteps = 16;

        double plotLeft = 46;
        double plotRight = w - 8;
        double plotTop = 8;
        double plotBottom = h - 22;

        var gridBrush = new SolidColorBrush(Color.FromRgb(80, 80, 80));
        var axisBrush = Brushes.White;
        var labelBrush = Brushes.LightGray;

        // Y 轴网格 + 刻度
        for (int i = 0; i <= ySteps; i++)
        {
            double y = plotTop + (plotBottom - plotTop) * i / ySteps;
            var line = new Line
            {
                StartPoint = new Point(plotLeft, y),
                EndPoint = new Point(plotRight, y),
                Stroke = gridBrush,
                StrokeThickness = 0.6
            };
            RootCanvas.Children.Add(line);

            double val = yMax - yMax * i / ySteps;
            var tb = new TextBlock
            {
                Text = val.ToString("0.00") + "km",
                Foreground = labelBrush,
                FontSize = 10
            };
            Canvas.SetLeft(tb, 2);
            Canvas.SetTop(tb, y - 6);
            RootCanvas.Children.Add(tb);
        }

        // X 轴网格 + 刻度
        for (int i = 0; i <= xSteps; i++)
        {
            double x = plotLeft + (plotRight - plotLeft) * i / xSteps;
            var line = new Line
            {
                StartPoint = new Point(x, plotTop),
                EndPoint = new Point(x, plotBottom),
                Stroke = gridBrush,
                StrokeThickness = 0.6
            };
            RootCanvas.Children.Add(line);

            var tb = new TextBlock
            {
                Text = i.ToString(),
                Foreground = labelBrush,
                FontSize = 10
            };
            Canvas.SetLeft(tb, x - 5);
            Canvas.SetTop(tb, plotBottom + 4);
            RootCanvas.Children.Add(tb);
        }

        // 边框
        var frame = new Rectangle
        {
            Width = plotRight - plotLeft,
            Height = plotBottom - plotTop,
            Stroke = axisBrush,
            StrokeThickness = 1
        };
        Canvas.SetLeft(frame, plotLeft);
        Canvas.SetTop(frame, plotTop);
        RootCanvas.Children.Add(frame);
    }
}
