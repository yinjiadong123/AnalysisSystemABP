using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    public class WindyProductTableCLSDev
    {
        /// <summary>
        /// 采样高度(Height)	String	米	N/A	五位整数	0x20(1)	0~5
        /// </summary>
        public String Height { get; set; }

        /// <summary>
        /// 风可信度(-1:无数据，0:数据不可信，1:数据可信)
        /// </summary>
        public int WindCredibility { get; set; } = -1;


        /// <summary>
        /// 垂直气流可信度(-1:无数据，0:数据不可信，1:数据可信)
        /// </summary>
        public int VACredibility { get; set; } = -1;

        /// <summary>
        /// 风速标准偏差
        /// </summary>
        public float StandardDev { get; set; } = 0;
    }
}
