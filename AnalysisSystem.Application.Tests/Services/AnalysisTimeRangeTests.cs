using System.Net;
using System.Text;
using System.Text.Json;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Winform.ViewModels;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class AnalysisTimeRangeTests
{
    [Fact]
    public async Task History_dbs_task_data_request_contains_selected_start_and_end()
    {
        var time = new DateTime(2026, 10, 27, 10, 0, 0);
        var handler = new TaskApiHandler(time);
        var api = CreateClient(handler);
        var model = new AnalysisMainViewModel(api)
        {
            IsHistory = true,
            HistoryStartText = "2026-10-27 09:15",
            HistoryEndText = "2026-10-27 11:45"
        };

        await model.QueryHistoryAsync();
        await model.LoadSelectedTaskAsync(Assert.Single(model.HistoryTasks));

        var request = Assert.Single(handler.Requests, uri => uri.AbsolutePath.EndsWith("/data"));
        var query = ParseQuery(request);
        Assert.Equal("2026-10-27T09:15:00.0000000", query["startTime"]);
        Assert.Equal("2026-10-27T11:45:00.0000000", query["endTime"]);
        Assert.Equal(4.2, model.TimeHeightData![0][0]);
    }

    [Fact]
    public async Task Realtime_dbs_list_and_task_data_use_the_same_24_hour_window()
    {
        var handler = new TaskApiHandler(DateTime.Now.AddMinutes(-1));
        var model = new AnalysisMainViewModel(CreateClient(handler));

        await model.RefreshAsync();

        var listRequest = Assert.Single(handler.Requests, uri => uri.AbsolutePath.EndsWith("/tasks"));
        var dataRequest = Assert.Single(handler.Requests, uri => uri.AbsolutePath.EndsWith("/data"));
        var listQuery = ParseQuery(listRequest);
        var dataQuery = ParseQuery(dataRequest);
        Assert.Equal(listQuery["startTime"], dataQuery["startTime"]);
        Assert.Equal(listQuery["endTime"], dataQuery["endTime"]);
        Assert.Equal(TimeSpan.FromHours(24), DateTime.Parse(dataQuery["endTime"]) - DateTime.Parse(dataQuery["startTime"]));
        Assert.NotNull(model.TimeHeightData);
    }

    [Fact]
    public async Task Existing_unbounded_task_data_call_remains_compatible()
    {
        var handler = new TaskApiHandler(DateTime.Now);
        var data = await CreateClient(handler).GetTaskDataAsync("dbs-test");
        var request = Assert.Single(handler.Requests);
        Assert.Equal("/api/v1/tasks/dbs-test/data", request.AbsolutePath);
        Assert.True(string.IsNullOrEmpty(request.Query));
        Assert.NotNull(data);
    }

    [Theory]
    [InlineData("无效", "2026-10-27 11:45")]
    [InlineData("2026-10-27 12:00", "2026-10-27 11:45")]
    public async Task Editing_history_range_after_query_rejects_invalid_values_before_loading_task(string start, string end)
    {
        var handler = new TaskApiHandler(new DateTime(2026, 10, 27, 10, 0, 0));
        var model = new AnalysisMainViewModel(CreateClient(handler))
        {
            IsHistory = true, HistoryStartText = "2026-10-27 09:15", HistoryEndText = "2026-10-27 11:45"
        };
        await model.QueryHistoryAsync();
        var selected = Assert.Single(model.HistoryTasks);
        model.HistoryStartText = start;
        model.HistoryEndText = end;

        await model.LoadSelectedTaskAsync(selected);

        Assert.DoesNotContain(handler.Requests, uri => uri.AbsolutePath.EndsWith("/data"));
        Assert.Contains("时间范围无效", model.StatusMessage);
    }

    private static AnalysisApiClient CreateClient(HttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://example.invalid/") });

    private static Dictionary<string, string> ParseQuery(Uri uri) => uri.Query.TrimStart('?')
        .Split('&', StringSplitOptions.RemoveEmptyEntries)
        .Select(part => part.Split('=', 2))
        .ToDictionary(part => Uri.UnescapeDataString(part[0]), part => Uri.UnescapeDataString(part[1]));

    private sealed class TaskApiHandler(DateTime time) : HttpMessageHandler
    {
        public List<Uri> Requests { get; } = new();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            Requests.Add(uri);
            object payload = uri.AbsolutePath.EndsWith("/data")
                ? new { processId = "dbs-test", detectMode = "DBS", heightLevels = new[] { 100.0 },
                    horizontalSpeedSeries = new Dictionary<DateTime, double[]> { [time] = [4.2] } }
                : new { totalCount = 1, items = new[] { new { processId = "dbs-test", detectMode = "DBS", startTime = time, endTime = time } } };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            });
        }
    }
}
