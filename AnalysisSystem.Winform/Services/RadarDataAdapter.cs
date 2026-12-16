using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnalysisSystem.Winform.Services;

/// <summary>
/// 雷达产品数据 → PpiScanControl 输入的适配器。
/// 解析 WindyRawDataDto.product_data（ProductsData 序列化 JSON），
/// 把 RadialDataList（方位角 + 各距离库的值）转成 PPI 方位×距离网格，
/// 无效值 -9999 / 999 统一转为 double.NaN。
/// </summary>
public static class RadarDataAdapter
{
    public sealed record PpiScanMetadata(double Elevation, double AngleStep, double AzimuthStart, double AzimuthEnd);

    /// <summary>从当前扫描周期的基数据元信息中提取 PPI 固定仰角、方位步进和扫描范围。</summary>
    public static PpiScanMetadata? GetPpiScanMetadata(string? productDataJson)
    {
        if (string.IsNullOrWhiteSpace(productDataJson)) return null;
        try
        {
            using var doc = JsonDocument.Parse(productDataJson);
            if (!TryGetProp(doc.RootElement, "RadialDataList", out var list) || list.ValueKind != JsonValueKind.Array) return null;
            var radials = new List<(double Elevation, double Azimuth, double Step)>();
            foreach (var radial in list.EnumerateArray())
            {
                if (!TryGetProp(radial, "RadialInfo", out var info) || info.ValueKind != JsonValueKind.Object ||
                    !TryGetProp(info, "Elevation", out var elevationElement) ||
                    !TryGetProp(info, "Azimuth", out var azimuthElement)) continue;
                var elevation = ToDouble(elevationElement);
                var azimuth = ToDouble(azimuthElement);
                var step = TryGetProp(info, "AngularResolution", out var stepElement) ? ToDouble(stepElement) : double.NaN;
                if (!double.IsFinite(elevation) || !double.IsFinite(azimuth)) continue;
                radials.Add((elevation, (azimuth % 360 + 360) % 360, step));
            }
            if (radials.Count == 0) return null;

            var ordered = radials.Select(x => x.Azimuth).Distinct().OrderBy(x => x).ToArray();
            var inferredStep = ordered.Zip(ordered.Skip(1), (a, b) => b - a)
                .Where(x => x > 0.05 && x <= 30).DefaultIfEmpty(double.NaN).Min();
            var suppliedStep = radials.Select(x => x.Step).FirstOrDefault(x => double.IsFinite(x) && x > 0.05 && x <= 30);
            var angleStep = suppliedStep > 0 ? suppliedStep : inferredStep;
            var start = ordered.First();
            var end = ordered.Last();
            if (ordered.Length > 1 && double.IsFinite(angleStep) && end - start + angleStep >= 359.0)
            {
                start = 0;
                end = 360;
            }
            return new PpiScanMetadata(radials[0].Elevation, double.IsFinite(angleStep) ? angleStep : 0, start, end);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>原始文件中的无效值标记。</summary>
    private static bool IsInvalid(double v) => v == -9999 || v == 999;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    /// <summary>PPI 可绘制的径向数据类型。</summary>
    public enum RadialDataKind
    {
        /// <summary>径向速度 (Doppler_Velocity)</summary>
        RadialSpeed,
        /// <summary>载噪比 (CNR)</summary>
        Cnr,
        /// <summary>带宽 / 谱宽 (Spectrum_Width)</summary>
        BandWidth,
        SpectralData
    }

    /// <summary>RHI 仰角分箱数据；距离范围是原始数据坐标，不随显示窗口变化。</summary>
    public sealed class RhiGrid
    {
        public required double[,] Data { get; init; }
        public required double RangeStart { get; init; }
        public required double RangeEnd { get; init; }
        public required double AngleStep { get; init; }
    }

    public static RhiGrid? ToRhiGrid(string? productDataJson, RadialDataKind kind)
    {
        if (string.IsNullOrWhiteSpace(productDataJson)) return null;
        using var doc = JsonDocument.Parse(productDataJson);
        var root = doc.RootElement;
        if (!TryGetProp(root, "Range", out var range) || range.ValueKind != JsonValueKind.Object ||
            !TryGetProp(root, "RadialDataList", out var list) || list.ValueKind != JsonValueKind.Array) return null;
        var start = TryGetProp(range, "Start", out var startElement) ? ToDouble(startElement) : 0;
        var gateStep = TryGetProp(range, "GateResolution", out var stepElement) ? ToDouble(stepElement) : double.NaN;
        if (!double.IsFinite(start) || !double.IsFinite(gateStep) || gateStep <= 0) return null;
        var field = kind switch
        {
            RadialDataKind.RadialSpeed => "RadialSpeed", RadialDataKind.Cnr => "CNR",
            RadialDataKind.BandWidth => "BandWidth", _ => "SpectralData"
        };
        var radials = new List<(double angle, double resolution, double[] values)>();
        foreach (var radial in list.EnumerateArray())
        {
            if (!TryGetProp(radial, "RadialInfo", out var info) || info.ValueKind != JsonValueKind.Object ||
                !TryGetProp(info, "Elevation", out var elevation) || !TryGetProp(radial, field, out var values) ||
                values.ValueKind != JsonValueKind.Array) continue;
            var angle = ToDouble(elevation);
            if (!double.IsFinite(angle) || angle < 0 || angle > 180) continue;
            var resolution = TryGetProp(info, "AngularResolution", out var res) ? ToDouble(res) : double.NaN;
            radials.Add((angle, resolution, values.EnumerateArray().Select(value =>
            {
                var v = ToDouble(value);
                return !double.IsFinite(v) || IsInvalid(v) ? double.NaN : v;
            }).ToArray()));
        }
        if (radials.Count == 0) return null;
        var gateCount = radials.Max(x => x.values.Length);
        if (gateCount == 0) return null;
        var suppliedStep = radials.Select(x => x.resolution).FirstOrDefault(x => double.IsFinite(x) && x >= 0.1 && x <= 30);
        var sortedAngles = radials.Select(x => x.angle).Distinct().OrderBy(x => x).ToArray();
        var inferred = sortedAngles.Zip(sortedAngles.Skip(1), (a, b) => b - a).Where(x => x >= 0.1 && x <= 30).DefaultIfEmpty(3).Min();
        var requestedStep = suppliedStep > 0 ? suppliedStep : inferred;
        var angleCount = Math.Clamp((int)Math.Round(180 / requestedStep), 6, 1800) + 1;
        var angleStep = 180d / (angleCount - 1);
        var result = new double[angleCount, Math.Max(2, gateCount)];
        for (var a = 0; a < result.GetLength(0); a++)
            for (var g = 0; g < result.GetLength(1); g++) result[a, g] = double.NaN;
        foreach (var radial in radials)
        {
            var bin = Math.Min((int)Math.Round(radial.angle / angleStep, MidpointRounding.AwayFromZero), angleCount - 1);
            for (var g = 0; g < radial.values.Length; g++)
                if (double.IsNaN(result[bin, g])) result[bin, g] = radial.values[g];
            if (gateCount == 1) result[bin, 1] = result[bin, 0];
        }
        return new RhiGrid { Data = result, RangeStart = start, RangeEnd = start + gateStep * gateCount, AngleStep = angleStep };
    }

    /// <summary>适配结果。</summary>
    public sealed class PpiGrid
    {
        /// <summary>[方位 bin][距离 bin]，NaN = 无数据。</summary>
        public required double[][] Data { get; init; }
        /// <summary>最大距离 (m)。</summary>
        public required double RangeMax { get; init; }
        /// <summary>距离库分辨率 (m)。</summary>
        public required double RangeStep { get; init; }
        /// <summary>起始距离 (m)。</summary>
        public required double RangeStart { get; init; }
    }

    /// <summary>
    /// 解析 product_data JSON 并栅格化为 PPI 网格。
    /// </summary>
    /// <param name="productDataJson">ProductsData 序列化 JSON。</param>
    /// <param name="kind">取哪一种径向数据。</param>
    /// <param name="azimuthBins">方位 bin 数（0 = 按实际径向数）。</param>
    public static PpiGrid? ToPpiGrid(string? productDataJson, RadialDataKind kind, int azimuthBins = 0)
    {
        if (string.IsNullOrWhiteSpace(productDataJson)) return null;

        using var doc = JsonDocument.Parse(productDataJson);
        var root = doc.RootElement;

        // ---- 距离参数 ----
        double rangeStart = 0, gateResolution = 100;
        int gatesNum = 0;
        if (TryGetProp(root, "Range", out var rangeEl) && rangeEl.ValueKind == JsonValueKind.Object)
        {
            if (TryGetProp(rangeEl, "Start", out var s) && s.ValueKind == JsonValueKind.Number)
                rangeStart = s.GetDouble();
            if (TryGetProp(rangeEl, "GateResolution", out var g) && g.ValueKind == JsonValueKind.Number)
                gateResolution = g.GetDouble();
            if (TryGetProp(rangeEl, "GatesNum", out var n) && n.ValueKind == JsonValueKind.Number)
                gatesNum = n.GetInt32();
        }

        // ---- 径向列表 ----
        if (!TryGetProp(root, "RadialDataList", out var radialList) || radialList.ValueKind != JsonValueKind.Array)
            return null;

        string valueProp = kind switch
        {
            RadialDataKind.RadialSpeed => "RadialSpeed",
            RadialDataKind.Cnr => "CNR",
            _ => "BandWidth"
        };

        // 收集 (azimuth, values[])
        var radials = new List<(double azimuth, double[] values)>();
        foreach (var radial in radialList.EnumerateArray())
        {
            if (!TryGetProp(radial, "RadialInfo", out var info) || info.ValueKind != JsonValueKind.Object)
                continue;
            if (!TryGetProp(info, "Azimuth", out var azEl) || azEl.ValueKind != JsonValueKind.Number)
                continue;
            if (!TryGetProp(radial, valueProp, out var valuesEl) || valuesEl.ValueKind != JsonValueKind.Array)
                continue;

            var values = new double[valuesEl.GetArrayLength()];
            int k = 0;
            foreach (var v in valuesEl.EnumerateArray())
            {
                double val = v.ValueKind == JsonValueKind.Number ? v.GetDouble() : double.NaN;
                values[k++] = IsInvalid(val) ? double.NaN : val;
            }
            radials.Add((azEl.GetDouble(), values));
        }

        if (radials.Count == 0) return null;

        // 距离库数：取 Range.GatesNum 与实际径向数据长度的最大值
        int rangeBins = Math.Max(gatesNum, radials.Max(r => r.values.Length));
        if (rangeBins <= 0) return null;

        // ---- 按方位角排序并栅格化 ----
        radials.Sort((a, b) => a.azimuth.CompareTo(b.azimuth));

        int bins = azimuthBins > 0 ? azimuthBins : radials.Count;
        var data = new double[bins][];
        for (int i = 0; i < bins; i++)
        {
            data[i] = new double[rangeBins];
            Array.Fill(data[i], double.NaN);
        }

        // 每个径向落入对应方位 bin（同一 bin 多条径向时取第一条非 NaN 值）
        foreach (var (azimuth, values) in radials)
        {
            double norm = ((azimuth % 360) + 360) % 360;
            int bin = Math.Min((int)(norm / 360.0 * bins), bins - 1);
            var row = data[bin];
            int len = Math.Min(values.Length, rangeBins);
            for (int j = 0; j < len; j++)
            {
                if (double.IsNaN(row[j]) && !double.IsNaN(values[j]))
                    row[j] = values[j];
            }
        }

        return new PpiGrid
        {
            Data = data,
            RangeMax = rangeStart + rangeBins * gateResolution,
            RangeStep = gateResolution,
            RangeStart = rangeStart
        };
    }

    /// <summary>
    /// 风羽叠加：把风速/风向 object 数组（-9999/999 无效值）转 double 并置 NaN。
    /// 供 DBS 剖面或后续网格化使用。
    /// </summary>
    public static double[] SanitizeArray(IEnumerable<double> raw)
        => raw.Select(v => IsInvalid(v) ? double.NaN : v).ToArray();

    /// <summary>垂直伪彩图（时间 × 高度）适配结果。</summary>
    public sealed class TimeHeightSeries
    {
        /// <summary>时间轴（升序）。</summary>
        public required DateTime[] Times { get; init; }
        /// <summary>高度轴（米）。</summary>
        public required double[] Heights { get; init; }
        /// <summary>[时间索引][高度索引]，NaN = 无数据。</summary>
        public required double[][] Data { get; init; }
        /// <summary>水平风向 [时间索引][高度索引]（度，0 = 北），NaN = 无数据；无风向数据时为 null。</summary>
        public double[][]? DirectionData { get; init; }
        /// <summary>有效值最小值。</summary>
        public required double ValueMin { get; init; }
        /// <summary>有效值最大值。</summary>
        public required double ValueMax { get; init; }
        /// <summary>有效单元数。</summary>
        public int ValidCells { get; init; }
    }

    /// <summary>
    /// 把抽稀后的水平风速时间序列（时间 → 高度廓线）转成垂直伪彩图网格。
    /// object 元素经 System.Text.Json 反序列化后通常为 JsonElement，统一转 double；
    /// 无效值 -9999 / 999 置 NaN。
    /// </summary>
    /// <param name="series">时间 → 高度廓线（HorizontalSpeedSeries / HorizontalDirectionSeries）。</param>
    /// <param name="heightLevels">高度轴（米），为空时按廓线长度生成 0/100/200…</param>
    public static TimeHeightSeries? ToTimeHeight(
        IReadOnlyDictionary<DateTime, object[]>? series,
        object[]? heightLevels,
        IReadOnlyDictionary<DateTime, object[]>? directionSeries = null)
    {
        if (series == null || series.Count == 0) return null;

        var ordered = series.OrderBy(kv => kv.Key).ToList();
        int timeCount = ordered.Count;

        // 高度轴：优先用 HeightLevels，否则按最长廓线生成 0,100,200…
        double[] heights;
        if (heightLevels != null && heightLevels.Length > 0)
        {
            heights = new double[heightLevels.Length];
            for (int j = 0; j < heightLevels.Length; j++)
                heights[j] = ToDouble(heightLevels[j]);
        }
        else
        {
            int n = ordered.Max(kv => kv.Value?.Length ?? 0);
            heights = new double[n];
            for (int j = 0; j < n; j++) heights[j] = j * 100.0;
        }
        if (heights.Length == 0) return null;

        var times = new DateTime[timeCount];
        var data = new double[timeCount][];
        int validCells = 0;
        double vMin = double.MaxValue, vMax = double.MinValue;

        for (int i = 0; i < timeCount; i++)
        {
            var (time, profile) = ordered[i];
            times[i] = time;
            var row = new double[heights.Length];
            Array.Fill(row, double.NaN);
            if (profile != null)
            {
                int len = Math.Min(profile.Length, row.Length);
                for (int j = 0; j < len; j++)
                {
                    double v = ToDouble(profile[j]);
                    if (IsInvalid(v)) continue;
                    row[j] = v;
                    validCells++;
                    if (v < vMin) vMin = v;
                    if (v > vMax) vMax = v;
                }
            }
            data[i] = row;
        }

        if (validCells == 0) return null;

        // 风向网格：与风速共用时间/高度轴，缺省或无有效值时为 null（控件据此隐藏风羽）
        double[][]? dirData = null;
        if (directionSeries != null && directionSeries.Count > 0)
        {
            var dirByTime = directionSeries.ToDictionary(kv => kv.Key, kv => kv.Value);
            dirData = new double[timeCount][];
            int dirValid = 0;

            for (int i = 0; i < timeCount; i++)
            {
                var row = new double[heights.Length];
                Array.Fill(row, double.NaN);

                if (dirByTime.TryGetValue(times[i], out var dirProfile) && dirProfile != null)
                {
                    int len = Math.Min(dirProfile.Length, row.Length);
                    for (int j = 0; j < len; j++)
                    {
                        double v = ToDouble(dirProfile[j]);
                        if (IsInvalid(v)) continue;
                        // 风向归一化到 [0, 360)
                        if (v < 0) v += 360.0;
                        if (v >= 360.0) v -= 360.0;
                        row[j] = v;
                        dirValid++;
                    }
                }
                dirData[i] = row;
            }

            if (dirValid == 0) dirData = null;
        }

        return new TimeHeightSeries
        {
            Times = times,
            Heights = heights,
            Data = data,
            DirectionData = dirData,
            ValueMin = Math.Round(vMin, 1),
            ValueMax = Math.Round(vMax, 1),
            ValidCells = validCells
        };
    }

    /// <summary>
    /// 把后端 HorizontalSpeed / HorizontalDirection（object[] 一维扁平数组）
    /// 兼容旧响应的严格方形栅格；非完全平方长度不再静默裁剪。
    /// </summary>
    /// <param name="flat">后端返回的扁平数组（092 水平风速 / 093 水平风向）。</param>
    /// <returns>方形二维数组；长度为 0 时返回 null。</returns>
    public static double[,]? ToPpiGrid2D(object[]? flat)
    {
        if (flat == null || flat.Length == 0) return null;
        int side = (int)Math.Sqrt(flat.Length);
        return side * side == flat.Length ? ToPpiGrid2D(flat, side, side) : null;
    }

    /// <summary>按后端明确的 X/Y 维度恢复 PPIArray[x,y]，绝不猜尺寸、补齐或裁剪。</summary>
    public static double[,]? ToPpiGrid2D(object[]? flat, int sizeX, int sizeY)
    {
        if (flat == null || sizeX <= 0 || sizeY <= 0 || (long)sizeX * sizeY != flat.Length) return null;
        var grid = new double[sizeX, sizeY];
        int filled = 0;
        for (int i = 0; i < sizeX; i++)
        {
            for (int j = 0; j < sizeY; j++)
            {
                double v = ToDouble(flat[i * sizeY + j]);
                grid[i, j] = IsInvalid(v) || !double.IsFinite(v) ? double.NaN : v;
                if (double.IsFinite(grid[i, j])) filled++;
            }
        }
        return filled > 0 ? grid : null;
    }

    /// <summary>object → double（兼容 JsonElement / 装箱数值 / 字符串）。</summary>
    private static double ToDouble(object? o)
    {
        if (o == null) return double.NaN;
        if (o is JsonElement je)
        {
            return je.ValueKind switch
            {
                JsonValueKind.Number => je.GetDouble(),
                JsonValueKind.String => double.TryParse(je.GetString(), out var ds) ? ds : double.NaN,
                _ => double.NaN
            };
        }
        return o switch
        {
            double d => d,
            float f => f,
            int i => i,
            long l => l,
            short s => s,
            decimal m => (double)m,
            string str => double.TryParse(str, out var d2) ? d2 : double.NaN,
            _ => double.NaN
        };
    }

    /// <summary>大小写不敏感的属性查找（System.Text.Json 默认大小写敏感）。</summary>
    private static bool TryGetProp(JsonElement el, string name, out JsonElement value)
    {
        foreach (var prop in el.EnumerateObject())
        {
            if (string.Equals(prop.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = prop.Value;
                return true;
            }
        }
        value = default;
        return false;
    }
}
