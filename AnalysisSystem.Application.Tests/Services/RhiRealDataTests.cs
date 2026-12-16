using AlgorithmEx;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Profiles;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.Winform.Services;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WindyDataStandardFormatLib;
using Xunit;
using Xunit.Abstractions;
using AlgorithmSystem.Infrastructure.Repositories.Kingbase;
using Kdbndp;
using System.Text.Json;

namespace AnalysisSystem.Application.Tests.Services;

public sealed class RhiRealDataFactAttribute : FactAttribute
{
    public RhiRealDataFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WINDY_RHI_TEST_FILE")))
            Skip = "Opt-in read-only RHI fixture: set WINDY_RHI_TEST_FILE to an existing base file.";
    }
}

public class RhiRealDataTests
{
    [RhiRealDataFact]
    public async Task Service_returns_real_rhi_base_data_and_frontend_preserves_elevation_and_range()
    {
        var path = Environment.GetEnvironmentVariable("WINDY_RHI_TEST_FILE")!;
        var original = new WindyDataFormat().Read(path, out var success);
        Assert.True(success);
        Assert.NotEmpty(original.RadialDataList);
        var time = DateTime.Now.AddMinutes(-1);
        var task = new WindyDetectionTask("rhi-real", "RHI", time, time, 0, 180, 3)
        {
            WindyRawDatas = [new WindyRawData { process_id = "rhi-real", lidar_code = "test", detect_time = time,
                data_path = Path.GetFileName(path), source_type = 0 }]
        };
        var repository = new Mock<IDetectionTaskRepository<WindyDetectionTask>>();
        repository.Setup(r => r.GetTaskByProcessIdAsync("rhi-real", It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<bool>())).ReturnsAsync(task);
        var config = new Mock<IConfigurationService>();
        config.Setup(c => c.GetAppSettingsAsync()).ReturnsAsync(new AppSettings
        { FilePaths = new FilePathSettings { RawDataBackupDirectory = Path.GetDirectoryName(path)! } });
        var mapper = new MapperConfiguration(c => c.AddProfile<WindyDetectionTaskProfile>()).CreateMapper();
        var service = new WindyDetectionTaskAppService(config.Object, repository.Object,
            Mock.Of<IAlgorithmService<WindyDetectionTask>>(), Mock.Of<IDetectionTaskRepository<WindyDeviceStatus>>(),
            NullLogger<WindyDetectionTaskAppService>.Instance, mapper);
        var dto = Assert.IsType<WindyDetectionTaskDto>(await service.GetTaskDataByTaskIdAsync("rhi-real"));
        var json = Assert.Single(dto.WindyRawDatas).product_data;
        Assert.False(string.IsNullOrWhiteSpace(json));
        var scan = RadarDataAdapter.ToRhiGrid(json, RadarDataAdapter.RadialDataKind.RadialSpeed);
        Assert.NotNull(scan);
        Assert.Equal(original.Range.Start, scan!.RangeStart);
        Assert.Contains(scan.Data.Cast<double>(), double.IsFinite);
        Assert.True(scan.RangeEnd > scan.RangeStart);
    }
}

public sealed class RhiDatabaseFactAttribute : FactAttribute
{
    public RhiDatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WINDY_RHI_DB_CONFIG")) ||
            string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WINDY_RHI_BACKUP_ROOT")))
            Skip = "Opt-in read-only integration: set RHI database config and backup root.";
    }
}

