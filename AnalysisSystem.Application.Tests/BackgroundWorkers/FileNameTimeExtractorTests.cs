using AlgorithmEx.Model;
using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.Application.Tests.Utilities;
using FluentAssertions;
using System;
using System.IO;
using System.Linq;
using Xunit;

namespace AnalysisSystem.Application.Tests.BackgroundWorkers
{
    /// <summary>
    /// 文件名时间提取器单元测试
    /// 验证 Windy、MPL、VIS 等雷达类型文件名时间解析的正确性
    /// </summary>
    public class FileNameTimeExtractorTests : IDisposable
    {
        private readonly BackgroundWorkerTestHelper _helper;

        public FileNameTimeExtractorTests()
        {
            _helper = new BackgroundWorkerTestHelper();
        }

        public void Dispose()
        {
            _helper.Dispose();
        }

        #region Windy 文件名时间解析

        [Fact]
        public void ExtractTime_WindyFileName_ShouldReturnCorrectTime()
        {
            // Arrange - Windy 文件名格式
            var fileName = @"D:\data\radar_B_P_20251209_105658_001.dat";
            var expected = new DateTime(2025, 12, 9, 10, 56, 58);

            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void ExtractTime_WindyFileName_WithFullPath_ShouldReturnCorrectTime()
        {
            // Arrange
            var fileName = @"C:\LidarData\测风雷达\data_B_P_20251210_143022_999.csv";

            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(new DateTime(2025, 12, 10, 14, 30, 22));
        }

        [Theory]
        [InlineData("data_B_P_20251209_105658_001.dat", 2025, 12, 9, 10, 56, 58)]
        [InlineData("radar_B_P_20240101_000000_000.dat", 2024, 1, 1, 0, 0, 0)]
        [InlineData("test_B_P_20251231_235959_999.dat", 2025, 12, 31, 23, 59, 59)]
        public void ExtractTime_WindyVariousNames_ShouldReturnCorrectTime(
            string fileName, int year, int month, int day, int hour, int minute, int second)
        {
            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(new DateTime(year, month, day, hour, minute, second));
        }

        #endregion

        #region MPL 文件名时间解析

        [Fact]
        public void ExtractTime_MplFileName_ShouldReturnCorrectTime()
        {
            // Arrange - MPL 文件名格式: prefix.YYYYMMDDHHmmss.ext
            var fileName = "data.20251209105658.csv";

            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.MPL);

            // Assert
            result.Should().Be(new DateTime(2025, 12, 9, 10, 56, 58));
        }

        [Fact]
        public void ExtractTime_MplFileName_WithFullPath_ShouldReturnCorrectTime()
        {
            // Arrange
            var fileName = @"E:\MPLData\radar.20251210143022.dat";

            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.MPL);

            // Assert
            result.Should().Be(new DateTime(2025, 12, 10, 14, 30, 22));
        }

        [Theory]
        [InlineData("data.20251209105658.csv", 2025, 12, 9, 10, 56, 58)]
        [InlineData("test.20240101000000.dat", 2024, 1, 1, 0, 0, 0)]
        [InlineData("radar.20251231235959.dat", 2025, 12, 31, 23, 59, 59)]
        public void ExtractTime_MplVariousNames_ShouldReturnCorrectTime(
            string fileName, int year, int month, int day, int hour, int minute, int second)
        {
            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.MPL);

