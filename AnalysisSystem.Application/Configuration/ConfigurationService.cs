using Abp.Application.Services;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Contracts.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Modularity;
using Volo.Abp.Settings;

namespace AnalysisSystem.Application.Configuration
{
    // Application/Configuration/ConfigurationService.cs
    public class ConfigurationService : ApplicationService, IConfigurationService
    {
        private readonly IConfiguration _configuration;
        private readonly ISettingProvider _settingProvider;
        private readonly ILogger<ConfigurationService> _logger;
        private readonly IOptionsMonitor<AppSettings> _optionsMonitor;
        //private readonly Lazy<Task<AppSettings>> _lazyAppSettings;
        // 使用双重检查锁定的同步对象
        private readonly object _loadLock = new object();

        private AppSettings _cachedSettings;
        private DateTime _lastLoadTime;

        public event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;

        public ConfigurationService(
            IConfiguration configuration,
            ISettingProvider settingProvider,
            ILogger<ConfigurationService> logger,
            IOptionsMonitor<AppSettings> optionsMonitor)
        {
            _configuration = configuration;
            _settingProvider = settingProvider;
            _logger = logger;
            _optionsMonitor = optionsMonitor;

            _optionsMonitor.OnChange(settings =>
            {
                _logger.LogInformation("检测到配置变更，重新加载配置");

                var oldSettings = _cachedSettings;
                _cachedSettings = settings;
                _lastLoadTime = DateTime.Now;

                OnConfigurationChanged("Global", oldSettings, settings);
            });
        }

        public LIDARTYPE GetRadarType()
        {
            try
            {
                var settings = GetAppSettingsAsync().GetAwaiter().GetResult();
                return settings.FilePaths?.RadarType ?? LIDARTYPE.MPL;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取雷达类型失败，使用默认值MPL");
                return LIDARTYPE.MPL;
            }
        }
 

        public async Task<AppSettings> GetAppSettingsAsync()
        {
            lock (_loadLock)
            {
                //return await _lazyAppSettings.Value;
                if (_cachedSettings == null)
                {
                     LoadConfigurationFromFileAsync().GetAwaiter().GetResult();
                }

                return _cachedSettings;
            }
           
        }
        private async Task ReloadSettingsAsync()
        {
            try
            {
                _cachedSettings = new AppSettings();

                // 从各个配置节加载
                //_cachedSettings.Database = await GetSectionAsync<DatabaseSettings>("Database");
                //_cachedSettings.Algorithm = await GetSectionAsync<AlgorithmSettings>(AppSettingNames.Algorithm);
                //_cachedSettings.LidarDevices = await GetSectionAsync<LidarDeviceSettings>(AppSettingNames.LidarDevices);
                //_cachedSettings.DataProcessing = await GetSectionAsync<DataProcessingSettings>(AppSettingNames.DataProcessing);
                _cachedSettings.FilePaths = await GetSectionAsync<FilePathSettings>("FilePaths");
                //_cachedSettings.Communication = await GetSectionAsync<CommunicationSettings>(AppSettingNames.Communication);
                //_cachedSettings.UI = await GetSectionAsync<UISettings>(AppSettingNames.UI);

                _lastLoadTime = DateTime.Now;
                //await SaveConfigurationToFileAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重新加载配置失败");
                throw;
            }
        }
        public async Task<T> GetSectionAsync<T>(string sectionName) where T : class, new()
        {
            var section = _configuration.GetSection(sectionName);
            if (!section.Exists())
            {
                return new T();
            }

            return section.Get<T>();
        }

        public async Task<string> GetSettingAsync(string name)
        {
            // 优先从ABP设置系统获取
            var settingValue = await _settingProvider.GetOrNullAsync(name);
            if (!string.IsNullOrEmpty(settingValue))
            {
                return settingValue;
            }

            // 从配置文件获取
            return _configuration[name] ?? string.Empty;
        }

        public async Task UpdateAppSettingsAsync(AppSettings settings, string filePath = null)
        {
            try
            {
                _logger.LogInformation("开始更新应用程序配置");
                var path = filePath ?? Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "appsettings.custom.json");
                // 1. 获取要保存的配置文件路径
                //var configFilePath = GetTargetConfigFilePath();

                // 2. 序列化配置到 JSON
                var jsonSettings = JsonSerializer.Serialize(settings, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                // 3. 备份现有配置文件
                await BackupConfigurationFileAsync(path);

                // 4. 写入新配置文件
                await File.WriteAllTextAsync(path, jsonSettings);

                //// 5. 更新内存中的配置
                //UpdateConfigurationInMemory(settings);

                //// 6. 触发配置变更事件
                //OnConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs
                //{
                //    SectionName = "AppSettings",
                //    OldValue = null,
                //    NewValue = settings,
                //    ChangeTime = DateTime.Now
                //});

                _logger.LogInformation("应用程序配置更新完成");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新应用程序配置失败");
                throw;
            }
        }
        private async Task BackupConfigurationFileAsync(string configFilePath)
        {
            if (!File.Exists(configFilePath))
            {
                return;
            }

            var backupDir = Path.Combine(Path.GetDirectoryName(configFilePath), "Backups");
            if (!Directory.Exists(backupDir))
            {
                Directory.CreateDirectory(backupDir);
            }

            var backupName = $"appsettings_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var backupPath = Path.Combine(backupDir, backupName);

             File.Copy(configFilePath, backupPath, true);

            _logger.LogDebug("配置文件已备份: {BackupPath}", backupPath);

            // 清理旧的备份文件（保留最近10个）
            //CleanupOldBackups(backupDir);
        }
        public async Task UpdateSectionAsync<T>(string sectionName, T section) where T : class
        {
            //var oldValue = await GetSectionAsync<T>(sectionName);

            // 更新逻辑（需要持久化实现）
            // ...

            //OnConfigurationChanged(sectionName, oldValue, section);
        }

