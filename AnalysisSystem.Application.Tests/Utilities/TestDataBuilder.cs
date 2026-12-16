using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;

namespace AnalysisSystem.Application.Tests.Utilities
{
    /// <summary>
    /// 测试数据构造器
    /// </summary>
    public static class TestDataBuilder
    {
        /// <summary>
        /// 创建有效的中文 JSON 配置文件内容
        /// 注意：传入的 monitorDir/backupDir 应为 C# 字符串，内部会自动转义为 JSON 格式
        /// </summary>
        public static string CreateValidChineseJson(
            string monitorDir = @"E:\LidarData\data",
            string backupDir = @"E:\LidarData\bak",
            LIDARTYPE radarType = LIDARTYPE.Windy,
            int intervalTime = 30,
            bool isStartup = true,
            string fileType = "*.*")
        {
            // JSON 中反斜杠需要转义为 \\
            var jsonMonitorDir = monitorDir.Replace(@"\", @"\\");
            var jsonBackupDir = backupDir.Replace(@"\", @"\\");

            return $@"{{
  ""文件监控"": {{
    ""是否启动文件解析"": {isStartup.ToString().ToLower()},
    ""雷达类型"": {(int)radarType},
    ""监控目录"": ""{jsonMonitorDir}"",
    ""数据备份目录"": ""{jsonBackupDir}"",
    ""扫描时间"": {intervalTime},
    ""最新入库时间"": ""2025-12-09T10:56:58"",
    ""解析文件类型"": ""{fileType}""
  }}
}}";
        }

        /// <summary>
        /// 创建空的 JSON
        /// </summary>
        public static string CreateEmptyJson() => "{}";

        /// <summary>
        /// 创建无效的 JSON（缺少右括号）
        /// </summary>
        public static string CreateInvalidJson() => "{ \"文件监控\": { ";

        /// <summary>
        /// 创建 AppSettings 测试实例
        /// </summary>
        public static AppSettings CreateAppSettings(
            string monitorDir = @"E:\LidarData\data",
            string backupDir = @"E:\LidarData\bak",
            LIDARTYPE radarType = LIDARTYPE.Windy,
            int intervalTime = 30)
        {
            return new AppSettings
            {
                FilePaths = new FilePathSettings
                {
                    IsStartup = true,
                    RadarType = radarType,
                    RawDataDirectory = monitorDir,
                    RawDataBackupDirectory = backupDir,
                    IntervalTime = intervalTime,
                    FileType = "*.*",
                    LastAnalysisTime = DateTime.MinValue
                }
            };
        }

        /// <summary>
        /// 创建一个真实的 IConfiguration（基于内存字典）
        /// </summary>
        public static IConfiguration CreateConfiguration(Dictionary<string, string> values = null)
        {
            var builder = new ConfigurationBuilder();
            if (values != null && values.Count > 0)
            {
                builder.AddInMemoryCollection(values);
            }
            return builder.Build();
        }

        /// <summary>
        /// 创建 FilePathSettings 测试实例
        /// </summary>
        public static FilePathSettings CreateFilePathSettings(
            string monitorDir = @"E:\LidarData\data",
            string backupDir = @"E:\LidarData\bak",
            LIDARTYPE radarType = LIDARTYPE.Windy)
        {
            return new FilePathSettings
            {
                IsStartup = true,
                RadarType = radarType,
                RawDataDirectory = monitorDir,
                RawDataBackupDirectory = backupDir,
                IntervalTime = 30,
                FileType = "*.*"
            };
        }

        /// <summary>
        /// 创建临时 JSON 文件路径
        /// </summary>
        public static string CreateTempJsonFilePath()
        {
            return Path.Combine(
                Path.GetTempPath(),
                $"AnalysisSystemTests_{Guid.NewGuid():N}.json");
        }

        /// <summary>
        /// 删除临时文件（如果存在）
        /// </summary>
        public static void DeleteTempFile(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch { /* 忽略清理失败 */ }
        }
    }
}