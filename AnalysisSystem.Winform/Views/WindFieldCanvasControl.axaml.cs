using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace AnalysisSystem.Winform.Views;

/// <summary>
/// 底部风场图：Y=高度 0~500，X=时间 0~16。
/// </summary>
public partial class WindFieldCanvasControl : UserControl
{
    public WindFieldCanvasControl()
    {
        InitializeComponent();
        Loaded += (_, _) => DrawAxes();
        SizeChanged += (_, _) => DrawAxes();
    }

    private void DrawAxes()
    {
        RootCanvas.Children.Clear();
        double w = Bounds.Width > 0 ? Bounds.Width : 1200;
        double h = Bounds.Height > 0 ? Bounds.Height : 250;

        const double yMax = 500;
        const int ySteps = 10;
        const int xSteps = 16;

        double plotLeft = 50;
        double plotRight = w - 8;
        double plotTop = 8;
        double plotBottom = h - 22;

        var gridBrush = new SolidColorBrush(Color.FromRgb(80, 80, 80));
        var axisBrush = Brushes.White;
        var labelBrush = Brushes.LightGray;

        for (int i = 0; i <= ySteps; i++)
        {
            double y = plotTop + (plotBottom - plotTop) * i / ySteps;
            RootCanvas.Children.Add(new Line
            {
                StartPoint = new Point(plotLeft, y),
                EndPoint = new Point(plotRight, y),
                Stroke = gridBrush,
                StrokeThickness = 0.6
            });
            double val = yMax - yMax * i / ySteps;
            var tb = new TextBlock { Text = val.ToString("0.0"), Foreground = labelBrush, FontSize = 10 };
            Canvas.SetLeft(tb, 2);
            Canvas.SetTop(tb, y - 6);
            RootCanvas.Children.Add(tb);
        }

        for (int i = 0; i <= xSteps; i++)
        {
            double x = plotLeft + (plotRight - plotLeft) * i / xSteps;
            RootCanvas.Children.Add(new Line
            {
                StartPoint = new Point(x, plotTop),
                EndPoint = new Point(x, plotBottom),
                Stroke = gridBrush,
                StrokeThickness = 0.6
            });
            var tb = new TextBlock { Text = i.ToString(), Foreground = labelBrush, FontSize = 10 };
            Canvas.SetLeft(tb, x - 5);
            Canvas.SetTop(tb, plotBottom + 4);
            RootCanvas.Children.Add(tb);
        }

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
