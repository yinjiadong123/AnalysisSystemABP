//using LogService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindyDataStandardFormatLib.DataConfiguration;
using WindyDataStandardFormatLib.Entity;
using WindyDataStandardFormatLib.Tools;

namespace WindyDataStandardFormatLib
{
    public class WriteFileService
    {
        public string CreateFilePath(string filePath, object name)
        {
            try
            {
                NamingRules namingRules = name as NamingRules;
                if (namingRules == null)
                {
                    throw new Exception("name 类型不对应！");
                }
                string fileName = string.Empty;
                if (namingRules.scantype != null)
                {
                    // 基数据
                    fileName = namingRules.pFlag + "_" + namingRules.productidentifier + "_" + namingRules.of1ag + "_" + namingRules.originator + "_" + namingRules.createTime + "_" + namingRules.ftype + "_" + namingRules.deviceidentification + "_" + namingRules.scantype + "_" + namingRules.lidartype + "." + namingRules.type;
                }
                else
                {
                    // 产品数据
                    fileName = namingRules.pFlag + "_" + namingRules.productidentifier + "_" + namingRules.of1ag + "_" + namingRules.originator + "_" + namingRules.createTime + "_" + namingRules.ftype + "_" + namingRules.deviceidentification + "_" + namingRules.lidartype + "_" + namingRules.productnumber + "." + namingRules.type;
                }

                // 如果不存在就创建file文件夹
                if (Directory.Exists(filePath) == false)
                {
                    Directory.CreateDirectory(filePath);
                }
                return filePath + "\\" + fileName;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 写公共数据块
        /// </summary>
        /// <param name="windyData"></param>
        /// <param name="buffer"></param>
        /// <param name="byte_id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<byte> CreateCommonBlock(WindyData windyData, List<byte> buffer, int byte_id, byte type)
        {

            // *************** 1. 公共数据块 (Common Block) ***************
            // --------------- 1.1 通用头 (GENERIC HEADER) 32字节
            // --------------- 1.2 站点配置 (SITE CONFIGURATION) 128字节
            // --------------- 1.3 任务配置 (TASK CONFIGURATION) 256字节
            // --------------- 1.4 扫描配置#1 (CUT #1 CONFIGURATION)  128字节

            Union union = new Union();

            // --------------- 1.1 通用头 (GENERIC HEADER) 32字节
            // 魔术字 (Magic Number) Integer×4 0x4344574C (2) 固定标志，用来指示雷达数据文件。 0~3
            // 主版本号(Magic Number) Integer×1 1~255                                          4
            // 次版本号(Minor Version) Integer×1 0~255                                         5
            // 文件类型(3) (Generic Type) Integer×1 1~2 设置为 1                               6
            // 基数据代码（4）(Product Code) Integer×1 1~100 设置为 0 表示无效                 7
            // 保留字段 (Reserved) N/A N/A                                                      8~31

            #region 0-31字节
            byte[] cdwlByte = ConvertHelper.GetBytesByString("CDWL", 4); // 魔术字 (Magic Number) CDWL
            foreach (byte cdwl in cdwlByte)
            {
                buffer.Add(cdwl);
            }
            byte_id += cdwlByte.Length;

            buffer.Add(Convert.ToByte(1)); // 主版本号
            buffer.Add(Convert.ToByte(0)); // 次版本号
            buffer.Add(Convert.ToByte(type)); // 文件类型（1基数据，2产品数据）
            // 产品代码 (Product Code)
            // 基数据【CNR: 1 V: 2 W: 3 I: 4 CL:5；】
            // 产品数据【参考表 B.11 产品类型说明，例如载噪比 010 PPI】
            if (1 == type) // 基数据
            {
                buffer.Add(Convert.ToByte(1));
            }
            else
            {
                buffer.Add(Convert.ToByte(windyData.ProductCode));
            }

            fillZero(buffer, 8, 31); // 8~31 设置为0
            #endregion


            // --------------- 1.2 站点配置 (SITE CONFIGURATION) 128字节
            #region 32-160字节
            byte[] siteCode = ConvertHelper.GetBytesByString(windyData.SiteCode, 16); // 站号 (Site Code) String N/A  N/A  站号具有唯一性，用来区别不同的雷达站 ， 如Z9010  0~15
            foreach (byte scode in siteCode)
            {
                buffer.Add(scode);
            }
            byte_id += siteCode.Length;

            byte[] siteName = ConvertHelper.GetBytesByString(windyData.SiteName, 24);  // 站名 (Site Name) String N/A  N/A  站点名称，建议拼音方式表达，如 BeiJing。如果站点的拼音重复，则在拼音后使用下划线加雷达站号的方法区分 ， 如BeiJing_Z9010  16~39
            foreach (byte sName in siteName)
            {
                buffer.Add(sName);
            }
            byte_id += siteName.Length;

            //windyData.Longitude = 23.2304F;
            //windyData.Latitude = 121.5012F;

            float longti = Convert.ToSingle(windyData.Longitude); // 纬度 (Latitude) Real×4 度  -90.0~90.0     40~43
            union.DataSgl = longti;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            float lati = Convert.ToSingle(windyData.Latitude);   // 经度 (Longitude)Real×4 度  -180.0~180.0    44~47
            union.DataSgl = lati;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //windyData.SiteHeight = 50.2F;
            float siteHeight = Convert.ToSingle(windyData.SiteHeight);  // 站点高度(Site Height) Real×4 米      -160.0~9000.0  激光雷达所在位置的海拔高度   48~51
            union.DataSgl = siteHeight;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //windyData.WindowHeight = 55.3F;
            float windowHeight = Convert.ToSingle(windyData.WindowHeight); // 发射窗口高度(Window Height) Real×4 米 0.0~1000.0   发射窗口距离地面的高度        52~55
            union.DataSgl = windowHeight;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            UInt32 wavelength = Convert.ToUInt32(windyData.Wavelength);   // 激光波长 (Wavelength) Integer×4 纳米 1~100000     56~59
            union.DataUInt32 = wavelength;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            UInt16 softwareBuildNumber = Convert.ToUInt16(windyData.SoftwareBuildNumber);   // 软件版本号 (Software Build Number) Scaled Integer×2 N/A 0~9999(1) 泛指负责从硬件获取数据的软件的版本(上位机软件、FPGA 程序等)  60~61
            union.DataUInt16 = softwareBuildNumber;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);

            buffer.Add(Convert.ToByte(windyData.RadarType)); // 雷达类型(Radar Type) Integer×1 N/A N/A  1：脉冲相干 2：连续波相干 3、其他  62

            fillZero(buffer, 63, 127);  // 保留字段 (Reserved) N/A   N/A   N/A   63~127 【设置为0】
            #endregion

            // --------------- 1.3 任务配置 (TASK CONFIGURATION) 256字节
            #region 161-416字节
            byte[] taskName = ConvertHelper.GetBytesByString(windyData.TaskName, 32); // 任务名称(Task Name)	String	N/A	ASCII		0~31
            foreach (byte tname in taskName)
            {
                buffer.Add(tname);
            }

            byte[] taskDescription = ConvertHelper.GetBytesByString(windyData.TaskDescription, 128); // 任务描述(Task Description)  String N/ A ASCII       32~159
            foreach (byte td in taskDescription)
            {
                buffer.Add(td);
            }

            // 扫描类型(Scan Type) Integer×1   N / A
            // 1~8
            // 1：体扫
            // 2：单层 PPI
            // 3：单层 RHI
            // 4：单层扇扫
            // 5：扇体扫
            // 6：多层 RHI
            // 7：DBS
            // 8：特殊扫描方式
            buffer.Add(Convert.ToByte(windyData.ScanType)); // 扫描类型(Scan Type) 160

            union.DataUInt32 = Convert.ToUInt32(windyData.PulseWidth);   // 脉冲宽度(Pulse Width)   Integer×4   纳秒  1~1000000   半高全宽(FWHM) 161~164 
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 转换为世界时
            DateTime sUTC = DateTimeUtil.CovertBeiJingTimeToUTC(windyData.StartTimestamp);  // 扫描起始时间戳(Start Timestamp)    Integer×8   秒 扫描开始时间为 UTC 标准时间 计数,1970 年 1 月 1  日 0 时为起 始计数基准点到当前时刻的总 秒数  165~172
            union.DataUInt64 = Convert.ToUInt64(DateTimeUtil.CovertDateTimeToTimeStamp(sUTC));
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);
            buffer.Add(union.Byte4);
            buffer.Add(union.Byte3);
            buffer.Add(union.Byte2);
            buffer.Add(union.Byte1);

            buffer.Add(Convert.ToByte(windyData.CutNumber)); // 扫描层数(Cut Number)    Integer×1   N / A 1~255   根据扫描类型确定的扫描层数   173

            union.DataSgl = Convert.ToSingle(windyData.ScanNorth); // 扫描头指北修正(1)  Real×4  度 - 90.0~90.0      174~177
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            double aom = Convert.ToDouble(windyData.AOMOffset);   // AOM 频移量    Real×8  MHz 0.0~200.0       178~185
            union.DataDouble = aom;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);
            buffer.Add(union.Byte4);
            buffer.Add(union.Byte3);
            buffer.Add(union.Byte2);
            buffer.Add(union.Byte1);