            // Assert
            result.Should().Be(new DateTime(year, month, day, hour, minute, second));
        }

        #endregion

        #region VIS 文件名时间解析

        [Fact]
        public void ExtractTime_VisFileName_ShouldReturnCorrectTime()
        {
            // Arrange - VIS 与 MPL 格式相同
            var fileName = "vis.20251209105658.csv";

            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.VIS);

            // Assert
            result.Should().Be(new DateTime(2025, 12, 9, 10, 56, 58));
        }

        #endregion

        #region 边界情况

        [Fact]
        public void ExtractTime_NullFileName_ShouldReturnMinValue()
        {
            // Act
            var result = FileNameTimeExtractor.ExtractTime(null!, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(FileNameTimeExtractor.InvalidTime);
        }

        [Fact]
        public void ExtractTime_EmptyFileName_ShouldReturnMinValue()
        {
            // Act
            var result = FileNameTimeExtractor.ExtractTime(string.Empty, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(FileNameTimeExtractor.InvalidTime);
        }

        [Fact]
        public void ExtractTime_InvalidFormat_ShouldReturnMinValue()
        {
            // Arrange
            var invalidFileName = "this_is_not_a_valid_filename.dat";

            // Act
            var result = FileNameTimeExtractor.ExtractTime(invalidFileName, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(FileNameTimeExtractor.InvalidTime);
        }

        [Fact]
        public void ExtractTime_TooShortWindyName_ShouldReturnMinValue()
        {
            // Arrange - 段数不足
            var fileName = "data_B_P.csv";

            // Act
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.Windy);

            // Assert
            result.Should().Be(FileNameTimeExtractor.InvalidTime);
        }

        [Fact]
        public void ExtractTime_UnsupportedRadarType_ShouldReturnMinValue()
        {
            // Arrange
            var fileName = "data_B_P_20251209_105658_001.dat";

            // Act - HPL 不支持
            var result = FileNameTimeExtractor.ExtractTime(fileName, LIDARTYPE.HPL);

            // Assert
            result.Should().Be(FileNameTimeExtractor.InvalidTime);
        }

        #endregion

        #region FindHistoryFiles - 文件查找

        [Fact]
        public void FindHistoryFiles_NonExistingDirectory_ShouldReturnEmpty()
        {
            // Arrange
            var nonExistingPath = Path.Combine(_helper.TempDir, "NonExisting");

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                nonExistingPath, "*.dat", LIDARTYPE.Windy,
                DateTime.MinValue, DateTime.MaxValue, DateTime.Now);

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public void FindHistoryFiles_DirectoryCreationTimeBeforeLastTime_ShouldReturnEmpty()
        {
            // Arrange
            var dirPath = Path.Combine(_helper.TempDir, "oldDir");
            Directory.CreateDirectory(dirPath);
            var oldCreationTime = new DateTime(2020, 1, 1);
            Directory.SetCreationTime(dirPath, oldCreationTime);

            var lastTime = new DateTime(2025, 1, 1);

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                dirPath, "*.dat", LIDARTYPE.Windy,
                lastTime, DateTime.MaxValue, oldCreationTime);

            // Assert
            result.Should().BeEmpty("目录创建时间早于最后分析时间");
        }

        [Fact]
        public void FindHistoryFiles_DirectoryCreationTimeAfterEndTime_ShouldReturnEmpty()
        {
            // Arrange
            var dirPath = Path.Combine(_helper.TempDir, "futureDir");
            Directory.CreateDirectory(dirPath);
            var futureTime = new DateTime(2099, 1, 1);
            Directory.SetCreationTime(dirPath, futureTime);

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                dirPath, "*.dat", LIDARTYPE.Windy,
                DateTime.MinValue, new DateTime(2030, 1, 1), futureTime);

            // Assert
            result.Should().BeEmpty("目录创建时间晚于结束时间");
        }

        [Fact]
        public void FindHistoryFiles_FilesInRange_ShouldReturnMatchedFiles()
        {
            // Arrange
            var dirPath = Path.Combine(_helper.TempDir, "validDir");
            Directory.CreateDirectory(dirPath);
            // 目录创建时间必须在 lastTime 之后、endTime 之前
            Directory.SetCreationTime(dirPath, new DateTime(2025, 12, 2));

            var lastTime = new DateTime(2025, 12, 1, 0, 0, 0);
            var endTime = new DateTime(2025, 12, 31, 23, 59, 59);

            // 创建时间范围内的文件
            _helper.CreateTestFile(
                Path.Combine(dirPath, "data_B_P_20251210_120000_001.dat"),
                new DateTime(2025, 12, 10, 12, 0, 0));

            _helper.CreateTestFile(
                Path.Combine(dirPath, "data_B_P_20251215_180000_002.dat"),
                new DateTime(2025, 12, 15, 18, 0, 0));

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                dirPath, "*.dat", LIDARTYPE.Windy,
                lastTime, endTime, new DateTime(2025, 12, 2));

            // Assert
            result.Should().HaveCount(2, "时间范围内应有 2 个文件");
        }

        [Fact]
        public void FindHistoryFiles_FilesOutOfRange_ShouldBeFiltered()
        {
            // Arrange
            var dirPath = Path.Combine(_helper.TempDir, "mixedDir");
            Directory.CreateDirectory(dirPath);
            Directory.SetCreationTime(dirPath, new DateTime(2025, 12, 2));

            var lastTime = new DateTime(2025, 12, 1, 0, 0, 0);
            var endTime = new DateTime(2025, 12, 31, 23, 59, 59);

            // 在范围内
            _helper.CreateTestFile(
                Path.Combine(dirPath, "data_B_P_20251210_120000_in.dat"),
                new DateTime(2025, 12, 10, 12, 0, 0));

            // 早于 lastTime（文件名中时间在 2025 年 12 月 1 日之前）
            _helper.CreateTestFile(
                Path.Combine(dirPath, "data_B_P_20251101_120000_old.dat"),
                new DateTime(2025, 11, 1, 12, 0, 0));

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                dirPath, "*.dat", LIDARTYPE.Windy,
                lastTime, endTime, new DateTime(2025, 12, 2));

            // Assert
            result.Should().HaveCount(1, "只有 in 范围内的文件应被返回");
            result[0].Should().EndWith("in.dat");
        }

        [Fact]
        public void FindHistoryFiles_NoMatchingFiles_ShouldReturnEmpty()
        {
            // Arrange
            var dirPath = Path.Combine(_helper.TempDir, "emptyDir");
            Directory.CreateDirectory(dirPath);
            Directory.SetCreationTime(dirPath, new DateTime(2025, 12, 1));

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                dirPath, "*.dat", LIDARTYPE.Windy,
                DateTime.MinValue, DateTime.MaxValue, new DateTime(2025, 12, 1));

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public void FindHistoryFiles_InvalidFileNameTime_ShouldBeFiltered()
        {
            // Arrange
            var dirPath = Path.Combine(_helper.TempDir, "invalidNameDir");
            Directory.CreateDirectory(dirPath);
            Directory.SetCreationTime(dirPath, new DateTime(2025, 12, 1));

            // 创建文件名格式无效的文件
            _helper.CreateTestFile(
                Path.Combine(dirPath, "invalid_file_name.dat"),
                new DateTime(2025, 12, 10, 12, 0, 0));

            // Act
            var result = FileNameTimeExtractor.FindHistoryFiles(
                dirPath, "*.dat", LIDARTYPE.Windy,
                new DateTime(2025, 12, 1), new DateTime(2025, 12, 31),
                new DateTime(2025, 12, 1));

            // Assert
            result.Should().BeEmpty("文件名时间解析失败的文件应被过滤");
        }

        #endregion
    }
}