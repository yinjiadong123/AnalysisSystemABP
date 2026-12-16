using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AnalysisSystem.Application.Tests.Utilities
{
    /// <summary>
    /// 公共 Mock 辅助工具
    /// </summary>
    public static class MockHelpers
    {
        /// <summary>
        /// 创建 Logger Mock
        /// </summary>
        public static Mock<ILogger<T>> CreateLoggerMock<T>()
        {
            return new Mock<ILogger<T>>();
        }

        /// <summary>
        /// 创建临时目录（测试结束后自动删除）
        /// </summary>
        public static string CreateTempDirectory()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "AnalysisSystemTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            return tempDir;
        }

        /// <summary>
        /// 创建临时配置文件
        /// </summary>
        public static string CreateTempJsonFile(string content)
        {
            var tempFile = Path.Combine(Path.GetTempPath(), "AnalysisSystemTests_" + Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(tempFile, content, Encoding.UTF8);
            return tempFile;
        }
    }
}