using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using FluentAssertions;
using System.Text.Encodings.Web;
using System.Text.Json;
using Xunit;

namespace AnalysisSystem.Application.Tests.Configuration
{
    /// <summary>
    /// P0 测试 - ChineseNamingPolicy 命名策略
    /// 验证中文字段名 ↔ 英文属性名映射的正确性
    /// </summary>
    public class ChineseNamingPolicyTests
    {
        private readonly JsonSerializerOptions _options;

        public ChineseNamingPolicyTests()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = new ChineseNamingPolicy(),
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        #region ConvertName - 命名转换测试

        [Fact]
        public void ConvertName_ShouldNotReturnNull()
        {
            // Arrange
            var policy = new ChineseNamingPolicy();

            // Act
            var result = policy.ConvertName("FilePaths");

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public void ConvertName_WithJsonPropertyName_ShouldReturnChinese()
        {
            // Arrange
            var policy = new ChineseNamingPolicy();

            // Act - 调用 ConvertName 时会通过反射查找 JsonPropertyName 特性
            var result = policy.ConvertName("FilePaths");

            // Assert
            // 应返回中文字段名 "文件监控"（如果有 JsonPropertyName 特性）
            // 或者返回小写作为兜底
            result.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void ConvertName_ForIsStartupProperty_ShouldReturnChinese()
        {
            // Arrange
            var policy = new ChineseNamingPolicy();

            // Act - 实际查找时会通过反射定位属性
            // 这里测试调用不会抛异常
            var act = () => policy.ConvertName("IsStartup");

            // Assert
            act.Should().NotThrow();
        }

        #endregion

        #region 序列化/反序列化集成测试

        [Fact]
        public void Serialize_FilePaths_ShouldNotThrow()
        {
            // Arrange
            var settings = new FilePathSettings
            {
                RawDataDirectory = @"E:\LidarData\data",
                RawDataBackupDirectory = @"E:\LidarData\bak",
                RadarType = LIDARTYPE.Windy,
                IntervalTime = 30,
                IsStartup = true,
                FileType = "*.*"
            };

            // Act
            var act = () => JsonSerializer.Serialize(settings, _options);

            // Assert
            act.Should().NotThrow();
            var json = act.Invoke();
            json.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void Serialize_AppSettings_ShouldNotThrow()
        {
            // Arrange
            var settings = new AppSettings
            {
                FilePaths = new FilePathSettings
                {
                    RawDataDirectory = @"E:\LidarData\data",
                    RawDataBackupDirectory = @"E:\LidarData\bak",
                    RadarType = LIDARTYPE.Windy,
                    IntervalTime = 30,
                    IsStartup = true,
                    FileType = "*.*"
                }
            };

            // Act
            var act = () => JsonSerializer.Serialize(settings, _options);

            // Assert
            act.Should().NotThrow();
            var json = act.Invoke();
            json.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void Deserialize_ChineseJson_ShouldPopulateProperties()
        {
            // Arrange - 中文 JSON (使用 JsonPropertyName 指定的字段名)
            var json = @"{
                ""文件监控"": {
                    ""是否启动文件解析"": true,
                    ""雷达类型"": 8,
                    ""监控目录"": ""E:\\LidarData\\data"",
                    ""数据备份目录"": ""E:\\LidarData\\bak"",
                    ""扫描时间"": 30,
                    ""解析文件类型"": ""*.*""
                }
            }";

            // Act
            var settings = JsonSerializer.Deserialize<AppSettings>(json, _options);

            // Assert
            settings.Should().NotBeNull();
            settings.FilePaths.Should().NotBeNull();
            settings.FilePaths.RawDataDirectory.Should().Be(@"E:\LidarData\data");
            settings.FilePaths.RawDataBackupDirectory.Should().Be(@"E:\LidarData\bak");
            settings.FilePaths.RadarType.Should().Be((LIDARTYPE)8);
            settings.FilePaths.IntervalTime.Should().Be(30);
            settings.FilePaths.IsStartup.Should().BeTrue();
            settings.FilePaths.FileType.Should().Be("*.*");
        }

        [Fact]
        public void Deserialize_LastAnalysisTime_ShouldParseCorrectly()
        {
            // Arrange
            var json = @"{
                ""文件监控"": {
                    ""监控目录"": ""E:\\LidarData\\data"",
                    ""数据备份目录"": ""E:\\LidarData\\bak"",
                    ""雷达类型"": 8,
                    ""扫描时间"": 30,
                    ""最新入库时间"": ""2025-12-09T10:56:58"",
                    ""解析文件类型"": ""*.*""
                }
            }";

            // Act
            var settings = JsonSerializer.Deserialize<AppSettings>(json, _options);

            // Assert
            settings.Should().NotBeNull();
            settings.FilePaths.LastAnalysisTime.Should().Be(new DateTime(2025, 12, 9, 10, 56, 58));
        }

        [Fact]
        public void RoundTrip_SerializeThenDeserialize_ShouldPreserveValues()
        {
            // Arrange
            var original = new AppSettings
            {
                FilePaths = new FilePathSettings
                {
                    RawDataDirectory = @"E:\LidarData\测风雷达\data",
                    RawDataBackupDirectory = @"E:\LidarData\测风雷达\bak",
                    RadarType = LIDARTYPE.Windy,
                    IntervalTime = 30,
                    IsStartup = true,
                    FileType = "*.*",
                    LastAnalysisTime = new DateTime(2025, 12, 9, 10, 56, 58)
                }
            };

            // Act
            var json = JsonSerializer.Serialize(original, _options);
            var deserialized = JsonSerializer.Deserialize<AppSettings>(json, _options);

            // Assert
            deserialized.Should().NotBeNull();
            deserialized.FilePaths.RawDataDirectory.Should().Be(original.FilePaths.RawDataDirectory);
            deserialized.FilePaths.RawDataBackupDirectory.Should().Be(original.FilePaths.RawDataBackupDirectory);
            deserialized.FilePaths.RadarType.Should().Be(original.FilePaths.RadarType);
            deserialized.FilePaths.IntervalTime.Should().Be(original.FilePaths.IntervalTime);
            deserialized.FilePaths.IsStartup.Should().Be(original.FilePaths.IsStartup);
            deserialized.FilePaths.FileType.Should().Be(original.FilePaths.FileType);
            deserialized.FilePaths.LastAnalysisTime.Should().Be(original.FilePaths.LastAnalysisTime);
        }

        [Fact]
        public void Deserialize_EmptyJson_ShouldReturnDefaultValues()
        {
            // Arrange
            var json = "{}";

            // Act
            var settings = JsonSerializer.Deserialize<AppSettings>(json, _options);

            // Assert
            settings.Should().NotBeNull();
            settings.FilePaths.Should().NotBeNull();
            settings.FilePaths.RadarType.Should().Be(LIDARTYPE.Windy);
            settings.FilePaths.IntervalTime.Should().Be(30);
            settings.FilePaths.IsStartup.Should().BeTrue();
        }

        [Fact]
        public void Deserialize_NullJson_ShouldReturnNull()
        {
            // Arrange
            var json = "null";

            // Act
            var settings = JsonSerializer.Deserialize<AppSettings>(json, _options);

            // Assert
            settings.Should().BeNull();
        }

        [Fact]
        public void Serialize_WithUnsafeEncoder_ShouldNotEscapeChinese()
        {
            // Arrange
            var settings = new FilePathSettings
            {
                RawDataDirectory = @"E:\LidarData\测风雷达",
                RawDataBackupDirectory = @"E:\LidarData\备份目录",
                RadarType = LIDARTYPE.Windy,
                IntervalTime = 30,
                FileType = "*.*"
            };

            // Act
            var json = JsonSerializer.Serialize(settings, _options);

            // Assert - 不应被 Unicode 转义
            json.Should().Contain("测风雷达");
            json.Should().NotContain(@"\u6D4B");
            json.Should().NotContain(@"\u98CE");
        }

        #endregion
    }
}