        public async Task UpdateSettingAsync(string name, string value)
        {
            var oldValue = await GetSettingAsync(name);

            // 更新到ABP设置系统或配置文件
            // ...

            OnConfigurationChanged(name, oldValue, value);
        }

        public async Task<bool> ValidateSettingsAsync()
        {
            var settings = await GetAppSettingsAsync();
            var errors = new List<string>();

            // 验证数据库配置
            //if (string.IsNullOrEmpty(settings.Database.ConnectionString))
            //{
            //    errors.Add("数据库连接字符串不能为空");
            //}

            // 验证文件路径
            if (!Directory.Exists(settings.FilePaths.RawDataDirectory))
            {
                errors.Add($"原始数据目录不存在: {settings.FilePaths.RawDataDirectory}");
            }

            // 验证雷达设备配置
            //if (settings.LidarDevices.Devices.Count == 0)
            //{
            //    errors.Add("至少需要配置一个雷达设备");
            //}

            //// 验证算法配置
            //if (string.IsNullOrEmpty(settings.Algorithm.DefaultAlgorithm))
            //{
            //    errors.Add("默认算法不能为空");
            //}

            return errors.Count == 0;
        }

        public async Task<List<string>> ValidateSectionAsync<T>(T section) where T : class
        {
            var errors = new List<string>();

            // 使用数据注解验证
            var validationContext = new ValidationContext(section);
            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(section, validationContext, validationResults, true))
            {
                errors.AddRange(validationResults.Select(r => r.ErrorMessage));
            }

            return errors;
        }



        public async Task<FilePathSettings> GetFilePathSettingsAsync()
        {
            var settings = await GetAppSettingsAsync();
            return settings.FilePaths;
        }

