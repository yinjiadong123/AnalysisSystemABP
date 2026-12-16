using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Events;

namespace AnalysisSystem.Domain.Events
{
    public class WindyDetectionTaskCreatedEvent
    {
        public WindyDetectionTask DetectionTask { get; }

        public WindyDetectionTaskCreatedEvent(WindyDetectionTask task)
        {
            DetectionTask = task;
        }
    }
}
