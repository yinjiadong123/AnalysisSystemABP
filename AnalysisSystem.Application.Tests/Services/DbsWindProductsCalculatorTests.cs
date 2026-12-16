using System;
using System.Collections.Generic;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Services;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class DbsWindProductsCalculatorTests
{
    [Fact]
    public void Windows_x86_legacy_native_algorithm_is_deployed_and_returns_wind_products()
    {
        if (!OperatingSystem.IsWindows()) return;
        Assert.Equal(4, IntPtr.Size);
        var library = System.IO.Path.Combine(AppContext.BaseDirectory, "Dll", "Wind.dll");
        Assert.True(System.IO.File.Exists(library), $"缺少 Windows 风算法库: {library}");
        var time = new DateTime(2026, 4, 9, 10, 0, 0);
        var dto = new WindyDetectionTaskDto { HeightLevels = [100d, 200d, 300d, 400d, 500d], HorizontalSpeedSeries = new()
        {
            [time] = [2d, 3d, 5d, 7d, 9d], [time.AddMinutes(1)] = [3d, 4d, 6d, 8d, 10d]
        } };
        DbsWindProductsCalculator.CalculateWithNativeLibrary(dto);
        Assert.Equal(2, dto.HWind_Shear.Count);
        Assert.Equal(2, dto.HWind_Intensity.Count);
        Assert.Equal(5, dto.HWind_Shear[time].Length);
        Assert.Contains(dto.HWind_Shear[time], value => double.IsFinite(Convert.ToDouble(value)) && Convert.ToDouble(value) != 0);
    }

    [Fact]
    public void Calculates_sorted_ten_minute_windows_and_populates_both_products()
    {
        var t = new DateTime(2026, 4, 9, 10, 0, 0);
        var dto = new WindyDetectionTaskDto { HeightLevels = [100d, 200d], HorizontalSpeedSeries = new()
        {
            [t.AddMinutes(12)] = [5d, 6d], [t] = [1d, 2d], [t.AddMinutes(5)] = [3d, 4d]
        } };
        var counts = new List<int>();
        Action<double[], double[,], double[], double[], int, int> algorithm = (heights, speed, turbulence, shear, n, count) =>
        {
            counts.Add(count);
            Assert.Equal(new[] { 100d, 200d }, heights);
            for (var i = 0; i < n; i++) { turbulence[i] = count; shear[i] = speed[i, count - 1]; }
        };
        var type = typeof(WindyDetectionTaskAppService).Assembly.GetType("AnalysisSystem.Application.Services.DbsWindProductsCalculator");
        Assert.NotNull(type);
        type!.GetMethod("Calculate")!.Invoke(null, [dto, algorithm]);
        Assert.Equal(new[] { 1, 2, 2 }, counts);
        Assert.Equal(5d, dto.HWind_Shear[t.AddMinutes(12)][0]);
        Assert.Equal(2d, dto.HWind_Intensity[t.AddMinutes(12)][1]);
    }

    [Fact]
    public void Algorithm_failure_does_not_publish_partial_results()
    {
        var t = DateTime.Now;
        var dto = new WindyDetectionTaskDto { HeightLevels = [100d], HorizontalSpeedSeries = new() { [t] = [1d], [t.AddMinutes(1)] = [2d] } };
        int calls = 0;
        Action<double[], double[,], double[], double[], int, int> algorithm = (_, _, _, _, _, _) => { if (++calls == 2) throw new InvalidOperationException("failed"); };
        var type = typeof(WindyDetectionTaskAppService).Assembly.GetType("AnalysisSystem.Application.Services.DbsWindProductsCalculator");
        Assert.NotNull(type);
        Assert.Throws<System.Reflection.TargetInvocationException>(() => type!.GetMethod("Calculate")!.Invoke(null, [dto, algorithm]));
        Assert.Empty(dto.HWind_Shear);
        Assert.Empty(dto.HWind_Intensity);
    }
}