            fillZero(buffer, 186, 255); // 保留字段(Reserved)  N / A N / A N / A     186~255 【设置为0】
            #endregion

            // --------------- 1.4 扫描配置#1 (CUT #1 CONFIGURATION)  128字节
            #region 417-544字节
            foreach (CutConfiguration cc in windyData.CutConfigurationList)
            {
                buffer.Add(Convert.ToByte(cc.ProcessMode)); // 处理模式(Process Mode)  Integer×1   N / A 1~2 1：功率谱分析 2：其他    0
                buffer.Add(Convert.ToByte(cc.StepScan)); // 步进扫描(1)(Step Scan) Integer×1   N / A 1~3 1：连续扫描2：步进扫描    1 

                union.DataSgl = Convert.ToSingle(cc.Azimuth); // 方位角(Azimuth)    Real×4  度   0.0~360.0   RHI 模式的方位角  2~5
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.Elevation); // 俯仰角(Elevation)  Real×4  度 - 2.0~90.0   PPI 模式的俯仰角   6~9
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.AzStart); // 起始方位角(Az Start) Real×4  度   0.0~360.0   PPI 扇扫的起始方位角    10~13
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.ElStart);  // 起始俯仰角(El Start) Real×4  度 - 2.0~90.0   RHI 模式的高限仰角       14~17
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.AzEnd);  // 结束方位角(Az End)   Real×4  度   0.0~360.0   PPI 扇扫的结束方位角    18~21
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.ElEnd);  // 结束俯仰角(El End)   Real×4  度 - 2.0~90.0   RHI 模式的低限仰角       22~25
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.AngularResolution);  // 角度分辨率(Angular Resolution)   Real×4  度   0.0~120.0   当前径向数据与下一组径向数据 所代表的波束之间的角度间隔    26~29
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.ScanSpeed);  // 方位扫描速度(Scan Speed)  Real×4  度 / 秒 0.0~360.0   方位扫描速度              30~33
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(cc.ElevationScanSpeed);  // 俯仰扫描速度(Elevation Scan Speed)    Real×4  度 / 秒 0.0~90.0    俯仰扫描速度  34 - 37
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                buffer.Add(Convert.ToByte(cc.Direction));  // 扫描头转动方向(2)(Direction)   Integer×1   N / A 0~1 1：顺时针 0：逆时针          38

                UInt16 rangeResolution = Convert.ToUInt16(cc.RangeResolution);   // 距离分辨率(Range Resolution) Integer×2   米   1~1000         39~40
                union.DataUInt16 = rangeResolution;
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                UInt32 maximumRange = Convert.ToUInt32(cc.MaximumRange);   // 最大探测距离(Maximum Range) Integer×4   米   1~100000        41~44
                union.DataUInt32 = maximumRange;
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                UInt16 startRange = Convert.ToUInt16(cc.StartRange); // 起始距离(Start Range)	Integer×2	米	1~1000	第一个有效探测数据代表的 相对发射窗口的实际距离	45~46
                union.DataUInt16 = startRange;
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                UInt32 sample = Convert.ToUInt16(cc.Sample);// 采样点数(Sample)	Integer×2	N/A	16~1024（基数据的范围是是16~512）	采样距离库数	47~48
                union.DataUInt32 = sample;
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                union.DataSgl = Convert.ToSingle(cc.MaxMeasurementSpeed);  // 最大探测速度(Max Measurement Speed)	Real×4	米/秒	0.0~200.0		49~52
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);


                if (1 == type) // 基数据
                {
                    buffer.Add(Convert.ToByte(cc.MomentsMask));   // 要素类型掩码(3)  (Moments Mask)	Code*1	N/A	0~255	以掩码的形式表示当前允许 获取的观测要素类型。  【基数据 53】
                    buffer.Add(Convert.ToByte(cc.DopplerReference));   // 多普勒方向参考(Doppler Reference)    SInteger× 1 字节 - 1 或 1 多普勒速度方向远离为 1 ， 否则 为-1  53 【基数据 54】

                    union.DataSgl = Convert.ToSingle(cc.CNRThreshold);  // 载噪比阈值 Real×4  dB - 100.0~100.0                                   54~57 【基数据 55~58】
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    buffer.Add(Convert.ToByte(cc.RangeResolutionUniformity)); // 距离分辨率均匀性(Range Resolution Uniformity)   SInteger× 1 字节  0 或 1   测风激光雷达具有统一距离分辨率为 0，雷达远近距离分辨率不同为 1 58【基数据 59】
                    buffer.Add(Convert.ToByte(cc.OperatingMode)); // 工作方式(Operating Mode)	SInteger× 1	字节	0 或 1	固定式测风激光雷达为 0，移 动式测风激光雷达为 1	【基数据 60】

                    fillZero(buffer, 61, 127); // 61~127 设置为0
                }
                else // 产品数据
                {

                    buffer.Add(Convert.ToByte(cc.DopplerReference));   // 多普勒方向参考(Doppler Reference)    SInteger× 1 字节 - 1 或 1 多普勒速度方向远离为 1 ， 否则 为-1  53 【基数据 54】

                    union.DataSgl = Convert.ToSingle(cc.CNRThreshold);  // 载噪比阈值 Real×4  dB - 100.0~100.0                                   54~57 【基数据 55~58】
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    buffer.Add(Convert.ToByte(cc.RangeResolutionUniformity)); // 距离分辨率均匀性(Range Resolution Uniformity)   SInteger× 1 字节  0 或 1   测风激光雷达具有统一距离分辨率为 0，雷达远近距离分辨率不同为 1 58【基数据 59】

                    fillZero(buffer, 59, 127); // 59~127 设置为0
                }



            }
             #endregion


             return buffer;

        }


        /// <summary>
        /// 写基数据的径向部分
        /// </summary>
        /// <param name="windyData"></param>
        /// <param name="buffer"></param>
        /// <param name="byte_id"></param>
        /// <returns></returns>
        public List<byte> CreateBaseRadialBlock(WindyData windyData, List<byte> buffer, int byte_id)
        {
            Union union = new Union();

            List<WindyBaseRadial> WindyBaseRadialMomentList = windyData.WindyBaseRadialMomentList;

            if (null == windyData.WindyBaseRadialMomentList || windyData.WindyBaseRadialMomentList.Count < 1)
            {
                throw new ArgumentNullException("windyData.WindyBaseRadialMomentList cannot be null");
            }

            foreach (WindyBaseRadial brb in WindyBaseRadialMomentList)
            {
                // --------------- 径向数据通用头 共 64 字节，详见表 A.11 ---------------
                union.DataUInt16 = Convert.ToUInt16(brb.RadialState); // 径向数据状态 (Radial State) Code×2(1) N/A 0~133 定义该径向数据在体扫或平扫中的位置。    0~1
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                union.DataUInt16 = Convert.ToUInt16(brb.SequenceNumber); // 序号(Sequence Number) Integer×2 N/A 0~65535 径向序号，如果超过 65535 后将从 0 开始重新计数    2~3
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                union.DataUInt16 = Convert.ToUInt16(brb.RadialNumber); // 径向数(Radial Number) Integer×2 N/A 0~1000 每个层扫中径向的个数     4~5
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                union.DataUInt16 = Convert.ToUInt16(brb.ElAzNumber); // 仰角或方位的编号(El/Az Number) Integer×2 N/A 0~50 对多层扫描（如 PPI 俯仰方向上或 RHI 方位方向上）的扫描层进行编号计数。单层扫描时编号始终为 0。 6~7
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                union.DataSgl = Convert.ToSingle(brb.Azimuth); // 方位角 (Azimuth) Real×4 度 0.0~360.0      8~11
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(brb.Elevation); // 仰角 (Elevation) Real×4 度 -10.0~90.0    12~15
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                // 转换为世界时
                DateTime rtUTC = DateTimeUtil.CovertBeiJingTimeToUTC(brb.RadialTimestamp);
                union.DataUInt64 = Convert.ToUInt64(DateTimeUtil.CovertDateTimeToTimeStamp(rtUTC));// 径向数据时间戳(Timestamp) Integer×8 秒 从 1970-1-1 00:00:00 到当前时刻的总秒数     16~23
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);
                buffer.Add(union.Byte4);
                buffer.Add(union.Byte3);
                buffer.Add(union.Byte2);
                buffer.Add(union.Byte1);

                if (null == windyData.StartTimestamp || null == brb.RadialTimestamp)
                {
                    brb.Residual = 0;
                } 
                else
                {
                    double diff = DateTimeUtil.MillisecondsDiff(windyData.StartTimestamp, brb.RadialTimestamp);
                    if (diff > 999)
                    {
                        brb.Residual = 999;
                    }
                    else 
                    {
                        brb.Residual = (ushort)diff;
                    }
                    
                }
                union.DataUInt16 = Convert.ToUInt16(brb.Residual); // 时间戳毫秒残余 (Residual) Integer×2 毫秒 0~999    数据采集时间与径向数据时间戳所代表的时间之差，以毫秒计。     24~25
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                // 径向要素通用头+N*（径向要素数据头+径向要素数据）
                int mCount = brb.BaseRadialMomentList.Count; // 要素个数
                int dCount = brb.BaseRadialMomentList[0].DataList.Count; // 数据长度
                brb.LengthOfData = (ushort) (64 + mCount * (32 + (8 * dCount)));
                union.DataUInt16 = Convert.ToUInt16(brb.LengthOfData); // 数据长度(Length of data) Integer×2 字节 1～100000 本径向数据块所占用内存空间大小   26~27
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);

                union.DataUInt16 = Convert.ToUInt16(brb.MomentNumber); // 要素个数(Moment Number) Integer×2  N/A  1～64       该径向数据所包含的不同观测要素(CNR、V、W、I 等)类别的数量。  28~29
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);


                fillZero(buffer, 30, 63);  // 保留字段 (Reserved) N/A N/A 30~63


                foreach (WindyBaseRadialMoment brm in brb.BaseRadialMomentList)
                {
                    // --------------- 径向要素数据头 共 32 个字节，定义如下表 A.13 所示 ---------------
                    buffer.Add(Convert.ToByte(brm.MomentsType));  // 要素类型 (Moments Type) Integer×1 N/A 1~5(1) 具体径向数据类型见表 A.10  0

                    union.DataUInt32 = 0;         // 比例(Scale) Integer×4 N/A 0~65535 数据编码的比例(2)  1~4 【如果比例为 0，则表示浮点类型的数据不使用编码方式转换为整型进行保存，而是直接按浮点类型进行存储】
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    union.DataUInt32 = 0;         // 偏移(Offset) Integer×4 N/A 0~65535 数据编码的偏移    5~8
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    union.DataInt = Convert.ToByte(8);
                    buffer.Add(union.Byte8);      // 数据占用字节数 (Bin Length) Integer×1 字节 1~8 保存一个距离库值用的字节数   9

                    buffer.Add(0);                // 标识(Flags) Integer×1 N/A 数据标志位，暂不使用        10

                    union.DataUInt32 = Convert.ToUInt32((uint)(33 + (8 * brm.DataList.Count))); // 长度(Length) Integer×4 字节 1~32768 距离库数据的长度，不包括当前的径向数据头大小  11~14
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    fillZero(buffer, 15, 31);      // 保留字段 (Reserved) N/A N/A   15~31

                    // --------------- 径向要素数据体，径向要素数据保存具体的径向数据详细内容参考下表 A.15 ---------------
                    union.DataSgl = Convert.ToSingle(brb.Azimuth);   // 方位角 (Azimuth) Real×4 度 0.0～360.0    0~3
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    union.DataSgl = Convert.ToSingle(brb.Elevation);  // 俯仰角 (Elevation) Real×4 度 -2.0~90.0   4~7
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    buffer.Add(Convert.ToByte(brb.RadialTimestamp.Hour)); // 小时(Hh) Integer×1 时 0~24                8
                    buffer.Add(Convert.ToByte(brb.RadialTimestamp.Minute)); // 分钟(Mm) Integer×1 分 0~60                9
                    buffer.Add(Convert.ToByte(brb.RadialTimestamp.Second)); // 秒(Ss)   Integer×1 秒 0~60               10

                    union.DataUInt16 = Convert.ToUInt16((ushort)brb.RadialTimestamp.Millisecond);   // 毫秒(Ms) Integer×2 毫秒 0~1000        11~12
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);

                    fillZero(buffer, 13, 32); // 保留 (Reserved) N/A N/A                 13~32

                    // 第一个库(BIN#1) N/A(1) N/A 第 1 个库数据(2)
                    // ......
                    // 第 N 个库(BIN#N) N/A(1) N/A 第 N 个库数据(2)
                    foreach (float data in brm.DataList)
                    {
                        union.DataDouble = Convert.ToDouble((Double)Convert.ChangeType(data, typeof(Double))); ;
                        buffer.Add(union.Byte8);
                        buffer.Add(union.Byte7);
                        buffer.Add(union.Byte6);
                        buffer.Add(union.Byte5);
                        buffer.Add(union.Byte4);
                        buffer.Add(union.Byte3);
                        buffer.Add(union.Byte2);
                        buffer.Add(union.Byte1);
                    }

                }

            }

            return buffer;
        }


        /// <summary>
        /// 写产品数据 - 产品数据头块
        /// </summary>
        /// <param name="windyData"></param>
        /// <param name="buffer"></param>
        /// <param name="byte_id"></param>
        /// <returns></returns>
        public List<byte> CreateProductHeaderBlock(WindyData windyData, List<byte> buffer, int byte_id)
        {
            // TODO windyData.ProductCode需要传入
            // 这里根据ScanType来定ProductCode
            if (7 == windyData.ScanType && 99 != windyData.ProductCode) // 7：DBS
            {
                windyData.ProductCode = 95;
            }
            //else if (2 == windyData.ScanType || 3 == windyData.ScanType) // 2：单层 PPI  3：单层 RHI
            //{
            //    windyData.ProductCode = 92;
            //}

            Union union = new Union();

            #region
            // 产品头信息
            // 产品代码 (Product Code)	Integer×1   N/A 1~255   见表 B.11 0
            union.DataUInt16 = windyData.ProductCode;
            buffer.Add(union.Byte8);

            // 产品名(Product Name)  String N/A N/A 表 B.11 所列的产品用字符串表示，例 如填入“CNR” 、“V”等。英文缩写    1~16
            string ProductName = "";
            if (10 <= windyData.ProductCode && windyData.ProductCode <= 19)
            {
                ProductName = "CNR";
            }
            else if (20 <= windyData.ProductCode && windyData.ProductCode <= 29)
            {
                ProductName = "V";
            } 
            else if(30 <= windyData.ProductCode && windyData.ProductCode <= 39)
            {
                ProductName = "W";
            }
            else if (40 <= windyData.ProductCode && windyData.ProductCode <= 49)
            {
                ProductName = "I";
            }
            else if (50 <= windyData.ProductCode && windyData.ProductCode <= 59)
            {
                ProductName = "CL";
            }
            else if (60 == windyData.ProductCode || windyData.ProductCode == 61)
            {
                ProductName = "RWSH";
            }
            else if (70 == windyData.ProductCode)
            {
                ProductName = "AWSH";
            }
            else if (80 == windyData.ProductCode)
            {
                ProductName = "EWSH";
            }
            else if (91 == windyData.ProductCode)
            {
                ProductName = "WSH";
            }
            else if (92 == windyData.ProductCode)
            {
                ProductName = "HWS";
            }
            else if (93 == windyData.ProductCode)
            {
                ProductName = "HWD";
            }
            else if (94 == windyData.ProductCode)
            {
                ProductName = "VWS";
            }
            else if (95 == windyData.ProductCode)
            {
                ProductName = "ROBS";
            }
            else if (96 == windyData.ProductCode)
            {
                ProductName = "MOBS";
            }
            else if (97 == windyData.ProductCode)
            {
                ProductName = "HOBS";
            }
            else if (98 == windyData.ProductCode)
            {
                ProductName = "OOBS";
            }
            else if (99 == windyData.ProductCode)
            {
                ProductName = "STCL";
            }

            byte[] ProductNameByte = ConvertHelper.GetBytesByString(ProductName, 16);
            foreach (byte scode in ProductNameByte)
            {
                buffer.Add(scode);
            }
            byte_id += ProductNameByte.Length;

            // 产品生成时间(Product Generation Time) Integer×8 秒 N/A 产品数据的开始时间。以 PPI  产品为 例，第一层开始的时间为 UTC 标准时 间计数,1970 年 1 月 1  日 0 时为起始计 数基准点到当前时刻的总秒数 17~24
            // 转换为世界时
            DateTime pgUTC = DateTimeUtil.CovertBeiJingTimeToUTC(windyData.ProductGenerationTime);
            union.DataUInt64 = Convert.ToUInt64(DateTimeUtil.CovertDateTimeToTimeStamp(pgUTC));
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);
            buffer.Add(union.Byte4);
            buffer.Add(union.Byte3);
            buffer.Add(union.Byte2);
            buffer.Add(union.Byte1);

            // 产品数据结束时间(Product End Time) Integer×8 秒 N/A 产品数据结束时间。以 PPI 产品为例， 最后一层结束的时间为 UTC 标准时间 计数,1970 年 1 月 1  日 0 时为起始计数 基准点到当前时刻的总秒数 25~32
            // 转换为世界时
            DateTime peUTC = DateTimeUtil.CovertBeiJingTimeToUTC(windyData.ProductEndTime);
            union.DataUInt64 = Convert.ToUInt64(DateTimeUtil.CovertDateTimeToTimeStamp(peUTC));
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);
            buffer.Add(union.Byte4);
            buffer.Add(union.Byte3);
            buffer.Add(union.Byte2);
            buffer.Add(union.Byte1);

            // 保留字段(Reserved) N / A N / A N / A     33~63
            fillZero(buffer, 33, 63);
            #endregion


            #region 
            // 产品显示参数
            // PPI	
            // 1	仰角(Elevation)	Real×4	度	-2.00~90.00	0~3
            // 2	起始方位	Real×4	度	0~360	4~7
            // 3	结束方位	Real×4	度	0~360	8~11
            // 4	保留字段 (Reserved)	N/A	N/A	N/A	12~63

            // RHI	
            // 1	方位角(Azimuth)	Real×4	度	0.00~360.00	0~3
            // 2	高限仰角(High limit elevation Angle)	Real×4	度	0~21,000	4~7
            // 3	低限仰角(Low limit elevation Angle)	Real×4	度	0~10,000	8~11
            // 4	保留字段 (Reserved)	N/A	N/A	N/A	12~63

            // THI	体扫
            // 1	最大范围	Integer×4	米	0~100000	0~3
            // 2	保留字段 (Reserved)	N/A	N/A	N/A	4~63

            // TRI	扇体扫
            // 1	方位角(Azimuth)	Real×4	度	0.00~360.00	0~3
            // 2	俯仰角(Elevation)	Real×4	度	-10.00~90.00	4~7
            // 3	最大范围	Integer×4	米	0~100000	8~11
            // 4	保留字段 (Reserved)	N/A	N/A	N/A	12~63

            // PPI
            if (10 == windyData.ProductCode || 20 == windyData.ProductCode || 30 == windyData.ProductCode || 40 == windyData.ProductCode || 50 == windyData.ProductCode || 60 == windyData.ProductCode || 70 == windyData.ProductCode
                || ( 91 <= windyData.ProductCode &&  windyData.ProductCode <= 94))
            {
                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].Elevation);   // 1	仰角(Elevation)	Real×4	度	-2.00~90.00	0~3
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].AzStart);   // 2	起始方位	Real×4	度	0~360	4~7
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].AzEnd);   // 3	结束方位	Real×4	度	0~360	8~11
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                fillZero(buffer, 12, 63); // 4 保留字段(Reserved) N / A N / A N / A 12~63
            }
            // RHI
            else if (11 == windyData.ProductCode || 21 == windyData.ProductCode || 31 == windyData.ProductCode || 41 == windyData.ProductCode || 51 == windyData.ProductCode || 61 == windyData.ProductCode || 71 == windyData.ProductCode
                || 80 == windyData.ProductCode)
            {
                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].Azimuth);   // 1 方位角(Azimuth)	Real×4	度	0.00~360.00	0~3
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].ElStart);   // 2 高限仰角(High limit elevation Angle)	Real×4	度	0~21,000	4~7
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].ElEnd);   // 3	低限仰角(Low limit elevation Angle)	Real×4	度	0~10,000	8~11
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                fillZero(buffer, 12, 63); // 4	保留字段 (Reserved)	N/A	N/A	N/A	12~63
            }
            // THI
            else if (12 == windyData.ProductCode || 22 == windyData.ProductCode || 32 == windyData.ProductCode || 42 == windyData.ProductCode || 52 == windyData.ProductCode || 62 == windyData.ProductCode || 72 == windyData.ProductCode)
            {
                
                union.DataUInt32 = Convert.ToUInt32(windyData.CutConfigurationList[0].MaximumRange); // 1	最大范围	Integer×4	米	0~100000	0~3
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                fillZero(buffer, 4, 63);  // 2 保留字段 (Reserved)	N/A	N/A	N/A	4~63
            }
            // TRI
            else if (13 == windyData.ProductCode || 23 == windyData.ProductCode || 33 == windyData.ProductCode || 43 == windyData.ProductCode || 53 == windyData.ProductCode || 63 == windyData.ProductCode || 73 == windyData.ProductCode)
            {
                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].Azimuth);   // 1	方位角(Azimuth)	Real×4	度	0.00~360.00	0~3
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataSgl = Convert.ToSingle(windyData.CutConfigurationList[0].Elevation);   // 2	俯仰角(Elevation)	Real×4	度	-10.00~90.00	4~7
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                union.DataUInt32 = Convert.ToUInt32(windyData.CutConfigurationList[0].MaximumRange); // 1	最大范围	Integer×4	米	0~100000	0~3
                buffer.Add(union.Byte8);
                buffer.Add(union.Byte7);
                buffer.Add(union.Byte6);
                buffer.Add(union.Byte5);

                fillZero(buffer, 12, 63);  // 4	保留字段 (Reserved)	N/A	N/A	N/A	12~63

            }
            else // 默认填充64个字节
            {
                fillZero(buffer, 0, 63);
            }
            #endregion


           return buffer;
        }


        /// <summary>
        /// 写产品数据 - 产品数据块 - 径向格式
        /// </summary>
        public List<byte> CreateProductDataBlockRadial(WindyData windyData, List<byte> buffer, int byte_id)
        {
            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"windyData.ProductCode = {windyData.ProductCode}");
            Union union = new Union();

            // 径向头信息
            #region
            // 产品代码 (Product Code)	Integer×1   N / A 1~255   见表 B.11“产品代码”列  0
            union.DataUInt16 = windyData.ProductCode;
            buffer.Add(union.Byte8);

            // 比例(Scale)   Integer×4   N / A 0~65535 数据编码的比例(1)  1~4
            union.DataUInt32 = 0;     // 径向数据也可以为单精度或双精度浮点数，此时比例(Scale)设置为 0。
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 偏移量(Offset) Integer×4   N / A 0~65535 数据编码的偏移 5~8
            union.DataUInt32 = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 数据占用字节数 (Bin Length)    Integer×1   字节  1~2 保存的数据占用的字节 数    9
            union.DataUInt16 = 4;
            buffer.Add(union.Byte8);

            // 标志位(Flags)  Integer×1   N / A N / A 数据掩码标志位，暂时保 留   10
            union.DataInt = Convert.ToByte(0);
            buffer.Add(union.Byte8);

            // 径向分辨率(Resolution)  Integer×2   米   1~65535 径向数据的库长分辨率  11~12
            union.DataUInt16 = Convert.ToUInt16(windyData.CutConfigurationList[0].RangeResolution);   // 距离分辨率(Range Resolution) Integer×2   米   1~1000
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);

            // 角度分辨率 (Anglular)  Real×4  度   0.00～2.00       13~16
            union.DataSgl = windyData.CutConfigurationList[0].AngularResolution;  // 角度分辨率(Angular Resolution)  当前径向数据与下一组径向数据 所代表的波束之间的角度间隔
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 库数 (Bin Number)    Integer×2   N / A 1~65535 径向数据的库数 17~18
            union.DataUInt16 = Convert.ToUInt16(windyData.WindyProductRadialList[0].RadialDataList.Count);
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);

            // 起始距离 (Start Range)   Integer×4   米   1~100000    用户请求的数据起始距 离    19~22
            union.DataUInt32 = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 最大范围 (Max Range) Integer×4   米   1~100000    请求的数据的最大距离  23~26
            union.DataUInt32 = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 径向数 (Number of Radials) Integer×2   N / A 1~32768 在数据块中的径向个数  27~28
            union.DataUInt16 = Convert.ToUInt16(windyData.WindyProductRadialList.Count);
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);

            // 最大值 (Maximum Value) Real×4  N / A     数据块中的最大值(2) 29~32
            union.DataSgl = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 最大值距离 (Range of Maximum Value)  Integer×4   米   1~100000        33~36
            union.DataUInt32 = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 最大值方位角 (Azimuth of Maximum Value)  Real×4  度   0.0~360.0       37~40
            union.DataSgl = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 最小值 (Minimum Value) Real×4  N / A     数据块中的最小值(2) 41~44
            union.DataSgl = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 最小值距离 (Range of Minimum Value)  Integer×4   米   1~100000        45~48
            union.DataUInt32 = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 最小值方位角 (Azimuth of Minimum Value)  Real×4  度   0.0~360.0       49~52
            union.DataSgl = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 保留(Reserved)    N / A N / A         53~63
            fillZero(buffer, 53, 63);
            #endregion

            #region
            if (null != windyData.WindyProductRadialList && 0 != windyData.WindyProductRadialList.Count) {
                for (int i = 0; i < windyData.WindyProductRadialList.Count; i++)
                {
                    // 方位角 (Azimuth)	Real×4	度	0.0～360.0		0~3
                    union.DataSgl = windyData.WindyProductRadialList[i].Azimuth;
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    // 俯仰角(Elevation) Real×4  度 -2.0~90.0       4~7
                    union.DataSgl = windyData.WindyProductRadialList[i].Elevation;
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);
                    buffer.Add(union.Byte6);
                    buffer.Add(union.Byte5);

                    // 小时(Hh)  Integer×1   时   0~24        8
                    union.DataUInt16 = 0;
                    buffer.Add(union.Byte8);

                    // 分钟(Mm)  Integer×1   分   0~60        9
                    union.DataUInt16 = 0;
                    buffer.Add(union.Byte8);

                    // 秒(Ss)   Integer×1   秒   0~60        10
                    union.DataUInt16 = 0;
                    buffer.Add(union.Byte8);

                    // 毫秒(Ms)  Integer×2   毫秒  0~1000      11~12
                    union.DataUInt16 = 0;
                    buffer.Add(union.Byte8);
                    buffer.Add(union.Byte7);

                    // 保留(Reserved)   N / A N / A         13~32
                    fillZero(buffer, 13, 32);

                    // 第一个库(BIN#1)	N/A(1)	N/A		第 1 个库数据(2)	
                    // …	N / A(1)  N / A		…(2)
                    // 第 N 个库(BIN#N)	N/A(1)	N/A		第 N 个库数据(2)
                    if (null != windyData.WindyProductRadialList[i].RadialDataList && 0 != windyData.WindyProductRadialList[i].RadialDataList.Count)
                    {
                        for (int j = 0; j < windyData.WindyProductRadialList[i].RadialDataList.Count; j++)
                        {
                            union.DataSgl = windyData.WindyProductRadialList[i].RadialDataList[j];
                            buffer.Add(union.Byte8);
                            buffer.Add(union.Byte7);
                            buffer.Add(union.Byte6);
                            buffer.Add(union.Byte5);
                        }
                    }
                }
            }
            #endregion

            return buffer;
        }

        /// <summary>
        /// 写产品数据 - 产品数据块 - 栅格格式
        /// </summary>
        public List<byte> CreateProductDataBlockRaster(WindyData windyData, List<byte> buffer, int byte_id)
        {
            Union union = new Union();
            // 产品代码 (Product Code) Integer×1 N / A 1~255 见表 B.11 中“产品代码”列 0
            union.DataUInt16 = windyData.ProductCode;
            buffer.Add(union.Byte8);

            // 比例(Scale) Integer×4 N / A 0~65535 数据编码的比例(1) 1~4
            union.DataUInt32 = 0;     // 径向数据也可以为单精度或双精度浮点数，此时比例(Scale)设置为 0。
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            // 偏移量(Offset) Integer×4 N / A 0~65535 数据编码的偏移 5~8
            union.DataUInt32 = 0;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 11");

            // 库长(Bin Length) Integer×1 字节 1~8 保存的数据占用的字节数 9
            union.DataUInt16 = 4;
            buffer.Add(union.Byte8);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 12");

            // 标志位(Flags) Integer×1 N / A N / A 数据掩码标志位，暂时保留 10
            union.DataInt = Convert.ToByte(0);
            buffer.Add(union.Byte8);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 121");

            // 横轴分辨率 (Row Resolution) Integer×2 米 1~1000 11~12
            union.DataUInt16 = Convert.ToUInt16(windyData.WindyProductRaster.RowResolution);
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 13");

            // 纵轴分辨率 (Column Resolution) Integer×2 米 1~1000 13~14
            union.DataUInt16 = Convert.ToUInt16(windyData.WindyProductRaster.ColumnResolution);
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);

           //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 14");

            // 横轴格点数 (Number of grids in the horizontal axis) Integer * 4 N / A 15~18
            union.DataUInt32 = Convert.ToUInt16(windyData.WindyProductRaster.HorizontalAxisNumber);
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 15");

            // 纵轴格点数 (Number of grids in the vertical axis) Integer * 4 N / A 19~22
            union.DataUInt32 = Convert.ToUInt16(windyData.WindyProductRaster.VerticalAxisNumber);
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 16");

            // 最大值 (Maximum Value) Real * 4 N / A 数据块中的最大值(2) 23~26
            union.DataSgl = windyData.WindyProductRaster.MaximumValue;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 17");

            // 最大值横轴坐标 (The horizontal coordinate of the maximum value) Integer * 4 米 1~100000 27~30
            union.DataUInt32 = windyData.WindyProductRaster.MaximumValueHorizontal;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 18");

            // 最大值纵轴坐标 (The vertical coordinat of the maximum value) Integer * 4 米 1~100000 31~34
            union.DataUInt32 = windyData.WindyProductRaster.MaximumValueVertical;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 19");

            // 最小值 (Minimum Value) Real * 4 N / A 数据块中的最小值(2) 35~38
            union.DataSgl = windyData.WindyProductRaster.MinimumValue;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 20");

            // 最小值横轴坐标 (The horizontal coordinate of the minimum value) Integer * 4 米 1~100000 39~42
            union.DataUInt32 = windyData.WindyProductRaster.MinimumValueHorizontal;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 21");

            // 最小值纵轴坐标 (The vertical coordinat of the minimum value) Integer * 4 米 1~100000 43~46
            union.DataUInt32 = windyData.WindyProductRaster.MinimumValueVertical;
            buffer.Add(union.Byte8);
            buffer.Add(union.Byte7);
            buffer.Add(union.Byte6);
            buffer.Add(union.Byte5);

            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 22");

            // 保留(Reserved) N / A N / A 47~63
            fillZero(buffer, 47, 63);

            // 01 Data [Row #1,Column #1] N/A(1) N/A 第一行第一列的数据(2)
            // 02 Data[Row #1,Column #2] N/A(1) N/A 第一行第二列的数据(2)
            // … … … … …
            // N Data[Row #1,Column #N] N/A(1) N/A 第一行最后一列的数据(2)
            // N+1 Data [Row #2,Column #1] N/A(1) N/A 第二行第二列的数据(2)
            // … … … … …
            // N* N Data[Row #N,Column #N] N/A(1) N/A 最后一行最后一列的数据(2)
            //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"------------ = 2=== {windyData.WindyProductRaster.DataList.GetLength(0)}, {windyData.WindyProductRaster.DataList.GetLength(1)}");
            if (null != windyData.WindyProductRaster.DataList && 0 < windyData.WindyProductRaster.DataList.Length)
            {
                for (int i = 0; i < windyData.WindyProductRaster.DataList.GetLength(0); i++)
                {
                    for (int j = 0; j < windyData.WindyProductRaster.DataList.GetLength(1); j++)
                    {

                        union.DataSgl = windyData.WindyProductRaster.DataList[i, j];
                        buffer.Add(union.Byte8);
                        buffer.Add(union.Byte7);
                        buffer.Add(union.Byte6);
                        buffer.Add(union.Byte5);
                    }
                }
            }

            return buffer;
        }

        /// <summary>
        /// 写产品数据 - 产品数据块 - 列表格式
        /// </summary>
        public List<byte> CreateProductDataBlockTable(WindyData windyData, List<byte> buffer, int byte_id)
        {
            Union union = new Union();

            // 表 B.18 列表头信息
            // 字段名称 类型   单位 范围 描述              字节位置
            // 分隔符   String N/A  N/A  <CR><LF>           0~1
            // 产品代号 String N/A  N/A  3个ASCII码表示     2~4
            // 记录行尾 String N/A  N/A  <CR><LF>           5~6
            // 例：<CR><LF>095<CR><LF>
            buffer.Add(13);
            buffer.Add(10);

            //buffer.Add(0);
            //buffer.Add(0);
            //buffer.Add(Convert.ToByte(windyData.ProductCode));

            int digitSize = (int)Math.Floor(Math.Log10(windyData.ProductCode)) + 1;
            string ProductCodeStr = windyData.ProductCode.ToString();
            if (digitSize < 3)
            {
                String str = "";
                for (int j = 0; j < 3 - digitSize; j++)
                {
                    str += "0";
                }
                ProductCodeStr = str + ProductCodeStr;
            }

            byte[] ProductCodeStrArr = ConvertHelper.GetBytesByString(ProductCodeStr, 3);
            foreach (byte h in ProductCodeStrArr)
            {
                buffer.Add(h);
            }


            buffer.Add(13);
            buffer.Add(10);

            // 表 B.19 记录行结构
            // 字段名称           类型     单位    范围           描述                                 额外字节    字节位置
            // 采样高度(Height)   String   米      N/A            五位整数                             0x20(1)     0~5
            // 水平风向(HWD)      String   度      000.0~360.0    三位整数，一位小数                   0x20        6~11
            // 水平风速(HWS)      String   米/秒   000.0~200.0    三位整数，一位小数                   0x20        12~17
            // 垂直风速(VWS)      String   米/秒   -200.0～200.0  第一位为符号位，三位整数，一位小数   0x20        18~24
            // 记录行尾           String   N/A     N/A            <CR><LF>                             无          25~26

            // 记录行模板：
            // [高度][半角空格][水平风向][半角空格][水平风速][半角空格][垂直风速][回车换行符]
            // 符合上述模板的具体列表数据体：
            // 00150 078.0 001.2 0004.2<CR><LF>
            // 00270 024.0 004.1 -000.1<CR><LF>
            // 00390 ///// 004.4 -003.3<CR><LF>
            // ...

            if (null != windyData.WindyProductTableList && 0 < windyData.WindyProductTableList.Count)
            {

                int HeightInt;
                string HeightStr;
                int digits;

                byte[] HeightStrArr;

                string HWDStr;
                byte[] HWDStrArr;
                string HWSStr;
                byte[] HWSStrArr;
                string VWSStr;
                byte[] VWSStrArr;

                for (int i = 0; i < windyData.WindyProductTableList.Count; i++)
                {
                    if (71 == i)
                    {
                        int iii = 123;
                    }
                    // 采样高度(Height)   String   米      N/A            五位整数                             0x20(1)     0~5
                    HeightInt = int.Parse(windyData.WindyProductTableList[i].Height);
                    digits = (int)Math.Floor(Math.Log10(HeightInt)) + 1;
                    HeightStr = HeightInt.ToString();
                    if (digits < 5)
                    {
                        String str = "";
                        for (int j = 0; j < 5 - digits; j++)
                        {
                            str += "0";
                        }
                        HeightStr = str + HeightStr;
                    }

                    HeightStrArr = ConvertHelper.GetBytesByString(HeightStr, 5);
                    foreach (byte h in HeightStrArr)
                    {
                        buffer.Add(h);
                    }

                    buffer.Add(32);

                    // 水平风向(HWD)      String   度      000.0~360.0    三位整数，一位小数                   0x20        6~11
                    if (float.NaN == windyData.WindyProductTableList[i].HWD || -9999 == windyData.WindyProductTableList[i].HWD)
                    {
                        buffer.Add(47); // 空值用 / 填充
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                    }
                    else
                    {
                        HWDStr = windyData.WindyProductTableList[i].HWD.ToString("F" + 1);
                        HWDStrArr = ConvertHelper.GetBytesByString(HWDStr, 5);
                        foreach (byte h in HWDStrArr)
                        {
                            buffer.Add(h);
                        }
                    }
                    buffer.Add(32);

                    // 水平风速(HWS)      String   米/秒   000.0~200.0    三位整数，一位小数                   0x20        12~17
                    if (float.NaN == windyData.WindyProductTableList[i].HWS || -9999 == windyData.WindyProductTableList[i].HWS)
                    {
                        buffer.Add(47); // 空值用 / 填充
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                    }
                    else
                    {
                        HWSStr = windyData.WindyProductTableList[i].HWS.ToString("F" + 1);
                        HWSStrArr = ConvertHelper.GetBytesByString(HWSStr, 5);
                        foreach (byte h in HWSStrArr)
                        {
                            buffer.Add(h);
                        }
                    }
                    buffer.Add(32);

                    // 垂直风速(VWS)      String   米/秒   -200.0～200.0  第一位为符号位，三位整数，一位小数   0x20        18~24
                    if (float.NaN == windyData.WindyProductTableList[i].VWS || -9999 == windyData.WindyProductTableList[i].VWS)
                    {
                        buffer.Add(47);  // 空值用 / 填充
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                    }
                    else
                    {
                        float temp = windyData.WindyProductTableList[i].VWS;
                        if (windyData.WindyProductTableList[i].VWS < 0)
                        {
                            //float numberAbs = Math.Abs(windyData.WindyProductTableList[i].VWS);
                            //string numberStr = numberAbs.ToString("0"); // 转换为字符串并去掉小数点
                            //int digitCount = numberStr.Length; // 获取整数位数
                            //VWSStr = "";
                            //string VWSNumber = numberAbs.ToString("F1");
                            //if (1 == digitCount)
                            //{
                            //    VWSStr += "00" + VWSNumber;
                            //}
                            //else if (2 == digitCount)
                            //{
                            //    VWSStr += "0" + VWSNumber;
                            //}
                            //else
                            //{
                            //    VWSStr = VWSNumber;
                            //}
                            float result = (float)Math.Round(Math.Abs(windyData.WindyProductTableList[i].VWS), 1);
                            int VWSLength = 0;
                            if (0 == result)
                            {
                                VWSLength = 6;
                            }
                            else {
                                buffer.Add(45);
                                VWSLength = 5;
                            }
                            VWSStr = Math.Abs(windyData.WindyProductTableList[i].VWS).ToString("F1");
                            VWSStrArr = ConvertHelper.GetBytesByString(VWSStr, VWSLength);
                            foreach (byte h in VWSStrArr)
                            {
                                buffer.Add(h);
                            }


                        }
                        else
                        {
                            VWSStr = windyData.WindyProductTableList[i].VWS.ToString("F" + 1);
                            VWSStrArr = ConvertHelper.GetBytesByString(VWSStr, 6);
                            foreach (byte h in VWSStrArr)
                            {
                                buffer.Add(h);
                            }
                        }

                    }
                    //buffer.Add(32); // 待确认问题，表格有空格，但是样例没有

                    // 记录行尾           String   N/A     N/A            <CR><LF>                             无          25~26
                    buffer.Add(13);
                    buffer.Add(10);
                }

                // 结尾NNNN
                buffer.Add(78);
                buffer.Add(78);
                buffer.Add(78);
                buffer.Add(78);

            }

            return buffer;
        }

        /// <summary>
        /// 写产品数据 - 产品数据块 - 列表格式 099
        /// </summary>
        public List<byte> CreateProductDataBlockTableCLSDev(WindyData windyData, List<byte> buffer, int byte_id)
        {
            Union union = new Union();

            // 表 B.18 列表头信息
            // 字段名称 类型   单位 范围 描述              字节位置
            // 分隔符   String N/A  N/A  <CR><LF>           0~1
            // 产品代号 String N/A  N/A  3个ASCII码表示     2~4
            // 记录行尾 String N/A  N/A  <CR><LF>           5~6
            // 例：<CR><LF>095<CR><LF>
            buffer.Add(13);
            buffer.Add(10);

            //buffer.Add(0);
            //buffer.Add(0);
            //buffer.Add(Convert.ToByte(windyData.ProductCode));
            windyData.ProductCode = 99;
            int digitSize = (int)Math.Floor(Math.Log10(windyData.ProductCode)) + 1;
            string ProductCodeStr = windyData.ProductCode.ToString();
            if (digitSize < 3)
            {
                String str = "";
                for (int j = 0; j < 3 - digitSize; j++)
                {
                    str += "0";
                }
                ProductCodeStr = str + ProductCodeStr;
            }

            byte[] ProductCodeStrArr = ConvertHelper.GetBytesByString(ProductCodeStr, 3);
            foreach (byte h in ProductCodeStrArr)
            {
                buffer.Add(h);
            }


            buffer.Add(13);
            buffer.Add(10);

            // 表 B.19 记录行结构
            // 字段名称             类型     单位    范围           描述                                 额外字节    字节位置
            // 采样高度(Height)     String   米      N/A            五位整数                             0x20(1)     0~5
            // 风可信度(HWD)        String   度      000.0~360.0    -1:无数据，0:数据不可信，1:数据可信  0x20        6~11
            // 垂直气流可信度(HWS)  String   米/秒   000.0~200.0    三位整数，一位小数                   0x20        12~17
            // 风速标准偏差(VWS)    String   米/秒   -200.0～200.0  第一位为符号位，三位整数，一位小数   0x20        18~24
            // 记录行尾             String   N/A     N/A            <CR><LF>                             无          25~26

            // 风可信度(-1:无数据，0:数据不可信，1:数据可信) WindCredibility
            // 垂直气流可信度(-1:无数据，0:数据不可信，1:数据可信) VACredibility
            // 风速标准偏差 StandardDev

            // 记录行模板：
            // [高度][半角空格][水平风向][半角空格][水平风速][半角空格][垂直风速][回车换行符]
            // 符合上述模板的具体列表数据体：
            // 00150 078.0 001.2 0004.2<CR><LF>
            // 00270 024.0 004.1 -000.1<CR><LF>
            // 00390 ///// 004.4 -003.3<CR><LF>
            // ...

            if (null != windyData.WindyProductTableCLSDevList && 0 < windyData.WindyProductTableCLSDevList.Count)
            {

                int HeightInt;
                string HeightStr;
                int digits;

                byte[] HeightStrArr;

                string WindCredibilityStr;
                byte[] WindCredibilityStrArr;
                string VACredibilityStr;
                byte[] VACredibilityStrArr;
                string StandardDevStr;
                byte[] StandardDevStrArr;

                for (int i = 0; i < windyData.WindyProductTableCLSDevList.Count; i++)
                {
                    if (71 == i)
                    {
                        int iii = 123;
                    }
                    // 采样高度(Height)   String   米      N/A            五位整数                             0x20(1)     0~5
                    HeightInt = int.Parse(windyData.WindyProductTableCLSDevList[i].Height);
                    digits = (int)Math.Floor(Math.Log10(HeightInt)) + 1;
                    HeightStr = HeightInt.ToString();
                    if (digits < 5)
                    {
                        String str = "";
                        for (int j = 0; j < 5 - digits; j++)
                        {
                            str += "0";
                        }
                        HeightStr = str + HeightStr;
                    }

                    HeightStrArr = ConvertHelper.GetBytesByString(HeightStr, 5);
                    foreach (byte h in HeightStrArr)
                    {
                        buffer.Add(h);
                    }

                    buffer.Add(32);

                    // 风可信度(-1:无数据，0:数据不可信，1:数据可信) WindCredibility 第一位为符号位
                    // 垂直风速(VWS)      String   米/秒   -200.0～200.0  第一位为符号位，三位整数，一位小数   0x20        18~24
                    int tempWindCredibility = windyData.WindyProductTableCLSDevList[i].WindCredibility;
                    if (float.NaN == tempWindCredibility || -9999 == tempWindCredibility)
                    {
                        buffer.Add(47);  // 空值用 / 填充
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                    }
                    else
                    {
                        
                        if (tempWindCredibility < 0)
                        {
                            buffer.Add(45);
                            int Length = 4;
                            WindCredibilityStr = Math.Abs(tempWindCredibility).ToString();
                            WindCredibilityStrArr = ConvertHelper.GetBytesByString(WindCredibilityStr, Length);
                            foreach (byte h in WindCredibilityStrArr)
                            {
                                buffer.Add(h);
                            }


                        }
                        else
                        {
                            WindCredibilityStr = Math.Abs(tempWindCredibility).ToString();
                            WindCredibilityStrArr = ConvertHelper.GetBytesByString(WindCredibilityStr, 5);
                            foreach (byte h in WindCredibilityStrArr)
                            {
                                buffer.Add(h);
                            }
                        }

                    }

                    buffer.Add(32);

                    // 垂直气流可信度(-1:无数据，0:数据不可信，1:数据可信) VACredibility 第一位为符号位
                    int tempVACredibility = windyData.WindyProductTableCLSDevList[i].VACredibility;
                    if (float.NaN == tempVACredibility || -9999 == tempVACredibility)
                    {
                        buffer.Add(47);  // 空值用 / 填充
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                    }
                    else
                    {
                        if (tempVACredibility < 0)
                        {
                            buffer.Add(45);
                            int Length = 4;
                            VACredibilityStr = Math.Abs(tempVACredibility).ToString();
                            VACredibilityStrArr = ConvertHelper.GetBytesByString(VACredibilityStr, Length);
                            foreach (byte h in VACredibilityStrArr)
                            {
                                buffer.Add(h);
                            }


                        }
                        else
                        {
                            VACredibilityStr = Math.Abs(tempVACredibility).ToString();
                            VACredibilityStrArr = ConvertHelper.GetBytesByString(VACredibilityStr, 5);
                            foreach (byte h in VACredibilityStrArr)
                            {
                                buffer.Add(h);
                            }
                        }

                    }
                    buffer.Add(32);

                    // 风速标准偏差 StandardDev
                    float tempStandardDev = windyData.WindyProductTableCLSDevList[i].StandardDev;
                    if (float.NaN == tempStandardDev || -9999 == tempStandardDev)
                    {
                        buffer.Add(47); // 空值用 / 填充
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                        buffer.Add(47);
                    }
                    else
                    {
                        StandardDevStr = tempStandardDev.ToString("F" + 1);
                        StandardDevStrArr = ConvertHelper.GetBytesByString(StandardDevStr, 6);
                        foreach (byte h in StandardDevStrArr)
                        {
                            buffer.Add(h);
                        }
                    }
                    buffer.Add(32);

                    // 记录行尾           String   N/A     N/A            <CR><LF>                             无          25~26
                    buffer.Add(13);
                    buffer.Add(10);
                }

                // 结尾NNNN
                buffer.Add(78);
                buffer.Add(78);
                buffer.Add(78);
                buffer.Add(78);

            }

            return buffer;
        }


        private void fillZero(List<byte> buffer, int begin, int end)
        {
            for (int i = 0; i <= end - begin; i++)
            {
                buffer.Add(0);
            }
        }

    }
}
