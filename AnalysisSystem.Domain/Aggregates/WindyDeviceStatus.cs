
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace AnalysisSystem.Domain.Aggregates
{
    public class WindyDeviceStatus : Entity<string>
    {


        public string FileName { get; set; }

        public string StatusInfo { get; set; }

        public DateTime CreateTime { get; set; }

        public string LidarCode { get; set; }

        public string FullName { get; set; }
    }
}
