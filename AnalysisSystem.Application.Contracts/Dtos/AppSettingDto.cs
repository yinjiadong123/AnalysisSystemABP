
using System;
using System.ComponentModel.DataAnnotations;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    /// <summary>
    /// 应用设置 DTO - 用于 HTTP 接口的入参和出参
    /// </summary>
    public class AppSettingDto
    {
        /// <summary>
        /// 文件监控配置
        /// </summary>
        public FilePathSettingsDto FilePaths { get; set; } = new();
    }

    /// <summary>
    /// 文件路径设置 DTO
    /// </summary>
    public class FilePathSettingsDto
    {
        /// <summary>
        /// 是否启动文件解析
        /// </summary>
        public bool IsStartup { get; set; } = true;

        /// <summary>
        /// 雷达类型
        /// </summary>
        public string RadarType { get; set; } = "Windy";

        /// <summary>
        /// 监控目录
        /// </summary>
        [Required(ErrorMessage = "监控目录不能为空")]
        public string RawDataDirectory { get; set; } = string.Empty;

        /// <summary>
        /// 数据备份目录
        /// </summary>
        [Required(ErrorMessage = "数据备份目录不能为空")]
        public string RawDataBackupDirectory { get; set; } = string.Empty;

        /// <summary>
        /// 扫描时间（秒）
        /// </summary>
        [Range(10, 300, ErrorMessage = "扫描时间必须在10-300秒之间")]
        public int IntervalTime { get; set; } = 30;

        /// <summary>
        /// 最新入库时间
        /// </summary>
        //public DateTime LastAnalysisTime { get; set; } = DateTime.MinValue;

        /// <summary>
        /// 解析文件类型
        /// </summary>
        public string FileType { get; set; } = "*.*";
    }
}