public sealed class RhiDatabaseTests(ITestOutputHelper output)
{
    [RhiDatabaseFact]
    public async Task Kingbase_task_and_real_file_reach_rhi_graph_data()
    {
        using var configFile = JsonDocument.Parse(await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("WINDY_RHI_DB_CONFIG")!));
        var connectionString = configFile.RootElement.GetProperty("ConnectionStrings").GetProperty("Kingbase").GetString()!;
        var root = Environment.GetEnvironmentVariable("WINDY_RHI_BACKUP_ROOT")!;
        var processId = Environment.GetEnvironmentVariable("WINDY_RHI_PROCESS_ID") ?? "1778693203";
        var repository = new KingbaseWindyDetectionTaskRepository(new ReadOnlyConnectionFactory(connectionString),
            NullLogger<KingbaseWindyDetectionTaskRepository>.Instance);
        var task = await repository.GetTaskByProcessIdAsync(processId, DateTime.MinValue, DateTime.MaxValue, true);
        Assert.NotNull(task);
        var config = new Mock<IConfigurationService>();
        config.Setup(c => c.GetAppSettingsAsync()).ReturnsAsync(new AppSettings
        { FilePaths = new FilePathSettings { RawDataBackupDirectory = root } });
        var mapper = new MapperConfiguration(c => c.AddProfile<WindyDetectionTaskProfile>()).CreateMapper();
        var service = new WindyDetectionTaskAppService(config.Object, repository,
            Mock.Of<IAlgorithmService<WindyDetectionTask>>(), Mock.Of<IDetectionTaskRepository<WindyDeviceStatus>>(),
            NullLogger<WindyDetectionTaskAppService>.Instance, mapper);
        var result = Assert.IsType<WindyDetectionTaskDto>(await service.GetTaskDataByTaskIdAsync(processId, includeProcessedDatas: true));
        var raw = Assert.Single(result.WindyRawDatas.Where(x => !string.IsNullOrWhiteSpace(x.product_data)));
        var scan = RadarDataAdapter.ToRhiGrid(raw.product_data, RadarDataAdapter.RadialDataKind.RadialSpeed);
        Assert.NotNull(scan);
        Assert.Contains(scan!.Data.Cast<double>(), double.IsFinite);
        var relative = raw.data_path.TrimStart('\\', '/').Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
        var original = new WindyDataFormat().Read(Path.Combine(root, relative), out var success);
        Assert.True(success);
        Assert.Equal(original.Range.Start, scan.RangeStart);
        Assert.Equal(original.Range.Start + original.Range.GateResolution * original.RadialDataList.Max(x => x.RadialSpeed?.Length ?? 0), scan.RangeEnd, 3);
        Assert.Equal(37, scan.Data.GetLength(0));
        foreach (var radial in original.RadialDataList)
        {
            var angleIndex = (int)Math.Round(radial.RadialInfo.Elevation / scan.AngleStep, MidpointRounding.AwayFromZero);
            for (var gate = 0; gate < radial.RadialSpeed.Length; gate++)
            {
                var expected = Convert.ToDouble(radial.RadialSpeed[gate]);
                if (!double.IsFinite(expected) || expected is 999 or -9999) expected = double.NaN;
                Assert.Equal(expected, scan.Data[angleIndex, gate]);
            }
        }
        output.WriteLine($"RHI task={processId}, raw radials={original.RadialDataList.Count}, " +
            $"elevation={original.RadialDataList.Min(x => x.RadialInfo.Elevation):F2}..{original.RadialDataList.Max(x => x.RadialInfo.Elevation):F2}°, " +
            $"distance={scan.RangeStart:F1}..{scan.RangeEnd:F1} m, grid={scan.Data.GetLength(0)}x{scan.Data.GetLength(1)}, " +
            $"valid={scan.Data.Cast<double>().Count(double.IsFinite)}, bin={scan.AngleStep:F2}°");
    }

    private sealed class ReadOnlyConnectionFactory(string connectionString) : IKingbaseConnectionFactory
    {
        public async Task<KdbndpConnection> OpenAsync(CancellationToken cancellationToken = default)
        {
            var connection = new KdbndpConnection(connectionString);
            try
            {
                await connection.OpenAsync(cancellationToken);
                await using var command = connection.CreateCommand();
                command.CommandText = "SET default_transaction_read_only = on";
                await command.ExecuteNonQueryAsync(cancellationToken);
                return connection;
            }
            catch { await connection.DisposeAsync(); throw; }
        }
    }
}
