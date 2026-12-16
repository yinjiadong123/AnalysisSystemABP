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
using AutoMapper;

namespace AnalysisSystem.Application.EventHandlers
{
    public class WindyDeviceStatusCreatedEventHandler : ILocalEventHandler<WindyDeviceStatusCreatedEvent>,
    ITransientDependency//用于自动注册DetectionTaskCreatedEventHandler

    {
        private readonly IDetectionTaskRepository<WindyDeviceStatus> _detectionTaskRepository;
        private readonly ILogger<WindyDeviceStatusCreatedEventHandler> _logger;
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
        public WindyDeviceStatusCreatedEventHandler(ILogger<WindyDeviceStatusCreatedEventHandler> logger, IDetectionTaskRepository<WindyDeviceStatus> detectionTaskRepository,
            IConfigurationService configuration)
        {
            _logger = logger;
            _detectionTaskRepository = detectionTaskRepository;
            _configuration = configuration;

        }

        public async Task HandleEventAsync(WindyDeviceStatusCreatedEvent eventData)
        {
            //_logger.LogInformation("处理数据产品创建事件: {DataProductId}", eventData.DetectionTask.ProcessId);

            MoveFile(eventData);
        }

        private void MoveFile(WindyDeviceStatusCreatedEvent eventData)
        {
            //if (eventData.DetectionTask.WindyRawDatas == null || !eventData.DetectionTask.WindyRawDatas.Any())
            //{
            //    _logger.LogWarning("任务 {ProcessId} 没有需要备份的数据文件", eventData.DetectionTask.ProcessId);
            //    return;
            //}

            var backupDir = AppConfig.FilePaths.RawDataBackupDirectory;
            var rawDataDir = AppConfig.FilePaths.RawDataDirectory;

            string oriFile = eventData.DeviceStatus.FullName;
            string newFile = oriFile.Replace(rawDataDir, backupDir);
            if (!File.Exists(eventData.DeviceStatus.FullName))
            {
                _logger.LogWarning("源文件不存在: {SourceFile}", eventData.DeviceStatus.FullName);

            }
            else
            {
                if (!Directory.Exists(Path.GetDirectoryName(newFile)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(newFile));
                }
                if (File.Exists(newFile))
                {
                    _logger.LogInformation("目标文件已存在，将覆盖: {DestFile}", newFile);
                    File.Delete(newFile);
                }

                File.Move(oriFile, newFile);
                _logger.LogInformation("文件移动成功: {SourceFile} -> {DestFile}", oriFile, newFile);
            } 
            
        }
    }
}