        public async Task SaveConfigurationToFileAsync(string filePath = null)
        {
            await Task.Run(async () =>
            {
                try
                {
                    var settings = await GetAppSettingsAsync();
                    var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNamingPolicy = new ChineseNamingPolicy(),  // ← 使用中文命名
                                                                           //PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });

                    var path = filePath ?? Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "appsettings.custom.json");

                    await File.WriteAllTextAsync(path, json);
                    _logger.LogInformation("配置已保存到文件: {FilePath}", path);
                }
                catch (Exception e)
                {
                    _logger.LogInformation($"配置文件保存失败: {e.Message}");
                }
            });



        }



        public async Task LoadConfigurationFromFileAsync(string filePath = null)
        {

            try
            {

                    var path = filePath ?? Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "appsettings.custom.json");

                    if (!File.Exists(path))
                    {
                        await ResetToDefaultsAsync();
                        await SaveConfigurationToFileAsync();
                        //await SaveConfigurationToFileAsync();
                        _logger.LogWarning("配置文件不存在: {FilePath}", path);
                        return;
                    }

                    var json = await File.ReadAllTextAsync(path);
                    json = FixPropertyValues(json);
                    _cachedSettings = JsonSerializer.Deserialize<AppSettings>(json, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = new ChineseNamingPolicy(),
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });

                //if (_cachedSettings != null)
                //{
                //    await UpdateAppSettingsAsync(_cachedSettings);
                //    _logger.LogInformation("配置已从文件加载: {FilePath}", path);
                //}
            }
            catch (Exception e)
            {

                _logger.LogError($"加载配置文件失败！{e.Message}");
            }


        }

        private string FixPropertyValues(string json)
        {
            // 修复属性值中的特殊字符
            var result = json;

            // 匹配字符串值并修复其中的特殊字符
            var stringValuePattern = @"""([^""\\]*(?:\\.[^""\\]*)*)""";

            result = Regex.Replace(result, stringValuePattern, match =>
            {
                var value = match.Groups[1].Value;

                // 修复字符串中的无效转义
                var fixedValue = FixStringEscapes(value);

                return $"\"{fixedValue}\"";
            });

            return result;
        }
        private string FixStringEscapes(string value)
        {
            var result = new StringBuilder();

            for (int i = 0; i < value.Length; i++)
            {
                char current = value[i];

                if (current == '\\' && i + 1 < value.Length)
                {
                    char next = value[i + 1];

                    // 检查是否为有效转义序列
                    if (IsValidEscapeSequence(next))
                    {
                        result.Append(current);
                        result.Append(next);
                        i++; // 跳过已处理的字符
                    }
                    else
                    {
                        // 无效转义，转义反斜杠
                        result.Append(@"\\");
                        result.Append(next);
                        i++;
                    }
                }
                else if (current == '"')
                {
                    // 转义双引号
                    result.Append("\\\"");
                }
                else if (current < 32 || current == 127) // 控制字符
                {
                    // 移除控制字符
                    continue;
                }
                else
                {
                    result.Append(current);
                }
            }

            return result.ToString();
        }
        private bool IsValidEscapeSequence(char next)
        {
            return next switch
            {
                '"' or '\\' or '/' or 'b' or 'f' or 'n' or 'r' or 't' => true,
                'u' => true, // \uXXXX
                _ => false
            };
        }
        public async Task ResetToDefaultsAsync()
        {
            var defaultSettings = new AppSettings();
            await UpdateAppSettingsAsync(defaultSettings);

            _logger.LogInformation("配置已重置为默认值");
        }



        private void OnConfigurationChanged(string sectionName, object oldValue, object newValue)
        {
            ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs
            {
                SectionName = sectionName,
                OldValue = oldValue,
                NewValue = newValue,
                ChangeTime = DateTime.Now
            });
        }

        #region DTO 转换与 HTTP 接口支持

        /// <summary>
        /// 获取应用设置 DTO
        /// </summary>
        public async Task<AppSettingDto> GetAppSettingDtoAsync()
        {
            var settings = await GetAppSettingsAsync();
            return MapToDto(settings);
        }

        /// <summary>
        /// 获取文件路径设置 DTO
        /// </summary>
        public async Task<FilePathSettingsDto> GetFilePathSettingDtoAsync()
        {
            var settings = await GetAppSettingsAsync();
            return MapToDto(settings.FilePaths);
        }

        /// <summary>
        /// 通过 DTO 更新应用设置
        /// </summary>
        public async Task UpdateAppSettingsFromDtoAsync(AppSettingDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // 数据验证
            var errors = new List<string>();
            if (dto.FilePaths != null)
            {
                if (string.IsNullOrWhiteSpace(dto.FilePaths.RawDataDirectory))
                    errors.Add("监控目录不能为空");
                if (string.IsNullOrWhiteSpace(dto.FilePaths.RawDataBackupDirectory))
                    errors.Add("数据备份目录不能为空");
                if (dto.FilePaths.IntervalTime < 10 || dto.FilePaths.IntervalTime > 300)
                    errors.Add("扫描时间必须在10-300秒之间");
            }
            if (errors.Any())
                throw new ValidationException(string.Join("; ", errors));

            // 加载当前设置
            var current = await GetAppSettingsAsync();
            var oldSettings = current;

            // 合并更新
            if (dto.FilePaths != null)
            {
                current.FilePaths.IsStartup = dto.FilePaths.IsStartup;
                current.FilePaths.RadarType =(LIDARTYPE)Enum.Parse(typeof(LIDARTYPE), dto.FilePaths.RadarType);
                current.FilePaths.RawDataDirectory = dto.FilePaths.RawDataDirectory;
                current.FilePaths.RawDataBackupDirectory = dto.FilePaths.RawDataBackupDirectory;
                current.FilePaths.IntervalTime = dto.FilePaths.IntervalTime;
                //current.FilePaths.LastAnalysisTime = dto.FilePaths.LastAnalysisTime;
                current.FilePaths.FileType = dto.FilePaths.FileType;
            }

            // 保存
            await UpdateAppSettingsAsync(current);

            // 刷新内存缓存
            lock (_loadLock)
            {
                _cachedSettings = current;
                _lastLoadTime = DateTime.Now;
            }

            // 触发变更事件
            OnConfigurationChanged("AppSettings", oldSettings, current);

            _logger.LogInformation("配置已通过 DTO 更新");
        }

        /// <summary>
        /// 仅更新文件路径配置（便捷方法）
        /// </summary>
        public async Task UpdateFilePathSettingsFromDtoAsync(FilePathSettingsDto dto)
        {
            var appDto = new AppSettingDto
            {
                FilePaths = dto
            };
            await UpdateAppSettingsFromDtoAsync(appDto);
        }

        /// <summary>
        /// AppSettings → AppSettingDto
        /// </summary>
        private static AppSettingDto MapToDto(AppSettings settings)
        {
            if (settings == null) return new AppSettingDto();
            return new AppSettingDto
            {
                FilePaths = MapToDto(settings.FilePaths)
            };
        }

        /// <summary>
        /// FilePathSettings → FilePathSettingsDto
        /// </summary>
        private static FilePathSettingsDto MapToDto(FilePathSettings settings)
        {
            if (settings == null) return new FilePathSettingsDto();
            return new FilePathSettingsDto
            {
                IsStartup = settings.IsStartup,
                RadarType = settings.RadarType.ToString(),
                RawDataDirectory = settings.RawDataDirectory,
                RawDataBackupDirectory = settings.RawDataBackupDirectory,
                IntervalTime = settings.IntervalTime,
                //LastAnalysisTime = settings.LastAnalysisTime,
                FileType = settings.FileType
            };
        }

        #endregion

    }
}
