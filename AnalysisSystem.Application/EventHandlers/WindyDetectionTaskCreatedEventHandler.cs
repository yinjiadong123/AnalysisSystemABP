using Abp.Events.Bus;
using Abp.Events.Bus.Handlers;
using AnalysisSystem.Domain.Events;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EventBus;
using Volo.Abp.DependencyInjection;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Application.Configuration;

namespace AnalysisSystem.Application.EventHandlers
{
    public class WindyDetectionTaskCreatedEventHandler : ILocalEventHandler<WindyDetectionTaskCreatedEvent>,
    ITransientDependency//用于自动注册DetectionTaskCreatedEventHandler

    {
        private readonly IDetectionTaskRepository<WindyDetectionTask> _detectionTaskRepository;
        private readonly ILogger<WindyDetectionTaskCreatedEventHandler> _logger;
        private readonly IConfigurationService _configuration;
        public AppSettings AppConfig
        {
            get
            {
                lock (this)
                {
                    if (appSettings == null)
                        appSettings = _configuration.GetAppSettingsAsync().Result;
                    return appSettings;
                }

            }
        }
        private AppSettings appSettings;
        public WindyDetectionTaskCreatedEventHandler(ILogger<WindyDetectionTaskCreatedEventHandler> logger, IDetectionTaskRepository<WindyDetectionTask> detectionTaskRepository,
            IConfigurationService configuration)
        {
            _logger = logger;
            _detectionTaskRepository = detectionTaskRepository;
            _configuration = configuration;

        }

        public async Task HandleEventAsync(WindyDetectionTaskCreatedEvent eventData)
        {
            _logger.LogInformation("处理数据产品创建事件: {DataProductId}", eventData.DetectionTask.ProcessId);

            MoveFile(eventData);
        }

        private void MoveFile(WindyDetectionTaskCreatedEvent eventData)
        {
            if (eventData.DetectionTask.WindyRawDatas == null || !eventData.DetectionTask.WindyRawDatas.Any())
            {
                _logger.LogWarning("任务 {ProcessId} 没有需要备份的数据文件", eventData.DetectionTask.ProcessId);
                return;
            }

            var backupDir = AppConfig.FilePaths.RawDataBackupDirectory;
            var rawDataDir = AppConfig.FilePaths.RawDataDirectory;

            if (!Directory.Exists(backupDir))
            {
                Directory.CreateDirectory(backupDir);
                _logger.LogInformation("创建备份目录: {BackupDir}", backupDir);
            }

            int successCount = 0;
            int failCount = 0;

            foreach (var rawData in eventData.DetectionTask.WindyRawDatas)
            {
                try
                {
                    if (string.IsNullOrEmpty(rawData.data_path))
                    {
                        _logger.LogWarning("数据文件路径为空，跳过");
                        continue;
                    }

                    string orifile = rawDataDir + rawData.data_path;//Path.Combine(rawDataDir, rawData.data_path);
                    string desfile = backupDir + rawData.data_path;// Path.Combine(backupDir, rawData.data_path);

                    if (!File.Exists(orifile))
                    {
                        _logger.LogWarning("源文件不存在: {SourceFile}", orifile);
                        failCount++;
                        continue;
                    }

                    string desDir = Path.GetDirectoryName(desfile);
                    if (!string.IsNullOrEmpty(desDir) && !Directory.Exists(desDir))
                    {
                        Directory.CreateDirectory(desDir);
                    }

                    if (File.Exists(desfile))
                    {
                        _logger.LogInformation("目标文件已存在，将覆盖: {DestFile}", desfile);
                        File.Delete(desfile);
                    }

                    File.Move(orifile, desfile);
                    successCount++;
                    _logger.LogInformation("文件移动成功: {SourceFile} -> {DestFile}", orifile, desfile);
                }
                catch (Exception ex)
                {
                    failCount++;
                    _logger.LogError(ex, "文件移动失败: {FilePath}", rawData.data_path);
                }
            }

            _logger.LogInformation("文件移动完成: 成功 {SuccessCount} 个，失败 {FailCount} 个", successCount, failCount);
        }
    }
}
