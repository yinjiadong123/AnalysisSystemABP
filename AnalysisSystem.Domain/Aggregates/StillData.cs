using AnalysisSystem.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Values;

namespace AnalysisSystem.Domain.Aggregates
{
    public class StillData : ValueObject
    {
        //public string LidarCode { get; set; }
        //public string OrigionalA { get; }
        //public string OrigionalB { get; }
        //public string OrigionalC { get; }
        //public string ChAPRR { get; }
        //public string ChBPRR { get; }
        //public string ChCPRR { get; }
        //public string CO3 { get; }
        //public string ExtinO3 { get; }
        //public string Extin532 { get; }
        //public string Extin355 { get; }
        //public string ChASNR { get; }
        //public string ChBSNR { get; }
        //public string Depol { get; }
        //public string Pm10 { get; }
        //public string PM2dot5 { get; }
        //public string PBL { get; }
        //public float? Visibility { get; }
        //public float? AOD { get; }
        //public float? CloudBase { get; }
        //public float? CloudTop { get; }
        //public float? CloudPeak { get; }
        //public string Visibilities { get; }
        //public float? Feature { get; }
        //public string B19 { get; }

        //public decimal? NorthAngle { get; }
        //public decimal? HeightInterval { get; }
        //public decimal? Hangle { get; }
        //public decimal? Vangle { get; }
        //public decimal? Longitude { get; }
        //public float? Latitude { get; }
        //public float? Altitude { get; }
        public DateTime DetectTime { get; set; }
        public DataProduct Content { get; }

        public string LidarCode { get; set; }

        public StillData()
        {
        }
        public StillData(DateTime detectTime, DataProduct content)
        {
            DetectTime = detectTime;
            Content = content;
            LidarCode = "000000";
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            //yield return ProcessID;
            yield return DetectTime;
            yield return Content;  // Content 自身也是值对象
            //yield return Location;
        }



        //public virtual LidarDevice LidarDevice { get; private set; }
    }
}
