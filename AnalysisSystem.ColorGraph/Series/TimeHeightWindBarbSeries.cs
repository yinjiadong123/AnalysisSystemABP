/***************************************************************************************
* 命名空间: AnalysisSystem.ColorGraph.Series
* 文件名:   TimeHeightWindBarbSeries
* 描述:
*   直角坐标（时间-高度）风羽叠加层，用于在垂直伪彩图上叠加显示图2 的风羽效果。
*   羽片几何与风速分级规则参照原 WPF 控件库 CASP.BaseGraph.WindGraphCurve：
*   每 2 m/s 一片羽（2~4 半羽，4~6 全羽，之后全羽/半羽交替），
*   40 m/s 以上加三角旗，60 m/s 以上加双三角旗；颜色按风速 11 级配色。
***************************************************************************************/

using System;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace AnalysisSystem.ColorGraph.Series;

/// <summary>
/// 时间-高度平面风羽 Series。继承 XYAxisSeries（不参与 tracker 与图例）。
/// 配合 DateTimeAxis(Key=X) + LinearAxis(Key=Y) 使用，绘制在伪彩图之上。
/// </summary>
public class TimeHeightWindBarbSeries : XYAxisSeries
{
    // ========= 羽片几何（严格移植 WindGraphCurve.InitWindBards 的windPoints 表） =========
// 原库以归一化坐标定义 20 段线：索引 0~7 全羽、8~15 半羽、16~18 三角旗、19 羽杆。
// 坐标含义：X 为羽片横向伸出长度，Y 为沿羽杆方向的纵向位置（负值表示远离原点）。
// 渲染时以「北风竖直向上」为基准姿态（rotation = dir），羽杆自数据点向上延伸。

/// <summary>索引 0~7：全羽（每片代表 4 m/s，Y 间隔 0.125）。</summary>
private static readonly (double X0, double Y0, double X1, double Y1)[] FullBarbs =
    {
        (0.0000, -1.0000, 0.3250, -1.1250),
        (0.0000, -0.8750, 0.3250, -1.0000),
        (0.0000, -0.7500, 0.3250, -0.8750),
        (0.0000, -0.6250, 0.3250, -0.7500),
        (0.0000, -0.5000, 0.3250, -0.6250),
        (0.0000, -0.3750, 0.3250, -0.5000),
        (0.0000, -0.2500, 0.3250, -0.3750),
        (0.0000, -0.1250, 0.3250, -0.2500),
    };

/// <summary>索引 8~15：半羽（每片代表 2 m/s，Y 间隔 0.125）。</summary>
private static readonly (double X0, double Y0, double X1, double Y1)[] HalfBarbs =
    {
        (0.0000, -1.0000, 0.1625, -1.0625),
        (0.0000, -0.8750, 0.1625, -0.9375),
        (0.0000, -0.7500, 0.1625, -0.8125),
        (0.0000, -0.6250, 0.1625, -0.6875),
        (0.0000, -0.5000, 0.1625, -0.5625),
        (0.0000, -0.3750, 0.1625, -0.4375),
        (0.0000, -0.2500, 0.1625, -0.3125),
        (0.0000, -0.1250, 0.1625, -0.1875),
    };

/// <summary>索引 16：≥20 m/s 的三角旗。</summary>
private static readonly (double X0, double Y0, double X1, double Y1) Flag1 = (-0.5000, -0.9000, 0.3250, -0.7750);

/// <summary>索引 17：≥40 m/s 的三角旗。</summary>
private static readonly (double X0, double Y0, double X1, double Y1) Flag2 = (-0.2500, -0.6500, 0.3250, -0.5250);

/// <summary>索引 18：≥60 m/s 的三角旗。</summary>
private static readonly (double X0, double Y0, double X1, double Y1) Flag3 = (0.0000, -0.4000, 0.3250, -0.2750);

/// <summary>索引 19：羽杆（从原点沿 -Y 延伸 1.0，X 恒为 0）。</summary>
private static readonly (double X0, double Y0, double X1, double Y1) Shaft = (0.0000, -0.1000, 0.0000, -1.0000);

    // ========= 分级配色（与原库 colors[] 一致） =========

    /// <summary>
    /// 风速分级配色（11 级），索引与 <see cref="SpeedColorFor"/> 的分档一一对应。
    /// 公开供风羽色标控件复用，保证色标颜色与风羽颜色严格一致。
    /// </summary>
    public static readonly OxyColor[] SpeedColors =
    {
        OxyColor.FromRgb(44, 187, 215),   // 0-2      青
        OxyColor.FromRgb(0, 149, 249),    // 2-4      蓝
        OxyColor.FromRgb(4, 82, 175),     // 4-6      深蓝
        OxyColor.FromRgb(42, 135, 4),     // 6-8      绿
        OxyColor.FromRgb(104, 171, 60),   // 8-10     黄绿
        OxyColor.FromRgb(137, 199, 4),    // 10-14    亮绿
        OxyColor.FromRgb(255, 171, 0),    // 14-18    橙
        OxyColor.FromRgb(249, 188, 30),   // 18-25    黄
        OxyColor.FromRgb(253, 0, 0),      // 25-35    红
        OxyColor.FromRgb(179, 2, 24),     // 35-50    深红
        OxyColor.FromRgb(112, 2, 20),     // >= 50    暗红
    };

