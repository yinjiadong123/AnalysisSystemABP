using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.RegularExpressions;
using AnalysisSystem.Application.Contracts.Dtos;
using WindyDataStandardFormatLib;
using AlgorithmEx;

namespace AnalysisSystem.Winform.Services;

public static class LocalFileImportService
{
    public sealed record Result(string Mode, DetectionTaskDtoBase Task, WindyDetectionTaskDto Data, DateTime Start, DateTime End);
    private static readonly JsonSerializerOptions JsonOptions = new() { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };

    public static Result Read(string[] paths)
    {
        if (paths.Length == 0) throw new ArgumentException("未选择文件。");
        var format = new WindyDataFormat();
        var products = new List<ProductsData>();
        string? mode = null;
        foreach (var path in paths)
        {
            var name = Path.GetFileName(path);
            var currentMode = name.Contains("RHI", StringComparison.OrdinalIgnoreCase) ? "RHI" :
                name.Contains("PPI", StringComparison.OrdinalIgnoreCase) ? "PPI" : "DBS";
            if (mode != null && currentMode != mode) throw new InvalidOperationException("请选择同一种扫描模式的文件。");
            mode = currentMode;
            if (Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                if (currentMode != "DBS") throw new InvalidOperationException("仅支持 DBS CSV 文件。");
                var items = format.ReadList(path, 0);
                if (items == null || items.Count == 0) throw new InvalidOperationException($"无法解析文件：{name}");
                var heights = ReadCsvHeights(path, name.Contains("L0", StringComparison.OrdinalIgnoreCase) ? 4 : 3);
                foreach (var item in items)
                    if (item?.Range != null && heights.Length == item.Range.GatesNum)
                        item.Range.Value = heights;
                products.AddRange(items.Where(x => x != null));
            }
            else if (Path.GetExtension(path).Equals(".bin", StringComparison.OrdinalIgnoreCase))
            {
                var product = format.Read(path, out var success);
                if (!success || product == null) throw new InvalidOperationException($"无法解析文件：{name}");
                products.Add(product);
            }
            else throw new InvalidOperationException($"不支持的文件格式：{name}");
        }
        if (products.Count == 0) throw new InvalidOperationException("文件中没有可用数据。");
        products = products.OrderBy(p => p.EndTime).ToList();
        var start = products.Min(p => p.StartTime);
        var end = products.Max(p => p.EndTime);
        var task = new DetectionTaskDtoBase { ProcessId = Path.GetFileName(paths[0]), DetectMode = mode!, StartTime = start, EndTime = end };
        var dto = new WindyDetectionTaskDto { ProcessId = task.ProcessId, DetectMode = mode! };
        if (mode is "PPI" or "RHI")
        {
            var scan = products.LastOrDefault(p => p.RadialDataList?.Count > 0) ?? throw new InvalidOperationException("所选文件没有径向扫描数据。");
            var json = JsonSerializer.Serialize(new { scan.Range, RadialDataList = scan.RadialDataList.Select(r => new { r.RadialInfo, r.RadialSpeed, r.CNR, r.BandWidth, r.SpectralData }) }, JsonOptions);
            dto.WindyRawDatas.Add(new WindyRawDataDto { detect_time = scan.EndTime, product_data = json });
        }
        else
        {
            foreach (var p in products)
            {
                var time = p.EndTime;
                void Add(Dictionary<DateTime, object[]> target, object[]? values) { if (values != null && values.Length > 0) target[time] = values; }
                Add(dto.HorizontalSpeedSeries, p.HorizontalSpeed);
                Add(dto.HorizontalDirectionSeries, p.HorizontalDirection);
                Add(dto.VerticalSpeed, p.VerticalSpeed);
                Add(dto.CNR, p.CNR);
                Add(dto.RadialSpeed, p.RadialSpeed);
                Add(dto.Bandwidth, p.Bandwidth);
                Add(dto.SpectralData, p.SpectralData);
                Add(dto.HWind_Intensity, p.HWind_Intensity);
                Add(dto.HWind_Shear, p.HWind_Shear);
                if (dto.HeightLevels == null && p.Range != null)
                    dto.HeightLevels = p.Range.Value?.Select(x => (object)x).ToArray() ?? Enumerable.Range(0, p.Range.GatesNum).Select(i => (object)(double)(p.Range.Start + i * p.Range.GateResolution)).ToArray();
            }
        }
        return new Result(mode!, task, dto, start, end);
    }

    private static float[] ReadCsvHeights(string path, int columnsPerHeight)
    {
        using var reader = File.OpenText(path);
        reader.ReadLine();
        var header = reader.ReadLine();
        if (header == null) return [];
        var columns = header.Split(',');
        var heights = new List<float>();
        for (var i = 6; i < columns.Length; i += columnsPerHeight)
        {
            var match = Regex.Match(columns[i], @"^\s*([+-]?\d+(?:\.\d+)?)\s*m\b", RegexOptions.IgnoreCase);
            if (!match.Success || !float.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var height))
                return [];
            heights.Add(height);
        }
        return heights.ToArray();
    }
}
