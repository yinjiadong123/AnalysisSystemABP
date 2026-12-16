using System.Globalization;
using System.Runtime.InteropServices;
using AnalysisSystem.Application.Contracts.Dtos;

namespace AnalysisSystem.Application.Services;

/// <summary>将 DBS 水平风速按旧版的十分钟滑动窗口送入原生风切变/湍流算法。</summary>
public static class DbsWindProductsCalculator
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void NativeWindAlgorithm([In] double[] heights, [In] double[,] speed,
        [Out] double[] turbulence, [Out] double[] shear, int heightCount, int timeCount);

    public static void Calculate(WindyDetectionTaskDto dto, Action<double[], double[,], double[], double[], int, int> algorithm)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(algorithm);
        var heights = (dto.HeightLevels ?? []).Select(ConvertValue).ToArray();
        if (heights.Length == 0 || heights.Any(x => !double.IsFinite(x)) ||
            heights.Zip(heights.Skip(1), (a, b) => b > a).Any(increasing => !increasing))
            throw new InvalidOperationException("风切变计算需要有效且递增的高度数据。 ");

        var samples = dto.HorizontalSpeedSeries.OrderBy(x => x.Key)
            .Select(x => (x.Key, Values: x.Value?.Select(ConvertValue).ToArray()))
            .Where(x => x.Values?.Length == heights.Length && x.Values.Any(double.IsFinite)).ToArray();
        var shearResults = new Dictionary<DateTime, object[]>();
        var turbulenceResults = new Dictionary<DateTime, object[]>();
        int first = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            while (samples[i].Key - samples[first].Key > TimeSpan.FromMinutes(10)) first++;
            int count = i - first + 1;
            var speed = new double[heights.Length, count];
            for (int t = 0; t < count; t++)
            for (int h = 0; h < heights.Length; h++)
            {
                var value = samples[first + t].Values![h];
                // 与旧版 TIntensityWShear 一致，无效风速作为 0 输入原生算法。
                speed[h, t] = double.IsFinite(value) && value != -9999 && value != 999 ? (double)(float)value : 0;
            }
            var turbulence = new double[heights.Length];
            var shear = new double[heights.Length];
            algorithm(heights, speed, turbulence, shear, heights.Length, count);
            // 原生算法在无有效输入时可能返回 NaN/Infinity；转换为项目约定的缺测值，避免 API JSON 序列化失败。
            turbulenceResults.Add(samples[i].Key, turbulence.Select(value => (object)(double.IsFinite(value) ? value : -9999d)).ToArray());
            shearResults.Add(samples[i].Key, shear.Select(value => (object)(double.IsFinite(value) ? value : -9999d)).ToArray());
        }
        dto.HWind_Intensity = turbulenceResults;
        dto.HWind_Shear = shearResults;
    }

    public static void CalculateWithNativeLibrary(WindyDetectionTaskDto dto)
    {
        var configured = Environment.GetEnvironmentVariable("WINDY_WIND_LIBRARY");
        var path = string.IsNullOrWhiteSpace(configured)
            ? OperatingSystem.IsWindows() ? Path.Combine(AppContext.BaseDirectory, "Dll", "Wind.dll")
                : Path.Combine(AppContext.BaseDirectory, "dll", "WindL2.so")
            : configured;
        var handle = NativeLibrary.Load(path);
        try
        {
            var native = Marshal.GetDelegateForFunctionPointer<NativeWindAlgorithm>(NativeLibrary.GetExport(handle, "_Fun_CalWind"));
            Calculate(dto, (heights, speed, turbulence, shear, heightCount, timeCount) =>
                native(heights, speed, turbulence, shear, heightCount, timeCount));
        }
        finally { NativeLibrary.Free(handle); }
    }

    private static double ConvertValue(object? value)
    {
        try
        {
            if (value is System.Text.Json.JsonElement element)
                return element.ValueKind == System.Text.Json.JsonValueKind.Number ? element.GetDouble() : double.NaN;
            return value == null ? double.NaN : Convert.ToDouble(value, CultureInfo.InvariantCulture);
        }
        catch (Exception e) when (e is FormatException or InvalidCastException or OverflowException) { return double.NaN; }
    }
}
