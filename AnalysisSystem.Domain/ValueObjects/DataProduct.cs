using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Values;

namespace AnalysisSystem.Domain.ValueObjects
{
    // 数据产品实体 (如：消光系数、退偏比)
    public class DataProduct : ValueObject
    {

        //public string PROCESS_ID { get; }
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

        // 构造函数和GetAtomicValues方法...


        protected override IEnumerable<object> GetAtomicValues()
        {
            //yield return PROCESS_ID;
            yield return OrigionalA;
            yield return OrigionalB;
            yield return OrigionalC;
            yield return ChAPRR;
            yield return ChBPRR;
            yield return ChCPRR;
            yield return CO3;
            yield return ExtinO3;
            yield return Extin532;
            yield return Extin355;
            yield return ChASNR;
            yield return ChBSNR;
            yield return Depol;
            yield return PM10;
            yield return PM2dot5;
            yield return PBL;
            yield return Visibility;
            yield return AOD;
            yield return CloudBase;
            yield return CloudTop;
            yield return CloudPeak;
            yield return Visibilities;
            yield return Feature;
            yield return NorthAngle;
            yield return HeightInterval;
            yield return Hangle;
            yield return Vangle;
            yield return Longitude;
            yield return Latitude;
            yield return Altitude;
        }
    }
}
