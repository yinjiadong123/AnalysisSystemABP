using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.Tools
{
    [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Auto, Size = 32)]
    public struct Union
    {
        /// <summary>
        /// int32
        /// </summary>
        [FieldOffset(0)]
        public Int32 DataInt;
        /// <summary>
        /// UInt16
        /// </summary>
        [FieldOffset(0)]
        public UInt16 DataUInt16;
        /// <summary>
        /// uint32
        /// </summary>
        [FieldOffset(0)]
        public UInt32 DataUInt32;
        /// <summary>
        /// uint32
        /// </summary>
        [FieldOffset(0)]
        public UInt64 DataUInt64;
        /// <summary>
        /// float
        /// </summary>
        [FieldOffset(0)]
        public Single DataSgl;        
        /// <summary>
        /// float
        /// </summary>
        [FieldOffset(0)]
        public Double DataDouble;
        /// <summary>
        /// 第一字节
        /// </summary>
        [FieldOffset(7)]
        public Byte Byte1;
        /// <summary>
        /// 第二字节
        /// </summary>
        [FieldOffset(6)]
        public Byte Byte2;
        /// <summary>
        /// 第三字节
        /// </summary>
        [FieldOffset(5)]
        public Byte Byte3;
        /// <summary>
        /// 第四字节
        /// </summary>
        [FieldOffset(4)]
        public Byte Byte4;
        /// <summary>
        /// 第五字节
        /// </summary>
        [FieldOffset(3)]
        public Byte Byte5;
        /// <summary>
        /// 第六字节
        /// </summary>
        [FieldOffset(2)]
        public Byte Byte6;
        /// <summary>
        /// 第七字节
        /// </summary>
        [FieldOffset(1)]
        public Byte Byte7;
        /// <summary>
        /// 第八字节
        /// </summary>
        [FieldOffset(0)]
        public Byte Byte8;
    }
}
