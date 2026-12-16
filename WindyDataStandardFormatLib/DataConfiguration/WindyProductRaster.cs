using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    public class WindyProductRaster
    {
        /// --------------- 栅格头信息 ---------------
        /// <summary>
        /// 产品代码 (Product Code) Integer×1	N/A	1~255	见表5-2中“产品代码”列	0
        /// </summary>
        public Byte ProductCode { get; set; }

        /// <summary>
        /// 横轴分辨率 (Row Resolution) 米	1~1000
        /// </summary>
        public UInt16 RowResolution { get; set; }

        /// <summary>
        /// 纵轴分辨率 (Column Resolution) 米	1~1000
        /// </summary>
        public UInt16 ColumnResolution { get; set; }

        /// <summary>
        /// 横轴格点数 (Number of grids in the horizontal axis)
        /// </summary>
        public UInt32 HorizontalAxisNumber { get; set; }

        /// <summary>
        /// 纵轴格点数 (Number of grids in the vertical axis)
        /// </summary>
        public UInt32 VerticalAxisNumber { get; set; }

        /// <summary>
        /// 最大值 (Maximum Value) 数据块中的最大值(2) 
        /// </summary>
        public float MaximumValue { get; set; }

        /// <summary>
        /// 最大值横轴坐标 (The horizontal coordinate of the maximum value)	米	1~100000
        /// </summary>
        public UInt32 MaximumValueHorizontal { get; set; }

        /// <summary>
        /// 最大值纵轴坐标 (The vertical coordinat of the maximum value)	米	1~100000
        /// </summary>
        public UInt32 MaximumValueVertical { get; set; }

        /// <summary>
        /// 最小值 (Minimum Value) Real*4 数据块中的最小值
        /// </summary>
        public float MinimumValue { get; set; }

        /// <summary>
        /// 最小值横轴坐标 (The horizontal coordinate of the minimum value) 米	1~100000
        /// </summary>
        public UInt32 MinimumValueHorizontal { get; set; }

        /// <summary>
        /// 最小值纵轴坐标  (The vertical coordinat of the minimum value) 米	1~100000
        /// </summary>
        public UInt32 MinimumValueVertical { get; set; }


        /// --------------- 栅格数据体 ---------------
        /// <summary>
        /// 01	Data [Row #1,Column #1]	N/A(1)	N/A	第一行第一列的数据(2)
        /// </summary>
        public float[,] DataList { get; set; }
    }
}
