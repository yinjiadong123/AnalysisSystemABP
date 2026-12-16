/***********************************************************************************
 * 命名空间: AnalysisSystem.ColorGraph.Series
 * 文件名:   PolarHeatMapSeries
 * 原始作者: xiaoyun_liu
 * 迁移说明: 从原 CASP.ColorGraph 迁移，去除 WPF/UWP 依赖，适配 OxyPlot.Core 2.2.0
 *
 * 极坐标热力图 Series: 内部生成 OxyImage（逐像素反变换→双线性插值），
 * 再通过 IRenderContext.DrawImage 绘制到 PlotArea。
 * 依赖 PlotModel.PlotType = PlotType.Polar，配合 AngleAxis + MagnitudeAxis + LinearColorAxis 使用。
 **************************************************************************************/

using System;
using System.Collections.Generic;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace AnalysisSystem.ColorGraph.Series;

/// <summary>
/// 极坐标热力图 Series。继承 XYAxisSeries。
/// 配合 PlotType.Polar + AngleAxis(Key=Y) + MagnitudeAxis(Key=X) + LinearColorAxis 一起使用。
/// </summary>
public class PolarHeatMapSeries : XYAxisSeries
{
    /// <summary>逐像素反变换生成的 OxyImage，缓存后避免重复生成。</summary>
    private OxyImage? _image;

    /// <summary>像素缓冲，缓存尺寸匹配 PlotArea 时复用。</summary>
    private OxyColor[,]? _pixels;

    private const string DefaultColorAxisTitle = "Value";

    public PolarHeatMapSeries()
    {
        this.TrackerFormatString = DefaultTrackerFormatString;
        this.Interpolate = true;
        this.LabelFormatString = "0.00";
        this.LabelFontSize = 0;
        this.Opacity = 1;
    }

    // ========= 属性 =========

    /// <summary>
    /// 固定图像尺寸。若 >0 则在 ImageSize×ImageSize 固定像素网格上生成图像（不随 PlotArea 自适应）。
    /// 默认 0 = 动态匹配 PlotArea 尺寸。
    /// </summary>
    public int ImageSize { get; set; }

    /// <summary>数据二维数组 [angleIndex, magnitudeIndex]。double.NaN 表示无数据。</summary>
    public double[,]? Data { get; set; }

    public double Angle0 { get; set; }
    public double Angle1 { get; set; }
    public double Magnitude0 { get; set; }
    public double Magnitude1 { get; set; }
    /// <summary>仅限制绘制范围，不修改数据对应的原始距离坐标。</summary>
    public double ClipMagnitudeMin { get; set; } = double.NegativeInfinity;
    public double ClipMagnitudeMax { get; set; } = double.PositiveInfinity;

    public bool Interpolate { get; set; }
    public double MinValue { get; protected set; }
    public double MaxValue { get; protected set; }

    public IColorAxis? ColorAxis { get; protected set; }
    public string? ColorAxisKey { get; set; }

    public string LabelFormatString { get; set; } = "0.00";
    public double LabelFontSize { get; set; }
    public double Opacity { get; set; } = 1;

    public HeatMapCoordinateDefinition CoordinateDefinition { get; set; } = HeatMapCoordinateDefinition.Center;

    public new const string DefaultTrackerFormatString = "{0}\n{1}: {2}\n{3}: {4}\n{5}: {6}";

    // ========= Render 入口 =========

    public override void Render(IRenderContext rc)
    {
        if (Data == null || Data.Length == 0 || Data.GetLength(1) == 0)
        {
            _image = null;
            return;
        }

        if (ImageSize > 0)
            RenderFixed(rc, PlotModel!);
        else
            RenderDynamic(rc, PlotModel!);
    }

    /// <summary>标记下次 Render 时重新生成图像。</summary>
    public void Refresh() => _image = null;

    // ========= 动态渲染（随 PlotArea 尺寸自适应） =========

