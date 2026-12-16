using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    /// <summary>
    /// 径向数据及包含的要素
    /// </summary>
    public class WindyBaseRadial
    {
        /// --------------- 径向数据通用头 共 64 字节，详见表 A.11 ---------------
        /// <summary>
        /// 径向数据状态 (Radial State) 定义该径向数据在体扫或平扫中的位置
        /// ##### 径向数据的位置，即第几根径向数据
        /// 扫描模式：
        /// 第一条径向数：0x00，     缺测：0x80
        /// 中间数据：0x01，         缺测：0x81
        /// 最后一条径向数据：0x02， 缺测：0x82
        /// 
        /// 体扫模式：
        /// 第一条数据：0x03，       缺测：0x82
        /// 最后一条数据：0x04       缺测：0x83
        /// </summary>
        public UInt16 RadialState { get; set; }

        /// <summary>
        /// 序号(Sequence Number)  0~65535 径向序号，如果超过 65535 后将从 0 开始重新计数
        /// ##### 
        /// </summary>
        public UInt16 SequenceNumber { get; set; }

        /// <summary>
        /// 径向数(Radial Number) 0~1000 每个层扫中径向的个数
        /// ##### 
        /// </summary>
        public UInt16 RadialNumber { get; set; }

        /// <summary>
        /// 仰角或方位的编号(El/Az Number) 0~50 对多层扫描（如 PPI 俯仰方向上或 RHI 方位方向上）的扫描层进行编号计数。
        /// 单层扫描时编号始终为 0
        /// </summary>
        public UInt16 ElAzNumber { get; set; }

        /// <summary>
        /// 方位角 (Azimuth) 度 0.0~360.0
        /// </summary>
        public float Azimuth { get; set; }

        /// <summary>
        /// 仰角 (Elevation) 度 -10.0~90.0
        /// </summary>
        public float Elevation { get; set; }

        /// <summary>
        /// 径向数据时间戳(Timestamp)
        /// </summary>
        public DateTime RadialTimestamp { get; set; }

        /// <summary>
        /// 时间戳毫秒残余 (Residual) 毫秒 0~999    数据采集时间与径向数据时间戳所代表的时间之差，以毫秒计
        /// </summary>
        public UInt16 Residual { get; set; }

        /// <summary>
        /// 数据长度(Length of data) 1～100000 本径向数据块所占用内存空间大小
        /// </summary>
        public UInt16 LengthOfData { get; set; }

        /// <summary>
        /// 要素个数(Moment Number) 1～64 该径向数据所包含的不同观测要素(CNR、V、W、I 等)类别的数量 
        /// ##### 一般包含CNR（载噪比）、V（径向速度）、W（谱宽）、I（谱强）四个
        /// </summary>
        public UInt16 MomentNumber { get; set; }


        public List<WindyBaseRadialMoment> BaseRadialMomentList { get; set; }
    }
}
