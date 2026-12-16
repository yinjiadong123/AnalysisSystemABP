using AlgorithmEx;
using AlgorithmSystem.Infrastructure.Repositories.Kingbase;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Profiles;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.Winform.Services;
using AutoMapper;
using Kdbndp;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Text.Json;
using System.Text.Json.Serialization;
using WindyDataStandardFormatLib;
using Xunit;
using Xunit.Abstractions;

namespace AnalysisSystem.Application.Tests.Services;

public sealed class PpiDatabaseFactAttribute : FactAttribute
{
    public PpiDatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WINDY_PPI_DB_CONFIG"))
            || string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WINDY_PPI_BACKUP_ROOT")))
            Skip = "Opt-in read-only integration: set WINDY_PPI_DB_CONFIG and WINDY_PPI_BACKUP_ROOT.";
    }
}

public sealed class PpiDatabaseRegressionTests(ITestOutputHelper output)
{
    [PpiDatabaseFact]
    public async Task Kingbase_files_service_json_and_frontend_preserve_all_ppi_cells()
    {
        // Credentials remain in the user's configuration; never embedded in tests or logs.
        using var config = JsonDocument.Parse(await File.ReadAllTextAsync(
            Environment.GetEnvironmentVariable("WINDY_PPI_DB_CONFIG")!));
        var connectionString = config.RootElement.GetProperty("ConnectionStrings").GetProperty("Kingbase").GetString()!;
        var backupRoot = Environment.GetEnvironmentVariable("WINDY_PPI_BACKUP_ROOT")!;
        var processId = Environment.GetEnvironmentVariable("WINDY_PPI_PROCESS_ID") ?? "1788825643";
        var factory = new ReadOnlyConnectionFactory(connectionString);
        var repository = new KingbaseWindyDetectionTaskRepository(factory,
            NullLogger<KingbaseWindyDetectionTaskRepository>.Instance);
        var task = await repository.GetTaskByProcessIdAsync(processId, DateTime.MinValue, DateTime.MaxValue, true);
        Assert.NotNull(task);
        var configuration = new Mock<IConfigurationService>();
        configuration.Setup(c => c.GetAppSettingsAsync()).ReturnsAsync(new AppSettings
        {
            FilePaths = new FilePathSettings { RawDataBackupDirectory = backupRoot }
        });
        var mapper = new MapperConfiguration(c => c.AddProfile<WindyDetectionTaskProfile>()).CreateMapper();
        var service = new WindyDetectionTaskAppService(configuration.Object, repository,
            Mock.Of<IAlgorithmService<WindyDetectionTask>>(), Mock.Of<IDetectionTaskRepository<WindyDeviceStatus>>(),
            NullLogger<WindyDetectionTaskAppService>.Instance, mapper);
        var dto = (WindyDetectionTaskDto)await service.GetTaskDataByTaskIdAsync(processId, includeProcessedDatas: true);
        var jsonOptions = new JsonSerializerOptions { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };
        var received = JsonSerializer.Deserialize<WindyDetectionTaskDto>(JsonSerializer.Serialize(dto, jsonOptions), jsonOptions)!;
        var speed = RadarDataAdapter.ToPpiGrid2D(received.HorizontalSpeed, received.PpiGridSizeX, received.PpiGridSizeY);
        var direction = RadarDataAdapter.ToPpiGrid2D(received.HorizontalDirection, received.PpiGridSizeX, received.PpiGridSizeY);
        Assert.NotNull(speed);
        Assert.NotNull(direction);
        Assert.Contains(received.WindyRawDatas, r => !string.IsNullOrEmpty(r.product_data));
        Assert.Empty(received.HorizontalSpeedSeries);
        foreach (var productCode in new[] { "092", "093" })
        {
            var raw = task.WindyRawDatas.Single(r => r.data_path.EndsWith($"_{productCode}.BIN", StringComparison.OrdinalIgnoreCase));
            var relative = raw.data_path.TrimStart('\\', '/').Replace('\\', Path.DirectorySeparatorChar);
            var product = new WindyDataFormat().Read(Path.Combine(backupRoot, relative), out bool parsed);
            Assert.True(parsed);
            var source = product.RawResolutionProducts.Single();
            var actual = productCode == "092" ? speed : direction;
            Assert.Equal(source.PPIArray.GetLength(0), actual.GetLength(0));
            Assert.Equal(source.PPIArray.GetLength(1), actual.GetLength(1));
            Assert.Equal(source.PpiXResolution, received.PpiGridXResolution);
            Assert.Equal(source.PpiYResolution, received.PpiGridYResolution);
            for (var x = 0; x < actual.GetLength(0); x++)
            for (var y = 0; y < actual.GetLength(1); y++)
            {
                var expected = Convert.ToDouble(source.PPIArray[x, y]);
                if (expected == 999 || expected == -9999 || !double.IsFinite(expected)) expected = double.NaN;
                Assert.Equal(expected, actual[x, y]);
            }
            var valid = actual.Cast<double>().Count(double.IsFinite);
            Assert.True(valid > 0);
            output.WriteLine($"{processId} / {productCode}: {actual.GetLength(0)}x{actual.GetLength(1)}, "
                + $"valid={valid}, resolution={received.PpiGridXResolution}x{received.PpiGridYResolution} m; every cell verified.");
        }
        var vectorCells = 0;
        for (var x = 0; x < speed.GetLength(0); x++)
        for (var y = 0; y < speed.GetLength(1); y++)
            if (double.IsFinite(speed[x, y]) && speed[x, y] > 0 && double.IsFinite(direction[x, y]))
                vectorCells++;
        Assert.True(vectorCells > 0, "PPI 092/093 栅格没有可配对绘制的风速、风向单元。" );
        output.WriteLine($"paired vector cells={vectorCells}");
    }

    // Enforce read-only at every connection used by the real repository.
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
