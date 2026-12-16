using AlgorithmEx.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Configuration
{
    // Shared/Configuration/AppSettings.cs
    public class AppSettings
    {
        // 构造函数，接受IConfiguration进行绑定
        public AppSettings(IConfiguration configuration)
        {
            configuration.Bind(this);
        }

        // 空构造函数用于反序列化
        public AppSettings() { }

        // 数据库配置
        //[ConfigurationKeyName("Database")]
        //[JsonPropertyName("数据库连接")]
        //public DatabaseSettings Database { get; set; } = new();

        // 算法配置
        //[ConfigurationKeyName("Algorithm")]
        //public AlgorithmSettings Algorithm { get; set; } = new();

        // 雷达设备配置
        //[ConfigurationKeyName("LidarDevices")]
        //public LidarDeviceSettings LidarDevices { get; set; } = new();

        // 数据处理配置
        //[ConfigurationKeyName("DataProcessing")]
        //public DataProcessingSettings DataProcessing { get; set; } = new();

        // 文件路径配置
        [ConfigurationKeyName("FilePaths")]
        [JsonPropertyName("文件监控")]
        public FilePathSettings FilePaths { get; set; } = new();

        // 通信配置
        //[ConfigurationKeyName("Communication")]
        //public CommunicationSettings Communication { get; set; } = new();

        // UI配置
        //[ConfigurationKeyName("UI")]
        //public UISettings UI { get; set; } = new();
    }

    // 使用Configuration属性标记配置绑定
    public class DatabaseSettings
    {
        [JsonPropertyName("数据库类型")]
        [ConfigurationKeyName("Provider")]
        public string Provider { get; set; } = "MySQL";

        [JsonPropertyName("连接字符串")]
        [ConfigurationKeyName("连接字符串")]
        [Required(ErrorMessage = "数据库连接字符串不能为空")]
        public string ConnectionString { get; set; } = string.Empty;
        [JsonIgnore]
        [ConfigurationKeyName("EnableAutoMigration")]
        public bool EnableAutoMigration { get; set; } = true;
        [JsonPropertyName("命令超时时间")]
        [ConfigurationKeyName("命令超时时间")]
        [Range(10, 300, ErrorMessage = "命令超时时间必须在10-300秒之间")]
        public int CommandTimeout { get; set; } = 30;
    }

    // 使用JsonPropertyName同时支持JSON序列化和配置绑定
    //public class AlgorithmSettings
    //{
    //    [JsonPropertyName("defaultAlgorithm")]
    //    [ConfigurationKeyName("DefaultAlgorithm")]
    //    public string DefaultAlgorithm { get; set; } = "MPL";

    //    [JsonPropertyName("maxConcurrentProcesses")]
    //    [ConfigurationKeyName("MaxConcurrentProcesses")]
    //    [Range(1, 10, ErrorMessage = "最大并发进程数必须在1-10之间")]
    //    public int MaxConcurrentProcesses { get; set; } = 2;

    //    [JsonPropertyName("timeoutSeconds")]
    //    [ConfigurationKeyName("TimeoutSeconds")]
    //    [Range(10, 3600, ErrorMessage = "超时时间必须在10-3600秒之间")]
    //    public int TimeoutSeconds { get; set; } = 300;

    //    [JsonPropertyName("algorithmParameters")]
    //    [ConfigurationKeyName("AlgorithmParameters")]
    //    public Dictionary<string, AlgorithmParameters> AlgorithmParameters { get; set; } = new();
    //}

    public  class FilePathSettings
    {
        [JsonPropertyName("DBS抽稀目标列数")]
        [ConfigurationKeyName("DBS抽稀目标列数")]
        public int DbsTargetColumnCount { get; set; } = 800;

        [JsonPropertyName("是否启动文件解析")]
        [ConfigurationKeyName("是否启动文件解析")]
        [Required(ErrorMessage = "")]
        public bool IsStartup { get; set; } = true;

        [JsonPropertyName("雷达类型")]
        [ConfigurationKeyName("雷达类型")]
        [Required(ErrorMessage = "监控目录不能为空")]
        public LIDARTYPE RadarType { get; set; } = LIDARTYPE.Windy;
        [JsonPropertyName("监控目录")]
        [ConfigurationKeyName("监控目录")]
        [Required(ErrorMessage = "监控目录不能为空")]
        public string RawDataDirectory { get; set; } = string.Empty;

        [JsonPropertyName("数据备份目录")]
        [ConfigurationKeyName("数据备份目录")]
        [Required(ErrorMessage = "数据备份目录不能为空")]
        public string RawDataBackupDirectory { get; set; } = string.Empty;

        [JsonPropertyName("扫描时间")]
        [ConfigurationKeyName("扫描时间")]
        [Required(ErrorMessage = "扫描时间必须在10-300秒之间")]
        public int IntervalTime { get; set; } = 30;

        [JsonPropertyName("最新入库时间")]
        [ConfigurationKeyName("最新入库时间")]
        [Required(ErrorMessage = "")]
        public DateTime LastAnalysisTime { get; set; } = DateTime.MinValue;

        [JsonPropertyName("解析文件类型")]
        [ConfigurationKeyName("解析文件类型")]
        [Required(ErrorMessage = "")]
        public string FileType { get; set; } = "*.*";

    }
}