    /// <summary>
    /// 各分级区间的上界（升序），长度 = <see cref="SpeedColors"/> 长度 + 1。
    /// 用于色标绘制：第i 档覆盖 [Boundaries[i], Boundaries[i+1])。
    /// </summary>
    public static readonly double[] SpeedBoundaries = { 2, 4, 6, 8, 10, 14, 18, 25, 35, 50, double.PositiveInfinity };

    /// <summary>各分级区间的显示文本，与 <see cref="SpeedBoundaries"/> 一一对应。</summary>
    public static readonly string[] SpeedLabels =
    {
        "0-2", "2-4", "4-6", "6-8", "8-10", "10-14",
        "14-18", "18-25", "25-35", "35-50", "50-999"
    };

    // ========= 属性 =========

    /// <summary>风速数据 [时间索引][高度索引]，double.NaN = 无数据。</summary>
    public double[][]? SpeedData { get; set; }

    /// <summary>风向数据 [时间索引][高度索引]（单位：度，0 = 北，顺时针增大），double.NaN = 无数据。</summary>
    public double[][]? DirectionData { get; set; }

    /// <summary>时间轴（与数据的时间维一一对应）。</summary>
    public DateTime[]? Times { get; set; }

    /// <summary>高度轴（米）。</summary>
    public double[]? Heights { get; set; }

    /// <summary>是否显示风羽。</summary>
    public bool ShowWindBarbs { get; set; } = true;

    /// <summary>羽片基准长度（像素）。</summary>
    public double BarbLength { get; set; } = 20.0;

    /// <summary>羽杆线宽（像素）。</summary>
    public double BarbThickness { get; set; } = 1.0;

    /// <summary>高度抽稀间隔：1 = 每个高度层绘制；N = 每隔 N 层绘制一次。</summary>
    public int HeightSkip { get; set; } = 1;

    /// <summary>时间抽稀间隔：1 = 每个时刻绘制；N = 每隔 N 个时刻绘制一次。</summary>
    public int TimeSkip { get; set; } = 1;

    /// <summary>绘制的高度下限（米）；默认负无穷表示不限制。</summary>
    public double HeightMin { get; set; } = double.NegativeInfinity;

    /// <summary>绘制的高度上限（米）；默认正无穷表示不限制。</summary>
    public double HeightMax { get; set; } = double.PositiveInfinity;

    /// <summary>复用的羽片索引缓冲，避免每个风羽都分配新集合。</summary>
    private readonly System.Collections.Generic.List<int> _indexBuffer = new(24);

    public TimeHeightWindBarbSeries()
    {
        this.TrackerFormatString = "{0}";
        this.RenderInLegend = false;

        // 拾取交由伪彩 HeatMapSeries 处理：返回 null 表示本系列不参与拾取，
        // 避免风羽覆盖伪彩图的悬停读数
        this.TrackerKey = null;
    }

    /// <summary>风羽不参与数据拾取（悬停读数由伪彩 HeatMapSeries 提供）。</summary>
    public override TrackerHitResult? GetNearestPoint(ScreenPoint point, bool interpolate) => null;

    // ========= Render =========

