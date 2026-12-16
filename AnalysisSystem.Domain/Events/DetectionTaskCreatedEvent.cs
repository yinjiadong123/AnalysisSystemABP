using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Events;

namespace AnalysisSystem.Domain.Events
{
    public class DetectionTaskCreatedEvent
    {   public DetectionTask DetectionTask { get; }

        public DetectionTaskCreatedEvent(DetectionTask task)
        {
            DetectionTask = task;
        }
    }
}
