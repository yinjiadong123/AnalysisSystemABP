using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Domain.ValueObjects
{
    public class PhotoData
    {
        public string ID { get; set; }
        public string ProcessID { get; set; }

        public float HAngle { get; set; }
        public float Lon { get; set; }
        public float Lat { get; set; }
        public string BackUp { get; set; }

        public DetectionTask DetectionTask { get; set; }

    }
}