    public override void Render(IRenderContext rc)
    {
        var speeds = SpeedData;
        var dirs = DirectionData;
        var times = Times;
        var xAxis = XAxis;
        var yAxis = YAxis;

        if (!ShowWindBarbs || speeds == null || dirs == null || times == null
            || xAxis == null || yAxis == null)
        {
            return;
        }

        int timeCount = Math.Min(speeds.Length, Math.Min(dirs.Length, times.Length));
        if (timeCount == 0) return;

        // 高度轴：以传入的 Heights 为准；缺省时按各行最大长度生成 0/100/200…
        var heights = Heights;
        int heightCount = heights?.Length ?? 0;
        if (heightCount == 0)
        {
            for (int i = 0; i < timeCount; i++)
            {
                if (speeds[i] != null) heightCount = Math.Max(heightCount, speeds[i].Length);
                if (dirs[i] != null) heightCount = Math.Max(heightCount, dirs[i].Length);
            }
            if (heightCount == 0) return;

            heights = new double[heightCount];
            for (int j = 0; j < heightCount; j++) heights[j] = j * 100.0;
        }

        int hSkip = Math.Max(1, HeightSkip);
        int tSkip = Math.Max(1, TimeSkip);

        // 逐段绘制：每根羽片线段独立成一条折线（只含2 个点），
        // 若把所有点塞进同一个列表，DrawLine 会把上一段终点连到下一段起点
        var segment = new System.Collections.Generic.List<ScreenPoint>(2)
        {
            default,
            default
        };

        for (int i = 0; i < timeCount; i += tSkip)
        {
            var speedRow = speeds[i];
            var dirRow = dirs[i];
            if (speedRow == null || dirRow == null) continue;

            double sx = xAxis.Transform(DateTimeAxis.ToDouble(times[i]));
            if (!double.IsFinite(sx)) continue;

            int limit = Math.Min(Math.Min(speedRow.Length, dirRow.Length), heights.Length);
            for (int j = 0; j < limit; j += hSkip)
            {
                // 高度范围过滤（与伪彩裁剪保持一致）
                double height = heights[j];
                if (height < HeightMin || height > HeightMax) continue;

                double speed = speedRow[j];
                double dir = dirRow[j];
                if (double.IsNaN(speed) || double.IsNaN(dir)) continue;
                if (speed <= 0) continue;

                double sy = yAxis.Transform(heights[j]);
                if (!double.IsFinite(sy)) continue;

                var color = SpeedColorFor(speed);
                var origin = new ScreenPoint(sx, sy);

                // 局部 -Y 为羽杆延伸方向。基准姿态：北风（dir=0）竖直向上，
                // 羽杆自数据点向上起笔、随风向顺时针偏转。
                //   北风(0) 向上 · 东风(90) 向右 · 南风(180) 向下 · 西风(270) 向左
                double rad = dir * Math.PI / 180.0;
                double cos = Math.Cos(rad);
                double sin = Math.Sin(rad);

                foreach (int idx in SelectBarbIndices(speed))
                {
                    var g = GetBarbSegment(idx);

                    segment[0] = new ScreenPoint(
                        origin.X + (g.X0 * cos - g.Y0 * sin) * BarbLength,
                        origin.Y + (g.X0 * sin + g.Y0 * cos) * BarbLength);
                    segment[1] = new ScreenPoint(
                        origin.X + (g.X1 * cos - g.Y1 * sin) * BarbLength,
                        origin.Y + (g.X1 * sin + g.Y1 * cos) * BarbLength);

                    rc.DrawLine(segment, color, BarbThickness,
                                EdgeRenderingMode.Automatic, null, LineJoin.Round);
                }
            }
        }
    }

    /// <summary>
    /// 按风速选择需要绘制的羽片索引（移植原库 WindGraphCurve.CheckWind）。
    /// 返回 windPoints 表中的下标集合，绘制时按索引取对应线段。
    /// </summary>
    private System.Collections.Generic.List<int> SelectBarbIndices(double wspeed)
    {
        var indices = _indexBuffer;
        indices.Clear();

        // ---- 全羽（每片 4 m/s） ----
        if (wspeed >= 4 && wspeed < 20) indices.Add(0);
        if (wspeed >= 8 && wspeed < 20) indices.Add(1);
        if (wspeed >= 12) indices.Add(2);
        if ((wspeed >= 16 && wspeed < 20) || (wspeed >= 24 && wspeed < 40)) indices.Add(3);
        if (wspeed >= 28) indices.Add(4);
        if (wspeed >= 32 && wspeed < 40) indices.Add(5);
        if (wspeed >= 60) indices.Add(6);

        // ---- 半羽（每片 2 m/s） ----
        if (wspeed >= 2 && wspeed < 4) indices.Add(8);
        if (wspeed >= 6 && wspeed < 8) indices.Add(9);
        if (wspeed >= 10 && wspeed < 12) indices.Add(10);
        if ((wspeed >= 14 && wspeed < 16) || (wspeed >= 22 && wspeed < 24)) indices.Add(11);
        if ((wspeed >= 18 && wspeed < 20) || wspeed >= 40) indices.Add(12);

        // ---- 三角旗（每面 20 m/s） ----
        if (wspeed >= 20) indices.Add(16);
        if (wspeed >= 40) indices.Add(17);
        if (wspeed >= 60) indices.Add(18);

        // ---- 羽杆（有风速即画） ----
        if (wspeed > 0) indices.Add(19);

        return indices;
    }

    /// <summary>按索引取windPoints 表中的线段定义。</summary>
    private static (double X0, double Y0, double X1, double Y1) GetBarbSegment(int index)
    {
        if (index >= 0 && index <= 7) return FullBarbs[index];
        if (index >= 8 && index <= 15) return HalfBarbs[index - 8];
        return index switch
        {
            16 => Flag1,
            17 => Flag2,
            18 => Flag3,
            _ => Shaft
        };
    }

    /// <summary>风速 → 颜色分级（与原库 CheckWindColor 阈值一致）。</summary>
    private static OxyColor SpeedColorFor(double speed)
    {
        int idx = speed switch
        {
            < 2 => 0,
            < 4 => 1,
            < 6 => 2,
            < 8 => 3,
            < 10 => 4,
            < 14 => 5,
            < 18 => 6,
            < 25 => 7,
            < 35 => 8,
            < 50 => 9,
            _ => 10
        };
        return SpeedColors[idx];
    }
}