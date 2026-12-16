using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    public class Status
    {
        // ----- 第一部分 通用头数据
        /// <summary>
        /// 1表示Lidar状态数据    int
        /// </summary>
        public int DataType { get; set; } = 1;

        /// <summary>
        /// 记录格式版本号（本文定义的格式版本号为ZT1.0）	string
        /// </summary>
        public string Version { get; set; } = "ZT1.0";

        // ----- 第二部分 静态参数数据
        /// <summary>
        /// 区站号 string
        /// </summary>
        public string AreaStation { get; set; }

        /// <summary>
        /// 雷达型号：远距离（LR）中距离（MR）近距离（CR）	string
        /// </summary>
        public string Type { get; set; }
        
        /// <summary>
        /// 经度（存储数据= 经度（xxx.xxxx度）*10000），如经度为120.2356度）
        /// </summary>
        public float Lon { get; set; }
        
        /// <summary>
        /// 纬度（存储数据= 纬度（xx.xxxx度）*10000），如纬度为36.4518度）
        /// </summary>
        public float Lat { get; set; }

        /// <summary>
        /// 海拔高度
        /// </summary>
        public float Altitude { get; set; }

        /// <summary>
        /// 工作体制1：脉冲相干；2：连续波相干；3：其他 int
        /// </summary>
        public int WorkSystem { get; set; }

        /// <summary>
        /// 激光器的波长，单位nm int
        /// </summary>
        public int Wavelength { get; set; }

        /// <summary>
        /// 脉冲宽度，单位ns   int
        /// </summary>
        public int PulseWidth { get; set; }

        /// <summary>
        /// 重复频率，单位kHz, 如果是连续光，数值是“0”	int
        /// </summary>
        public int PRF { get; set; }

        /// <summary>
        /// 望远镜口径（整数形式，单位mm）	int
        /// </summary>
        public int TelescopeAperture { get; set; }
        
        /// <summary>
        /// 发散角（整数形式，单位μrad）	int
        /// </summary>
        public int DivergenceAngle { get; set; }

        /// <summary>
        /// 接收视场角（整数形式，单位μrad）	int
        /// </summary>
        public int FOV { get; set; }
        
        /// <summary>
        /// 软件版本号   string
        /// </summary>
        public string SoftwareVersion { get; set; }


        //----- 第三部分 运行模式参数数据
        /// <summary>
        /// 不需要设置值
        /// 儒略日（Julian）表示，自1970年1月1日开始，每增加1天，计数增加1。	int
        /// </summary>
        public int Julian { get; set; }

        /// <summary>
        /// 不需要设置值
        /// 状态数据收集结束时间(秒, 自00:00开始),每增加1秒钟，计数增加1。	int
        /// </summary>
        public int RadialEndTime { get; set; }

        /// <summary>
        /// 状态文件时间
        /// </summary>
        public DateTime FileTime { get; set; }


        /// <summary>
        /// <ScanType>	        二层子节点 扫描类型
        ///1：体扫
        ///2：单层PPI
        ///3：单层RHI
        ///4：单层扇扫
        ///5：扇体扫
        ///6：多层RHI
        ///7：DBS
        ///：特殊扫描方式
        ///int
        /// </summary>
        public int ScanType { get; set; }

        /// <summary>
        /// 体扫时，根据设定任务确定的扫描层数 int
        /// </summary>
        public int CutNumber { get; set; }

        /// <summary>
        /// 系统状态（0：维护，1：标定，2：运行，3：待机，4：故障）	int
        /// </summary>
        public int SystemStatus { get; set; }

        /// <summary>
        /// 仰角（编码方式：[数值/8.]*[180./ 4096.]=度）	float
        /// </summary>
        public float Elevation { get; set; }

        /// <summary>
        /// 方位角（编码方式：[数值/8.]*[180./ 4096.]=度）如果定点测量，无方位角信息，则显示“0”	float
        /// </summary>
        public float Azimuth { get; set; }


        //----- 第四部分 运行环境参数数据
        /// <summary>
        /// 激光器温度
        /// </summary>
        public float LaserTemp { get; set; }

        /// <summary>
        /// 雷达内部环境工作温度
        /// </summary>
        public float LidarInT { get; set; }

        /// <summary>
        /// 雷达内部环境工作湿度
        /// </summary>
        public float LidarInRh { get; set; }

        /// <summary>
        /// 雷达外部环境工作温度
        /// </summary>
        public float LidarOutT { get; set; }

        /// <summary>
        /// 雷达外部环境工作湿度
        /// </summary>
        public float LidarOutRh { get; set; }

        /// <summary>
        /// 外部气压值（整数形式，单位：Pa）
        /// </summary>
        public float LidarOutPa { get; set; }

        /// <summary>
        /// 0：无雨，1：下雨   int
        /// </summary>
        public int IsRain { get; set; }

        //----- 第五部分 运行状态参数数据
        /// <summary>
        /// 硬盘空间数据存储剩余空间（单位：GB）	float
        /// </summary>
        public float HardDisk { get; set; }

        /// <summary>
        /// 内存空间（单位：GB）	float
        /// </summary>
        public float Memory { get; set; }

        /// <summary>
        /// 激光器总工作时间（单位：h）	float
        /// </summary>
        public float LaserWorkTime { get; set; }

        /// <summary>
        /// 发射激光功率（单位：mW）	float
        /// </summary>
        public float LaserPower { get; set; }

        /// <summary>
        /// 距离分辨率（单位：m）	float
        /// </summary>
        public float RangeResolution { get; set; }

        /// <summary>
        /// 采集卡状态, 1：正常；-999：异常 int
        /// </summary>
        public int AcqCard { get; set; }

        /// <summary>
        /// 探测器状态, 1：正常；-999：异常 int
        /// </summary>
        public int DetectorState { get; set; }
        
        /// <summary>
        /// 激光器状态, 1：正常；-999：异常 int
        /// </summary>
        public int LaserState { get; set; }

        /// <summary>
        /// 伺服状态
        /// 1：电机1正常
        /// 2：电机2正常
        /// …
        /// -998：电机2异常
        /// -999：电机1异常
        /// int
        /// </summary>
        public int ServoState { get; set; }

        /// <summary>
        /// 通信状态, 1：正常；-999：异常  int
        /// </summary>
        public int CommunicationStatus { get; set; }



    }
}
