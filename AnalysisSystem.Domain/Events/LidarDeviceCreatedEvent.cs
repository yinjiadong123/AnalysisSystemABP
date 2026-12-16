using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Domain.Events
{
    public class LidarDeviceCreatedEvent 
    {
        public Guid DeviceId { get; }
        public string LidarCode { get; }
        public string LidarType { get; }

        public LidarDeviceCreatedEvent(LidarDevice device)
        {
            DeviceId = device.Id;
            LidarCode = device.LidarCode;
            LidarType = device.LidarType;
        }
    }
}
