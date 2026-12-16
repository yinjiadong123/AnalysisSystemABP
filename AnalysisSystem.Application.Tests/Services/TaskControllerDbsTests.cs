using Abp.Application.Services.Dto;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Services;
using AnalysisSystem.HttpApi.Controllers;
using Moq;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class TaskControllerDbsTests
{
    [Theory]
    [InlineData("DBS")]
    [InlineData("dbs")]
    public async Task Dbs_filter_includes_both_mode_capitalizations(string mode)
    {
        var configuration = new Mock<IConfigurationService>();
        configuration.Setup(x => x.GetRadarType()).Returns(LIDARTYPE.Windy);
        var service = new Mock<IDetectionTaskAppService>();
        service.Setup(x => x.GetListAsync(It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), false))
            .ReturnsAsync(new ListResultDto<DetectionTaskDtoBase>(new List<DetectionTaskDtoBase>
            {
                new() { ProcessId = "upper", DetectMode = "DBS" },
                new() { ProcessId = "lower", DetectMode = "dbs" },
                new() { ProcessId = "other", DetectMode = "PPI" }
            }));
        var factory = new Mock<IDetectionTaskAppServiceFactory>();
        factory.Setup(x => x.GetAppService(LIDARTYPE.Windy)).Returns(service.Object);

        var result = await new TaskController(configuration.Object, factory.Object).GetListAsync(detectMode: mode);

        Assert.Equal(new[] { "upper", "lower" }, result.Items.Select(x => x.ProcessId));
    }
}
