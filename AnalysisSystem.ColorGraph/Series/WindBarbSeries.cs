/***************************************************************************************
* 命名空间: AnalysisSystem.ColorGraph.Series
* 文件名:   WindBarbSeries
* 描述:
*   PPI 矢量叠加：参照原 CASP.ColorGraph.LineSegmentSeries 绘制箭头并按风速分级着色。
*   依赖 PlotModel.PlotType = PlotType.Polar，配合 AngleAxis + MagnitudeAxis 使用。
***************************************************************************************/

using System;
using OxyPlot;
using OxyPlot.Series;

namespace AnalysisSystem.ColorGraph.Series;

/// <summary>
/// 极坐标风羽 Series。继承 LineSeries。
/// 配合 PlotType.Polar + AngleAxis(Key=Y) + MagnitudeAxis(Key=X) 使用。
/// </summary>
public class WindBarbSeries : LineSeries
{
    public WindBarbSeries()
    {
        this.TrackerFormatString = "{0}\n{1}: {2:0.00}\n{3}: {4:0.0}";
        this.CanTrackerInterpolatePoints = false;
        this.MarkerType = MarkerType.None;
    }

    // ========= 属性 =========

    /// <summary>数据二维数组 [angleIndex, magnitudeIndex]，double.NaN 表示无数据。</summary>
    public double[,]? SpeedData { get; set; }

    /// <summary>风向数据二维数组 [angleIndex, magnitudeIndex]（单位：度，0 = 北，顺时针）。</summary>
    public double[,]? DirectionData { get; set; }

    /// <summary>起始方位角（度）。</summary>
    public double Angle0 { get; set; }

    /// <summary>终止方位角（度）。</summary>
    public double Angle1 { get; set; }

    /// <summary>起始距离（与 Magnitude 轴一致）。</summary>
    public double Magnitude0 { get; set; }

    /// <summary>终止距离（与 Magnitude 轴一致）。</summary>
    public double Magnitude1 { get; set; }

    /// <summary>探测最大高度/距离（用于归一化羽片长度）。</summary>
    public double HeightMax { get; set; }

    /// <summary>高度/距离间隔（默认 1，与归一化坐标一致）。</summary>
    public double HeightInterval { get; set; } = 1.0;

    /// <summary>源栅格 X/Y 分辨率；未指定时按最大距离兼容原测试数据。</summary>
    public double CellSizeX { get; set; }
    public double CellSizeY { get; set; }

    /// <summary>为常见 PPI 风场网格保留完整箭头密度，大规模网格仍限制绘制量。</summary>
    public static int GetSamplingStep(int angleCount, int magnitudeCount) =>
        (int)Math.Max(1, Math.Ceiling(Math.Sqrt((double)angleCount * magnitudeCount / 40000.0)));

    // ========= 分级配色（与原库 colors[] 一致） =========

    private static readonly OxyColor[] SpeedColors =
    {
        OxyColor.FromRgb(44, 187, 215),   // < 2      青
        OxyColor.FromRgb(0, 149, 249),    // < 4      蓝
        OxyColor.FromRgb(4, 82, 175),     // < 6      深蓝
        OxyColor.FromRgb(42, 135, 4),     // < 8      绿
        OxyColor.FromRgb(104, 171, 60),   // < 10     黄绿
        OxyColor.FromRgb(137, 199, 4),    // < 14     亮绿
        OxyColor.FromRgb(255, 171, 0),    // < 18     橙
        OxyColor.FromRgb(249, 188, 30),   // < 25     黄
        OxyColor.FromRgb(253, 0, 0),      // < 35     红
        OxyColor.FromRgb(179, 2, 24),     // < 50     深红
        OxyColor.FromRgb(112, 2, 20),     // >= 50    暗红
    };

    // ========= Render =========

