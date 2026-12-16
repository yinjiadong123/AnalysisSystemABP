using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    /// <summary>
    /// 径向要素数据
    /// </summary>
    public class WindyBaseRadialMoment
    {

        /// <summary>
        /// 要素类型 (Moments Type) 
        /// </summary>
        public Byte MomentsType { get; set; }

        /// <summary>
        /// 要素数据
        /// </summary>
        public List<float> DataList { get; set; }

    }
}
