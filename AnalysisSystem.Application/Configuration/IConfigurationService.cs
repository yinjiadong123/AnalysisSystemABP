using Abp.Application.Services;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Contracts.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Configuration
{
    public interface IConfigurationService : IApplicationService
    {
        LIDARTYPE GetRadarType();

        Task<AppSettings> GetAppSettingsAsync();
        Task<T> GetSectionAsync<T>(string sectionName) where T : class, new();
        Task<string> GetSettingAsync(string name);

        // 更新配置
        Task UpdateAppSettingsAsync(AppSettings settings,string filePath=null);
        Task UpdateSectionAsync<T>(string sectionName, T section) where T : class;
        Task UpdateSettingAsync(string name, string value);

        // 配置验证
        Task<bool> ValidateSettingsAsync();
        Task<List<string>> ValidateSectionAsync<T>(T section) where T : class;

        // 配置事件
        event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;

        Task<FilePathSettings> GetFilePathSettingsAsync();

        // 保存/加载配置文件
        Task SaveConfigurationToFileAsync(string filePath = null);
        Task LoadConfigurationFromFileAsync(string filePath = null);

        // 重置配置
        Task ResetToDefaultsAsync();

        // DTO 转换与 HTTP 接口支持
        Task<AppSettingDto> GetAppSettingDtoAsync();
        Task<FilePathSettingsDto> GetFilePathSettingDtoAsync();
        Task UpdateAppSettingsFromDtoAsync(AppSettingDto dto);
        Task UpdateFilePathSettingsFromDtoAsync(FilePathSettingsDto dto);
    }

    public class ConfigurationChangedEventArgs : EventArgs
    {
        public string SectionName { get; set; }
        public object OldValue { get; set; }
        public object NewValue { get; set; }
        public DateTime ChangeTime { get; set; }
    }
}
