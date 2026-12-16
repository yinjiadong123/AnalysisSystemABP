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

namespace AnalysisSystem.Application.EventHandlers
{
    public class DetectionTaskCreatedEventHandler : ILocalEventHandler<DetectionTaskCreatedEvent>,
    ITransientDependency//用于自动注册DetectionTaskCreatedEventHandler

    {
        private readonly IDetectionTaskRepository<DetectionTask> _detectionTaskRepository;
        private readonly ILogger<DetectionTaskCreatedEventHandler> _logger;

        public DetectionTaskCreatedEventHandler(ILogger<DetectionTaskCreatedEventHandler> logger, IDetectionTaskRepository<DetectionTask> detectionTaskRepository)
        {
            _logger = logger;
            _detectionTaskRepository = detectionTaskRepository;
        }

        public async Task HandleEventAsync(DetectionTaskCreatedEvent eventData)
        {
            _logger.LogInformation("处理数据产品创建事件: {DataProductId}", eventData.DetectionTask.ProcessId);
            //TODO 数据库完成新增任务插入 通知业务处理
            
            //return Task.CompletedTask;
            //throw new NotImplementedException();
        }
    }
}
