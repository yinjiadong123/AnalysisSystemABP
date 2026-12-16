using AnalysisSystem.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp;
using AnalysisSystem.Domain.ValueObjects;

namespace AnalysisSystem.Domain.Aggregates
{
    public class LidarDevice : FullAuditedAggregateRoot<Guid>
    {
        // 业务标识
        public string LidarCode { get; private set; }
        public string LidarType { get; private set; }
        public string SiteName { get; private set; }
        public string Contact { get; private set; }

        //public float Longitude => Location.Longitude;

        //public float Latitude => Location.Latitude;
        public string Tel { get; private set; }

        // 值对象
        //public DeviceLocation Location { get; private set; }

        // 导航属性
        //public virtual ICollection<DeviceStatus> StatusHistory { get; private set; }
        //public virtual ICollection<DetectionTask> DetectionTasks { get; private set; }
        //public virtual ICollection<StillData> StillDataRecords { get; private set; }

        protected LidarDevice() { } // EF Core required

        public LidarDevice(
            string lidarCode,
            string lidarType,
            string siteName,
            DeviceLocation location)
        {
            Id = Guid.NewGuid();
            LidarCode = Check.NotNullOrWhiteSpace(lidarCode, nameof(lidarCode));
            LidarType = Check.NotNullOrWhiteSpace(lidarType, nameof(lidarType));
            SiteName = Check.NotNullOrWhiteSpace(siteName, nameof(siteName));
            //Location = location;

            //StatusHistory = new List<DeviceStatus>();
            //DetectionTasks = new List<DetectionTask>();
            //StillDataRecords = new List<StillData>();

            //AddDomainEvent(new LidarDeviceCreatedEvent(this));
        }

        // 业务方法
        public LidarDevice UpdateInfo(string siteName, string contact, string tel)
        {
            SiteName = siteName;
            Contact = contact;
            Tel = tel;

            return this;
        }

        public LidarDevice UpdateLocation(DeviceLocation newLocation)
        {
            //Location = newLocation;
            return this;
        }

        
    }
}
