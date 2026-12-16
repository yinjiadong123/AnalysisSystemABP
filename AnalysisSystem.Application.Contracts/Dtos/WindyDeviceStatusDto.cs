
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    
    public partial class WindyDeviceStatusDto
    {
        public string FileName { get; set; }

        public string StatusInfo { get; set; }

        public DateTime CreateTime { get; set; }

        public string LidarCode { get; set; }

        public string FullName { get; set; }

    }

   
}