    /// <summary>
    /// 在 PlotArea 的每个像素上执行：
    ///   屏点 → 反变换(InverseTransform) → 极坐标(angle°/magnitude) → 数据索引 → 双线性插值 → 取色轴颜色
    /// 最后 OxyImage.Create + DrawImage。
    /// </summary>
    private void RenderDynamic(IRenderContext rc, PlotModel model)
    {
        int m = Data!.GetLength(0); // angle bin 数
        int n = Data.GetLength(1);  // magnitude bin 数

        var dest = model.PlotArea;
        int width = (int)dest.Width;
        int height = (int)dest.Height;
        if (width <= 0 || height <= 0) return;

        if (_pixels == null || _pixels.GetLength(0) != height || _pixels.GetLength(1) != width)
            _pixels = new OxyColor[width, height];

        var p = _pixels;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var sp = new ScreenPoint(dest.Left + x, dest.Top + y);
                var xy = InverseTransform(sp);

                double angle;
                double magnitude;
                if (model.PlotType != PlotType.Polar)
                {
                    // 非极坐标：直接算 atan2 + sqrt
                    angle = Math.Atan2(xy.Y, xy.X) * 180.0 / Math.PI;
                    magnitude = Math.Sqrt(xy.X * xy.X + xy.Y * xy.Y);
                }
                else
                {
                    // Polar: AngleAxis 用弧度，MagnitudeAxis 用原值
                    angle = xy.Y * 180.0 / Math.PI;
                    magnitude = xy.X;

                    // 归一化 angle 到 [0, 360)
                    double temp = Angle0 < 0 ? -360 : 0;
                    while (angle < temp) angle += 360;
                    while (angle > 360) angle -= 360;
                }

                // 映射到数据索引
                double ii = (angle - Angle0) / (Angle1 - Angle0) * m;
                double jj = (magnitude - Magnitude0) / (Magnitude1 - Magnitude0) * n;

                if (magnitude >= ClipMagnitudeMin && magnitude <= ClipMagnitudeMax && ii >= 0 && ii < m && jj >= 0 && jj < n)
                {
                    double value = GetValue(ii, jj);
                    p[x, y] = double.IsNaN(value) ? OxyColors.Transparent
                        : OxyColor.FromAColor((byte)(Opacity * 255), ColorAxis!.GetColor(value));
                }
                else
                {
                    p[x, y] = OxyColors.Transparent;
                }
            }
        }

        _image = OxyImage.Create(p, ImageFormat.Png);
        rc.DrawImage(_image, dest.Left, dest.Top, dest.Width, dest.Height, 1, false);
    }

    // ========= 固定尺寸渲染 =========

    private void RenderFixed(IRenderContext rc, PlotModel model)
    {
        if (_image != null)
        {
            // 已生成过：只画
        }
        else
        {
            int m = Data!.GetLength(0);
            int n = Data.GetLength(1);
            int w = ImageSize;
            int h = ImageSize;
            if (_pixels == null || _pixels.GetLength(0) != h || _pixels.GetLength(1) != w)
                _pixels = new OxyColor[w, h];

            var p = _pixels;
            for (int yi = 0; yi < h; yi++)
            {
                for (int xi = 0; xi < w; xi++)
                {
                    // 归一化像素到 [-1, 1] × Magnitude1
                    double x = (xi - w * 0.5) / (w * 0.5) * Magnitude1;
                    double y = -(yi - h * 0.5) / (h * 0.5) * Magnitude1;

                    double angle = Math.Atan2(y, x) * 180.0 / Math.PI;
                    double magnitude = Math.Sqrt(x * x + y * y);

                    while (angle < 0) angle += 360;
                    while (angle > 360) angle -= 360;

                    double ii = (angle - Angle0) / (Angle1 - Angle0) * m;
                    double jj = (magnitude - Magnitude0) / (Magnitude1 - Magnitude0) * n;

                    if (magnitude >= ClipMagnitudeMin && magnitude <= ClipMagnitudeMax && ii >= 0 && ii < m && jj >= 0 && jj < n)
                    {
                        double value = GetValue(ii, jj);
                        p[xi, yi] = double.IsNaN(value) ? OxyColors.Transparent : OxyColor.FromAColor(160, ColorAxis!.GetColor(value));
                    }
                    else
                    {
                        p[xi, yi] = OxyColors.Transparent;
                    }
                }
            }
            _image = OxyImage.Create(p, ImageFormat.Png);
        }

        // 计算目标绘制区域（Polar PlotArea 内切矩形）
        OxyRect dest;
        if (model.PlotType != PlotType.Polar)
        {
            var tl = Transform(new DataPoint(-Magnitude1, Magnitude1));
            var br = Transform(new DataPoint(Magnitude1, -Magnitude1));
            dest = new OxyRect(tl.X, tl.Y, br.X - tl.X, br.Y - tl.Y);
        }
        else
        {
            var top = Transform(new DataPoint(Magnitude1, 90));
            var bottom = Transform(new DataPoint(Magnitude1, 270));
            var left = Transform(new DataPoint(Magnitude1, 180));
            var right = Transform(new DataPoint(Magnitude1, 0));
            dest = new OxyRect(left.X, top.Y, right.X - left.X, bottom.Y - top.Y);
        }
        rc.DrawImage(_image, dest.Left, dest.Top, dest.Width, dest.Height, 1, false);
    }

    // ========= 取值 =========

    /// <summary>
    /// 取出数据数组 [ii, jj] 位置的值，Interpolate=true 时做双线性插值。
    /// </summary>
    protected virtual double GetValue(double ii, double jj)
    {
        if (!Interpolate)
        {
            int i = (int)Math.Floor(ii);
            int j = (int)Math.Floor(jj);
            return Data![i, j];
        }

        ii -= 0.5;
        jj -= 0.5;

        int r = (int)Math.Floor(ii);
        int c = (int)Math.Floor(jj);
        int m = Data!.GetLength(0);
        int n = Data.GetLength(1);

        int r0 = Math.Max(r, 0);
        int r1 = Math.Min(r + 1, m - 1);
        int c0 = Math.Max(c, 0);
        int c1 = Math.Min(c + 1, n - 1);

        double v00 = Data[r0, c0];
        double v01 = Data[r0, c1];
        double v10 = Data[r1, c0];
        double v11 = Data[r1, c1];

        double di = ii - r;
        double dj = jj - c;

        double v0 = v00 * (1 - dj) + v01 * dj;
        double v1 = v10 * (1 - dj) + v11 * dj;
        return v0 * (1 - di) + v1 * di;
    }

    // ========= 基类覆盖 =========

    protected override void EnsureAxes()
    {
        base.EnsureAxes();

        ColorAxis = ColorAxisKey != null
            ? PlotModel?.GetAxis(ColorAxisKey) as IColorAxis
            : PlotModel?.DefaultColorAxis;
    }

    protected override void UpdateAxisMaxMin()
    {
        base.UpdateAxisMaxMin();

        if (ColorAxis is Axis ca)
        {
            ca.Include(MinValue);
            ca.Include(MaxValue);
        }
    }

    protected override void UpdateMaxMin()
    {
        base.UpdateMaxMin();

        if (Data == null || Data.Length == 0) return;

        UpdateMaxMinXY();

        // 手动遍历求 Min/Max（HeatMapSeries 的 Min2D/Max2D 扩展方法不在 XYAxisSeries 上）
        double mn = double.MaxValue, mx = double.MinValue;
        int m = Data.GetLength(0), n = Data.GetLength(1);
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                double v = Data[i, j];
                if (double.IsNaN(v)) continue;
                if (v < mn) mn = v;
                if (v > mx) mx = v;
            }
        }
        MinValue = mn == double.MaxValue ? 0 : mn;
        MaxValue = mx == double.MinValue ? 0 : mx;
    }

    protected internal void UpdateMaxMinXY()
    {
        MinX = Math.Min(Angle0, Angle1);
        MaxX = Math.Max(Angle0, Angle1);
        MinY = Math.Min(Magnitude0, Magnitude1);
        MaxY = Math.Max(Magnitude0, Magnitude1);

        if (Data == null || Data.Length == 0) return;

        int m = Data.GetLength(0);
        int n = Data.GetLength(1);

        if (CoordinateDefinition == HeatMapCoordinateDefinition.Center)
        {
            if (XAxis?.IsLogarithmic() == true)
            {
                double gx = Math.Log(MaxX / MinX) / (m - 1);
                MinX *= Math.Exp(gx / -2);
                MaxX *= Math.Exp(gx / 2);
            }
            else
            {
                double dx = (MaxX - MinX) / (m - 1);
                MinX -= dx / 2;
                MaxX += dx / 2;
            }

            if (YAxis?.IsLogarithmic() == true)
            {
                double gy = Math.Log(MaxY / MinY) / (n - 1);
                MinY *= Math.Exp(gy / -2);
                MaxY *= Math.Exp(gy / 2);
            }
            else
            {
                double dy = (MaxY - MinY) / (n - 1);
                MinY -= dy / 2;
                MaxY += dy / 2;
            }
        }
    }

    public override TrackerHitResult? GetNearestPoint(ScreenPoint point, bool interpolate)
    {
        if (Data == null) return null;
        if (!Interpolate) interpolate = false;

        var p = InverseTransform(point);

        double dx = (Magnitude1 - Magnitude0) / (Data.GetLength(1) - 1);
        double j = (p.X - Magnitude0) / dx;

        double dy = (Angle1 * Math.PI / 180.0 - Angle0 * Math.PI / 180.0) / (Data.GetLength(0) - 1);
        double i;
        if (p.Y >= 2 * Math.PI) i = (p.Y - 2 * Math.PI - Angle0 * Math.PI / 180.0) / dy;
        else if (p.Y < 0) i = (p.Y + 2 * Math.PI - Angle0 * Math.PI / 180.0) / dy;
        else i = (p.Y - Angle0 * Math.PI / 180.0) / dy;

        if (!interpolate)
        {
            i = Math.Round(i);
            j = Math.Round(j);
            double dx2 = (Angle1 * Math.PI / 180.0 - Angle0 * Math.PI / 180.0) / (Data.GetLength(0) - 1);
            double px = i * dx2 + Angle0 * Math.PI / 180.0;
            double dy2 = (Magnitude1 - Magnitude0) / (Data.GetLength(1) - 1);
            double py = j * dy2 + Magnitude0;
            p = new DataPoint(px, py);
            point = Transform(p);
        }

        if (i < -0.5 || i > Data.GetLength(0) - 0.5 || j < -0.5 || j > Data.GetLength(1) - 0.5)
            return null;

        double value = GetValue(i, j);
        double angleRad = XAxis != null ? (double)XAxis.GetValue(p.Y) : 0;
        string angle = (angleRad * 180.0 / Math.PI).ToString("F2");
        double dist = YAxis != null ? (double)YAxis.GetValue(p.X) : 0;

        return new TrackerHitResult
        {
            Series = this,
            DataPoint = p,
            Position = point,
            Text = StringHelper.Format(
                ActualCulture,
                TrackerFormatString,
                null,
                Title,
                "角度(°)", angle,
                "距离(m)", dist.ToString("F2"),
                "值", value.ToString("F5"))
        };
    }
}
