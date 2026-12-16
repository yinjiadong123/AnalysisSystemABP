using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace AnalysisSystem.Domain.Aggregates
{
    // Domain/Entities/DeviceStatus.cs
    public class DeviceStatus : Entity<Guid>
    {
        public string LidarCode { get; private set; }
        public string DeviceName { get; private set; }
        public bool LaserConnection { get; private set; }
        public float LaserCurrent { get; private set; }
        public float LaserTempBox { get; private set; }
        public float LaserTempTLA { get; private set; }
        public DateTime UpdateTime { get; private set; }

        // 导航属性
        public virtual LidarDevice LidarDevice { get; private set; }

        protected DeviceStatus() { }

        public DeviceStatus(
            string lidarCode,
            string deviceName,
            bool laserConnection,
            float laserCurrent,
            float laserTempBox,
            float laserTempTLA)
        {
            Id = Guid.NewGuid();
            LidarCode = lidarCode;
            DeviceName = deviceName;
            LaserConnection = laserConnection;
            LaserCurrent = laserCurrent;
            LaserTempBox = laserTempBox;
            LaserTempTLA = laserTempTLA;
            UpdateTime = DateTime.Now;
        }
    }

   
}
