using AnalysisSystem.Domain.Events;
using Volo.Abp.Domain.Entities;

namespace AnalysisSystem.Domain.Aggregates
{
    public class DetectionTest : AggregateRoot<string>
    {
        public string DetectionId { get; private set; }
        public DateTime Time { get; private set; }
        protected DetectionTest() { } // EF Core

        public DetectionTest(string id, string detectionId)
            : base(id)
        {
            DetectionId = detectionId;
            Time= DateTime.Now;
            AddLocalEvent(new DetectionTestCreatedEvent(detectionId));
        }
    }
}
