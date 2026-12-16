using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using WindyDataStandardFormatLib.DataConfiguration;
using WindyDataStandardFormatLib.Tools;

namespace WindyDataStandardFormatLib
{
    public class XMLService
    {
        public XmlDocument CreateStatusXML(Status status)
        {
            // 创建XmlDocument对象
            XmlDocument doc = new XmlDocument();

            // 创建Xml declaration
            XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
            doc.AppendChild(xmlDeclaration);

            // 创建根元素
            XmlElement rootElement = doc.CreateElement("LidarStatus");
            doc.AppendChild(rootElement);

            // 创建子元素
            // ----- 第一部分 通用头数据
            XmlElement geneHeaderElement = doc.CreateElement("GeneHeader");
            rootElement.AppendChild(geneHeaderElement);

            XmlElement dataTypeElement = doc.CreateElement("dataType"); // 给的样例文档里首字母小写，规范文档里是大写
            dataTypeElement.InnerText = status.DataType.ToString();
            geneHeaderElement.AppendChild(dataTypeElement);

            XmlElement versionElement = doc.CreateElement("version"); // 给的样例文档里首字母小写，规范文档里是大写
            versionElement.InnerText = status.Version.ToString();
            geneHeaderElement.AppendChild(versionElement);

            // ----- 第二部分 静态参数数据
            //< LidarStaticParms> 一层子节点   相干多普勒测风激光雷达静态参数块开始
            // <AreaStation>      二层子节点   区站号 string
            //<Type>              二层子节点 雷达型号：远距离（LR）中距离（MR）近距离（CR）	string
            //< Lon >             二层子节点   经度（存储数据 = 经度（xxx.xxxx度）*10000），如经度为120.2356度，存储值为1202356）	int
            //<Lat>               二层子节点 纬度（存储数据= 纬度（xx.xxxx度）*10000），如纬度为36.4518度，存储值为364518 int
            //<Altitude>          二层子节点 海拔高度（存储数据= 海拔高度（xx.xx m）*100）	int
            //<WorkSystem>        二层子节点 工作体制1：脉冲相干；2：连续波相干；3：其他 int
            //<Wavelength>        二层子节点 激光器的波长，单位nm int
            //< PulseWidth >      二层子节点   脉冲宽度，单位ns   int
            //<PRF>               二层子节点 重复频率，单位kHz, 如果是连续光，数值是“0”	int
            //<TelescopeAperture> 二层子节点 望远镜口径（整数形式，单位mm）	int
            //< DivergenceAngle > 二层子节点   发散角（整数形式，单位μrad）	int
            //<FOV>               二层子节点 接收视场角（整数形式，单位μrad）	int
            //< SoftwareVersion > 二层子节点   软件版本号   string
            //</ LidarStaticParms > 一层子节点   相干多普勒测风激光雷达静态参数块结束
            XmlElement lidarStaticParmsElement = doc.CreateElement("LidarStaticParms");
            rootElement.AppendChild(lidarStaticParmsElement);

            XmlElement areaStationElement = doc.CreateElement("AreaStation");
            areaStationElement.InnerText = status.AreaStation;
            lidarStaticParmsElement.AppendChild(areaStationElement);

            XmlElement typeElement = doc.CreateElement("Type");
            typeElement.InnerText = status.Type;
            lidarStaticParmsElement.AppendChild(typeElement);

            XmlElement lonElement = doc.CreateElement("Lon");
            lonElement.InnerText = (Math.Round(status.Lon, 4) * 10000).ToString();
            lidarStaticParmsElement.AppendChild(lonElement);

            XmlElement latElement = doc.CreateElement("Lat");
            latElement.InnerText = (Math.Round(status.Lat, 4) * 10000).ToString();
            lidarStaticParmsElement.AppendChild(latElement);

            XmlElement altitudeElement = doc.CreateElement("Altitude");
            altitudeElement.InnerText = (Math.Round(status.Altitude, 2) * 100).ToString();
            lidarStaticParmsElement.AppendChild(altitudeElement);

            XmlElement workSystemElement = doc.CreateElement("WorkSystem");
            workSystemElement.InnerText = status.WorkSystem.ToString();
            lidarStaticParmsElement.AppendChild(workSystemElement);

            XmlElement wavelengthElement = doc.CreateElement("Wavelength");
            wavelengthElement.InnerText = status.Wavelength.ToString();
            lidarStaticParmsElement.AppendChild(wavelengthElement);

            XmlElement pulseWidthElement = doc.CreateElement("PulseWidth");
            pulseWidthElement.InnerText = status.PulseWidth.ToString();
            lidarStaticParmsElement.AppendChild(pulseWidthElement);

            XmlElement PRFElement = doc.CreateElement("PRF");
            PRFElement.InnerText = status.PRF.ToString();
            lidarStaticParmsElement.AppendChild(PRFElement);

            XmlElement telescopeApertureElement = doc.CreateElement("TelescopeAperture");
            telescopeApertureElement.InnerText = status.TelescopeAperture.ToString();
            lidarStaticParmsElement.AppendChild(telescopeApertureElement);

            XmlElement divergenceAngleElement = doc.CreateElement("DivergenceAngle");
            divergenceAngleElement.InnerText = status.DivergenceAngle.ToString();
            lidarStaticParmsElement.AppendChild(divergenceAngleElement);

            XmlElement FOVElement = doc.CreateElement("FOV");
            FOVElement.InnerText = status.FOV.ToString();
            lidarStaticParmsElement.AppendChild(FOVElement);

            XmlElement softwareVersionElement = doc.CreateElement("SoftwareVersion");
            softwareVersionElement.InnerText = status.SoftwareVersion;
            lidarStaticParmsElement.AppendChild(softwareVersionElement);

            // ----- 第三部分 运行模式参数数据
            //< LidarWorkingModes > 一层子节点   相干多普勒测风激光雷达运行模式块开始
            //  <julian>            二层子节点   儒略日（Julian）表示，自1970年1月1日开始，每增加1天，计数增加1。	int
            //<radialEndTime>       二层子节点 状态数据收集结束时间(秒, 自00:00开始),每增加1秒钟，计数增加1。	int
            //<ScanType>            二层子节点 扫描类型
            //1：体扫
            //2：单层PPI
            //3：单层RHI
            //4：单层扇扫
            //5：扇体扫
            //6：多层RHI
            //7：DBS
            //8：特殊扫描方式
            //int
            //<CutNumber>             二层子节点 体扫时，根绝设定任务确定的扫描层数   int
            //< SystemStatus >        二层子节点   系统状态（0：维护，1：标定，2：运行，3：待机，4：故障）	int
            //<Elevation>             二层子节点 仰角（编码方式：[数值/ 8.]*[180./ 4096.] = 度）	float
            //<Azimuth>               二层子节点 方位角（编码方式：[数值/ 8.]*[180./ 4096.] = 度）如果定点测量，无方位角信息，则显示“0”	float
            //</ LidarWorkingModes >  一层子节点   相干多普勒测风激光雷达运行模式块结束
            XmlElement lidarWorkingModesElement = doc.CreateElement("LidarWorkingModes");
            rootElement.AppendChild(lidarWorkingModesElement);

            XmlElement julianElement = doc.CreateElement("julian");
            julianElement.InnerText = Convert.ToInt32(DateTimeUtil.CalcJulian(status.FileTime)).ToString();
            lidarWorkingModesElement.AppendChild(julianElement);

            XmlElement radialEndTimeElement = doc.CreateElement("radialEndTime");
            DateTime midnight = new DateTime(status.FileTime.Year, status.FileTime.Month, status.FileTime.Day, 0, 0, 0);
            radialEndTimeElement.InnerText = DateTimeUtil.CalcDiffSeconds(midnight, status.FileTime).ToString();
            lidarWorkingModesElement.AppendChild(radialEndTimeElement);

            XmlElement scanTypeElement = doc.CreateElement("ScanType");
            scanTypeElement.InnerText = status.ScanType.ToString();
            lidarWorkingModesElement.AppendChild(scanTypeElement);

            XmlElement cutNumberElement = doc.CreateElement("CutNumber");
            cutNumberElement.InnerText = status.CutNumber.ToString();
            lidarWorkingModesElement.AppendChild(cutNumberElement);

            XmlElement systemStatusElement = doc.CreateElement("SystemStatus");
            systemStatusElement.InnerText = status.SystemStatus.ToString();
            lidarWorkingModesElement.AppendChild(systemStatusElement);

            XmlElement elevationElement = doc.CreateElement("Elevation");
            float elevationVal = 0f;
            if (0 != status.Elevation)
            {
                elevationVal = (status.Elevation / 8) * (180f / 4096f);
            }
            elevationElement.InnerText = elevationVal.ToString();
            lidarWorkingModesElement.AppendChild(elevationElement);

            XmlElement azimuthElement = doc.CreateElement("Azimuth");
            float azimuthVal = 0f;
            if (0 != status.Azimuth)
            {
                azimuthVal = (status.Azimuth / 8) * (180f / 4096f);
            }
            azimuthElement.InnerText = azimuthVal.ToString();
            lidarWorkingModesElement.AppendChild(azimuthElement);

            // -----第四部分 运行环境参数数据
            //<LidarWorkingEnvironment>   一层子节点   相干多普勒测风激光雷达运行环境块开始
            //<LaserTemp>                 二层子节点   激光器温度（存储方式：温度（xx.x℃）*10）	int
            //<LidarInT>                  二层子节点 雷达内部环境工作温度（存储方式：温度（xx.x℃）*10）	int
            //<LidarInRh>                 二层子节点 雷达内部环境工作湿度（存储方式：整数保存，单位%）	int
            //<LidarOutT>                 二层子节点 雷达外部环境工作温度（存储方式：温度（xx.x℃）*10）	int
            //<LidarOutRh>                二层子节点 雷达外部环境工作湿度（存储方式：整数保存，单位%）	int
            //<LidarOutPa>                二层子节点 外部气压值（整数形式，单位：Pa）	int
            //< IsRain > 二层子节点   0：无雨，1：下雨   int
            //</ LidarWorkingEnvironment > 一层子节点   相干多普勒测风激光雷达运行环境块结束
            XmlElement lidarWorkingEnvironmentElement = doc.CreateElement("LidarWorkingEnvironment");
            rootElement.AppendChild(lidarWorkingEnvironmentElement);

            XmlElement laserTempElement = doc.CreateElement("LaserTemp");
            laserTempElement.InnerText = (Math.Round(status.LaserTemp, 1) * 10).ToString();
            lidarWorkingEnvironmentElement.AppendChild(laserTempElement);

            XmlElement lidarInTElement = doc.CreateElement("LidarInT");
            lidarInTElement.InnerText = (Math.Round(status.LidarInT, 1) * 10).ToString();
            lidarWorkingEnvironmentElement.AppendChild(lidarInTElement);

            XmlElement lidarInRhElement = doc.CreateElement("LidarInRh");
            lidarInRhElement.InnerText = status.LidarInRh.ToString();
            lidarWorkingEnvironmentElement.AppendChild(lidarInRhElement);

            XmlElement lidarOutTElement = doc.CreateElement("LidarOutT");
            lidarOutTElement.InnerText = (Math.Round(status.LidarOutT, 1) * 10).ToString();
            lidarWorkingEnvironmentElement.AppendChild(lidarOutTElement);

            XmlElement lidarOutRhElement = doc.CreateElement("LidarOutRh");
            lidarOutRhElement.InnerText = status.LidarOutRh.ToString();
            lidarWorkingEnvironmentElement.AppendChild(lidarOutRhElement);

            XmlElement lidarOutPaElement = doc.CreateElement("LidarOutPa");
            lidarOutPaElement.InnerText = status.LidarOutPa.ToString();
            lidarWorkingEnvironmentElement.AppendChild(lidarOutPaElement);

            XmlElement isRainElement = doc.CreateElement("IsRain");
            isRainElement.InnerText = status.IsRain.ToString();
            lidarWorkingEnvironmentElement.AppendChild(isRainElement);


            // ----- 第五部分 运行状态参数数据
            //< LidarWorkingStatus >  一层子节点   激光雷达运行状态块开始
            //<HardDisk>              二层子节点   硬盘空间数据存储剩余空间（单位：GB）	float
            //<Memory>                二层子节点 内存空间（单位：GB）	float
            //< LaserWorkTime >       二层子节点   激光器总工作时间（单位：h）	float
            //<LaserPower>            二层子节点 发射激光功率（单位：mW）	float
            //< RangeResolution >     二层子节点   距离分辨率（单位：m）	float
            //<AcqCard>               二层子节点 采集卡状态, 1：正常；-999：异常 int
            //<DetectorState>         二层子节点 探测器状态, 1：正常；-999：异常 int
            //<LaserState>            二层子节点 激光器状态, 1：正常；-999：异常 int
            //<ServoState>            二层子节点 伺服状态，
            //1：电机1正常
            //2：电机2正常
            //…
            //-998：电机2异常
            //- 999：电机1异常
            //int
            //<Communication status>  二层子节点   通信状态, 1：正常；-999：异常  int
            //</ LidarWorkingStatus > 一层子节点   激光雷达运行状态块结束
            //</ LidarStatus > 根节点     表示该文件雷达状态信息结束
            XmlElement lidarWorkingStatusElement = doc.CreateElement("LidarWorkingStatus");
            rootElement.AppendChild(lidarWorkingStatusElement);

            XmlElement hardDiskElement = doc.CreateElement("HardDisk");
            hardDiskElement.InnerText = status.HardDisk.ToString();
            lidarWorkingStatusElement.AppendChild(hardDiskElement);

            XmlElement memoryElement = doc.CreateElement("Memory");
            memoryElement.InnerText = status.Memory.ToString();
            lidarWorkingStatusElement.AppendChild(memoryElement);

            XmlElement laserWorkTimeElement = doc.CreateElement("LaserWorkTime");
            laserWorkTimeElement.InnerText = status.LaserWorkTime.ToString();
            lidarWorkingStatusElement.AppendChild(laserWorkTimeElement);

            XmlElement laserPowerElement = doc.CreateElement("LaserPower");
            laserPowerElement.InnerText = status.LaserPower.ToString();
            lidarWorkingStatusElement.AppendChild(laserPowerElement);

            XmlElement rangeResolutionElement = doc.CreateElement("RangeResolution");
            rangeResolutionElement.InnerText = status.RangeResolution.ToString();
            lidarWorkingStatusElement.AppendChild(rangeResolutionElement);

            XmlElement acqCardElement = doc.CreateElement("AcqCard");
            acqCardElement.InnerText = status.AcqCard.ToString();
            lidarWorkingStatusElement.AppendChild(acqCardElement);

            XmlElement detectorStateElement = doc.CreateElement("DetectorState");
            detectorStateElement.InnerText = status.DetectorState.ToString();
            lidarWorkingStatusElement.AppendChild(detectorStateElement);

            XmlElement laserStateElement = doc.CreateElement("LaserState");
            laserStateElement.InnerText = status.LaserState.ToString();
            lidarWorkingStatusElement.AppendChild(laserStateElement);

            XmlElement servoStateElement = doc.CreateElement("ServoStat");
            servoStateElement.InnerText = status.ServoState.ToString();
            lidarWorkingStatusElement.AppendChild(servoStateElement);

            XmlElement CommunicationstatusElement = doc.CreateElement("CommunicationStatus");
            CommunicationstatusElement.InnerText = status.CommunicationStatus.ToString();
            lidarWorkingStatusElement.AppendChild(CommunicationstatusElement);

            return doc;
        }
    }
}
