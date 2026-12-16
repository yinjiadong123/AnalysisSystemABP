using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AnalysisSystem.ColorGraph.Series;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 风羽分级色标。实现方式参照原 WPF 控件库 CASP.BaseGraph.WindPalettePanel2.BuildWindCurve：
/// 纵向 StackPanel 逐行构建，每行 = 一个彩色矩形 + 右侧风速区间文本。
/// 分级阈值与配色直接复用 <see cref="TimeHeightWindBarbSeries"/>，保证与风羽颜色一致。
/// </summary>
public partial class WindBarbColorBarControl : UserControl
{
    /// <summary>单个色块高度（像素），与原库 scale2 一致。</summary>
    private const double Scale2 = 20;

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<WindBarbColorBarControl, string>(nameof(Title), "m/s");

    public static readonly StyledProperty<double> BlockHeightProperty =
        AvaloniaProperty.Register<WindBarbColorBarControl, double>(nameof(BlockHeight), Scale2);

    public static readonly StyledProperty<double> BlockWidthProperty =
        AvaloniaProperty.Register<WindBarbColorBarControl, double>(nameof(BlockWidth), 10);

    /// <summary>单位标题，显示在右上角。</summary>
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>单个色块高度（像素）。</summary>
    public double BlockHeight
    {
        get => GetValue(BlockHeightProperty);
        set => SetValue(BlockHeightProperty, value);
    }

    /// <summary>色块宽度（像素）。</summary>
    public double BlockWidth
    {
        get => GetValue(BlockWidthProperty);
        set => SetValue(BlockWidthProperty, value);
    }

    static WindBarbColorBarControl()
    {
        TitleProperty.Changed.AddClassHandler<WindBarbColorBarControl>((x, _) => x.BuildWindCurve());
        BlockHeightProperty.Changed.AddClassHandler<WindBarbColorBarControl>((x, _) => x.BuildWindCurve());
        BlockWidthProperty.Changed.AddClassHandler<WindBarbColorBarControl>((x, _) => x.BuildWindCurve());
    }

    public WindBarbColorBarControl()
    {
        InitializeComponent();
        // 不设 DataContext = this，避免影响外部绑定
        BuildWindCurve();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        BuildWindCurve();
    }

    /// <summary>
    /// 构建风羽色标：自上而下按风速从大到小排列，每行为「色块 + 区间标签」。
    /// 对应原库 BuildWindCurve 的逆序遍历（speeds 已Reverse，最高档在最上）。
    /// </summary>
    private void BuildWindCurve()
    {
        UnitText.Text = Title;

        var panel = ItemsPanel;
        if (panel == null) return;

        panel.Children.Clear();

        var colors = TimeHeightWindBarbSeries.SpeedColors;
        var labels = TimeHeightWindBarbSeries.SpeedLabels;
        int count = colors.Length;

        double blockH = Math.Max(4, BlockHeight);
        double blockW = Math.Max(4, BlockWidth);

        for (int j = 0; j < count; j++)
        {
            // j = 0 为最高档（50-999），显示在最上方
            int idx = count - 1 - j;

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            var rect = new Border
            {
                Width = blockW,
                Height = blockH,
                Background = new SolidColorBrush(Color.FromArgb(
                    colors[idx].A, colors[idx].R, colors[idx].G, colors[idx].B)),
                // 原库用 Margin(0,5,0,0) 制造行间距，此处保留视觉节奏
                Margin = new Thickness(0, j > 0 ? 1 : 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };

            var text = new TextBlock
            {
                Text = labels[idx],
                FontSize = 10,
                Margin = new Thickness(3, j > 0 ? 1 : 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                // 防止文字被容器宽度挤压裁剪
                TextWrapping = TextWrapping.NoWrap
            };

            row.Children.Add(rect);
            row.Children.Add(text);
            panel.Children.Add(row);
        }
    }
}