    public override void Render(IRenderContext rc)
    {
        var speeds = SpeedData;
        var dirs = DirectionData;
        var xAxis = XAxis;
        var yAxis = YAxis;

        if (speeds == null || dirs == null || xAxis == null || yAxis == null) return;

        int angleCount = Math.Min(speeds.GetLength(0), dirs.GetLength(0));
        int magCount = Math.Min(speeds.GetLength(1), dirs.GetLength(1));
        if (angleCount == 0 || magCount == 0) return;

        double magSpan = Magnitude1 - Magnitude0;
        if (Math.Abs(magSpan) < 1e-9) return;

        // 抽稀：大点数时降低绘制密度
        int step = GetSamplingStep(angleCount, magCount);

        for (int ai = 0; ai < angleCount; ai += step)
        {
            for (int mi = 0; mi < magCount; mi += step)
            {
                double speed = speeds[ai, mi];
                double dir = dirs[ai, mi];
                if (!double.IsFinite(speed) || !double.IsFinite(dir)) continue;
                if (speed <= 0) continue;
                var polarPoint = GetPolarPoint(ai, mi, angleCount, magCount);
                if (polarPoint.X < Magnitude0 || polarPoint.X > Magnitude1) continue;
                var dataPoint = Transform(polarPoint);
                if (!double.IsFinite(dataPoint.X) || !double.IsFinite(dataPoint.Y)) continue;
                // 旧版将气象风向（来向）旋转 180° 后绘制风的去向。
                double theta = (dir + 180.0) * Math.PI / 180.0;

                var color = SpeedColorFor(speed);
                var lp = GetLinePoints(dataPoint, theta);
                if (lp.Length >= 2)
                {
                    rc.DrawLineSegments(lp, color, this.StrokeThickness, EdgeRenderingMode.Automatic);
                }
            }
        }
    }

    private DataPoint GetPolarPoint(int row, int column, int rows, int columns)
    {
        double centerX = (rows - 1) / 2.0;
        double centerY = (columns - 1) / 2.0;
        double cellX = double.IsFinite(CellSizeX) && CellSizeX > 0 ? CellSizeX : Magnitude1 / Math.Max(1, centerX);
        double cellY = double.IsFinite(CellSizeY) && CellSizeY > 0 ? CellSizeY : Magnitude1 / Math.Max(1, centerY);
        // 与风场栅格控件一致，显示时顺时针旋转 90°。
        double east = (column - centerY) * cellY;
        double north = (centerX - row) * cellX;
        double angle = Math.Atan2(east, north) * 180.0 / Math.PI;
        if (angle < 0) angle += 360;
        return new DataPoint(Math.Sqrt(east * east + north * north), angle);
    }

    /// <summary>
    /// 生成旧版箭头的三条独立线段（屏幕坐标）。
    /// </summary>
    /// <param name="dataPoint">数据点在屏幕上的位置。</param>
    /// <param name="theta">风向弧度（0 = 北，顺时针为正）。</param>
    private ScreenPoint[] GetLinePoints(ScreenPoint dataPoint, double theta)
    {
        // 沿用旧版按显示距离缩放箭头的规则。
        double scale = Magnitude1 > 0 ? 14.0 / Math.Sqrt(Magnitude1 / 5000.0) : 14.0;

        double cos = Math.Cos(theta);
        double sin = Math.Sin(theta);

        var pts = new System.Collections.Generic.List<ScreenPoint>();

        void AddLine(double x0, double y0, double x1, double y1)
        {
            var ax = dataPoint.X + (x0 * cos - y0 * sin) * scale;
            var ay = dataPoint.Y + (x0 * sin + y0 * cos) * scale;
            var bx = dataPoint.X + (x1 * cos - y1 * sin) * scale;
            var by = dataPoint.Y + (x1 * sin + y1 * cos) * scale;
            pts.Add(new ScreenPoint(ax, ay));
            pts.Add(new ScreenPoint(bx, by));
        }

        double halfWidth = 0.25 * Math.Tan(40.0 * Math.PI / 180.0);
        AddLine(0, 0, 0, -0.75);
        AddLine(0, -0.75, -halfWidth, -0.5);
        AddLine(0, -0.75, halfWidth, -0.5);
        return pts.ToArray();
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

    // ========= Tracker =========

    public override TrackerHitResult? GetNearestPoint(ScreenPoint point, bool interpolate)
    {
        var speeds = SpeedData;
        var xAxis = XAxis;
        var yAxis = YAxis;
        if (speeds == null || xAxis == null || yAxis == null) return null;

        int angleCount = speeds.GetLength(0);
        int magCount = speeds.GetLength(1);
        for (int ai = 0; ai < angleCount; ai++)
        {
            for (int mi = 0; mi < magCount; mi++)
            {
                double speed = speeds[ai, mi];
                if (double.IsNaN(speed) || speed <= 0) continue;

                var polarPoint = GetPolarPoint(ai, mi, angleCount, magCount);
                if (polarPoint.X < Magnitude0 || polarPoint.X > Magnitude1) continue;
                var sp = Transform(polarPoint);

                if ((sp - point).Length <= 10)
                {
                    double dir = DirectionData![ai, mi];
                    return new TrackerHitResult
                    {
                        Series = this,
                        DataPoint = new DataPoint(sp.X, sp.Y),
                        Index = ai * magCount + mi,
                        Position = sp,
                        Text = $"风速: {speed:0.00} m/s\n风向: {dir:0.0}°"
                    };
                }
            }
        }
        return null;
    }
}
