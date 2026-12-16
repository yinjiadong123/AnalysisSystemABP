using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    /// <summary>
    /// 径向数据体
    /// </summary>
    public class WindyProductRadial
    {
        /// <summary>
        /// 方位角 (Azimuth) 0.0～360.0
        /// </summary>
        public float Azimuth { get; set; }

        /// <summary>
        /// 俯仰角 (Elevation) -2.0~90.0
        /// </summary>
        public float Elevation { get; set; }

        public List<float> RadialDataList { get; set; }

    }
}
