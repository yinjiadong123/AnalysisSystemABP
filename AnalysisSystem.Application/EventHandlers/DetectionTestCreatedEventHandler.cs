using AnalysisSystem.Domain.Events;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;

namespace AnalysisSystem.Application.EventHandlers
{
    public class DetectionTestCreatedEventHandler :
        ILocalEventHandler<DetectionTestCreatedEvent>,
        ITransientDependency
    {
        private readonly ILogger<DetectionTestCreatedEventHandler> _logger;

        public DetectionTestCreatedEventHandler(
            ILogger<DetectionTestCreatedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task HandleEventAsync(DetectionTestCreatedEvent eventData)
        {
            _logger.LogInformation(
                "DetectionTestCreatedEvent 触发，DetectionId={DetectionId}",
                eventData.DetectionId);

            return Task.CompletedTask;
        }
    }
}
