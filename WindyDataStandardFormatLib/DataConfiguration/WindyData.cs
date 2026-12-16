using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindyDataStandardFormatLib.DataConfiguration
{
    public class WindyData
    {
        /// --------------- 一、通用头(GENERIC HEADER) ---------------
        /// <summary>
        /// CDWL，表示“Coherent doppler Wind Lidar”
        /// 不用设置
        /// </summary>
        public string MagicNumber { get; set; }

        /// <summary>
        /// 主版本号(Magic Number)
        /// </summary>
        public Byte MajorVersion { get; set; }

        /// <summary>
        /// 次版本号(Minor Version)
        /// </summary>
        public Byte MinorVersion { get; set; }

        /// <summary>
        /// 文件类型：1表示基数据，2表示气象产品数据
        /// </summary>
        public Byte GenericType { get; set; }

        /// <summary>
        /// 基数据文件设置为1
        /// or
        /// 产品文件设置如下值（设置为0表示无效）
        /// ----- PPI或RHI
        /// 091 综合风切变
        /// 092 水平风速
        /// 093 水平风向
        /// 094 垂直风速
        /// ----- DBS
        /// 095 实时风廓线
        /// 096 分钟级风廓线
        /// 097 半小时风廓线
        /// 098 一小时风廓线
        /// </summary>
        public Byte ProductCode { get; set; }

        /// --------------- 二、站点配置(SITE CONFIGURATION) ---------------
        /// <summary>
        /// 站号 (Site Code) 站号具有唯一性，用来区别不同的雷达站，如Z9010
        /// </summary>
        public string SiteCode { get; set; }

        /// <summary>
        /// 站名 (Site Name) 建议拼音方式表达，如BeiJing。如果站点的拼音重复，则在拼音后使用下划线加雷达站号的方法区分，如BeiJing_Z9010
        /// </summary>
        public string SiteName { get; set; }

        /// <summary>
        /// 纬度 (Latitude) 激光雷达站所在位置的纬度
        /// </summary>
        public float Longitude { get; set; }

        /// <summary>
        /// 经度 (Longitude) 激光雷达站所在位置经度
        /// </summary>
        public float Latitude { get; set; }

        /// <summary>
        /// 站点高度 (Site Height) 激光雷达所在位置的海拔高度 
        /// </summary>
        public float SiteHeight { get; set; }

        /// <summary>
        /// 发射窗口高度 (Window Height) 发射窗口距离地面的高度，单位米
        /// </summary>
        public float WindowHeight { get; set; }

        /// <summary>
        /// 激光波长 (Wavelength) 单位：纳米	1~100000 
        /// </summary>
        public int Wavelength { get; set; }

        /// <summary>
        /// 软件版本号 (Software Build Number) 泛指负责从硬件获取数据的软件的版本(上位机软件、FPGA程序等)
        /// </summary>
        public UInt16 SoftwareBuildNumber { get; set; }

        /// <summary>
        /// 雷达类型 (Radar Type) 	1：脉冲相干 2：连续波相干3：其他 
        /// </summary>
        public Byte RadarType { get; set; }


        /// --------------- 三、任务配置(TASK CONFIGURATION)	256	扫描任务配置 见表4-4 ---------------
        /// <summary>
        /// 任务名称 (Task Name)
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// 任务描述  (Task Description)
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
        /// 脉冲宽度 (Pulse Width) Integer×4	纳秒	1~1000000	半高全宽(FWHM)
        /// </summary>
        public UInt32 PulseWidth { get; set; }

        /// <summary>
        /// 扫描起始时间戳 (Start Timestamp) 扫描开始时间为UTC标准时间计数
        /// </summary>
        public DateTime StartTimestamp { get; set; }

        /// <summary>
        /// 扫描层数 (Cut Number) 根据扫描任务确定的扫描层数
        /// </summary>
        public Byte CutNumber { get; set; }

        /// <summary>
        /// 扫描头指北修正(1) -90.0~90.0
        /// </summary>
        public float ScanNorth { get; set; }

        /// <summary>
        /// AOM 频移量 MHz	0.0~200.0
        /// </summary>
        public float AOMOffset { get; set; }


        /// <summary>
        /// 扫描配置，可以是多个
        /// </summary>
        public virtual List<CutConfiguration> CutConfigurationList
        {
            get;
            set;
        }

        /// <summary>
        /// 基数据中的径向数据，基数据设置
        /// </summary>
        public List<WindyBaseRadial> WindyBaseRadialMomentList { get; set; }


        /// ---------------------- 产品数据(以下是产品数据设置，基数据不需要设置) ---------------------
        /// <summary>
        /// 产品名  (Product Name) String  N/A N/A 表B.11所列的产品用字符串表示，例如填入“CNR”、“V”等。英文缩写
        /// </summary>
        //public string ProductName { get; set; }

        /// <summary>
        /// 产品生成时间  (Product Generation Time)
        /// </summary>
        public DateTime ProductGenerationTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 产品数据结束时间  (Product End Time)
        /// </summary>
        public DateTime ProductEndTime { get; set; } = DateTime.Now;


        /// <summary>
        /// --------- ① 产品数据 - 径向格式
        /// 载噪比 CNR   径向速度 V       谱宽 W      谱强 I       可信度 CL
        /// 010 PPI       020 PPI         030 PPI     040 PPI      050 PPI
        /// 011 RHI       021 RHI         031 RHI     041 RHI      051 RHI
        /// 012 THI       022 THI         032 THI     042 THI      052 THI
        /// 013 TRI       023 TRI         033 TRI     043 TRI      053 TRI
        /// </summary>
        public List<WindyProductRadial> WindyProductRadialList { get; set; }

        /// <summary>
        /// --------- ② 产品数据 - 栅格数据
        /// 091 综合风切变
        /// 092 水平风速
        /// 093 水平风向
        /// 094 垂直风速
        /// </summary>
        public WindyProductRaster WindyProductRaster { get; set; }

        /// <summary>
        /// --------- ③ 产品数据 - 列表 TABLE 数据
        /// 095 实时风廓线
        /// 096 分钟级风廓线
        /// 097 半小时风廓线
        /// 098 一小时风廓线
        /// </summary>
        public List<WindyProductTable> WindyProductTableList { get; set; }


        /// <summary>
        /// 099 可信度、标准差
        /// </summary>
        public List<WindyProductTableCLSDev> WindyProductTableCLSDevList { get; set; }

    }

}
