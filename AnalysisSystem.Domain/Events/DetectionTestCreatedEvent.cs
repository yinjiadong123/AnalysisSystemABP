//using Abp.Events.Bus.Entities;
using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Events;

namespace AnalysisSystem.Domain.Events
{
    public class DetectionTestCreatedEvent 
    {
        public string DetectionId { get; }
        public DetectionTestCreatedEvent(string id) 
        {
            DetectionId =id;
        }
    }
}
