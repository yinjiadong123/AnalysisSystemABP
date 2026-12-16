using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 垂直风速分级色标。每个非均匀阈值使用相同高度的色块，显示方式与原版一致。
/// </summary>
public partial class VerticalWindSpeedColorBarControl : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<VerticalWindSpeedColorBarControl, string>(nameof(Title), "m/s");

    public static readonly StyledProperty<double> BlockHeightProperty =
        AvaloniaProperty.Register<VerticalWindSpeedColorBarControl, double>(nameof(BlockHeight), 9);

    public static readonly StyledProperty<double> BlockWidthProperty =
        AvaloniaProperty.Register<VerticalWindSpeedColorBarControl, double>(nameof(BlockWidth), 12);

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public double BlockHeight
    {
        get => GetValue(BlockHeightProperty);
        set => SetValue(BlockHeightProperty, value);
    }

    public double BlockWidth
    {
        get => GetValue(BlockWidthProperty);
        set => SetValue(BlockWidthProperty, value);
    }

    static VerticalWindSpeedColorBarControl()
    {
        TitleProperty.Changed.AddClassHandler<VerticalWindSpeedColorBarControl>((x, _) => x.BuildColorBar());
        BlockHeightProperty.Changed.AddClassHandler<VerticalWindSpeedColorBarControl>((x, _) => x.BuildColorBar());
        BlockWidthProperty.Changed.AddClassHandler<VerticalWindSpeedColorBarControl>((x, _) => x.BuildColorBar());
    }

    public VerticalWindSpeedColorBarControl()
    {
        InitializeComponent();
        BuildColorBar();
    }

    internal double Minimum { get; private set; } = -10;
    internal double Maximum { get; private set; } = 10;

    internal void SetRange(double minimum, double maximum)
    {
        Minimum = minimum;
        Maximum = maximum;
        BuildColorBar();
    }

    private void BuildColorBar()
    {
        if (ItemsPanel == null) return;

        UnitText.Text = Title;
        ItemsPanel.Children.Clear();
        var blockHeight = Math.Max(4, BlockHeight);
        var blockWidth = Math.Max(4, BlockWidth);

        for (var index = VerticalWindSpeedPalette.Thresholds.Length - 1; index >= 0; index--)
        {
            var color = VerticalWindSpeedPalette.Colors[index];
            var row = new Border
            {
                Height = blockHeight,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(new Border
            {
                Width = blockWidth,
                Background = new SolidColorBrush(Color.FromArgb(color.A, color.R, color.G, color.B))
            });
            content.Children.Add(new TextBlock
            {
                Text = VerticalWindSpeedPalette.ScaleThreshold(VerticalWindSpeedPalette.Thresholds[index], Minimum, Maximum).ToString("0.##", CultureInfo.InvariantCulture),
                FontSize = 8,
                Margin = new Thickness(2, -1, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            row.Child = content;
            ItemsPanel.Children.Add(row);
        }
    }
}
