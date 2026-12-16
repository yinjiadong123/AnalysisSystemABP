using System.Reflection;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AlgorithmEx;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class DbsDataDilutionPolicyTests
{
    [Fact]
    public void Failed_preferred_sample_falls_back_and_preserves_same_time_companions()
    {
        var start = new DateTime(2025, 1, 1);
        var raws = new List<WindyRawData>
        {
            new() { detect_time = start, data_path = "missing" },
            new() { detect_time = start.AddSeconds(1), data_path = "speed" },
            new() { detect_time = start.AddSeconds(1), data_path = "direction" }
        };
        var bins = new List<List<DateTime>> { new() { start, start.AddSeconds(1) } };
        Func<WindyRawData, ProductsData?> read = x => x.data_path == "missing" ? null : new ProductsData();
        var policy = typeof(WindyDetectionTaskAppService).Assembly.GetType("AnalysisSystem.Application.Services.DbsDataDilutionPolicy")!;
        var method = policy.GetMethod("SelectUsableSamples", BindingFlags.Public | BindingFlags.Static);
        Assert.NotNull(method);
        var samples = (IEnumerable<KeyValuePair<int, ProductsData>>)method!.Invoke(null, [raws, bins, read])!;
        Assert.Equal(new[] { 1, 2 }, samples.Select(x => x.Key));
    }
    [Fact]
    public void Sparse_data_across_long_gap_preserves_all_distinct_observation_times()
    {
        var start = new DateTime(2025, 1, 1);
        var times = Enumerable.Range(0, 60).Select(i => start.AddMinutes(i))
            .Concat(Enumerable.Range(0, 60).Select(i => start.AddDays(10).AddMinutes(i))).ToArray();
        var bins = Invoke<List<List<DateTime>>>("CreateSamplingBins", times.Reverse().Concat(times.Take(1)).ToArray(), 800, TimeSpan.FromMinutes(30));
        Assert.Equal(120, bins.Count);
        Assert.Equal(times, bins.SelectMany(x => x));
    }

    [Fact]
    public void Dense_segments_are_bounded_and_preserve_each_segment_endpoints()
    {
        var start = new DateTime(2025, 1, 1);
        var a = Enumerable.Range(0, 900).Select(i => start.AddSeconds(i)).ToArray();
        var b = Enumerable.Range(0, 900).Select(i => start.AddDays(5).AddSeconds(i)).ToArray();
        var bins = Invoke<List<List<DateTime>>>("CreateSamplingBins", a.Concat(b).ToArray(), 800, TimeSpan.FromMinutes(30));
        Assert.Equal(800, bins.Count);
        Assert.All(bins, bin => Assert.True(bin.All(t => t.Date == bin[0].Date)));
        Assert.Contains(a[0], bins[0]);
        Assert.Contains(a[^1], bins[399]);
        Assert.Contains(b[0], bins[400]);
        Assert.Contains(b[^1], bins[^1]);
        Assert.Equal(1800, bins.Sum(x => x.Count));
    }
    [Theory]
    [InlineData(1, 0, 0, 30)]
    [InlineData(1, 23, 59, 30)]
    [InlineData(2, 0, 0, 216)]
    [InlineData(10, 0, 0, 1080)]
    public void GetTimeResolution_matches_the_legacy_query_rule(
        int days, int hours, int minutes, int expectedSeconds)
    {
        var start = new DateTime(2026, 10, 1, 0, 0, 0);
        var end = start.AddDays(days).AddHours(hours).AddMinutes(minutes);

        GetTimeResolution(start, end).ShouldBe(expectedSeconds);
    }

    [Fact]
    public void GetEffectiveTimeResolution_uses_the_intersection_with_actual_data()
    {
        var requestedStart = new DateTime(2026, 1, 26, 14, 0, 0);
        var requestedEnd = new DateTime(2026, 10, 27, 14, 0, 0);
        var actualStart = new DateTime(2026, 4, 9, 10, 25, 49);
        var actualEnd = new DateTime(2026, 4, 9, 17, 3, 6);

        Invoke<int>("GetEffectiveTimeResolution",
            requestedStart, requestedEnd, actualStart, actualEnd).ShouldBe(30);
    }

    [Fact]
    public void ShouldInclude_keeps_equal_timestamps_for_companion_product_files()
    {
        var timestamp = new DateTime(2026, 10, 1, 12, 0, 0);

        ShouldInclude(timestamp, timestamp, 30).ShouldBe(true);
    }

    [Fact]
    public void ShouldInclude_uses_the_legacy_strictly_greater_than_boundary()
    {
        var last = new DateTime(2026, 10, 1, 12, 0, 0);

        ShouldInclude(last.AddSeconds(30), last, 30).ShouldBe(false);
        ShouldInclude(last.AddSeconds(31), last, 30).ShouldBe(true);
    }

    private static int GetTimeResolution(DateTime start, DateTime end) =>
        Invoke<int>("GetTimeResolution", start, end);

    private static bool ShouldInclude(DateTime current, DateTime last, int resolutionSeconds) =>
        Invoke<bool>("ShouldInclude", current, last, resolutionSeconds);

    private static T Invoke<T>(string methodName, params object[] arguments)
    {
        var policyType = typeof(WindyDetectionTaskAppService).Assembly.GetType(
            "AnalysisSystem.Application.Services.DbsDataDilutionPolicy");
        Assert.NotNull(policyType);

        var method = policyType.GetMethod(
            methodName,
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(method);

        return Assert.IsType<T>(method.Invoke(null, arguments));
    }
}

internal static class DbsDilutionAssertionExtensions
{
    public static void ShouldBe<T>(this T actual, T expected) => Assert.Equal(expected, actual);
}
