using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Profiles;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class DbsSamplingIntegrationTests
{
    [Fact]
    public async Task Dbs_service_retains_sparse_real_products_across_long_gaps()
    {
        var path = Environment.GetEnvironmentVariable("WINDY_DBS_095_TEST_FILE");
        if (string.IsNullOrWhiteSpace(path)) return;
        var start = new DateTime(2026, 4, 9, 0, 0, 0);
        var times = new[] { start, start.AddMinutes(1), start.AddDays(10), start.AddDays(10).AddMinutes(1) };
        var task = new WindyDetectionTask("sparse", "DBS", times[0], times[^1], 0, 0, 0)
        {
            WindyRawDatas = times.Select(t => new WindyRawData { process_id = "sparse", detect_time = t, data_path = Path.GetFileName(path) }).ToList()
        };
        var repository = new Mock<IDetectionTaskRepository<WindyDetectionTask>>();
        repository.Setup(r => r.GetTaskByProcessIdAsync("sparse", It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<bool>())).ReturnsAsync(task);
        var config = new Mock<IConfigurationService>();
        config.Setup(c => c.GetAppSettingsAsync()).ReturnsAsync(new AppSettings { FilePaths = new FilePathSettings { RawDataBackupDirectory = Path.GetDirectoryName(path)! } });
        var mapper = new MapperConfiguration(c => c.AddProfile<WindyDetectionTaskProfile>()).CreateMapper();
        var service = new WindyDetectionTaskAppService(config.Object, repository.Object, Mock.Of<IAlgorithmService<WindyDetectionTask>>(),
            Mock.Of<IDetectionTaskRepository<WindyDeviceStatus>>(), NullLogger<WindyDetectionTaskAppService>.Instance, mapper);
        var dto = Assert.IsType<WindyDetectionTaskDto>(await service.GetTaskDataByTaskIdAsync("sparse"));
        Assert.Equal(times, dto.HorizontalSpeedSeries.Keys.OrderBy(x => x));
        Assert.Null(dto.WindCalculationWarning);
        Assert.Equal(times, dto.HWind_Shear.Keys.OrderBy(x => x));
        Assert.Equal(times, dto.HWind_Intensity.Keys.OrderBy(x => x));
    }
}
