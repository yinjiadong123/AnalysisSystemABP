
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Contracts.Dtos
{
    public class StillDataDto
    {
        public DateTime DetectTime { get; set; }
        public DataProductDto Content { get; set; }
        public string LidarCode { get; set; }

        public StillDataDto()
        {
        }

        public StillDataDto(DateTime detectTime, DataProductDto content)
        {
            DetectTime = detectTime;
            Content = content;
            LidarCode = "000000";
        }
    }

    public class DataProductDto
    {
        public string OrigionalA { get; set; }
        public string OrigionalB { get; set; }
        public string OrigionalC { get; set; }
        public string ChAPRR { get; set; }
        public string ChBPRR { get; set; }
        public string ChCPRR { get; set; }
        public string CO3 { get; set; }
        public string ExtinO3 { get; set; }
        public string Extin532 { get; set; }
        public string Extin355 { get; set; }
        public string ChASNR { get; set; }
        public string ChBSNR { get; set; }
        public string Depol { get; set; }
        public string PM10 { get; set; }
        public string PM2dot5 { get; set; }
        public float? PBL { get; set; }
        public float? Visibility { get; set; }
        public float? AOD { get; set; }
        public float? CloudBase { get; set; }
        public float? CloudTop { get; set; }
        public float? CloudPeak { get; set; }
        public string Visibilities { get; set; }
        public float? Feature { get; set; }
        public string B19 { get; set; }

        public float? NorthAngle { get; set; }
        public float? HeightInterval { get; set; }
        public float? Hangle { get; set; }
        public float? Vangle { get; set; }
        public float? Longitude { get; set; }
        public float? Latitude { get; set; }
        public float? Altitude { get; set; }
    }
}
