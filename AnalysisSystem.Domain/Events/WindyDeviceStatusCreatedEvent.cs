using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Domain.Events
{
    public class WindyDeviceStatusCreatedEvent
    {
        public WindyDeviceStatus DeviceStatus { get; }
        public WindyDeviceStatusCreatedEvent(WindyDeviceStatus deviceStatus) {
            DeviceStatus=deviceStatus;
        }

    }
}
