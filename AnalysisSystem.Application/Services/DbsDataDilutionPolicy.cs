using AlgorithmEx;
using AnalysisSystem.Domain.Aggregates;

namespace AnalysisSystem.Application.Services;

internal static class DbsDataDilutionPolicy
{
    private const int DefaultResolutionSeconds = 30;
    private const int TargetColumnCount = 800;

    public static IEnumerable<KeyValuePair<int, ProductsData>> SelectUsableSamples(
        IReadOnlyList<WindyRawData> records, IReadOnlyList<List<DateTime>> bins, Func<WindyRawData, ProductsData?> read)
    {
        var groups = records.Select((item, index) => (item, index)).GroupBy(x => x.item.detect_time)
            .ToDictionary(x => x.Key, x => x.ToArray());
        foreach (var bin in bins)
        {
            foreach (var time in bin)
            {
                if (!groups.TryGetValue(time, out var group)) continue;
                var parsed = new List<KeyValuePair<int, ProductsData>>();
                foreach (var (item, index) in group)
                {
                    var product = read(item);
                    if (product != null) parsed.Add(new(index, product));
                }
                if (parsed.Count == 0) continue;
                foreach (var item in parsed) yield return item;
                break;
            }
        }
    }

    // 每个桶内为同一代表列的候选时刻，首选项在最前；读取失败时可尝试其余候选。
    public static List<List<DateTime>> CreateSamplingBins(IEnumerable<DateTime> times, int targetCount, TimeSpan gap)
    {
        if (targetCount <= 0) throw new ArgumentOutOfRangeException(nameof(targetCount));
        if (gap <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(gap));
        var sorted = times.Distinct().OrderBy(x => x).ToArray();
        if (sorted.Length == 0) return [];
        var segments = new List<List<DateTime>> { new() { sorted[0] } };
        for (var i = 1; i < sorted.Length; i++)
        {
            if (sorted[i] - sorted[i - 1] > gap) segments.Add([]);
            segments[^1].Add(sorted[i]);
        }
        // 段数超过预算时，按时间顺序合并相邻段，避免突破上限。
        if (segments.Count > targetCount)
        {
            var merged = new List<List<DateTime>>(targetCount);
            for (var i = 0; i < targetCount; i++)
                merged.Add(segments.Skip(i * segments.Count / targetCount).Take((i + 1) * segments.Count / targetCount - i * segments.Count / targetCount).SelectMany(s => s).ToList());
            segments = merged;
        }
        var quotas = Enumerable.Repeat(1, segments.Count).ToArray();
        var limit = Math.Min(targetCount, sorted.Length);
        for (var n = segments.Count; n < limit; n++)
        {
            var best = -1;
            var score = -1d;
            for (var i = 0; i < segments.Count; i++)
            {
                if (quotas[i] >= segments[i].Count) continue;
                var current = (double)segments[i].Count / quotas[i];
                if (current > score) { best = i; score = current; }
            }
            if (best < 0) break;
            quotas[best]++;
        }
        var bins = new List<List<DateTime>>(limit);
        for (var s = 0; s < segments.Count; s++)
        {
            var segment = segments[s];
            for (var i = 0; i < quotas[s]; i++)
            {
                var first = i * segment.Count / quotas[s];
                var last = (i + 1) * segment.Count / quotas[s];
                var preferred = i == 0 ? first : i == quotas[s] - 1 ? last - 1 : (first + last - 1) / 2;
                var bin = new List<DateTime> { segment[preferred] };
                for (var j = first; j < last; j++) if (j != preferred) bin.Add(segment[j]);
                bins.Add(bin);
            }
        }
        return bins;
    }

    public static int GetTimeResolution(DateTime start, DateTime end)
    {
        var timeSpan = end - start;
        return timeSpan.Days > 1
            ? (int)(timeSpan.TotalSeconds / TargetColumnCount)
            : DefaultResolutionSeconds;
    }

    public static int GetEffectiveTimeResolution(
        DateTime requestedStart,
        DateTime requestedEnd,
        DateTime actualStart,
        DateTime actualEnd)
    {
        var effectiveStart = requestedStart > actualStart ? requestedStart : actualStart;
        var effectiveEnd = requestedEnd < actualEnd ? requestedEnd : actualEnd;
        return effectiveEnd >= effectiveStart
            ? GetTimeResolution(effectiveStart, effectiveEnd)
            : DefaultResolutionSeconds;
    }

    public static bool ShouldInclude(DateTime current, DateTime last, int resolutionSeconds)
    {
        var elapsedSeconds = (current - last).TotalSeconds;
        return elapsedSeconds > resolutionSeconds || elapsedSeconds == 0;
    }
}
