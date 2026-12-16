using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    /// <summary>
    /// 基数据中的径向数据块包括了list根径向数据，每根径向数据包括径向数据通用头和list个径向要素数据头和体的对，数据结构层次较多，这里至列出关键字段，生成文件时再组合成标准格式
    /// 在调用生成文件方法时，传入list个此对象即可
    /// </summary>
    public class BaseRadialBlock<T>
    {
        /// --------------- 径向数据通用头 共 64 字节，详见表 A.11 ---------------
        /// <summary>
        /// 径向数据状态 (Radial State) Code×2(1) N/A 0~133 定义该径向数据在体扫或平扫中的位置。    0~1
        /// ##### 径向数据的位置，即第几根径向数据
        /// </summary>
        public UInt16 RadialState { get; set; }

        /// <summary>
        /// 序号(Sequence Number) Integer×2 N/A 0~65535 径向序号，如果超过 65535 后将从 0 开始重新计数    2~3
        /// ##### 
        /// </summary>
        public UInt16 SequenceNumber { get; set; }

        /// <summary>
        /// 径向数(Radial Number) Integer×2 N/A 0~1000 每个层扫中径向的个数     4~5
        /// ##### 
        /// </summary>
        public UInt16 RadialNumber { get; set; }

        /// <summary>
        /// 仰角或方位的编号(El/Az Number) Integer×2 N/A 0~50 对多层扫描（如 PPI 俯仰方向上或 RHI 方位方向上）的扫描层进行编号计数。单层扫描时编号始终为 0。 6~7
        /// ##### 
        /// </summary>
        public UInt16 ElAzNumber { get; set; }

        /// <summary>
        /// 方位角 (Azimuth) Real×4 度 0.0~360.0      8~11
        /// ##### 
        /// </summary>
        public float Azimuth { get; set; }

        /// <summary>
        /// 仰角 (Elevation) Real×4 度 -10.0~90.0    12~15
        /// ##### 
        /// </summary>
        public float Elevation { get; set; }

        /// <summary>
        /// 径向数据时间戳(Timestamp) Integer×8 秒 从 1970-1-1 00:00:00 到当前时刻的总秒数     16~23
        /// ##### 
        /// </summary>
        public UInt64 RadialTimestamp { get; set; }

        /// <summary>
        /// 时间戳毫秒残余 (Residual) Integer×2 毫秒 0~999    数据采集时间与径向数据时间戳所代表的时间之差，以毫秒计。     24~25
        /// ##### 
        /// </summary>
        public UInt16 Residual { get; set; }

        /// <summary>
        /// 数据长度(Length of data) Integer×2 字节 1～100000 本径向数据块所占用内存空间大小   26~27
        /// </summary>
        public UInt16 LengthOfData { get; set; }

        /// <summary>
        /// 要素个数(Moment Number) Integer×2 N/A 1～64       该径向数据所包含的不同观测要素(CNR、V、W、I 等)类别的数量。  28~29
        /// ##### 一般包含CNR（载噪比）、V（径向速度）、W（谱宽）、I（谱强）四种
        /// </summary>
        public UInt16 MomentNumber { get; set; }

        /// 保留字段 (Reserved) N/A N/A 30~63


        /// --------------- 径向要素数据头和径向要素数据体 ---------------
        /// 这两个是一一对应的关系，一根径向数据通用头对应list个要素对
        public List<BaseRadialMoment<T>> BaseRadialMomentList { get; set; }
    }
}
