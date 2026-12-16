using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    public class WindyProductTable
    {
        /// <summary>
        /// 采样高度(Height)	String	米	N/A	五位整数	0x20(1)	0~5
        /// </summary>
        public String Height { get; set; }

        /// <summary>
        /// 水平风向(HWD)	String	度	000.0~360.0	三位整数，一位小数	0x20	6~11
        /// 设置值时保留一位小数
        /// </summary>
        public float HWD { get; set; } = float.NaN;


        /// <summary>
        /// 水平风速(HWS)	String	米/秒	000.0~200.0	三位整数，一位小数	0x20	12~17
        /// 设置值时保留一位小数
        /// </summary>
        public float HWS { get; set; } = float.NaN;

        /// <summary>
        /// 垂直风速(VWS)	String	米/秒	-200.0～200.0	第一位为符号位，三位整数，一位小数	0x20	18~24
        /// </summary>
        public float VWS { get; set; } = float.NaN;
    }
}
