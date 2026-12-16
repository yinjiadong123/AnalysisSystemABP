using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using System;
using System.IO;
using System.Text;

namespace AnalysisSystem.Application.Tests.BackgroundWorkers
{
    /// <summary>
    /// BackgroundWorker 测试辅助类
    /// 提供测试用临时目录、文件创建等
    /// </summary>
    public class BackgroundWorkerTestHelper : IDisposable
    {
        /// <summary>
        /// 测试用的临时工作目录
        /// </summary>
        public string TempDir { get; }

        public BackgroundWorkerTestHelper()
        {
            TempDir = Path.Combine(
                Path.GetTempPath(),
                "DataParseWorkerTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(TempDir);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(TempDir))
                    Directory.Delete(TempDir, recursive: true);
            }
            catch { /* 忽略清理失败 */ }
        }

        /// <summary>
        /// 创建一个雷达数据文件名（基于指定时间）
        /// </summary>
        public string CreateRadarFileName(DateTime time, LIDARTYPE radarType, string prefix = "data", string extension = ".csv")
        {
            switch (radarType)
            {
                case LIDARTYPE.Windy:
                    // Windy 格式：prefix_B_P_YYYYMMDD_HHMMSS[_xxx].dat
                    return Path.Combine(TempDir,
                        $"{prefix}_B_P_{time:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 3)}{extension}");

                case LIDARTYPE.MPL:
                case LIDARTYPE.VIS:
                    // MPL/VIS 格式：prefix.YYYYMMDDHHmmss.extension
                    return Path.Combine(TempDir,
                        $"{prefix}.{time:yyyyMMddHHmmss}{extension}");

                default:
                    return Path.Combine(TempDir,
                        $"{prefix}_{time:yyyyMMddHHmmss}{extension}");
            }
        }

        /// <summary>
        /// 创建测试用文件并设置文件创建时间
        /// </summary>
        public string CreateTestFile(string fileName, DateTime creationTime, string content = "test data")
        {
            var directory = Path.GetDirectoryName(fileName)!;
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(fileName, content, Encoding.UTF8);
            File.SetCreationTime(fileName, creationTime);
            File.SetLastWriteTime(fileName, creationTime);
            return fileName;
        }

        /// <summary>
        /// 创建测试用 AppSettings
        /// </summary>
        public AppSettings CreateAppSettings(
            LIDARTYPE radarType = LIDARTYPE.Windy,
            string? monitorDir = null,
            string? backupDir = null,
            DateTime lastAnalysisTime = default,
            int intervalTime = 30,
            bool isStartup = true)
        {
            return new AppSettings
            {
                FilePaths = new FilePathSettings
                {
                    RadarType = radarType,
                    RawDataDirectory = monitorDir ?? TempDir,
                    RawDataBackupDirectory = backupDir ?? TempDir,
                    FileType = "*.dat",
                    LastAnalysisTime = lastAnalysisTime,
                    IntervalTime = intervalTime,
                    IsStartup = isStartup
                }
            };
        }
    }
}