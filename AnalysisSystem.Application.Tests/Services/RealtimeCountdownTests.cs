using System;
using System.Threading;
using System.Threading.Tasks;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Winform.Services;
using AnalysisSystem.Winform.ViewModels;
using Moq;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;
public class RealtimeCountdownTests
{
    [Fact]
    public async Task Countdown_refreshes_once_and_pauses_in_history()
    {
        var api = new Mock<IAnalysisApiClient>();
        api.Setup(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DetectionTaskDtoBase>());
        var model = new AnalysisMainViewModel(api.Object);
        var tick = typeof(AnalysisMainViewModel).GetMethod("AdvanceRefreshCountdownAsync");
        Assert.NotNull(tick);
        for (int i = 0; i < 90; i++) await (Task)tick!.Invoke(model, null)!;
        api.Verify(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
        model.IsHistory = true;
        for (int i = 0; i < 100; i++) await (Task)tick!.Invoke(model, null)!;
        api.Verify(x => x.GetTasksAsync("DBS", It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), 1, It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
