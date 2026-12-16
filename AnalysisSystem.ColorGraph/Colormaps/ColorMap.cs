using Avalonia.Media;

namespace AnalysisSystem.ColorGraph.Colormaps;

/// <summary>
/// 伪彩映射表基类：把标量值 (Normalized 0~1) 映射到颜色。
/// 同时能导出 OxyPlot 的 OxyPalette。
/// </summary>
public abstract class ColorMap
{
    /// <summary>颜色映射表名称（Jet / Rainbow / Viridis ...）。</summary>
    public abstract string Name { get; }

    /// <summary>在 GetColor 时，输入值小于 Min 视为 Min，大于 Max 视为 Max。</summary>
    public double Min { get; set; } = 0;

    public double Max { get; set; } = 1;

    /// <summary>把归一化 [0..1] 的值转成 Avalonia Color。</summary>
    protected abstract Color Map(double t);

    /// <summary>取一个颜色。val 在 [Min, Max] 外会被钳制。</summary>
    public Color GetColor(double val)
    {
        if (double.IsNaN(val)) return Colors.Transparent;
        if (val <= Min) return Map(0);
        if (val >= Max) return Map(1);
        double t = (val - Min) / (Max - Min);
        return Map(t);
    }

    /// <summary>取一个颜色数组（按 steps 均分）。</summary>
    public Color[] GetPalette(int steps)
    {
        var palette = new Color[steps];
        for (int i = 0; i < steps; i++)
            palette[i] = Map(steps == 1 ? 0 : (double)i / (steps - 1));
        return palette;
    }

    /// <summary>
    /// 导出给 OxyPlot 使用的调色板（OxyColors 数组）。
    /// </summary>
    public OxyPlot.OxyColor[] ToOxyPalette(int steps = 256)
    {
        var colors = GetPalette(steps);
        var result = new OxyPlot.OxyColor[steps];
        for (int i = 0; i < steps; i++)
        {
            var c = colors[i];
            result[i] = OxyPlot.OxyColor.FromRgb(c.R, c.G, c.B);
        }
        return result;
    }

    /// <summary>内置映射表工厂。</summary>
    public static ColorMap Create(string name) => name.ToLowerInvariant() switch
    {
        "jet" => new JetColorMap(),
        "rainbow" => new RainbowColorMap(),
        "viridis" => new ViridisColorMap(),
        "hot" => new HotColorMap(),
        "cool" => new CoolColorMap(),
        "turbo" => new TurboColorMap(),
        "seismic" => new SeismicColorMap(),
        _ => new JetColorMap()
    };
}

// ============== 各预设映射表实现 ==============

/// <summary>Jet 伪彩（蓝→青→绿→黄→红），Matlab 默认。</summary>
public class JetColorMap : ColorMap
{
    public override string Name => "Jet";

    protected override Color Map(double t)
    {
        double r = Math.Clamp(1.5 - Math.Abs(4 * t - 3), 0, 1);
        double g = Math.Clamp(1.5 - Math.Abs(4 * t - 2), 0, 1);
        double b = Math.Clamp(1.5 - Math.Abs(4 * t - 1), 0, 1);
        return Color.FromRgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
    }
}

/// <summary>Rainbow（蓝→绿→黄→红→紫）。</summary>
public class RainbowColorMap : ColorMap
{
    public override string Name => "Rainbow";

    protected override Color Map(double t)
    {
        double r, g, b;
        if (t < 0.2) { r = 0; g = 5 * t; b = 1; }
        else if (t < 0.4) { r = 0; g = 1; b = 1 - 5 * (t - 0.2); }
        else if (t < 0.6) { r = 5 * (t - 0.4); g = 1; b = 0; }
        else if (t < 0.8) { r = 1; g = 1 - 5 * (t - 0.6); b = 0; }
        else { r = 1; g = 0; b = 5 * (t - 0.8); }
        return Color.FromRgb((byte)(Math.Clamp(r, 0, 1) * 255),
                             (byte)(Math.Clamp(g, 0, 1) * 255),
                             (byte)(Math.Clamp(b, 0, 1) * 255));
    }
}

/// <summary>Viridis（matplotlib 默认，暗紫→青→黄）。</summary>
public class ViridisColorMap : ColorMap
{
    public override string Name => "Viridis";

    protected override Color Map(double t)
    {
        // 5 段线性插值（不用 C# 12 switch 模式匹配，避免某些 SDK 下的常量限制）
        double t0 = 0.00, t1 = 0.25, t2 = 0.50, t3 = 0.75, t4 = 1.00;
        Color c0 = Color.FromRgb(68, 1, 84);
        Color c1 = Color.FromRgb(59, 81, 139);
        Color c2 = Color.FromRgb(33, 145, 140);
        Color c3 = Color.FromRgb(94, 201, 98);
        Color c4 = Color.FromRgb(253, 231, 37);

        double k;
        Color lo, hi;
        if (t < t1) { lo = c0; hi = c1; k = (t - t0) / (t1 - t0); }
        else if (t < t2) { lo = c1; hi = c2; k = (t - t1) / (t2 - t1); }
        else if (t < t3) { lo = c2; hi = c3; k = (t - t2) / (t3 - t2); }
        else { lo = c3; hi = c4; k = (t - t3) / (t4 - t3); }

        byte R = (byte)(lo.R + (hi.R - lo.R) * k);
        byte G = (byte)(lo.G + (hi.G - lo.G) * k);
        byte B = (byte)(lo.B + (hi.B - lo.B) * k);
        return Color.FromRgb(R, G, B);
    }
}

/// <summary>Hot（黑→红→黄→白）。</summary>
public class HotColorMap : ColorMap
{
    public override string Name => "Hot";

    protected override Color Map(double t)
    {
        double r = Math.Clamp(8 * t, 0, 1);
        double g = Math.Clamp(8 * t - 1, 0, 1);
        double b = Math.Clamp(8 * t - 2, 0, 1);
        return Color.FromRgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
    }
}

/// <summary>Cool（青→粉）。</summary>
public class CoolColorMap : ColorMap
{
    public override string Name => "Cool";

    protected override Color Map(double t)
    {
        double r = t;
        double g = 1 - t;
        double b = 1;
        return Color.FromRgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
    }
}

/// <summary>Turbo（增强版 Jet）。</summary>
public class TurboColorMap : ColorMap
{
    public override string Name => "Turbo";

    protected override Color Map(double t)
    {
        t = Math.Clamp(t, 0, 1);
        double r = Math.Max(Math.Min(1.5 - Math.Abs(4 * t - 3.7), 1.0), 0.0);
        double g = Math.Max(Math.Min(1.5 - Math.Abs(4 * t - 2.7), 1.0), 0.0);
        double b = Math.Max(Math.Min(1.5 - Math.Abs(4 * t - 1.7), 1.0), 0.0);
        return Color.FromRgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
    }
}

/// <summary>Seismic（蓝→白→红，对称发散型）。</summary>
public class SeismicColorMap : ColorMap
{
    public override string Name => "Seismic";

    protected override Color Map(double t)
    {
        if (t < 0.5)
        {
            double k = t / 0.5;
            byte R = (byte)(k * 255);
            byte G = (byte)(k * 255);
            return Color.FromRgb(R, G, 255);
        }
        else
        {
            double k = (t - 0.5) / 0.5;
            byte G = (byte)((1 - k) * 255);
            byte B = (byte)((1 - k) * 255);
            return Color.FromRgb(255, G, B);
        }
    }
}
