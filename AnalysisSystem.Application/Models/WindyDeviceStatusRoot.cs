using AnalysisSystem.Application.Contracts;
using AnalysisSystem.Application.Contracts.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AnalysisSystem.Application.Models
{
    // 注意: 生成的代码可能至少需要 .NET Framework 4.5 或 .NET Core/Standard 2.0。
    /// <remarks/>
    [System.SerializableAttribute]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false, ElementName = "LidarStatus")]
    public class WindyDeviceStatusRoot
    {
        private GeneHeader geneHeaderField;

        private LidarStaticParms lidarStaticParmsField;

        private LidarWorkingModes lidarWorkingModesField;

        private LidarWorkingEnvironment lidarWorkingEnvironmentField;

        private LidarWorkingStatus lidarWorkingStatusField;

        /// <summary>
        /// Gets or sets 通用头数据
        /// </summary>
        public GeneHeader GeneHeader
        {
            get
            {
                return this.geneHeaderField;
            }

            set
            {
                this.geneHeaderField = value;
            }
        }

        /// <summary>
        /// Gets or sets 激光雷达静态参数数据
        /// </summary>
        public LidarStaticParms LidarStaticParms
        {
            get
            {
                return this.lidarStaticParmsField;
            }
            set
            {
                this.lidarStaticParmsField = value;
            }
        }

        /// <summary>
        /// Gets or sets 激光雷达运行模式参数数据
        /// </summary>
        public LidarWorkingModes LidarWorkingModes
        {
            get
            {
                return this.lidarWorkingModesField;
            }
            set
            {
                this.lidarWorkingModesField = value;
            }
        }

        /// <summary>
        /// Gets or sets 激光雷达运行环境参数数据
        /// </summary>
        public LidarWorkingEnvironment LidarWorkingEnvironment
        {
            get
            {
                return this.lidarWorkingEnvironmentField;
            }
            set
            {
                this.lidarWorkingEnvironmentField = value;
            }
        }

        /// <summary>
        /// Gets or sets 激光雷达运行状态参数数据
        /// </summary>
        public LidarWorkingStatus LidarWorkingStatus
        {
            get
            {
                return this.lidarWorkingStatusField;
            }
            set
            {
                this.lidarWorkingStatusField = value;
            }
        }
    }
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class GeneHeader
    {

        private int dataTypeField;

        private string versionField;

        /// <summary>
		/// Gets or sets 1表示Lidar状态数据
		/// </summary>
        public int dataType
        {
            get
            {
                return this.dataTypeField;
            }
            set
            {
                this.dataTypeField = value;
            }
        }

        /// <summary>
		/// Gets or sets 记录格式版本号（本文定义的格式版本号为ZT1.0）
		/// </summary>
        public string version
        {
            get
            {
                return this.versionField;
            }
            set
            {
                this.versionField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LidarStaticParms
    {

        private string areaStationField;

        private string typeField;

        private int lonField;

        private int latField;

        private int altitudeField;

        private int workSystemField;

        private int wavelengthField;

        private int pulseWidthField;

        private int pRFField;

        private int telescopeApertureField;

        private int divergenceAngleField;

        private int fOVField;

        private string softwareVersionField;

        /// <summary>
        /// Gets or sets 区站号（气象局规定），如北京站54511
        /// </summary>
        public string AreaStation
        {
            get
            {
                return this.areaStationField;
            }
            set
            {
                this.areaStationField = value;
            }
        }

        /// <summary>
		/// 雷达型号：远距离（LR）中距离（MR）近距离（CR）
		/// </summary>
        public string Type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <summary>
		/// Gets or sets 经度（存储数据=经度（xxx.xxxx度）*10000）
		/// </summary>
        [Remark("经度")]
        public int Lon
        {
            get
            {
                return this.lonField;
            }
            set
            {
                this.lonField = value;
            }
        }

        /// <summary>
		/// Gets or sets 纬度（存储数据=纬度（xx.xxxx度）*10000）
		/// </summary>
        [Remark("纬度")]
        public int Lat
        {
            get
            {
                return this.latField;
            }
            set
            {
                this.latField = value;
            }
        }

        /// <summary>
        /// Gets or sets 海拔高度（存储数据=海拔高度（xx.xx m）*100）
		/// </summary>
        [Remark("海拔高度")]
        public int Altitude
        {
            get
            {
                return this.altitudeField;
            }
            set
            {
                this.altitudeField = value;
            }
        }

        /// <summary>
        /// Gets or sets 工作体制1：脉冲相干；2：连续波相干；3：其他
        /// </summary>
        [Remark("工作体制")]
        public int WorkSystem
        {
            get
            {
                return this.workSystemField;
            }
            set
            {
                this.workSystemField = value;
            }
        }

        /// <summary>
        /// Gets or sets 发射波长,单位nm
        /// </summary>
        [Remark("发射波长")]
        public int Wavelength
        {
            get
            {
                return this.wavelengthField;
            }
            set
            {
                this.wavelengthField = value;
            }
        }

        /// <summary>
		/// Gets or sets 脉冲宽度,单位ns
		/// </summary>
        [Remark("脉冲宽度")]
        public int PulseWidth
        {
            get
            {
                return this.pulseWidthField;
            }
            set
            {
                this.pulseWidthField = value;
            }
        }

        /// <summary>
		/// Gets or sets 重复频率,单位kHz, 如果是连续光，数值是“0”
		/// </summary>
        [Remark("重复频率")]
        public int PRF
        {
            get
            {
                return this.pRFField;
            }
            set
            {
                this.pRFField = value;
            }
        }

        /// <summary>
		/// Gets or sets 望远镜口径（整数形式，单位mm）
		/// </summary>
        //[Remark("望远镜口径")]
        //public byte TelescopeAperture
        //{
        //    get
        //    {
        //        return this.telescopeApertureField;
        //    }
        //    set
        //    {
        //        this.telescopeApertureField = value;
        //    }
        //}

        /// <summary>
		/// Gets or sets 发散角（整数形式，单位μrad）
		/// </summary>
        //[Remark("发散角")]
        //public byte DivergenceAngle
        //{
        //    get
        //    {
        //        return this.divergenceAngleField;
        //    }
        //    set
        //    {
        //        this.divergenceAngleField = value;
        //    }
        //}

        /// <summary>
		/// Gets or sets 接收视场角（整数形式，单位μrad）
		/// </summary>
        //[Remark("接收视场角")]
        //public byte FOV
        //{
        //    get
        //    {
        //        return this.fOVField;
        //    }
        //    set
        //    {
        //        this.fOVField = value;
        //    }
        //}

        /// <summary>
		/// Gets or sets 软件版本号
		/// </summary>
        public string SoftwareVersion
        {
            get
            {
                return this.softwareVersionField;
            }
            set
            {
                this.softwareVersionField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LidarWorkingModes
    {

        private int julianField;

        private int radialEndTimeField;

        private int scanTypeField;

        private int cutNumberField;

        private int systemStatusField;

        private float elevationField;

        private float azimuthField;

        /// <summary>
        /// Gets or sets 儒略日，表示自1970年1月1日开始计
        /// </summary>
        [XmlElement("julian")]
        public int Julian
        {
            get
            {
                return this.julianField;
            }
            set
            {
                this.julianField = value;
            }
        }

        /// <summary>
		/// Gets or sets 状态数据收集结束时间(秒,自00:00开始)
		/// </summary>
		[XmlElement("radialEndTime")]
        public int RadialEndTime
        {
            get
            {
                return this.radialEndTimeField;
            }
            set
            {
                this.radialEndTimeField = value;
            }
        }

        /// <summary>
        /// Gets or sets 扫描类型（1：体扫，2：单层PPI，3：单层RHI，4：单层扇扫，5：扇体扫，6：多层RHI，7：DBS，8：特殊扫描方式）
        /// </summary>
        [Remark("扫描类型")]
        public int ScanType
        {
            get
            {
                return this.scanTypeField;
            }
            set
            {
                this.scanTypeField = value;
            }
        }

        /// <summary>
        /// Gets or sets 体扫时扫描层数
        /// </summary>
        public int CutNumber
        {
            get
            {
                return this.cutNumberField;
            }
            set
            {
                this.cutNumberField = value;
            }
        }

        /// <summary>
        /// Gets or sets 系统状态（0：维护，1：标定，2：运行，3：待机，4：故障）
        /// </summary>
        [Remark("系统状态")]
        public int SystemStatus
        {
            get
            {
                return this.systemStatusField;
            }
            set
            {
                this.systemStatusField = value;
            }
        }

        /// <summary>
        /// Gets or sets 仰角 （编码方式：[数值/8.]*[180./4096.]=度）
        /// </summary>
        [Remark("仰角")]
        public float Elevation
        {
            get
            {
                return this.elevationField;
            }
            set
            {
                this.elevationField = value;
            }
        }

        /// <summary>
        /// Gets or sets 方位角（编码方式：[数值/8.]*[180./4096.]=度），如果定点测量，无方位角信息，则显示“0”
        /// </summary>
        [Remark("方位角")]
        public float Azimuth
        {
            get
            {
                return this.azimuthField;
            }
            set
            {
                this.azimuthField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LidarWorkingEnvironment
    {
        private int laserTempField;

        private int lidarInTField;

        private int lidarInRhField;

        private int lidarOutTField;

        private int lidarOutRhField;

        private int lidarOutPaField;

        private int isRainField;

        /// <summary>
		/// Gets or sets 激光器温度（存储方式：温度（xx.x℃）*10）
		/// </summary>
        [Remark("激光器温度")]
        public int LaserTemp
        {
            get
            {
                return this.laserTempField;
            }
            set
            {
                this.laserTempField = value;
            }
        }

        /// <summary>
		/// Gets or sets 雷达内部环境工作温度（存储方式：温度（xx.x℃）*10）
		/// </summary>
        [Remark("雷达内部环境工作温度")]
        public int LidarInT
        {
            get
            {
                return this.lidarInTField;
            }
            set
            {
                this.lidarInTField = value;
            }
        }

        /// <summary>
		/// Gets or sets 雷达内部环境工作湿度（存储方式：整数保存，单位%）
		/// </summary>
        [Remark("雷达内部环境工作湿度")]
        public int LidarInRh
        {
            get
            {
                return this.lidarInRhField;
            }
            set
            {
                this.lidarInRhField = value;
            }
        }

        /// <summary>
		/// Gets or sets 雷达外部环境工作温度（存储方式：温度（xx.x℃）*10）
		/// </summary>
        [Remark("雷达外部环境工作温度")]
        public int LidarOutT
        {
            get
            {
                return this.lidarOutTField;
            }
            set
            {
                this.lidarOutTField = value;
            }
        }

        /// <summary>
		/// Gets or sets 雷达外部环境工作湿度（存储方式：整数保存，单位%）
		/// </summary>
        [Remark("雷达外部环境工作湿度")]
        public int LidarOutRh
        {
            get
            {
                return this.lidarOutRhField;
            }
            set
            {
                this.lidarOutRhField = value;
            }
        }

        /// <summary>
		/// Gets or sets 雷达外部气压值（整数形式，单位：Pa）
		/// </summary>
        [Remark("雷达外部气压值")]
        public int LidarOutPa
        {
            get
            {
                return this.lidarOutPaField;
            }
            set
            {
                this.lidarOutPaField = value;
            }
        }

        /// <summary>
		/// Gets or sets 0：无雨，1：下雨
		/// </summary>
        [Remark("是否下雨")]
        public int IsRain
        {
            get
            {
                return this.isRainField;
            }
            set
            {
                this.isRainField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LidarWorkingStatus
    {

        private float hardDiskField;

        private float memoryField;

        private float laserWorkTimeField;

        private float laserPowerField;

        private float rangeResolutionField;

        private int acqCardField;

        private int detectorStateField;

        private int laserStateField;

        private int servoStatField;

        private int communicationStatusField;

        /// <summary>
		/// Gets or sets 硬盘数据存储剩余空间,单位GB
		/// </summary>
        [Remark("硬盘数据存储剩余空间")]
        public float HardDisk
        {
            get
            {
                return this.hardDiskField;
            }
            set
            {
                this.hardDiskField = value;
            }
        }

        /// <summary>
		/// Gets or sets 内存空间,单位GB
		/// </summary>
        [Remark("内存空间")]
        public float Memory
        {
            get
            {
                return this.memoryField;
            }
            set
            {
                this.memoryField = value;
            }
        }

        /// <summary>
		/// Gets or sets 激光器总工作时间（单位：h）
		/// </summary>
        [Remark("激光器总工作时间")]
        public float LaserWorkTime
        {
            get
            {
                return this.laserWorkTimeField;
            }
            set
            {
                this.laserWorkTimeField = value;
            }
        }

        /// <summary>
		/// Gets or sets 发射激光功率（单位：mW）
		/// </summary>
        [Remark("发射激光功率")]
        public float LaserPower
        {
            get
            {
                return this.laserPowerField;
            }
            set
            {
                this.laserPowerField = value;
            }
        }

        /// <summary>
        /// Gets or sets 距离分辨率（单位m）
        /// </summary>
        [Remark("距离分辨率")]
        public float RangeResolution
        {
            get
            {
                return this.rangeResolutionField;
            }
            set
            {
                this.rangeResolutionField = value;
            }
        }

        /// <summary>
        /// Gets or sets 采集卡状态, 1：正常；-999：异常
        /// </summary>
        public int AcqCard
        {
            get
            {
                return this.acqCardField;
            }
            set
            {
                this.acqCardField = value;
            }
        }

        /// <summary>
		/// Gets or sets 探测器状态, 1：正常；-999：异常
		/// </summary>
        public int DetectorState
        {
            get
            {
                return this.detectorStateField;
            }
            set
            {
                this.detectorStateField = value;
            }
        }

        /// <summary>
		/// Gets or sets 激光器状态, 1：正常；-999：异常
		/// </summary>
        public int LaserState
        {
            get
            {
                return this.laserStateField;
            }
            set
            {
                this.laserStateField = value;
            }
        }

        /// <summary>
        /// Gets or sets 1：电机1正常，2：电机2正常，-998：电机2异常，-999：电机1异常
        /// </summary>
        public int ServoStat
        {
            get
            {
                return this.servoStatField;
            }
            set
            {
                this.servoStatField = value;
            }
        }

        /// <summary>
		/// Gets or sets 通信状态, 1：正常；-999：异常
		/// </summary>
        public int CommunicationStatus
        {
            get
            {
                return this.communicationStatusField;
            }
            set
            {
                this.communicationStatusField = value;
            }
        }
    }
}
