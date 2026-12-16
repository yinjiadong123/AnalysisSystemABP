using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    /// <summary>
    /// 公共数据块
    /// </summary>
    public class CommonBlock
    {

        /// --------------- 一、通用头(GENERIC HEADER)	32字节 ---------------
        /// <summary>
        /// 魔术字 (Magic Number)	Integer×4	0x4344574C (2)	固定标志，用来指示雷达数据文件。	0~3
        /// 注（2）采用“CDWL”四个字母的ASCII十六进制值，表示“Coherent doppler Wind Lidar”；
        /// </summary>
        public string MagicNumber { get; set; }

        /// <summary>
        /// 主版本号(Magic Number)	Integer×1	1~255		4
        /// </summary>
        public Byte MajorVersion { get; set; }

        /// <summary>
        /// 次版本号(Minor Version) Integer×1	0~255		5
        /// </summary>
        public Byte MinorVersion { get; set; }

        /// <summary>
        /// 文件类型(3) (Generic Type) Integer×1	1~2	设置为2	  6
        /// （3）参考天气雷达基数据格式。其中1表示基数据，2表示气象产品数据。针对测风激光雷达产品数据，此字段填写固定值2。
        /// </summary>
        public Byte GenericType { get; set; }

        /// <summary>
        /// 产品代码(Product Code) Integer×1	1~100	参考表5-2。设置为0表示无效	7
        /// or
        /// 基数据代码（4）(Product Code)	Integer×1	1~100	设置为 0 表示无效	7
        /// </summary>
        public Byte ProductCode { get; set; }

        /// 保留字段(Reserved) N/A N/A		8~31

        /// --------------- 二、站点配置(SITE CONFIGURATION)	128字节 ---------------
        /// <summary>
        /// 站号  (Site Code) String  N/A N/A 站号具有唯一性，用来区别不同的雷达站，如Z9010。	0~15
        /// </summary>
        public string SiteCode { get; set; }

        /// <summary>
        /// 站名 (Site Name) String  N/A N/A 站点名称，建议拼音方式表达，如BeiJing。如果站点的拼音重复，则在拼音后使用下划线加雷达站号的方法区分，如BeiJing_Z9010	16~39
        /// </summary>
        public string SiteName { get; set; }

        /// <summary>
        /// 经度 (Longitude) Real×4	度	-180.0~180.0	激光雷达站所在位置经度	44~47
        /// </summary>
        public float Longitude { get; set; }

        /// <summary>
        /// 纬度 (Latitude) Real×4	度	-90.0~90.0	激光雷达站所在位置纬度	40~43
        /// </summary>
        public float Latitude { get; set; }

        /// <summary>
        /// 站点高度 (Site Height) Real×4	米	-160.0~9000.0	激光雷达所在位置的海拔高度	48~51
        /// </summary>
        public float SiteHeight { get; set; }

        /// <summary>
        /// 发射窗口高度 (Window Height) Real×4	米	0.0~1000.0	发射窗口距离地面的高度	52~55
        /// </summary>
        public float WindowHeight { get; set; }

        /// <summary>
        /// 激光波长 (Wavelength) Integer×4	纳米	1~100000		56~59
        /// </summary>
        public int Wavelength { get; set; }

        /// <summary>
        /// 软件版本号 (Software Build Number)	Scaled Integer×2	N/A	0~9999(1)	泛指负责从硬件获取数据的软件的版本(上位机软件、FPGA程序等)    60~61
        /// </summary>
        public UInt16 SoftwareBuildNumber { get; set; }

        /// <summary>
        /// 雷达类型 (Radar Type) Integer×1	N/A N/A	1：脉冲相干 2：连续波相干3：其他	62
        /// </summary>
        public Byte RadarType { get; set; }

        /// <summary>
        /// 保留字段(Reserved) N/A N/A N/A		63~127
        /// </summary>

        /// --------------- 三、任务配置(TASK CONFIGURATION)	256	扫描任务配置 见表4-4 ---------------
        /// <summary>
        /// 任务名称 (Task Name) String  N/A ASCII		0~31
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// 任务描述  (Task Description) String  N/A ASCII		32~159
        /// </summary>
        public string TaskDescription { get; set; }

        /// <summary>
        /// 扫描类型 (Scan Type) Integer×1	N/A	1~8
        /// 1：体扫
        /// 2：单层PPI
        /// 3：单层RHI
        /// 4：单层扇扫
        /// 5：扇体扫
        /// 6：多层RHI
        /// 7：DBS
        /// 8：特殊扫描方式
        /// 160
        /// </summary>
        public Byte ScanType { get; set; }

        /// <summary>
        /// 脉冲宽度 (Pulse Width) Integer×4	纳秒	1~1000000	半高全宽(FWHM) 161~164
        /// </summary>
        public UInt32 PulseWidth { get; set; }

        /// <summary>
        /// 扫描起始时间戳 (Start Timestamp) Integer×8	秒 扫描开始时间为UTC标准时间计数,1970年1月1日0时为起始计数基准点到当前时刻的总秒数	165~172
        /// </summary>
        public UInt64 StartTimestamp { get; set; }

        /// <summary>
        /// 扫描层数 (Cut Number) Integer×1	N/A	1~255	根据扫描任务确定的扫描层数	173
        /// </summary>
        public Byte CutNumber { get; set; }

        /// <summary>
        /// 扫描头指北修正(1)	Real×4	度	-90.0~90.0		174~177
        /// </summary>
        public float ScanNorth { get; set; }

        /// <summary>
        /// AOM 频移量	Real×8	MHz	0.0~200.0		178~185
        /// </summary>
        public float AOMOffset { get; set; }

        /// <summary>
        /// 保留字段(Reserved)	N/A	N/A	N/A		186~255
        /// </summary>

        /// --------------- 四、扫描配置提供具体扫描配置信息。每个扫描配置信息由 128 个字节组成，---------------
        /// <summary>
        /// 扫描配置 128字节，可以是多个
        /// </summary>
        public virtual List<CutConfiguration> CutConfigurationList
        { 
            get; 
            set; 
        }
    }
}
