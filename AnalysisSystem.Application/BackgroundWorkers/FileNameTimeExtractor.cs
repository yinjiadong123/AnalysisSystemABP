using AlgorithmEx.Model;
using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace AnalysisSystem.Application.BackgroundWorkers
{
    /// <summary>
    /// 从雷达数据文件名中提取时间戳
    /// 支持 Windy、MPL、VIS 等不同雷达类型
    /// </summary>
    public static class FileNameTimeExtractor
    {
        /// <summary>
        /// 解析失败时返回的默认值
        /// </summary>
        public static readonly DateTime InvalidTime = DateTime.MinValue;

        /// <summary>
        /// 从文件名中提取时间
        /// </summary>
        /// <param name="filename">完整文件路径或仅文件名</param>
        /// <param name="radarType">雷达类型</param>
        /// <returns>解析出的时间，失败时返回 DateTime.MinValue</returns>
        public static DateTime ExtractTime(string filename, LIDARTYPE radarType)
        {
            try
            {
                if (string.IsNullOrEmpty(filename))
                    return InvalidTime;

                var timeString = Path.GetFileName(filename);

                switch (radarType)
                {
                    case LIDARTYPE.Windy:
                        return ExtractWindyTime(timeString);

                    case LIDARTYPE.MPL:
                    case LIDARTYPE.VIS:
                        return ExtractMplVisTime(timeString);

                    default:
                        return InvalidTime;
                }
            }
            catch
            {
                return InvalidTime;
            }
        }

        /// <summary>
        /// Windy 文件名格式：prefix_B_P_YYYYMMDD_HHMMSS_xxx.ext
        /// 例：data_B_P_20251209_105658_001.dat
        /// 时间需要拼接第 4 段（日期 8 位）+ 第 5 段（时间 6 位）= 14 位
        /// </summary>
        private static DateTime ExtractWindyTime(string fileName)
        {
            // split '_' 后拼接 parts[3] + parts[4]
            var parts = fileName.Split('_');
            if (parts.Length < 5)
                return InvalidTime;

            var timeString = parts[3] + parts[4];   // YYYYMMDD + HHMMSS = 14 位
            if (DateTime.TryParseExact(
                timeString,
                "yyyyMMddHHmmss",
                CultureInfo.CurrentCulture,
                DateTimeStyles.None,
                out var result))
            {
                return result;
            }
            return InvalidTime;
        }

        /// <summary>
        /// MPL/VIS 文件名格式：prefix.YYYYMMDDHHmmss.ext
        /// 例：data.20251209105658.dat
        /// 时间在第一个'.'之后，14 位连续数字
        /// </summary>
        private static DateTime ExtractMplVisTime(string fileName)
        {
            // 去除所有 '.' 后找到第一个 '2'，取 14 位
            var timeString = fileName.Replace(".", string.Empty);
            var indexOfTwo = timeString.IndexOf('2');
            if (indexOfTwo < 0)
                return InvalidTime;

            if (timeString.Length < indexOfTwo + 14)
                return InvalidTime;

            timeString = timeString.Substring(indexOfTwo, 14);

            if (DateTime.TryParseExact(
                timeString,
                "yyyyMMddHHmmss",
                CultureInfo.CurrentCulture,
                DateTimeStyles.None,
                out var result))
            {
                return result;
            }
            return InvalidTime;
        }

        /// <summary>
        /// 查找指定目录及其子目录下，符合条件的文件
        /// </summary>
        public static string[] FindHistoryFiles(
            string rootPath,
            string regex,
            LIDARTYPE radarType,
            DateTime lastTime,
            DateTime endTime,
            DateTime directoryCreationTime)
        {
            // 目录创建时间早于 lastTime 或晚于 endTime → 跳过
            if (directoryCreationTime <= lastTime || directoryCreationTime > endTime)
                return Array.Empty<string>();

            if (!Directory.Exists(rootPath))
                return Array.Empty<string>();

            var files = Directory.GetFiles(rootPath, regex)
                .Select(f => new { Path = f, Time = ExtractTime(f, radarType) })
                .Where(f => f.Time > lastTime && f.Time < endTime)
                .Select(f => f.Path)
                .ToArray();

            return files;
        }
    }
}