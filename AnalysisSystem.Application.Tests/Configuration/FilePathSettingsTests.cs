using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using FluentAssertions;
using Xunit;

namespace AnalysisSystem.Application.Tests.Configuration
{
    /// <summary>
    /// P0 测试 - FilePathSettings 配置验证
    /// 验证配置默认值、必填项、字段映射
    /// </summary>
    public class FilePathSettingsTests
    {
        [Fact]
        public void Default_ShouldHaveEmptyPaths()
        {
            // Act
            var settings = new FilePathSettings();

            // Assert
            settings.RawDataDirectory.Should().Be(string.Empty);
            settings.RawDataBackupDirectory.Should().Be(string.Empty);
            settings.FileType.Should().Be("*.*");
        }

        [Fact]
        public void Default_RadarTypeShouldBeWindy()
        {
            // Act
            var settings = new FilePathSettings();

            // Assert - 默认 RadarType = LIDARTYPE.Windy
            settings.RadarType.Should().Be(LIDARTYPE.Windy);
        }

        [Fact]
        public void Default_IntervalTimeShouldBe30()
        {
            // Act
            var settings = new FilePathSettings();

            // Assert
            settings.IntervalTime.Should().Be(30);
        }

        [Fact]
        public void Default_IsStartupShouldBeTrue()
        {
            // Act
            var settings = new FilePathSettings();

            // Assert
            settings.IsStartup.Should().BeTrue();
        }

        [Fact]
        public void Default_LastAnalysisTimeShouldBeMinValue()
        {
            // Act
            var settings = new FilePathSettings();

            // Assert
            settings.LastAnalysisTime.Should().Be(DateTime.MinValue);
        }

        [Fact]
        public void SetProperties_ShouldPersistValues()
        {
            // Act
            var settings = new FilePathSettings
            {
                RawDataDirectory = @"E:\LidarData\data",
                RawDataBackupDirectory = @"E:\LidarData\bak",
                RadarType = LIDARTYPE.Windy,
                IntervalTime = 30,
                IsStartup = true,
                FileType = "*.csv",
                LastAnalysisTime = new DateTime(2025, 12, 9, 10, 56, 58)
            };

            // Assert
            settings.RawDataDirectory.Should().Be(@"E:\LidarData\data");
            settings.RawDataBackupDirectory.Should().Be(@"E:\LidarData\bak");
            settings.RadarType.Should().Be(LIDARTYPE.Windy);
            settings.IntervalTime.Should().Be(30);
            settings.IsStartup.Should().BeTrue();
            settings.FileType.Should().Be("*.csv");
            settings.LastAnalysisTime.Should().Be(new DateTime(2025, 12, 9, 10, 56, 58));
        }

        [Theory]
        [InlineData(@"E:\LidarData\data")]
        [InlineData(@"E:\LidarData\测风雷达\data")]  // 中文路径
        [InlineData(@"D:\radar\raw")]
        [InlineData(@"\\server\share\data")]  // 网络路径
        public void Should_AcceptVariousDirectoryFormats(string directory)
        {
            // Act
            var settings = new FilePathSettings { RawDataDirectory = directory };

            // Assert
            settings.RawDataDirectory.Should().Be(directory);
        }

        [Theory]
        [InlineData(LIDARTYPE.Windy)]
        [InlineData(LIDARTYPE.MPL)]
        [InlineData(LIDARTYPE.AGHJ)]
        [InlineData(LIDARTYPE.HPL)]
        [InlineData(LIDARTYPE.O3)]
        [InlineData(LIDARTYPE.O3_2)]
        [InlineData(LIDARTYPE.VIS)]
        [InlineData(LIDARTYPE.Flux)]
        [InlineData(LIDARTYPE.Multi)]
        public void RadarType_ShouldAcceptValidLidarTypes(LIDARTYPE type)
        {
            // Act
            var settings = new FilePathSettings { RadarType = type };

            // Assert
            settings.RadarType.Should().Be(type);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(30)]
        [InlineData(60)]
        [InlineData(3600)]
        public void IntervalTime_ShouldAcceptPositiveValues(int interval)
        {
            // Act
            var settings = new FilePathSettings { IntervalTime = interval };

            // Assert
            settings.IntervalTime.Should().Be(interval);
        }

        [Fact]
        public void FileType_ShouldAcceptWildcards()
        {
            // Act & Assert
            new FilePathSettings { FileType = "*.*" }.FileType.Should().Be("*.*");
            new FilePathSettings { FileType = "*.csv" }.FileType.Should().Be("*.csv");
            new FilePathSettings { FileType = "*.dat" }.FileType.Should().Be("*.dat");
            new FilePathSettings { FileType = "data_*.csv" }.FileType.Should().Be("data_*.csv");
        }

        [Fact]
        public void IsStartup_ToggleTrueFalse_ShouldWork()
        {
            // Act
            var settings = new FilePathSettings();

            // Assert
            settings.IsStartup.Should().BeTrue();

            settings.IsStartup = false;
            settings.IsStartup.Should().BeFalse();

            settings.IsStartup = true;
            settings.IsStartup.Should().BeTrue();
        }
    }
}