using System.Globalization;

namespace AnalysisSystem.Winform.Services;

public static class DataCsvExport
{
    private static string Number(double value) => double.IsFinite(value) ? value.ToString("G17", CultureInfo.InvariantCulture) : "";

    public static void WriteTimeHeight(TextWriter writer, DateTime[] times, double[] heights, double[][] data)
    {
        if (times.Length != data.Length || data.Any(row => row == null || row.Length != heights.Length))
            throw new InvalidOperationException("时间、高度与数据维度不一致，无法导出。");
        writer.WriteLine("高度(米)/时间," + string.Join(",", times.Select(t => t.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))));
        for (var h = 0; h < heights.Length; h++)
            writer.WriteLine(Number(heights[h]) + "," + string.Join(",", data.Select(row => Number(row[h]))));
    }

    public static void WritePolar(TextWriter writer, string angleName, double start, double end, double angleStep, double[][] data)
    {
        if (data.Length == 0 || data[0].Length == 0 || data.Any(row => row == null || row.Length != data[0].Length))
            throw new InvalidOperationException("扫描数据维度无效，无法导出。");
        writer.WriteLine("高度(米)/" + angleName + "," + string.Join(",", Enumerable.Range(0, data.Length).Select(i => Number(i * angleStep))));
        for (var h = 0; h < data[0].Length; h++)
            writer.WriteLine(Number(start + (end - start) * h / data[0].Length) + "," + string.Join(",", data.Select(row => Number(row[h]))));
    }

    public static void WriteGrid(TextWriter writer, double[,] data, double xStep, double yStep)
    {
        writer.WriteLine("Y(米)/X(米)," + string.Join(",", Enumerable.Range(0, data.GetLength(0)).Select(i => Number((i + 0.5) * xStep))));
        for (var y = 0; y < data.GetLength(1); y++)
            writer.WriteLine(Number((y + 0.5) * yStep) + "," + string.Join(",", Enumerable.Range(0, data.GetLength(0)).Select(x => Number(data[x, y]))));
    }

    public static void WritePpiGrid(TextWriter writer, double[,] data, double xStep, double yStep)
    {
        var rotated = new double[data.GetLength(1), data.GetLength(0)];
        for (var i = 0; i < data.GetLength(0); i++)
            for (var j = 0; j < data.GetLength(1); j++)
                rotated[j, data.GetLength(0) - 1 - i] = data[i, j];
        WriteGrid(writer, rotated, yStep, xStep);
    }
}
