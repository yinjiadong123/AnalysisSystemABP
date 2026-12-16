using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    /// <summary>
    /// 径向要素数据头和径向要素数据体，生成文件时不用设置值的字段先注释掉
    /// 这两个是一一对应的关系，一个径向数据通用头对应list个要素对
    /// </summary>
    public class BaseRadialMoment<T>
    {
        /// --------------- 径向要素数据头 共 32 个字节，定义如下表 A.13 所示 ---------------
        /// <summary>
        /// 要素类型 (Moments Type) Integer×1 N/A 1~5(1) 具体径向数据类型见表 A.10  0
        /// </summary>
        public Byte MomentsType { get; set; }

        /// <summary>
        /// 比例(Scale) Integer×4 N/A 0~65535 数据编码的比例(2)  1~4
        /// </summary>
        public UInt32 Scale { get; set; }

        /// <summary>
        /// 偏移(Offset) Integer×4 N/A 0~65535 数据编码的偏移    5~8
        /// </summary>
        public UInt32 Offset { get; set; }

        /// <summary>
        /// 数据占用字节数 (Bin Length) Integer×1 字节 1~8 保存一个距离库值用的字节数   9
        /// float类型设置为4，double类型设置为8
        /// </summary>
        public Byte BinLength { get; set; }

        /// <summary>
        /// 标识(Flags) Integer×1 N/A 数据标志位，暂不使用        10
        /// </summary>
        // public Byte Flags { get; set; }

        /// <summary>
        /// 长度(Length) Integer×4 字节 1~32768 距离库数据的长度，不包括当前的径向数据头大小  11~14
        /// </summary>
        // public UInt32 Length { get; set; }

        /// 保留字段 (Reserved) N/A N/A   15~31

        /// --------------- 径向要素数据体，径向要素数据保存具体的径向数据详细内容参考下表 A.15 ---------------
        /// <summary>
        /// 方位角 (Azimuth) Real×4 度 0.0～360.0    0~3
        /// </summary>
        //public float Azimuth { get; set; }

        /// <summary>
        /// 俯仰角 (Elevation) Real×4 度 -2.0~90.0   4~7
        /// </summary>
        //public float Elevation { get; set; }

        /// <summary>
        /// 小时(Hh) Integer×1 时 0~24                 8
        /// </summary>
        public Byte Hh { get; set; }

        /// <summary>
        /// 分钟(Mm) Integer×1 分 0~60                 9
        /// </summary>
        public Byte Mm { get; set; }

        /// <summary>
        /// 秒(Ss)   Integer×1 秒 0~60                10
        /// </summary>
        public Byte Ss { get; set; }

        /// <summary>
        /// 毫秒(Ms) Integer×2 毫秒 0~1000         11~12
        /// </summary>
        public UInt16 Ms { get; set; }

        /// 保留 (Reserved) N/A N/A                 13~32

        /// <summary>
        /// 第一个库(BIN#1) N/A(1) N/A 第 1 个库数据(2)
        /// ......
        /// 第 N 个库(BIN#N) N/A(1) N/A 第 N 个库数据(2)
        /// </summary>
        public List<T> DataList { get; set; }
    }
}
