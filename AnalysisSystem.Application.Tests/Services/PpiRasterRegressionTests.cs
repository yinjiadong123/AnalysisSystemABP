using AlgorithmEx;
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
using WindyDataStandardFormatLib;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public sealed class PpiRasterRegressionTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ppi-regression-" + Guid.NewGuid().ToString("N"));

    public PpiRasterRegressionTests() => Directory.CreateDirectory(_directory);

    [Theory]
    [InlineData(92)]
    [InlineData(93)]
    public void Raster_parser_preserves_every_cell_including_missing_last_row(int code)
    {
        var path = WriteRaster("20260907160043", code, new float[] { 1, 2, 3, float.NaN, float.NaN, float.NaN });
        var product = new WindyDataFormat().Read(path, out var success);
        Assert.True(success);
        Assert.NotNull(product);
        var raster = product.RawResolutionProducts.Single().PPIArray;
        var flat = code == 92 ? product.HorizontalSpeed : product.HorizontalDirection;
        Assert.Equal(6, flat.Length);
        for (var x = 0; x < 2; x++)
        for (var y = 0; y < 3; y++)
        {
            Assert.NotNull(flat[x * 3 + y]);
            Assert.Equal(Convert.ToDouble(raster[x, y]), Convert.ToDouble(flat[x * 3 + y]));
        }
        Assert.Equal(1d, Convert.ToDouble(flat[0]));
    }

    [Fact]
    public async Task Ppi_products_seconds_apart_are_not_thinned_or_misclassified_by_date()
    {
        // The timestamp contains 092 too: searching the entire filename for 092 confuses 093 with 092.
        var stamp = "20260920160043";
        var start = new DateTime(2026, 9, 21, 0, 0, 43);
        var task = MakeTask(start,
            Raw(WriteRaster(stamp, 92, new float[] { 1, 2, 3, 4, 5, 6 }), start),
            Raw(WriteRaster(stamp, 93, new float[] { 10, 20, 30, 40, 50, 60 }), start.AddSeconds(1)));
        var dto = await ReadTask(task);
        Assert.NotNull(dto.HorizontalSpeed);
        Assert.NotNull(dto.HorizontalDirection);
        Assert.Equal(6, dto.HorizontalDirection.Length);
        Assert.Equal(60d, Convert.ToDouble(dto.HorizontalDirection[5]));
        Assert.Empty(dto.HorizontalSpeedSeries); // Cartesian PPI rows must not become height profiles.
        Assert.Empty(dto.HorizontalDirectionSeries);
    }

    [Fact]
    public async Task Newest_scan_does_not_reuse_direction_from_an_older_scan()
    {
        var start = new DateTime(2026, 9, 8, 0, 0, 43);
        var task = MakeTask(start,
            Raw(WriteRaster("20260907160043", 92, new float[] { 1, 2, 3, 4, 5, 6 }), start),
            Raw(WriteRaster("20260907160043", 93, new float[] { 10, 20, 30, 40, 50, 60 }), start),
            Raw(WriteRaster("20260907160149", 92, new float[] { 7, 8, 9, 10, 11, 12 }), start.AddSeconds(66)));
        var dto = await ReadTask(task);
        Assert.NotNull(dto.HorizontalSpeed);
        Assert.Equal(7d, Convert.ToDouble(dto.HorizontalSpeed[0]));
        Assert.Null(dto.HorizontalDirection);
    }

    private async Task<WindyDetectionTaskDto> ReadTask(WindyDetectionTask task)
    {
        var repository = new Mock<IDetectionTaskRepository<WindyDetectionTask>>();
        repository.Setup(r => r.GetTaskByProcessIdAsync(task.ProcessId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), true))
            .ReturnsAsync(task);
        var configuration = new Mock<IConfigurationService>();
        configuration.Setup(c => c.GetAppSettingsAsync()).ReturnsAsync(new AppSettings
        {
            FilePaths = new FilePathSettings { RawDataBackupDirectory = _directory }
        });
        var mapper = new MapperConfiguration(c => c.AddProfile<WindyDetectionTaskProfile>()).CreateMapper();
        var service = new WindyDetectionTaskAppService(configuration.Object, repository.Object,
            Mock.Of<IAlgorithmService<WindyDetectionTask>>(), Mock.Of<IDetectionTaskRepository<WindyDeviceStatus>>(),
            NullLogger<WindyDetectionTaskAppService>.Instance, mapper);
        return (WindyDetectionTaskDto)await service.GetTaskDataByTaskIdAsync(task.ProcessId, includeProcessedDatas: true);
    }

    private static WindyDetectionTask MakeTask(DateTime start, params WindyRawData[] raws) =>
        new("test-ppi", "PPI", start, start.AddMinutes(2), 0, 360, 1) { WindyRawDatas = raws };

    private static WindyRawData Raw(string path, DateTime time) => new()
    {
        process_id = "test-ppi", lidar_code = "test", detect_time = time,
        data_path = Path.GetFileName(path), source_type = 0
    };

    private string WriteRaster(string stamp, int code, float[] values)
    {
        var path = Path.Combine(_directory, $"Z_RADR_I_Iiiii_{stamp}_P_CDWL_MR_{code:000}.BIN");
        using var stream = new FileStream(path, FileMode.Create);
        using var writer = new BinaryWriter(stream);
        writer.Write(new byte[736 + values.Length * 4]);
        stream.Position = 7; writer.Write((byte)code);
        stream.Position = 320; writer.Write((byte)2); // PPI
        stream.Position = 333; writer.Write((byte)1); // one scan cut
        stream.Position = 544; writer.Write((byte)code);
        stream.Position = 672; writer.Write((byte)code);
        stream.Position = 681; writer.Write((byte)4); // float32, Scale=0
        stream.Position = 683; writer.Write((ushort)240);
        stream.Position = 685; writer.Write((ushort)120);
        stream.Position = 687; writer.Write((uint)2);
        stream.Position = 691; writer.Write((uint)3);
        stream.Position = 736;
        foreach (var value in values) writer.Write(value);
        return path;
    }

    public void Dispose() => Directory.Delete(_directory, recursive: true);
}
