using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    public  class DetectionTaskDtoBase
    {
        public string DetectMode { get; set; }
        public string ProcessId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class DetectionTaskDto : DetectionTaskDtoBase
    {
        //public string DetectMode { get; set; }
        public int FullAngle { get; set; }
        public string Remark { get; set; }
        public List<ProcessedDataDto> ProcessedDatas { get; set; }
        public List<StillDataDto> StillDatas { get; set; }

        public DetectionTaskDto()
        {
            ProcessedDatas = new List<ProcessedDataDto>();
            StillDatas = new List<StillDataDto>();
        }
    }
}
