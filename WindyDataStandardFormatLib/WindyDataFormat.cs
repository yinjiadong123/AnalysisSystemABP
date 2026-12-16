using AlgorithmEx;
using AlgorithmEx.Model;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using WindyDataStandardFormatLib.DataConfiguration;
using WindyDataStandardFormatLib.Tools;

namespace WindyDataStandardFormatLib
{
    public class WindyDataFormat : IDataFormat
    {
        public ProductsData Read(string file, out bool result)
        {
            
            ProductsData productsData = null;
            bool parseResult = true;
            try
            {
                FileInfo fileInfo = new FileInfo(file);

                // 取文件名时间，文件中的时间字段为1970年开头
                string filename = fileInfo.Name;
                //TXT数据
                if (filename.ToUpper().Contains(".TXT"))
                {
                    DateTime fileTime = DateTime.ParseExact(fileInfo.Name.Split('.')[0].Split('_')[3], "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
                    productsData = ParseTXTData(file, fileTime);
                }
                else if (filename.ToUpper().Contains(".CSV"))
                {
                    //DateTime fileTime = DateTime.ParseExact(fileInfo.Name.Split('.')[0].Split('_')[4], "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    //productsData = ParseCSVData(file, fileTime);
                }
                else
                {
                    string timeStr = filename.Substring(15, 14);
                    DateTime fileTime = DateTime.ParseExact(timeStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                    fileTime = DateTimeUtil.CovertUTCToBeiJingTime(fileTime);

                    string fileType = filename.Substring(30, 1);

                    if (string.Equals(fileType, "B"))
                    {
                        productsData = ParseBaseData(file, fileTime); // 基数据   
                    }
                    else
                    {
                        productsData = ParseProductData(file, fileTime); // 产品数据
                    }
                }               
            }
            catch (Exception e)
            {
                // 只有在解析失败时，赋值为false
                parseResult = false;
                Console.WriteLine("{0} First exception caught.", e);
            }

            result = parseResult;

            return productsData;
        }

        public List<ProductsData> ReadList(string file,int duration)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(file);

                // 取文件名时间，文件中的时间字段为1970年开头
                string filename = fileInfo.Name;
                if (filename.ToUpper().Contains(".CSV"))
                {
                    if (filename.ToUpper().Contains("L0"))
                    {
                        var data = ParseCSVL0Data(file, duration);
                        return data;
                    }
                    else if (filename.ToUpper().Contains("L1"))
                    {
                        var data = ParseCSVL1Data(file, duration);
                        return data;
                    }
                    //湍流风切变
                    else if (filename.ToUpper().Contains("WSHEAR"))
                    {
                        return ParseWShearData(file, duration);
                    }
                    else
                    {
                        var data = ParseCSVL1Data(file, duration);
                        return data;
                    }
                }
                else
                {
                    var data = ParseCSVL1Data(file, duration);
                    return data;
                }
            }
            catch (Exception e)
            {
                // 只有在解析失败时，赋值为false
                return null;
            }
        }

        /// <summary>
        /// 解析TXT数据文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="fileTime"></param>
        /// <returns></returns>
        private ProductsData ParseTXTData(string filePath, DateTime fileTime)
        {
            ProductsData productsData = new ProductsData();

            productsData.StartTime = fileTime; // 产品生成时间
            productsData.EndTime = fileTime;   // 产品数据结束时间

            var data = File.ReadAllLines(filePath);
            float[] heights = new float[data.Length - 1];
            object[] intensity = new object[data.Length - 1];
            object[] wshear = new object[data.Length - 1];
            for (int i = 1; i < data.Length; i++)
            {
                var temp = data[i].Split('\t');
                heights[i - 1] = float.Parse(temp[0]);
                intensity[i - 1] = double.Parse(temp[1]);
                wshear[i - 1] = double.Parse(temp[2]);
            }
			productsData.ProductsType = DataTypeWindy.HWind_Intensity | DataTypeWindy.HWind_Shear;
			productsData.RawResolutionProducts = new List<ProductsInfo>();
			productsData.RawResolutionProducts.Add(new ProductsInfo { WShear = wshear, TIntensity = intensity });
			productsData.Range = new Range() { Start = heights[0], GateResolution = heights[1] - heights[0], GatesNum = heights.Length, Value = heights, PointsNumPerGate = heights.Length };
			return productsData;
        }

        /// <summary>
        /// 解析湍流风切变的CSV文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        private List<ProductsData> ParseWShearData(string filePath, int duration)
        {
            List<ProductsData> productsDatas = new List<ProductsData>();

            var data = File.ReadAllLines(filePath);
            var heightInterval = float.Parse(Path.GetFileNameWithoutExtension(filePath).Split('_')[3]);

            int length = (data.First().Split(',').Length - 1) / 2;
            DateTime lastTime = DateTime.MinValue;
            for (int j = 0; j < data.Length - 1; j++)
            {
                ProductsData productsData = new ProductsData();
                var time = DateTime.Parse(data[j + 1].Split(',')[0]);
                productsData.StartTime = time;     // 产品生成时间
                productsData.EndTime = time;   // 产品数据结束时间

                if ((time - lastTime).TotalSeconds >= duration)
                {

                    float[] heights = new float[length];
                    object[] intensity = new object[length];
                    object[] wshear = new object[length];
                    for (int i = 0; i < length; i++)
                    {
                        heights[i] = (i + 1) * heightInterval;
                        intensity[i] = double.Parse(data[j + 1].Split(',')[1 + i * 2]);
                        wshear[i] = double.Parse(data[j + 1].Split(',')[2 + i * 2]);
                    }

                    productsData.ProductsType = DataTypeWindy.HWind_Intensity | DataTypeWindy.HWind_Shear;
                    productsData.RawResolutionProducts = new List<ProductsInfo>();
                    productsData.RawResolutionProducts.Add(new ProductsInfo { WShear = wshear, TIntensity = intensity });
                    productsData.Range = new Range() { Start = heights[0], GateResolution = heightInterval, GatesNum = heights.Length, Value = heights, PointsNumPerGate = heights.Length };

                    productsDatas.Add(productsData);

                    lastTime = time;
                }
            }
            return productsDatas;
        }

        /// <summary>
        /// 解析DBS L0 CSV文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="fileTime"></param>
        /// <param name="duration">间隔时间</param>
        /// <returns></returns>
        public List<ProductsData> ParseCSVL0Data(string filePath,int duration)
        {
            var data = File.ReadAllLines(filePath);
            return ParseCSVL0Data(data, duration);
        }


        public List<ProductsData> ParseCSVL0Data(string[] data, int duration)
        {
            List<ProductsData> productsDatas = new List<ProductsData>();
            char[] delimiters = { ',' };

            var temp = data[0].Split(delimiters, StringSplitOptions.RemoveEmptyEntries); 
            int length = int.Parse(temp[6].Split(':')[1]);
            float[] heights = new float[length];
            float startHeigt = float.Parse(temp[16].Split(':')[1]);
            float heightInterval = float.Parse(temp[10].Split(':')[1]);
            int radialCount = (int)((float.Parse(temp[13].Split(':')[1]) - float.Parse(temp[12].Split(':')[1])) / float.Parse(temp[14].Split(':')[1])) + 1;
            radialCount = radialCount < 0 ? 8 : radialCount;
            for (int i = 0; i < length; i++)
            {
                heights[i] = startHeigt + i * heightInterval;
            }

            var temp2 = data[1].Split(delimiters, StringSplitOptions.RemoveEmptyEntries) ;
            var start = int.Parse(data[0].Split(':')[13].Split(',')[0]);
            DateTime lastTime = DateTime.MinValue;

            for (int i = 2; i < data.Length - 1;)
            {
                if (i + radialCount < data.Length)
                {
                    var datasStart = data[i].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                    if (float.Parse(datasStart[4]) != start)
                    {
                        i++;
                        continue;
                    }

                    ProductsData productsData = new ProductsData();
                    productsData.ProductsType = DataTypeWindy.Spectrum_Intensity | DataTypeWindy.Doppler_Velocity | DataTypeWindy.Carrier_To_NoiseRatio | DataTypeWindy.Spectrum_Width;
                    productsData.Range = new Range() { Start = startHeigt, GateResolution = heightInterval, GatesNum = length, Value = heights, PointsNumPerGate = length };
                    productsData.RadialDataList = new List<RadialData>();
                    productsData.StartTime = DateTime.Parse(datasStart[0]); // 产品生成时间
                    var datasEnd = data[i + radialCount - 1].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                    productsData.EndTime = DateTime.Parse(datasEnd[0]);   // 产品数据结束时间

                    for (int m = 0; m < radialCount; m++)
                    {
                        var datas = data[i + m].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                        if (((DateTime.Parse(datas[0]) - lastTime).TotalSeconds >= duration && m == 0) || (m > 0))
                        {
                            RadialData radialData = new RadialData();
                            radialData.RadialInfo = new RadialInfo() { Azimuth = float.Parse(datas[4]), Elevation = float.Parse(datas[5]) };

                            object[] radialWind = new object[length];
                            object[] snr = new object[length];
                            object[] spectralWidth = new object[length];
                            object[] spectralIntensity = new object[length];
                            for (int j = 6, n = 0; j < datas.Length; j += 4, n++)
                            {
                                radialWind[n] = datas[j];
                                snr[n] = datas[j + 1];
                                spectralWidth[n] = datas[j + 2];
                                spectralIntensity[n] = datas[j + 3];
                            }
                            radialData.RadialSpeed = radialWind;
                            radialData.CNR = snr;
                            radialData.BandWidth = spectralWidth;
                            radialData.SpectralData = spectralIntensity;
                            productsData.RadialDataList.Add(radialData);

                            if (m == 0)
                            {
                                lastTime = (DateTime.Parse(datas[0]));
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    if (productsData.RadialDataList != null && productsData.RadialDataList.Count() > 0)
                        productsDatas.Add(productsData);
                }
                i = i + radialCount;
            }

            return productsDatas;
        }

        /// <summary>
        /// 解析DBS L1 CSV文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="fileTime"></param>
        /// <param name="duration">间隔时间</param>
        /// <returns></returns>
        public List<ProductsData> ParseCSVL1Data(string filePath, int duration)
        {
            //滑动积分1min数据频率
            if (filePath.ToUpper().Contains("WLD"))
            {
               return ParseCSVL1Data_1MIN(filePath, duration);
            }
            //10min积分
            else if (filePath.ToUpper().Contains("10MIN"))
            {
                return ParseCSVL1Data_10MIN(filePath, duration);
            }
            //瞬时
            else
            {
                return ParseCSVL1DataIn(filePath, duration);
            }
        }

        /// <summary>
        /// L1瞬时风场
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        private List<ProductsData> ParseCSVL1DataIn(string filePath, int duration)
        {
            List<ProductsData> productsDatas = new List<ProductsData>();
            var data = File.ReadAllLines(filePath);
            char[] delimiters = { ',' };

            var temp = data[0].Split(delimiters, StringSplitOptions.RemoveEmptyEntries); ;
            int length = int.Parse(temp[6].Split(':')[1]);
            float[] heights = new float[length];
            float startHeigt = float.Parse(temp[16].Split(':')[1]);
            float heightInterval = float.Parse(temp[10].Split(':')[1]);
            int radialCount = (int)((float.Parse(temp[13].Split(':')[1]) - float.Parse(temp[12].Split(':')[1])) / float.Parse(temp[14].Split(':')[1])) + 1;
            for (int i = 0; i < length; i++)
            {
                heights[i] = startHeigt + i * heightInterval;
            }

            var temp2 = data[1].Split(delimiters, StringSplitOptions.RemoveEmptyEntries); ;

            ProductsInfo productsInfo;
            DateTime lastTime = DateTime.MinValue;

            for (int i = 2; i < data.Length; i++)
            {
                try
                {
                    var datas = data[i].Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                    if ((DateTime.Parse(datas[0]) - lastTime).TotalSeconds >= duration)
                    {
                        ProductsData productsData = new ProductsData();
                        productsData.RawResolutionProducts = new List<ProductsInfo>();

                        productsData.ProductsType = DataTypeWindy.Horizontal_Wind_Direction | DataTypeWindy.Horizontal_Wind_Speed | DataTypeWindy.Vertical_Wind_Speed;
                        productsData.Range = new Range() { Start = startHeigt, GateResolution = heightInterval, GatesNum = length, Value = heights, PointsNumPerGate = length };

                        RadialData radialData = new RadialData();
                        radialData.RadialInfo = new RadialInfo() { Azimuth = float.Parse(datas[4]), Elevation = float.Parse(datas[5]) };

                        productsData.StartTime = DateTime.Parse(datas[0]); // 产品生成时间
                        productsData.EndTime = DateTime.Parse(datas[0]);   // 产品数据结束时间

                        productsInfo = new ProductsInfo();
                        object[] hSpeed = new object[length];
                        object[] hDirect = new object[length];
                        object[] vSpeed = new object[length];
                        for (int j = 6, n = 0; j < datas.Length; j += 3, n++)
                        {
                            hSpeed[n] = datas[j];
                            hDirect[n] = datas[j + 1];
                            vSpeed[n] = datas[j + 2];
                        }
                        productsInfo.HorizontalSpeed = hSpeed;
                        productsInfo.HorizontalDirection = hDirect;
                        productsInfo.VerticalSpeed = vSpeed;

                        productsData.RawResolutionProducts.Add(productsInfo);

                        productsDatas.Add(productsData);
                        lastTime = (DateTime.Parse(datas[0]));
                    }
                    else
                    {
                        continue;
                    }
                }
                catch (Exception ex)
                {

                }
            }

            return productsDatas;
        }

        /// <summary>
        /// 10分钟平均
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        private List<ProductsData> ParseCSVL1Data_10MIN(string filePath, int duration)
        {
            List<ProductsData> productsDatas = new List<ProductsData>();

            FileInfo fileInfo = new FileInfo(filePath);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; // 第一个工作表

                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;
                int length = (colCount - 1) / 3;
                float[] heights = new float[length];
                float startHeigt = float.Parse(worksheet.Cells[1, 2].Value?.ToString());
                float heightInterval = float.Parse(worksheet.Cells[1, 5].Value?.ToString()) - startHeigt;
                for (int i = 0; i < length; i++)
                {
                    heights[i] = startHeigt + i * heightInterval;
                }

                ProductsInfo productsInfo;
                DateTime lastTime = DateTime.MinValue;
                for (int row = 2; row <= rowCount; row++)
                {
                    var time= DateTime.Parse(worksheet.Cells[row, 1].Value?.ToString());
                    if ((time - lastTime).TotalSeconds >= duration)
                    {
                        ProductsData productsData = new ProductsData();
                        productsData.RawResolutionProducts = new List<ProductsInfo>();

                        productsData.ProductsType = DataTypeWindy.Horizontal_Wind_Direction | DataTypeWindy.Horizontal_Wind_Speed | DataTypeWindy.Vertical_Wind_Speed;
                        productsData.Range = new Range() { Start = startHeigt, GateResolution = heightInterval, GatesNum = length, Value = heights, PointsNumPerGate = length };

                        productsData.StartTime = time; // 产品生成时间
                        productsData.EndTime = time;   // 产品数据结束时间

                        productsInfo = new ProductsInfo();
                        object[] hSpeed = new object[length];
                        object[] hDirect = new object[length];
                        object[] vSpeed = new object[length];
                        for (int col = 2, n = 0; col <= colCount; col = col + 3, n++)
                        {

                            hSpeed[n] = worksheet.Cells[row, col].Value ==null ? -9999 :float.Parse(worksheet.Cells[row, col].Value?.ToString());
                            hDirect[n] = worksheet.Cells[row, col].Value == null ? -9999 : float.Parse(worksheet.Cells[row, col + 1].Value?.ToString());
                            vSpeed[n] = worksheet.Cells[row, col].Value == null ? -9999 : float.Parse(worksheet.Cells[row, col + 2].Value?.ToString());
                        }

                        productsInfo.HorizontalSpeed = hSpeed;
                        productsInfo.HorizontalDirection = hDirect;
                        productsInfo.VerticalSpeed = vSpeed;

                        productsData.RawResolutionProducts.Add(productsInfo);

                        productsDatas.Add(productsData);
                        lastTime = time;
                    }
                }
            }

            return productsDatas;
        }

        public void WriteExcel(Stream stream, string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(stream))
            {
                package.SaveAs(new FileInfo(filePath));
            }
        }

        /// <summary>
        /// 10分钟滑动平均
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        private List<ProductsData> ParseCSVL1Data_1MIN(string filePath, int duration)
        {
            List<ProductsData> productsDatas = new List<ProductsData>();
            var data = File.ReadAllLines(filePath);
            int length = data[0].Split(',').Length - 2;
            float startHeigt = float.Parse(data[0].Split(',')[2]);
            float heightInterval = float.Parse(data[0].Split(',')[3])- startHeigt;
            float[] heights = new float[length];
            for (int i = 0; i < length; i++)
            {
                heights[i] = startHeigt + i * heightInterval;
            }

            ProductsInfo productsInfo;
            DateTime lastTime = DateTime.MinValue;
            for (int i = 1; i < data.Length - 1; i = i + 3)
            {
                productsInfo = new ProductsInfo();
                object[] hSpeed = new object[length];
                object[] hDirect = new object[length];
                object[] vSpeed = new object[length];

                var time = DateTime.Parse(data[i].Split(',')[1]);
                if ((time - lastTime).TotalSeconds >= duration)
                {
                    ProductsData productsData = new ProductsData();
                    productsData.RawResolutionProducts = new List<ProductsInfo>();

                    productsData.ProductsType = DataTypeWindy.Horizontal_Wind_Direction | DataTypeWindy.Horizontal_Wind_Speed | DataTypeWindy.Vertical_Wind_Speed;
                    productsData.Range = new Range() { Start = startHeigt, GateResolution = heightInterval, GatesNum = length, Value = heights, PointsNumPerGate = length };

                    RadialData radialData = new RadialData();

                    productsData.StartTime = time; // 产品生成时间
                    productsData.EndTime = time;   // 产品数据结束时间

                    for (int j = 0; j < length; j++)
                    {
                        var str = data[i].Split(',');
                        hSpeed[j] = double.Parse(str[j + 2]);
                        var str2 = data[i + 1].Split(',');
                        hDirect[j] = double.Parse(str2[j + 2]);
                        var str3 = data[i + 2].Split(',');
                        vSpeed[j] = double.Parse(str3[j + 2]);
                    }

                    productsInfo.HorizontalSpeed = hSpeed;
                    productsInfo.HorizontalDirection = hDirect;
                    productsInfo.VerticalSpeed = vSpeed;

                    productsData.RawResolutionProducts.Add(productsInfo);

                    productsDatas.Add(productsData);
                    lastTime = time;
                }
            }
            return productsDatas;
        }

        private ProductsData ParseBaseData(string filePath, DateTime fileTime)
        {
            // +++++++++++++++ 返回对象 +++++++++++++++
            ProductsData productsData = new ProductsData();
            List<RadialData> RadialDataList = new List<RadialData>();

            //RadialData radialData = null;
            //RadialInfo radialInfo = null;
            //Range range = null;

            Object[] CNRArry = null;  // 1 CNR 载噪比 (Carrier-to-Noise Ratio)
            Object[] VArry = null;    // 2 V   径向速度 (Doppler Velocity)
            Object[] WArry = null;    // 3 W   谱宽 (Spectrum Width)
            Object[] IArry = null;    // 4 I   谱强 (Spectrum Intensity)


            // +++++++++++++++ 文件解析 +++++++++++++++
            byte[] byteArray = File.ReadAllBytes(filePath);

            //Console.WriteLine("文件的字节流：");

            //for (int i = 0; i < byteArray.Length; i++)
            //{
            //    Console.Write(i + "=" + byteArray[i].ToString("X2") + ", ");
            //}
            //Console.WriteLine("");
            //// 通用头用于标识文件的类别，内容主要包括文件格式版本、文件类型等信息，共32字节。具体内容见下表A.6。  ----- 共32字节
            //Console.WriteLine("-------通用头结构------"); // start = 0

            // 魔术字(Magic Number)  Integer×4   0x4344574C(2)  固定标志，用来指示雷达数据文件。	0~3
            string MagicNumber = ConvertToStringFromHigh(byteArray, 0, 3);
            // Console.WriteLine("魔术字(Magic Number)=" + MagicNumber);
            // 主版本号(Magic Number)  Integer×1   1~255       4
            byte mversion = ConvertToInteger1(byteArray, 4, 0);
            //  Console.WriteLine("主版本号(Magic Number)=" + mversion);
            // 次版本号(Minor Version) Integer×1   0~255       5
            byte Minorversion = ConvertToInteger1(byteArray, 5, 0);
            // Console.WriteLine("次版本号(Minor Version)" + Minorversion);
            // 文件类型(3) (Generic Type)	Integer×1	1~2	设置为1	6
            byte GenericType = ConvertToInteger1(byteArray, 6, 0);
            // Console.WriteLine("文件类型(3) (GenericType)=" + GenericType);
            // 基数据代码（4） (Product Code) Integer×1 1~100 设置为 0 表示无效 7
            // （4）参照表 A.13 注（1）
            // A13 注：（1）CNR: 1 V: 2 W: 3 I: 4 CL:5；
            byte ProductCode = ConvertToInteger1(byteArray, 7, 0);
            // Console.WriteLine("基数据代码 ProductCode=" + ProductCode);
            // 保留字段(Reserved) N / A N / A     8~31


            // 用于描述测风激光雷达站点相关信息，共128字节。具体内容见下表A.7。 ----- 共128字节
            // Console.WriteLine("-------站点配置信息------"); // start = 0 + 32

            // 从第32位开始
            // 站号 (Site Code) String N/ A N / A 站号具有唯一性，用来区别不同的雷达站，如Z9010。	0~15
            string siteCode = ConvertToStringFromLow(byteArray, 32, 47); // 32+15
            // Console.WriteLine("站号 siteCode=" + siteCode);

            // 站名(Site Name) String N/ A N / A 站点名称，建议拼音方式表达，如BeiJing。如果站点的拼音重复，则在拼音后使用下划线加雷达站号的方法区分，如BeiJing_Z9010    16~39
            string SiteName = ConvertToStringFromLow(byteArray, 48, 71); // 48 + 39 - 16 = 71
            // Console.WriteLine("站名 SiteName=" + SiteName);

            // 纬度 (Latitude)Real×4  度 - 90.0~90.0  激光雷达站所在位置纬度 40~43
            float Latitude = BitConverter.ToSingle(byteArray, 72); // 72 + 3
            // Console.WriteLine("纬度 Latitude=" + Latitude);

            // 经度 (Longitude)Real×4  度 - 180.0~180.0    激光雷达站所在位置经度 44~47
            float Longitude = BitConverter.ToSingle(byteArray, 76); // 76 + 3
            // Console.WriteLine("经度 Longitude=" + Longitude);

            // 站点高度 (Site Height)	Real×4  米 - 160.0~9000.0   激光雷达所在位置的海拔高度   48~51
            float SiteHeight = BitConverter.ToSingle(byteArray, 80); // 80 + 3
            // Console.WriteLine("站点高度 SiteHeight=" + SiteHeight);

            // 发射窗口高度 (Window Height)	Real×4  米   0.0~1000.0  发射窗口距离地面的高度 52~55
            float WindowHeigh = BitConverter.ToSingle(byteArray, 84); // 84 + 3
            // Console.WriteLine("发射窗口高度 WindowHeigh=" + WindowHeigh);

            // 激光波长 (Wavelength)Integer×4   纳米  1~100000        56~59
            float Wavelength = ConvertToInteger4(byteArray, 88, 4); // 88 + 3
            // Console.WriteLine("激光波长 Wavelength=" + Wavelength);

            // 软件版本号 (Software Build Number)	Scaled Integer×2    N / A 0~9999(1)   泛指负责从硬件获取数据的软件的版本(上位机软件、FPGA程序等)    60~61
            ushort SoftwareVersion = ConvertToInteger2(byteArray, 92, 2); // 92 + 2
            ushort SoftwareBuildNumber = 0;
            if (2 < SoftwareVersion / 100)
            {
                SoftwareBuildNumber = (ushort)(SoftwareVersion / 100);
            }
            else
            {
                SoftwareBuildNumber = (ushort)(SoftwareVersion / 10);
            }
            // Console.WriteLine("软件版本号 SoftwareBuildNumber=" + SoftwareBuildNumber);

            // 雷达类型 (Radar Type)	Integer×1   N / A N / A
            // 1：脉冲相干
            // 2：连续波相干
            // 3：其他
            // 62
            byte RadarType = ConvertToInteger1(byteArray, 94, 0);
            // Console.WriteLine("RadarType=" + RadarType);

            // 保留字段 (Reserved)N / A N / A N / A 63~127


            // 任务配置信息指测风激光雷达扫描任务一般信息，主要包括PPI、RHI、DBS、体扫、扇扫等，共256字节。具体内容见下表A.8。 ----- 共256字节
            // Console.WriteLine("-------任务配置信息------"); // start = 32 + 128 =160

            // 任务名称 (Task Name)	String N/ A ASCII       0~31
            string TaskName = ConvertToStringFromLowOffset(byteArray, 160, 32); // start=160, offset = 31-0+1 = 32
            // Console.WriteLine("任务名称 SiteName=" + TaskName);

            // 任务描述 (Task Description)	String N/ A ASCII       32~159
            string TaskDescription = ConvertToStringFromLowOffset(byteArray, 160 + 32, 128); // start=160+32=192, offset = 159-32+1 = 128
            // Console.WriteLine("任务描述 TaskDescription=" + TaskDescription);

            // 扫描类型  (Scan Type)	Integer×1   N / A 1~8
            // 1：体扫
            // 2：单层PPI
            // 3：单层RHI
            // 4：单层扇扫
            // 5：扇体扫
            // 6：多层RHI
            // 7：DBS
            // 8：特殊扫描方式
            // 160
            byte scanType = ConvertToInteger1(byteArray, 160 + 160, 0);  // start=160+160=320 offset = 0
            // Console.WriteLine("扫描类型 scanType=" + scanType);

            // 脉冲宽度 (Pulse Width)   Integer×4   纳秒  1~1000000   半高全宽(FWHM) 161~164
            uint PulseWidth = ConvertToInteger4(byteArray, 160 + 161, 4);  // start=160+161=321 offset = 164 - 161 + 1 = 4
            // Console.WriteLine("脉冲宽度=" + PulseWidth);

            // 扫描起始时间戳 (Start Timestamp)	Integer×8   秒 扫描开始时间为UTC标准时间计数,1970年1月1日0时为起始计数基准点到当前时刻的总秒数   165~172
            ulong StartTimestampLong = ConvertToInteger8(byteArray, 160 + 165, 8);  // start=160+165=325 offset = 172 - 165 + 1 = 8
            DateTime StartTimestamp = DateTimeUtil.CovertUTCTimeStampToLocalTime((long)StartTimestampLong);
            // Console.WriteLine("扫描起始时间戳=" + dateTime);

            // 扫描层数 (Cut Number)	Integer×1   N / A 1~255   根据扫描任务确定的扫描层数   173
            byte CutNumber = ConvertToInteger1(byteArray, 160 + 173, 0);  // start=160+173=333 offset = 0
            // Console.WriteLine("扫描层数 CutNumber = " + CutNumber);

            // 扫描头指北修正(1)	Real×4	度	-90.0~90.0		174~177
            float ScanNorth = BitConverter.ToSingle(byteArray, 160 + 174); // start=160+174=334 offset = 4
            // Console.WriteLine("扫描头指北修正 ScanNorth=" + ScanNorth);

            // AOM 频移量	Real×8	MHz	0.0~200.0		178~185
            double AOM = BitConverter.ToDouble(byteArray, 160 + 178); // start=160+178=338 offset = 8
            // Console.WriteLine("AOM 频移量=" + AOM);

            // 保留字段(Reserved) N/A N/A N/A 186~255


            // 扫描配置提供具体扫描配置信息。每个扫描配置信息由 128 个字节组成。详见表 A.9。                          ----- 共128字节
            // 对于扫描任务来说，通常包括不止一个仰角或方位角，多个扫描的配置块依次排列在任务配置块后面，参考表 A.5。 
            // Console.WriteLine("-------扫描配置------"); // start = 32 + 128 + 256 = 416

            int cutConfigIndex = 0;

            float AngularResolution = 0;

            ushort RangeResolution = 0;

            ushort StartRange = 0;

            ushort Sample = 0;

            // 这里循环读取
            for (int i = 0; i < CutNumber; i++)
            {
                cutConfigIndex = 32 + 128 + 256 + i * 128;

                // 处理模式 (Process Mode)	Integer×1   N / A 1~2 1：功率谱分析 2：其他    0
                byte ProcessMode = ConvertToInteger1(byteArray, cutConfigIndex, 0); // start = 416 + 0 = 416 offset = 0
                // Console.WriteLine("处理模式 ProcessMode=" + ProcessMode);

                // 步进扫描(1) (Step Scan)	Integer×1   N / A 1~3 1：连续扫描 2：步进扫描  1
                byte StepScan = ConvertToInteger1(byteArray, cutConfigIndex + 1, 0); // start = 416 + 1 = 417 offset = 0
                // Console.WriteLine("步进扫描(1) StepScan=" + StepScan);

                // 方位角 (Azimuth)Real×4 度 0.0~360.0        2~5
                float Azimuth = BitConverter.ToSingle(byteArray, cutConfigIndex + 2); ; // start = 416 + 2 = 418 offset = 4
                // Console.WriteLine("方位角 Azimuth=" + Azimuth);

                // 俯仰角 (Elevation)Real×4 度 - 2.0~90.0     6~9
                float Elevation = BitConverter.ToSingle(byteArray, cutConfigIndex + 6); ; // start = 416 + 6 = 422 offset = 4
                // Console.WriteLine("俯仰角 Elevation=" + Elevation);

                // 起始方位角 (Az Start)	Real×4  度   0.0~360.0     10~13
                float AzStart = BitConverter.ToSingle(byteArray, cutConfigIndex + 10); ; // start = 416 + 10 = 426 offset = 4
                // Console.WriteLine("起始方位角 AzStart=" + AzStart);

                // 起始俯仰角 (El Start)	Real×4  度 - 2.0~90.0      14~17
                float ElStart = BitConverter.ToSingle(byteArray, cutConfigIndex + 14); ; // start = 416 + 14 = 430 offset = 4
                // Console.WriteLine("起始俯仰角 ElStart=" + Elevation);

                // 结束方位角 (Az End)	Real×4  度   0.0~360.0         18~21
                float AzEnd = BitConverter.ToSingle(byteArray, cutConfigIndex + 18); ; // start = 416 + 18 = 434 offset = 4
                // Console.WriteLine("结束方位角 AzEnd=" + AzEnd);

                // 结束俯仰角 (El End)	Real×4  度 - 2.0~90.0          22~25
                float ElEnd = BitConverter.ToSingle(byteArray, cutConfigIndex + 22); ; // start = 416 + 22 = 438 offset = 4
                // Console.WriteLine("结束俯仰角 ElEnd=" + ElEnd);

                // 角度分辨率 (Angular Resolution)	Real×4  度   0.0~120.0   当前径向数据与下一组径向数据所代表的波束之间的角度间隔 26~29
                AngularResolution = BitConverter.ToSingle(byteArray, cutConfigIndex + 26); ; // start = 416 + 26 = 442 offset = 4
                // Console.WriteLine("角度分辨率 AngularResolution=" + AngularResolution);

                // 方位扫描速度  (Scan Speed)	Real×4  度 / 秒 0.0~360.0   方位或俯仰扫描速度  30~33
                float ScanSpeed = BitConverter.ToSingle(byteArray, cutConfigIndex + 30); ; // start = 416 + 30 = 446 offset = 4
                // Console.WriteLine("方位扫描速度 ScanSpeed=" + ScanSpeed);

                // 俯仰扫描速度 (Elevation Scan Speed)	Real×4  度 / 秒 0.0~90.0    俯仰扫描速度  34 - 37
                float ElevationScanSpeed = BitConverter.ToSingle(byteArray, cutConfigIndex + 34); ; // start = 416 + 34 = 450 offset = 4
                // Console.WriteLine("俯仰扫描速度 ElevationScanSpeed=" + ElevationScanSpeed);

                // 扫描头转动方向(2) (Direction)Integer×1   N / A 0~1 1：顺时针 0：逆时针   38
                byte Direction = ConvertToInteger1(byteArray, cutConfigIndex + 38, 0); // start = 416 + 38 = 454 offset = 0
                // Console.WriteLine("扫描头转动方向(2)  Direction=" + Direction);

                // 距离分辨率 (Range Resolution)	Integer×2   米   1~1000      39~40
                RangeResolution = ConvertToInteger2(byteArray, cutConfigIndex + 39, 2); // start = 416 + 39 = 455 offset = 2
                // Console.WriteLine("距离分辨率 RangeResolution=" + RangeResolution);

                // 最大探测距离 (Maximum Range)	Integer×4   米   1~100000        41~44
                uint MaximumRange = ConvertToInteger4(byteArray, cutConfigIndex + 41, 4); // start = 416 + 41 = 457 offset = 4
                // Console.WriteLine("最大探测距离 MaximumRange=" + MaximumRange);

                // 起始距离 (Start Range)	Integer×2   米   1~1000  第一个有效探测数据代表的相对发射窗口的实际距离 45~46
                StartRange = ConvertToInteger2(byteArray, cutConfigIndex + 45, 2); // start = 416 + 45 = 461 offset = 2
                // Console.WriteLine("起始距离 StartRange=" + StartRange);

                // 采样点数(Sample)	Integer×2	N/A	16~1024	采样距离库数	47~48
                Sample = ConvertToInteger2(byteArray, cutConfigIndex + 47, 2); // start = 416 + 47 = 463 offset = 2
                // Console.WriteLine("采样点数 Sample=" + Sample);

                // 最大探测速度 (Max Measurement Speed)	Real×4  米 / 秒 0.0~200.0       49~52
                float MaxMeasurementSpeed = BitConverter.ToSingle(byteArray, cutConfigIndex + 49); // start = 416 + 49 = 465 offset = 4
                // Console.WriteLine("最大探测速度 MaxMeasurementSpeed=" + MaxMeasurementSpeed);

                // 要素类型掩码(3) (Moments Mask) Code * 1 N / A 0~255 以掩码的形式表示当前允许获取的观测要素类型。 53
                byte MomentsMask = ConvertToInteger1(byteArray, cutConfigIndex + 53, 0);  // start = 416 + 49
                // Console.WriteLine("要素类型掩码(3) MomentsMask=" + MomentsMask);

                // 多普勒方向参考 (Doppler Reference)  SInteger×1  字节 - 1 或 1多普勒速度方向远离为 1，否则为 - 1   54
                sbyte DopplerReference = (sbyte)byteArray[cutConfigIndex + 54]; // start = 416 + 54
                // Console.WriteLine("多普勒方向参考 DopplerReference=" + DopplerReference);

                // 载噪比阈值 (CNR Threshold) Real×4 dB - 100.0~100.0       55~58
                float CNRLimit = BitConverter.ToSingle(byteArray, cutConfigIndex + 55); // start = 416 + 55
                // Console.WriteLine("载噪比阈值 CNRLimit=" + CNRLimit);

                // 距离分辨率均匀性 (Range Resolution Uniformity) SInteger×1  字节   0 或 1  测风激光雷达具有统一距离分辨率为 0，雷达远近距离分辨率不同为 1   59
                sbyte RangeResolutionUniformity = (sbyte)byteArray[cutConfigIndex + 59]; // start = 416 + 59
                // Console.WriteLine("距离分辨率均匀性 RangeResolutionUniformity=" + RangeResolutionUniformity);

                // 工作方式 (Operating Mode)	SInteger×1  字节  0或1 固定式测风激光雷达为0，移动式测风激光雷达为1  60
                sbyte OperatingMode = (sbyte)byteArray[cutConfigIndex + 60]; // start = 416 + 58
                // Console.WriteLine("工作方式 OperatingMode=" + OperatingMode);
            }


            Range range = new Range(); // Range 一个对象就够了

            // 后续字段的起始字节位置
            int RadialIndex = 32 + 128 + 256 + 128 * CutNumber;

            int RadialStartIndex = 0;

            int mCount = 0;

            int x = 0;

            // ----------------------------- 解析出径向数
            int RadialStartIndexTemp = RadialStartIndex + RadialIndex;
            ushort RadialStateTemp = ConvertToInteger2(byteArray, RadialStartIndexTemp + 0, 2); // start = 544 + 0 = 544 offset = 2
            // 序号 (Sequence Number)	Integer×2   N / A 0~65535 径向序号，如果超过65535后将从0开始重新计数    2~3
            ushort SequenceNumberTemp = ConvertToInteger2(byteArray, RadialStartIndexTemp + 2, 2); // start = 544 + 2 = 546 offset = 2
            // 径向数 (Radial Number)	Integer×2   N / A 0~1000  每个层扫中径向的个数  4~5
            ushort NumberOfRadialsTemp = ConvertToInteger2(byteArray, RadialStartIndexTemp + 4, 2); // start = 544 + 4 = 548 offset = 2
            // ----------------------------- 解析出径向数

            for (int nr = 0; nr < NumberOfRadialsTemp; nr++)
            {

                RadialStartIndex = RadialStartIndex + RadialIndex;
                // 径向数据块
                // 径向数据块代表了基数据格式中的数据部分。
                // 每一根径向数据由数据通用头和一组同属于该径向的数据组成。
                // 这些同属于一根径向的数据包含了不同观测要素。每组不同要素的数据在组织形式上又细分为径向要素数据头和包含该要素的数据。

                // ******************************************** 径向数据通用头 ********************************************
                // 径向通用头提供了该径向数据总的状态、采集时间等信息，共 64 字节，详见表 A.11。   ----- 共 64 字节
                // Console.WriteLine("------- 径向数据通用头 ------x=" + x + ", RadialStartIndex" + RadialStartIndex); // start = 32 + 128 + 256 + 128 = 544
                // 径向数据状态 (Radial State)	Code×2(1)   N / A 0~133   定义该径向数据在体扫或平扫中的位置。	0~1
                ushort RadialState = ConvertToInteger2(byteArray, RadialStartIndex + 0, 2); // start = 544 + 0 = 544 offset = 2
                // Console.WriteLine("径向数据状态 RadialState=" + RadialState);

                // 序号 (Sequence Number)	Integer×2   N / A 0~65535 径向序号，如果超过65535后将从0开始重新计数    2~3
                ushort SequenceNumber = ConvertToInteger2(byteArray, RadialStartIndex + 2, 2); // start = 544 + 2 = 546 offset = 2
                // Console.WriteLine("序号 SequenceNumber=" + SequenceNumber);

                // 径向数 (Radial Number)	Integer×2   N / A 0~1000  每个层扫中径向的个数  4~5
                ushort NumberOfRadials = ConvertToInteger2(byteArray, RadialStartIndex + 4, 2); // start = 544 + 4 = 548 offset = 2
                // Console.WriteLine("径向数 NumberOfRadials=" + NumberOfRadials);

                // 仰角或方位的编号(El/Az Number)	Integer×2	N/A	0~50	对多层扫描（如PPI俯仰方向上或RHI方位方向上）的扫描层进行编号计数。单层扫描时编号始终为0。	6~7
                ushort ElAzNumber = ConvertToInteger2(byteArray, RadialStartIndex + 6, 2); // start = 544 + 6 = 550 offset = 2
                // Console.WriteLine("仰角或方位的编号 ElAzNumber=" + ElAzNumber);

                // 方位角 (Azimuth)Real×4  度   0.0~360.0       8~11
                float AzimuthRadial = BitConverter.ToSingle(byteArray, RadialStartIndex + 8); // start = 544 + 10 = 560 offset = 4
                // Console.WriteLine("方位角 AzimuthRadial=" + AzimuthRadial);

                // 仰角 (Elevation)Real×4  度 - 10.0~90.0      12~15
                float ElevationRadial = BitConverter.ToSingle(byteArray, RadialStartIndex + 12);
                // Console.WriteLine("仰角 ElevationRadial=" + ElevationRadial);

                // 径向数据时间戳  (Timestamp)Integer×8   秒 从1970-1 - 1 00:00:00到当前时刻的总秒数 16~23
                ulong TimestampRadial = ConvertToInteger8(byteArray, RadialStartIndex + 16, 8);
                //DateTime DateTimeRadial = ConvertLongToDateTime(TimestampRadial);
                // Console.WriteLine("径向数据时间戳 DateTimeRadial=" + DateTimeRadial);

                DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                DateTime DateTimeRadial = epoch.AddSeconds(TimestampRadial);

                // 时间戳毫秒残余 (Residual)Integer×2   毫秒  0~999   数据采集时间与径向数据时间戳所代表的时间之差，以毫秒计。	24~25
                ulong Residual = ConvertToInteger2(byteArray, RadialStartIndex + 24, 2); // start = 544 + 24 = 568 offset = 2
                // DateTime ResidualDateTime = ConvertLongToDateTime(TimestampRadial);
                //  Console.WriteLine("时间戳毫秒残余 Residual=" + Residual);

                // 数据长度 (Length of data)	Integer×2   字节  1～100000    本径向数据块所占用内存空间大小 26~27
                ulong LengthData = ConvertToInteger2(byteArray, RadialStartIndex + 26, 2); // start = 544 + 26 = 570 offset = 2
                // Console.WriteLine("数据长度 LengthData=" + LengthData);

                // 要素个数 (Moment Number)	Integer×2   N / A 1～64    该径向数据所包含的不同观测要素(CNR、V、W、I等)类别的数量。	28~29
                ulong MomentNumber = ConvertToInteger2(byteArray, RadialStartIndex + 28, 2); // start = 544 + 28 = 572 offset = 2
                // Console.WriteLine("要素个数 MomentNumber=" + MomentNumber);

                // 保留字段 (Reserved)N / A N / A         30~63


                // ******************************************** 径向要素数据 ********************************************

                // 取当前径向中的要素，封装RadialData
                RadialData radialData = new RadialData(); // 基数据对象
                RadialInfo radialInfo = new RadialInfo();
                DateTime dt = new DateTime();


                int RadialMomentsStartIndex = 0;

                int momentsTotalLength = 0;
                for (int m = 0; m < (int)MomentNumber; m++)
                {
                    // 不同的产品具有不同的产品显示参数，但产品参数块的长度为固定64字节。产品相关的显示参数块的描述见表B.12，不同类型的产品按顺序保存这些参数。  ----- 64
                    // Console.WriteLine("------- 径向要素数据 ------m = " + m); // start = 32 + 128 + 256 + 128 * CutNumber + 64 = 608(当CutNumber=1时)
                    RadialMomentsStartIndex = RadialStartIndex + 64 + momentsTotalLength;

                    // Console.WriteLine("------- 径向要素数据头 ------RadialMomentsStartIndex=" + RadialMomentsStartIndex);
                    // 每组径向要素数据仅包含某一特定要素的数据，结构上按数据头和数据体进行划分。
                    // 径向要素数据头共32个字节，定义如下表A.13所示。

                    // 要素类型 (Moments Type) Integer×1 N / A 1~5 (1) 具体径向数据类型见表 A.10   0
                    int MomentsType = ConvertToInteger1(byteArray, RadialMomentsStartIndex + 0, 0);
                    // Console.WriteLine(RadialMomentsStartIndex + 0 + "= 要素类型 MomentsType=" + MomentsType);

                    // 比例(Scale)	Integer×4	N/A	0~65535	数据编码的比例(2)	1~4
                    uint Scale = ConvertToInteger4(byteArray, RadialMomentsStartIndex + 1, 4);
                    // Console.WriteLine(RadialMomentsStartIndex + 1 + "=比例 Scale=" + Scale);

                    // 偏移(Offset)	Integer×4	N/A	0~65535	数据编码的偏移	5~8
                    uint Offset = ConvertToInteger4(byteArray, RadialMomentsStartIndex + 5, 4);
                    // Console.WriteLine(RadialMomentsStartIndex + 5 + "=偏移 Offset=" + Offset);

                    // 数据占用字节数 (Bin Length)	Integer×1   字节  1~8 保存一个距离库值用的字节数   9
                    byte BinLength = ConvertToInteger1(byteArray, RadialMomentsStartIndex + 9, 0);
                    // Console.WriteLine(RadialMomentsStartIndex + 9 + "=数据占用字节数 BinLength=" + BinLength);

                    // 标识(Flags)	Integer×1	N/A		数据标志位，暂不使用	10
                    uint Flags = ConvertToInteger1(byteArray, RadialMomentsStartIndex + 10, 0);
                    // Console.WriteLine(RadialMomentsStartIndex + 10 + "=标识 Flags=" + Flags);

                    // 长度(Length)	Integer×4	字节	1~32768	距离库数据的长度，不包括当前的径向数据头大小	11~14
                    uint Length = ConvertToInteger4(byteArray, RadialMomentsStartIndex + 11, 4);
                    // Console.WriteLine(RadialMomentsStartIndex + 11 + "=长度 Length=" + Length);

                    // 保留字段 (Reserved)N / A N / A         15~31

                    // ******************************************** 径向要素数据体 ********************************************
                    // Console.WriteLine("------- 径向要素数据体 ------"); // start = 32+128+256+128+64+64+64=736

                    int index = RadialMomentsStartIndex + 32;

                    int BinNumberIndex = 0;

                    int momentsIndex = 0;

                    // 方位角 (Azimuth)	Real×4	度	0.0～360.0		0~3
                    float AzimuthProductDataBody = BitConverter.ToSingle(byteArray, index + 0); // start = 736 + 0 = 736 offset = 0
                    // Console.WriteLine(index + "=" + "AzimuthProductDataBody=" + AzimuthProductDataBody);

                    // 俯仰角 (Elevation)	Real×4	度	-2.0~90.0		4~7
                    float ElevationProductDataBody = BitConverter.ToSingle(byteArray, index + 4); // start = 736 + 4 = 740 offset = 4
                    // Console.WriteLine(index + 4 + "=" + "ElevationProductDataBody=" + ElevationProductDataBody);

                    // 小时(Hh)	Integer×1	时	0~24		8
                    byte Hh = ConvertToInteger1(byteArray, index + 8, 0); // start = 736 + 8 = 744 offset = 0
                    // Console.WriteLine(index + 8 + "=" + "Hh=" + Hh);

                    // 分钟(Mm)	Integer×1	分	0~60		9
                    byte Mm = ConvertToInteger1(byteArray, index + 9, 0); // start = 736 + 9 = 745 offset = 0
                    // Console.WriteLine(index + 9 + "=" + "Mm=" + Mm);

                    // 秒(Ss)	Integer×1	秒	0~60		10
                    byte Ss = ConvertToInteger1(byteArray, index + 10, 0); // start = 736 + 10 = 746 offset = 0
                    // Console.WriteLine(index + 10 + "=" + "Ss=" + Ss);

                    // 毫秒(Ms)	Integer×2	毫秒	0~1000		11~12
                    ushort Ms = ConvertToInteger2(byteArray, index + 11, 2); // start = 736 + 11 = 747 offset = 2
                    // Console.WriteLine(index + 11 + "=" + "Ms=" + Ms);

                    // 保留 (Reserved)	N/A	N/A			13~32


                    // ******************************************** 径向要素数据体的距离库数 ********************************************
                    // 要素类型 MomentsType = 1
                    // 比例 Scale = 0
                    // 偏移 Offset = 0
                    // 数据占用字节数 BinLength = 8
                    // 标识 Flags = 0
                    // 长度 Length = 1545
                    // 距离库数据的长度为1545,减去径向要素数据体的前33个字节，=1512，除以8个字节=189，等于采样点数Sample

                    // 距离库数一共有Length-33个字节，每个库数长度为BinLength个字节
                    int total = ((int)Length - 33) / BinLength;

                    CNRArry = new object[total];  // 1 CNR 载噪比 (Carrier-to-Noise Ratio)
                    VArry = new object[total];    // 2 V   径向速度 (Doppler Velocity)
                    WArry = new object[total];    // 3 W   谱宽 (Spectrum Width)
                    IArry = new object[total];    // 4 I   谱强 (Spectrum Intensity)

                    float height = 0;
                    float[] heightArr = new float[total];

                    Double temp = 0;
                    Object tempValue = null;
                    for (int i = 0; i < total; i++) // ① 循环获取当前要素的库数，计算高度
                    {
                        BinNumberIndex = index + 33 + i * BinLength;
                        //Console.WriteLine("BinNumberIndex=" + BinNumberIndex);
                        if (0 == Scale && 4 == BinLength) // 单精度浮点数
                        {
                            temp = (Double)Math.Round(BitConverter.ToSingle(byteArray, BinNumberIndex), 3);
                            // 非风速，如果为负值则认为是无效；风速范围为 [-50, 50]
                            if ((1 == MomentsType || 3 == MomentsType || 4 == MomentsType) && (temp < 0)) // 1 CNR 载噪比，2 V 径向速度， 3 W 谱宽，4 I 谱强
                            {
                                tempValue = Double.NaN;
                            }
                            else if ((2 == MomentsType) && (-50.0 > temp || temp > 50.0))
                            {
                                tempValue = Double.NaN;
                            }
                            else
                            {
                                tempValue = (Object)Convert.ChangeType(Math.Round(BitConverter.ToSingle(byteArray, BinNumberIndex), 3), typeof(Object)); // 保留3位小数
                            }

                            // Console.WriteLine(BinNumberIndex + "==" + i + "  " + BINValue[i]);
                        }
                        else if (0 == Scale && 8 == BinLength) // 单精度浮点数
                        {
                            temp = Math.Round(BitConverter.ToDouble(byteArray, BinNumberIndex), 3);
                            if ((1 == MomentsType || 3 == MomentsType || 4 == MomentsType) && (temp < 0))
                            {
                                tempValue = Double.NaN;
                            }
                            else if ((2 == MomentsType) && (-50.0 > temp || temp > 50.0))
                            {
                                tempValue = Double.NaN;
                            }
                            else
                            {
                                tempValue = (Object)Convert.ChangeType(temp, typeof(Object)); // 保留3位小数
                            }

                            // Console.WriteLine(BinNumberIndex + "==" + i + "  " + BINValue[i]);
                        }
                        else // 整型，编码
                        {
                            if (4 == BinLength)
                            {
                                tempValue = CalculateVaule(byteArray, Offset, Scale, BinNumberIndex);
                            }

                        }

                        if (1 == MomentsType) // 1 CNR 载噪比
                        {
                            CNRArry[i] = tempValue;
                        }
                        else if (2 == MomentsType) // 2 V   径向速度
                        {
                            VArry[i] = tempValue;
                        }
                        else if (3 == MomentsType) // 3 W   谱宽
                        {
                            WArry[i] = tempValue;
                        }
                        else if (4 == MomentsType) // 4 I   谱强
                        {
                            IArry[i] = tempValue;
                        }

                        // 高度
                        if (0 == i)
                        {
                            height = StartRange;
                        }
                        else
                        {
                            height += RangeResolution;
                        }

                        heightArr[i] = height;

                    }

                    // 这里循环赋值了，因为高度值在这里计算，也可以用采样点数来计算，先放这里，距离分辨率等信息都是一样的

                    range.GateResolution = RangeResolution;
                    range.Start = StartRange;
                    range.GatesNum = total;
                    range.Value = heightArr;

                    // 取文件的年月日，径向要素数据体中的时分秒
                    dt = new DateTime(fileTime.Year, fileTime.Month, fileTime.Day, Hh, Mm, Ss, Ms);

                    // ② 当前要素赋值到RadialData
                    // 每个径向要素包含m个要素，取CNR、V、W、I四种放入RadialData中
                    if (1 == MomentsType) // 1 CNR 载噪比
                    {
                        radialData.CNR = CNRArry;
                        //radialInfo.MomentMask = 1;
                    }
                    else if (2 == MomentsType) // 2 V   径向速度
                    {
                        radialData.RadialSpeed = VArry;
                        //radialInfo.MomentMask = 2;
                    }
                    else if (3 == MomentsType) // 3 W   谱宽
                    {
                        radialData.BandWidth = WArry;
                        //radialInfo.MomentMask = 3;
                    }
                    else if (4 == MomentsType) // 4 I   谱强
                    {
                        radialData.SpectralData = IArry;
                        //radialInfo.MomentMask = 4;
                    }

                    momentsTotalLength = (m + 1) * (32 + (int)Length);
                }

                // ③ 当前径向的俯仰角、序号信息
                radialInfo.Azimuth = AzimuthRadial; // 方位角，取径向数据通用头中的方位角，每个径向要素头对应多个径向要素体，角度信息都是一样的
                radialInfo.Elevation = ElevationRadial; // 俯仰角，取径向数据通用头中的俯仰角
                radialInfo.SeqNumber = SequenceNumber; // 径向序号

                //radialInfo.StartTime = dt; // 这里应该取径向的时间戳，因为样例都是1970年，先取文件时间和要素的时分秒
                radialInfo.StartTime = DateTimeRadial;
                radialInfo.AngularResolution = AngularResolution; // 角度分辨率

                // 径向数据状态
                // Radial data state          | 正常设置Hex | 缺测设置Hex
                // 扫描模式的第一条径向数     | 0x00        | 0x80
                // 扫描模式的中间数据         | 0x01        | 0x81
                // 扫描模式的最后一条径向数据 | 0x02        | 0x82
                // 该体扫的第一条数据         | 0x03        | 0x83
                // 该体扫的最后一条数据       | 0x04        | 0x84
                if (0 == RadialState) // 第一条径向
                {
                    radialInfo.IsFirstRadial = true;
                    radialInfo.IsLastRadial = false;
                }
                else if (2 == RadialState || 4 == RadialState) // 最后一条径向
                {
                    radialInfo.IsFirstRadial = false;
                    radialInfo.IsLastRadial = true;
                }
                else
                {
                    radialInfo.IsFirstRadial = false;
                    radialInfo.IsLastRadial = false;
                }

                radialData.RadialInfo = radialInfo;

                RadialDataList.Add(radialData);


                productsData.Range = range;

                // 最后一条径向
                //if (2 == RadialState || 4 == RadialState)
                //{
                //    break;
                //}

                x++;

                RadialStartIndex = x * (64 + momentsTotalLength);

            }

            productsData.RadialDataList = RadialDataList;

            productsData.ProductsType = DataTypeWindy.Carrier_To_NoiseRatio | DataTypeWindy.Doppler_Velocity | DataTypeWindy.Spectrum_Width | DataTypeWindy.Spectrum_Intensity;

            switch (scanType)
            {
                case 1: // 1：体扫
                    productsData.ScanMode = SCAN_MODE.Body;
                    break;
                case 2: // 2：单层PPI
                    productsData.ScanMode = SCAN_MODE.PPI;
                    break;
                case 3: // 3：单层RHI
                    productsData.ScanMode = SCAN_MODE.RHI;
                    break;
                case 4: // 4：单层扇扫
                    productsData.ScanMode = SCAN_MODE.Sector;
                    break;
                case 5: // 5：扇体扫
                    productsData.ScanMode = SCAN_MODE.SectorBody;
                    break;
                case 6: // 6：多层RHI
                    productsData.ScanMode = SCAN_MODE.MulitRHI;
                    break;
                case 7: // 7：DBS
                    productsData.ScanMode = SCAN_MODE.DBS;
                    break;
                default: // 8：特殊扫描方式
                    // productsData.ScanMode = SCAN_MODE.Another;
                    productsData.ScanMode = SCAN_MODE.RHI; // 临时用
                    break;
            }
            productsData.CutNum = CutNumber; // 扫描层数


            productsData.StartTime = StartTimestamp; // 产品生成时间
            productsData.EndTime = fileTime;          // 产品数据结束时间

            if (7 != scanType) // DBS不用赋值
            {
                productsData.ProcessId = (fileTime - new DateTime(1970, 1, 1)).TotalSeconds.ToString();
            }


            return productsData;

        }

        public ProductsData ParseProductData(string filePath, DateTime fileTime)
        {

            // +++++++++++++++ 返回对象 +++++++++++++++
            ProductsData productsData = new ProductsData();

            List<RadialData> RadialDataList = new List<RadialData>();
            List<ProductsInfo> ProductsInfoList = new List<ProductsInfo>();

            RadialData radialData = null;
            ProductsInfo productsInfo = null;

            RadialInfo radialInfo = null;

            Range range = null;

            // +++++++++++++++ 文件解析 +++++++++++++++
            byte[] byteArray = File.ReadAllBytes(filePath);

            // 通用头块用于标识文件的类别，内容主要包括文件格式版本、文件类型等信息，共32字节，具体内容见下表B.6。  ----- 32
            Console.WriteLine("-------通用头结构------"); // start = 0

            // 魔术字(Magic Number)  Integer×4   0x4344574C(2)  固定标志，用来指示雷达数据文件。	0~3
            string flag = ConvertToStringFromHigh(byteArray, 0, 3);
            // Console.WriteLine(flag);
            // 主版本号(Magic Number)  Integer×1   1~255       4
            byte mversion = ConvertToInteger1(byteArray, 4, 0);
            // Console.WriteLine(mversion);
            // 次版本号(Minor Version) Integer×1   0~255       5
            byte Minorversion = ConvertToInteger1(byteArray, 5, 0);
            // Console.WriteLine(Minorversion);
            // 文件类型(3)(Generic Type)  Integer×1   1~2 设置为2    6
            byte GenericType = ConvertToInteger1(byteArray, 6, 0);
            // Console.WriteLine(GenericType);
            // 产品代码(Product Code) Integer×1   1~100   参考表5 - 2。设置为0表示无效 7
            byte ProductCode = ConvertToInteger1(byteArray, 7, 0);
            // Console.WriteLine("ProductCode=" + ProductCode);
            // 保留字段(Reserved) N / A N / A     8~31

            // 产品文件的载噪比、径向速度、谱宽、谱强返回null
            //if ((10 <= ProductCode && ProductCode <= 49) || (50 <= ProductCode && ProductCode <= 59))
            //{
            //    return null;
            // ROBS	095	--	列表TABLE	实时风廓线ROBS (Real - time wind profile)
            // MOBS    096--  列表TABLE 分钟级风廓线
            // HOBS    097--  列表TABLE 半小时风廓线
            // OOBS    098--  列表TABLE 一小时风廓线

            // 10 ~ 19 载噪比 CNR
            // 20 ~ 29 径向速度 V
            // 30 ~ 39 谱宽 W
            // 40 ~ 49 谱宽 W
            // 50 ~ 59 可信度CL
            //}


            // 站点配置用于描述测风激光雷达站点相关信息，共128字节。具体内容见下表B.7。 ----- 128
            // Console.WriteLine("-------站点配置信息------"); // start = 0 + 32

            // 从第32位开始
            // 站号 (Site Code) String N/ A N / A 站号具有唯一性，用来区别不同的雷达站，如Z9010。	0~15
            string siteCode = ConvertToStringFromLow(byteArray, 32, 47); // 32+15
            // siteCode = new string(siteCode.ToCharArray().Reverse().ToArray()); // 再反一下
            // Console.WriteLine("siteCode=" + siteCode);

            // 站名(Site Name) String N/ A N / A 站点名称，建议拼音方式表达，如BeiJing。如果站点的拼音重复，则在拼音后使用下划线加雷达站号的方法区分，如BeiJing_Z9010    16~39
            string SiteName = ConvertToStringFromLow(byteArray, 48, 71); // 48 + 39 - 16 = 71
            // Console.WriteLine("SiteName=" + SiteName);

            // 纬度 (Latitude)Real×4  度 - 90.0~90.0  激光雷达站所在位置纬度 40~43
            float Latitude = BitConverter.ToSingle(byteArray, 72); // 72 + 3
            // Console.WriteLine("Latitude=" + Latitude);

            // 经度 (Longitude)Real×4  度 - 180.0~180.0    激光雷达站所在位置经度 44~47
            float Longitude = BitConverter.ToSingle(byteArray, 76); // 76 + 3
            // Console.WriteLine("Longitude=" + Longitude);

            // 站点高度 (Site Height)	Real×4  米 - 160.0~9000.0   激光雷达所在位置的海拔高度   48~51
            float SiteHeight = BitConverter.ToSingle(byteArray, 80); // 80 + 3
            // Console.WriteLine("SiteHeight=" + SiteHeight);

            // 发射窗口高度 (Window Height)	Real×4  米   0.0~1000.0  发射窗口距离地面的高度 52~55
            float WindowHeigh = BitConverter.ToSingle(byteArray, 84); // 84 + 3
            // Console.WriteLine("WindowHeigh=" + WindowHeigh);

            // 激光波长 (Wavelength)Integer×4   纳米  1~100000        56~59
            float Wavelength = ConvertToInteger4(byteArray, 88, 4); // 88 + 3
            // Console.WriteLine("Wavelength=" + Wavelength);

            // 软件版本号 (Software Build Number)	Scaled Integer×2    N / A 0~9999(1)   泛指负责从硬件获取数据的软件的版本(上位机软件、FPGA程序等)    60~61
            ushort SoftwareVersion = ConvertToInteger2(byteArray, 92, 2); // 92 + 2
            ushort SoftwareBuildNumber = 0;
            if (2 < SoftwareVersion / 100)
            {
                SoftwareBuildNumber = (ushort)(SoftwareVersion / 100);
            }
            else
            {
                SoftwareBuildNumber = (ushort)(SoftwareVersion / 10);
            }
            // Console.WriteLine("SoftwareBuildNumber=" + SoftwareBuildNumber);

            // 雷达类型 (Radar Type)	Integer×1   N / A N / A
            // 1：脉冲相干
            // 2：连续波相干
            // 3：其他
            // 62
            byte RadarType = ConvertToInteger1(byteArray, 94, 0);
            // Console.WriteLine(RadarType);

            // 任务配置信息指测风激光雷达扫描任务一般信息，主要包括PPI、RHI、DBS、体扫、扇扫等，共256字节。 ----- 256
            // Console.WriteLine("-------任务配置信息------"); // start = 32 + 128 =160
            // 任务名称 (Task Name)	String N/ A ASCII       0~31
            string TaskName = ConvertToStringFromLowOffset(byteArray, 160, 32); // start=160, offset = 31-0+1 = 32
            // Console.WriteLine("SiteName=" + TaskName);

            // 任务描述 (Task Description)	String N/ A ASCII       32~159
            string TaskDescription = ConvertToStringFromLowOffset(byteArray, 192, 128); // start=160+32=192, offset = 159-32+1 = 128
            // Console.WriteLine("TaskDescription=" + TaskDescription);

            // 扫描类型  (Scan Type)	Integer×1   N / A 1~8
            // 1：体扫
            // 2：单层PPI
            // 3：单层RHI
            // 4：单层扇扫
            // 5：扇体扫
            // 6：多层RHI
            // 7：DBS
            // 8：特殊扫描方式
            // 160
            byte scanType = ConvertToInteger1(byteArray, 320, 0);  // start=160+160=320 offset = 0
            // Console.WriteLine("scanType=" + scanType);

            // --------- add for DBS只解析095 ~ 098后缀的产品文件，其它后缀返回null @2024-02-26
            // 如果是DBS，只解析095 ~ 098
            if (0 == ProductCode)
            {
                return null;
            }
            else if (7 == scanType && !(95 <= ProductCode && ProductCode <= 99))
            {
                return null;
            }
            else if (2 == scanType && (95 <= ProductCode && ProductCode <= 98))
            {
                return null;
            }


            // 脉冲宽度 (Pulse Width)   Integer×4   纳秒  1~1000000   半高全宽(FWHM) 161~164
            uint PulseWidth = ConvertToInteger4(byteArray, 321, 4);  // start=160+161=321 offset = 164 - 161 + 1 = 4
            // Console.WriteLine(PulseWidth);

            // 扫描起始时间戳 (Start Timestamp)	Integer×8   秒 扫描开始时间为UTC标准时间计数,1970年1月1日0时为起始计数基准点到当前时刻的总秒数   165~172
            ulong StartTimestamp = ConvertToInteger8(byteArray, 325, 8);  // start=160+165=325 offset = 172 - 165 + 1 = 8
            DateTime dateTime = DateTimeUtil.CovertUTCTimeStampToLocalTime((long)StartTimestamp);
            // Console.WriteLine(dateTime);

            // 扫描层数 (Cut Number)	Integer×1   N / A 1~255   根据扫描任务确定的扫描层数   173
            byte CutNumber = ConvertToInteger1(byteArray, 333, 0);  // start=160+173=333 offset = 0
            // Console.WriteLine("CutNumber = " + CutNumber);

            // 扫描头指北修正(1)	Real×4	度	-90.0~90.0		174~177
            float ScanNorth = BitConverter.ToSingle(byteArray, 334); // start=160+174=334 offset = 4
            // Console.WriteLine("ScanNorth=" + ScanNorth);

            // AOM 频移量	Real×8	MHz	0.0~200.0		178~185
            double AOM = BitConverter.ToDouble(byteArray, 338); // start=160+178=338 offset = 8
            // Console.WriteLine("AOM=" + AOM);

            // 扫描配置提供具体扫描配置信息。
            // 每个扫描配置信息由128个字节组成，详见表B.9。
            // 对于扫描任务来说，通常包括不止一个仰角或方位角，多个扫描的配置块依次排列在任务配置块后面，参考表B.4。 ----- 128
            // Console.WriteLine("-------扫描配置------"); // start = 32 + 128 + 256 = 416

            int cutConfigIndex = 32 + 128 + 256;

            float AngularResolution = 0;
            ushort StartRangeCut = 0;
            uint MaxRangeCut = 0;

            float Elevation = 0;
            float AzStart = 0;
            float AzEnd = 0;
            // 这里循环读取
            for (int i = 0; i < CutNumber; i++)
            {
                cutConfigIndex = cutConfigIndex + i * 128;
                // 处理模式 (Process Mode)	Integer×1   N / A 1~2 1：功率谱分析 2：其他    0
                byte ProcessMode = ConvertToInteger1(byteArray, cutConfigIndex, 0); // start = 416 + 0 = 416 offset = 0
                // Console.WriteLine("ProcessMode=" + ProcessMode);

                // 步进扫描(1) (Step Scan)	Integer×1   N / A 1~3 1：连续扫描 2：步进扫描  1
                byte StepScan = ConvertToInteger1(byteArray, cutConfigIndex + 1, 0); // start = 416 + 1 = 417 offset = 0
                // Console.WriteLine("StepScan=" + StepScan);

                // 方位角 (Azimuth)Real×4  度   0.0~360.0   RHI模式的方位角   2~5
                float Azimuth = BitConverter.ToSingle(byteArray, cutConfigIndex + 2); ; // start = 416 + 2 = 418 offset = 4
                // Console.WriteLine("Azimuth=" + Azimuth);

                // 俯仰角 (Elevation)Real×4  度 - 2.0~90.0   PPI模式的俯仰角   6~9
                Elevation = BitConverter.ToSingle(byteArray, cutConfigIndex + 6); ; // start = 416 + 6 = 422 offset = 4
                // Console.WriteLine("Elevation=" + Elevation);

                // 起始方位角 (Az Start)	Real×4  度   0.0~360.0   PPI扇扫的起始方位角 10~13
                AzStart = BitConverter.ToSingle(byteArray, cutConfigIndex + 10); ; // start = 416 + 10 = 426 offset = 4
                // Console.WriteLine("AzStart=" + AzStart);

                // 起始俯仰角 (El Start)	Real×4  度 - 2.0~90.0   RHI模式的高限仰角  14~17
                float ElStart = BitConverter.ToSingle(byteArray, cutConfigIndex + 14); ; // start = 416 + 14 = 430 offset = 4
                // Console.WriteLine("ElStart=" + Elevation);

                // 结束方位角 (Az End)	Real×4  度   0.0~360.0   PPI扇扫的结束方位角 18~21
                AzEnd = BitConverter.ToSingle(byteArray, cutConfigIndex + 18); ; // start = 416 + 18 = 434 offset = 4
                // Console.WriteLine("AzEnd=" + AzEnd);

                // 结束俯仰角 (El End)	Real×4  度 - 2.0~90.0   RHI模式的低限仰角  22~25
                float ElEnd = BitConverter.ToSingle(byteArray, cutConfigIndex + 22); ; // start = 416 + 22 = 438 offset = 4
                // Console.WriteLine("ElEnd=" + ElEnd);

                // 角度分辨率 (Angular Resolution)	Real×4  度   0.0~120.0   当前径向数据与下一组径向数据所代表的波束之间的角度间隔 26~29
                AngularResolution = BitConverter.ToSingle(byteArray, cutConfigIndex + 26); ; // start = 416 + 26 = 442 offset = 4
                // Console.WriteLine("AngularResolution=" + AngularResolution);

                // 方位扫描速度  (Scan Speed)	Real×4  度 / 秒 0.0~360.0   方位扫描速度  30~33
                float ScanSpeed = BitConverter.ToSingle(byteArray, cutConfigIndex + 30); ; // start = 416 + 30 = 446 offset = 4
                // Console.WriteLine("ScanSpeed=" + ScanSpeed);

                // 俯仰扫描速度 (Elevation Scan Speed)	Real×4  度 / 秒 0.0~90.0    俯仰扫描速度  34 - 37
                float ElevationScanSpeed = BitConverter.ToSingle(byteArray, cutConfigIndex + 34); ; // start = 416 + 34 = 450 offset = 4
                // Console.WriteLine("ElevationScanSpeed=" + ElevationScanSpeed);

                // 扫描头转动方向(2) (Direction)Integer×1   N / A 0~1 1：顺时针 0：逆时针   38
                byte Direction = ConvertToInteger1(byteArray, cutConfigIndex + 38, 0); // start = 416 + 38 = 454 offset = 0
                // Console.WriteLine("Direction=" + Direction);

                // 距离分辨率 (Range Resolution)	Integer×2   米   1~1000      39~40
                ushort RangeResolution = ConvertToInteger2(byteArray, cutConfigIndex + 39, 2); // start = 416 + 39 = 455 offset = 2
                // Console.WriteLine("RangeResolution=" + RangeResolution);

                // 最大探测距离 (Maximum Range)	Integer×4   米   1~100000        41~44
                MaxRangeCut = ConvertToInteger4(byteArray, cutConfigIndex + 41, 4); // start = 416 + 41 = 457 offset = 4
                // Console.WriteLine("MaximumRange=" + MaximumRange);

                // 起始距离 (Start Range)	Integer×2   米   1~1000  第一个有效探测数据代表的相对发射窗口的实际距离 45~46
                StartRangeCut = ConvertToInteger2(byteArray, cutConfigIndex + 45, 2); // start = 416 + 45 = 461 offset = 2
                // Console.WriteLine("StartRange=" + StartRange);

                // 采样点数(Sample)	Integer×2	N/A	16~1024	采样距离库数	47~48
                ushort Sample = ConvertToInteger2(byteArray, cutConfigIndex + 47, 2); // start = 416 + 47 = 463 offset = 2
                // Console.WriteLine("Sample=" + Sample);

                // 最大探测速度 (Max Measurement Speed)	Real×4  米 / 秒 0.0~200.0       49~52
                float MaxMeasurementSpeed = BitConverter.ToSingle(byteArray, cutConfigIndex + 49); ; // start = 416 + 49 = 465 offset = 4
                // Console.WriteLine("MaxMeasurementSpeed=" + MaxMeasurementSpeed);

                // 多普勒方向参考 (Doppler Reference)	SInteger×1  字节 - 1或1 多普勒速度方向远离为1， 否则为 - 1  53
                sbyte DopplerReference = (sbyte)byteArray[cutConfigIndex + 53]; // start = 416 + 53 = 469 offset = 0
                // Console.WriteLine("DopplerReference=" + DopplerReference);

                // 载噪比阈值	Real×4	dB	-100.0~100.0		54~57
                float CNRLimit = BitConverter.ToSingle(byteArray, cutConfigIndex + 54); // start = 416 + 54 = 470 offset = 4
                // Console.WriteLine("CNRLimit=" + CNRLimit);

                // 距离分辨率均匀性 (Range Resolution Uniformity)	SInteger×1  字节 - 1或1 测风激光雷达具有统一距离分辨率为1，雷达远近距离分辨率不同为 - 1    58
                sbyte RangeResolutionUniformity = (sbyte)byteArray[cutConfigIndex + 58]; // start = 416 + 58 = 474 offset = 0
            }

            // 后续字段的起始字节位置
            int productHeaderIndex = 32 + 128 + 256 + 128 * CutNumber;

            // 产品头信息包括了产品类型、产品生成时间等，共64字节。详见表B.10。  ----- 64
            // Console.WriteLine("-------产品头信息------"); // start = 32 + 128 + 256 + 128 = 544
            // 产品代码 (Product Code)	Integer×1   N / A 1~255   见表B.11  0
            byte ProductCodeHeader = ConvertToInteger1(byteArray, productHeaderIndex + 0, 0); // start = 544 + 0 = 544 offset = 0
            // Console.WriteLine("ProductCodeHeader=" + ProductCodeHeader);

            // 产品名 (Product Name)	String N/ A N / A 表B.11所列的产品用字符串表示，例如填入“CNR”、“V”等。英文缩写    1~16
            string ProductName = ConvertToStringFromLowOffset(byteArray, productHeaderIndex + 1, 16); // start = 544 + 1 = 545 offset = 16
            // Console.WriteLine("ProductName=" + ProductName);

            // 产品生成时间 (Product Generation Time)	Integer×8   秒 N/ A 产品数据的开始时间。以PPI产品为例，第一层开始的时间为UTC标准时间计数,1970年1月1日0时为起始计数基准点到当前时刻的总秒数  17~24
            ulong ProductGenerationTime = ConvertToInteger8(byteArray, productHeaderIndex + 17, 8); // start = 544 + 17 = 561 offset = 8
            // Console.WriteLine("ProductGenerationTime=" + ProductGenerationTime);
            DateTime ProductGenerationDateTime = ConvertLongToDateTime(ProductGenerationTime);
            // Console.WriteLine(ProductGenerationDateTime);

            // 产品数据结束时间 (Product End Time)	Integer×8   秒 N/ A 产品数据结束时间。以PPI产品为例，最后一层结束的时间为UTC标准时间计数,1970年1月1日0时为起始计数基准点到当前时刻的总秒数  25~32
            ulong ProductEndTime = ConvertToInteger8(byteArray, productHeaderIndex + 25, 8); // start = 544 + 25 = 569 offset = 8
            // Console.WriteLine("ProductEndTime=" + ProductEndTime);
            DateTime ProductEndDateTime = ConvertLongToDateTime(ProductEndTime);
            // Console.WriteLine(ProductEndDateTime);


            // 不同的产品具有不同的产品显示参数，但产品参数块的长度为固定64字节。产品相关的显示参数块的描述见表B.12，不同类型的产品按顺序保存这些参数。  ----- 64
            // Console.WriteLine("-------产品显示参数------"); // start = 32 + 128 + 256 + 128 * CutNumber + 64 = 608(当CutNumber=1时)
            int productHeaderShowStartIndex = productHeaderIndex + 64;

            if (10 == ProductCodeHeader)
            {
                // PPI
                // 1	仰角(Elevation)	Real×4	度	-2.00~90.00	0~3
                float PPIElevation = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex); // start = 608 + 0 = 608 offset = 4
                // Console.WriteLine("PPIElevation=" + PPIElevation);

                // 2	起始方位	Real×4	度	0~360	4~7
                float PPIStart = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex + 4); // start = 608 + 4 = 612 offset = 4
                // Console.WriteLine("PPIStart=" + PPIStart);

                // 3	结束方位	Real×4	度	0~360	8~11
                float PPIEnd = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex + 8); // start = 608 + 8 = 616 offset = 4
                // Console.WriteLine("PPIEnd=" + PPIEnd);

                // 4	保留字段 (Reserved)	N/A	N/A	N/A	12~63
            }
            else if (11 == ProductCodeHeader)
            {
                // RHI
                // 1	方位角(Azimuth)	Real×4	度	0.00~360.00	0~3
                float RHIAzimuth = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex); // start = 608 + 0 = 608 offset = 4
                // Console.WriteLine("RHIAzimuth=" + RHIAzimuth);

                // 2	高限仰角(High limit elevation Angle)	Real×4	度	0~21,000	4~7
                float RHIHighLimitElevationAngle = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex + 4); // start = 608 + 4 = 612 offset = 4
                // Console.WriteLine("RHIHighLimitElevationAngle=" + RHIHighLimitElevationAngle);

                // 3	低限仰角(Low limit elevation Angle)	Real×4	度	0~10,000	8~11
                float RHILowLimitElevationAngle = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex + 8); // start = 608 + 8 = 616 offset = 4
                // Console.WriteLine("RHILowLimitElevationAngle=" + RHILowLimitElevationAngle);

                // 4   保留字段(Reserved) N / A N / A N / A 12~63
            }
            else if (12 == ProductCodeHeader || 22 == ProductCodeHeader)
            {
                // THI
                // 1	最大范围	Integer×4	米	0~100000	0~3
                uint THIMaxRange = ConvertToInteger4(byteArray, productHeaderShowStartIndex, 4);  // start = 608 + 0 = 608 offset = 4
                // Console.WriteLine("THIMaxRange=" + THIMaxRange);
            }
            else if (13 == ProductCodeHeader)
            {
                // TRI
                // 1	方位角(Azimuth)	Real×4	度	0.00~360.00	0~3
                float TRIAzimuth = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex); // start = 608 + 0 = 608 offset = 4
                // Console.WriteLine("TRIAzimuth=" + TRIAzimuth);

                // 2	俯仰角(Elevation)	Real×4	度	-10.00~90.00	4~7
                float TRIElevation = BitConverter.ToSingle(byteArray, productHeaderShowStartIndex + 4); // start = 608 + 4 = 612 offset = 4
                // Console.WriteLine("TRIElevation=" + TRIElevation);

                // 3	最大范围	Integer×4	米	0~100000	8~11
                uint TRIMaxRange = ConvertToInteger4(byteArray, productHeaderShowStartIndex + 8, 4);  // start = 608 + 8 = 616 offset = 4
                // Console.WriteLine("TRIMaxRange=" + TRIMaxRange);
            }

            /// 根据产品代码确定是径向格式、栅格格式、列表格式中的一种，参考表B.11产品类型说明
            /// ProductCode = [010, 080] 范围内是径向格式
            /// ProductCode = [091, 094] 范围内是栅格格式
            /// ProductCode = [095, 098] 范围内是列表格式

            if (10 <= ProductCodeHeader && ProductCodeHeader <= 80) // 径向格式
            {
                /// ----------------- 径向格式 ----------------- 

                // 产品头信息包括了产品类型、产品生成时间等，共64字节。详见表B.10。 ----- 64
                // Console.WriteLine("-------径向类产品：径向体------"); // start = 32+128+256+128+64+64=672

                int productDataStartIndex = productHeaderShowStartIndex + 64;

                // 产品代码 (Product Code)	Integer×1   N / A 1~255   见表5 - 3“产品代码”列    0
                byte ProductCodeProductDataHeader = ConvertToInteger1(byteArray, productDataStartIndex, 0); // start = 672 + 0 = 672 offset = 0
                // Console.WriteLine("ProductCodeProductDataHeader=" + ProductCodeProductDataHeader);

                // 比例(Scale)	Integer×4	N/A	0~65535	数据编码的比例(1)	1~5  ？？？这里多了一位？？？
                uint Scale = ConvertToInteger4(byteArray, productDataStartIndex + 1, 4); // start = 672 + 1 = 673 offset = 4
                // Console.WriteLine("Scale=" + Scale);

                // 偏移量(Offset)	Integer×4	N/A	0~65535	数据编码的偏移	6~9
                uint Offset = ConvertToInteger4(byteArray, productDataStartIndex + 5, 4); // start = 672 + 5 = 677 offset = 4
                // Console.WriteLine("Offset=" + Offset);

                // 数据占用字节数 (Bin Length)	Integer×1   字节  1~2 保存的数据占用的字节数 10
                byte BinLength = ConvertToInteger1(byteArray, productDataStartIndex + 9, 0); // start = 672 + 9 = 681 offset = 0
                // Console.WriteLine("BinLength=" + BinLength);

                // 标志位(Flags)	Integer×1	N/A	N/A	数据掩码标志位，暂时保留	11

                // 径向分辨率 (Resolution)	Integer×2	米	1~65535	径向数据的库长分辨率	12~13
                ushort Resolution = ConvertToInteger2(byteArray, productDataStartIndex + 11, 2); // start = 672 + 11 = 683 offset = 2
                // Console.WriteLine("Resolution=" + Resolution);

                // 角度分辨率 (Anglular)Real×4  度   0.00～2.00       14~17
                float AnglularRes = BitConverter.ToSingle(byteArray, productDataStartIndex + 13); // start = 672 + 13 = 685 offset = 4
                // Console.WriteLine("Anglular=" + Anglular);

                // 库数 (Bin Number)	Integer×2   N / A 1~65535 径向数据的库数 18~19
                ushort BinNumber = ConvertToInteger2(byteArray, productDataStartIndex + 17, 2); // start = 672 + 17 = 689 offset = 2
                // Console.WriteLine("BinNumber=" + BinNumber);

                // 起始距离  (Start Range)	Integer×4   米   1~100000    用户请求的数据起始距离 20~23
                uint StartRangeProductDataHeader = ConvertToInteger4(byteArray, productDataStartIndex + 19, 4); // start = 672 + 19 = 691 offset = 4
                // Console.WriteLine("StartRangeProductDataHeader=" + StartRangeProductDataHeader);

                // 最大范围 (Max Range)	Integer×4   米   1~100000    请求的数据的最大距离  24~27
                uint MaxRange = ConvertToInteger4(byteArray, productDataStartIndex + 23, 4); // start = 672 + 23 = 695 offset = 4
                // Console.WriteLine("MaxRange=" + MaxRange);

                // 径向数 (Number of Radials)	Integer×2   N / A 1~32768 在数据块中的径向个数  28~29
                ushort NumberOfRadials = ConvertToInteger2(byteArray, productDataStartIndex + 27, 2); // start = 672 + 27 = 699 offset = 2
                // Console.WriteLine("NumberOfRadials=" + NumberOfRadials);

                // 最大值 (Maximum Value)	Real×4  N / A     数据块中的最大值(2) 30~33
                float MaximumValue = BitConverter.ToSingle(byteArray, productDataStartIndex + 29); // start = 672 + 29 = 701 offset = 4
                // Console.WriteLine("MaximumValue=" + MaximumValue);

                // 最大值距离 (Range of Maximum Value)	Integer×4   米   1~100000        34~37
                uint RangeOfMaximumValue = ConvertToInteger4(byteArray, productDataStartIndex + 33, 4); // start = 672 + 33 = 705 offset = 4
                // Console.WriteLine("RangeOfMaximumValue=" + RangeOfMaximumValue);

                // 最大值方位角 (Azimuth of Maximum Value)	Real×4  度   0.0~360.0       38~41
                float AzimuthOfMaximumValue = BitConverter.ToSingle(byteArray, productDataStartIndex + 37); // start = 672 + 37 = 709 offset = 4
                // Console.WriteLine("AzimuthOfMaximumValue=" + AzimuthOfMaximumValue);

                // 最小值 (Minimum Value)	Real×4  N / A     数据块中的最小值(2) 42~45
                float MinimumValue = BitConverter.ToSingle(byteArray, productDataStartIndex + 41); // start = 672 + 41 = 713 offset = 4
                // Console.WriteLine("MinimumValue=" + MinimumValue);

                // 最小值距离 (Range of Minimum Value)	Integer×4   米   1~100000        46~49
                uint RangeOfMinimumValue = ConvertToInteger4(byteArray, productDataStartIndex + 45, 4); // start = 672 + 45 = 717 offset = 4
                // Console.WriteLine("RangeOfMinimumValue=" + RangeOfMinimumValue);

                // 最小值方位角 (Azimuth of Minimum Value)	Real×4  度   0.0~360.0       50~53
                float AzimuthOfMinimumValue = BitConverter.ToSingle(byteArray, productDataStartIndex + 49); // start = 672 + 49 = 721 offset = 4
                // Console.WriteLine("AzimuthOfMinimumValue=" + AzimuthOfMinimumValue);

                /// ----------------- 径向类产品数据体 ----------------- 
                // Console.WriteLine("-------径向类产品：径向数据体------"); // start = 32+128+256+128+64+64+64=736

                // 一共有NumberOfRadials个径向数，每个径向数有BinNumber个库数，每个库数长度为BinLength个字节
                int index = productDataStartIndex + 64;

                for (int m = 0; m < NumberOfRadials; m++)
                {

                    // Console.WriteLine("==========================" + m + "===" + index);

                    // 方位角 (Azimuth)	Real×4	度	0.0～360.0		0~3
                    float AzimuthProductDataBody = BitConverter.ToSingle(byteArray, index + 0); // start = 736 + 0 = 736 offset = 0
                    // Console.WriteLine(index + "=" + "AzimuthProductDataBody=" + AzimuthProductDataBody);

                    // 俯仰角 (Elevation)	Real×4	度	-2.0~90.0		4~7
                    float ElevationProductDataBody = BitConverter.ToSingle(byteArray, index + 4); // start = 736 + 4 = 740 offset = 4
                    // Console.WriteLine(index + 4 + "=" + "ElevationProductDataBody=" + ElevationProductDataBody);

                    // 小时(Hh)	Integer×1	时	0~24		8
                    byte Hh = ConvertToInteger1(byteArray, index + 8, 0); // start = 736 + 8 = 744 offset = 0
                    // Console.WriteLine(index + 8 + "=" + "Hh=" + Hh);

                    // 分钟(Mm)	Integer×1	分	0~60		9
                    byte Mm = ConvertToInteger1(byteArray, index + 9, 0); // start = 736 + 9 = 745 offset = 0
                    // Console.WriteLine(index + 9 + "=" + "Mm=" + Mm);

                    // 秒(Ss)	Integer×1	秒	0~60		10
                    byte Ss = ConvertToInteger1(byteArray, index + 10, 0); // start = 736 + 10 = 746 offset = 0
                    // Console.WriteLine(index + 10 + "=" + "Ss=" + Ss);

                    // 毫秒(Ms)	Integer×2	毫秒	0~1000		11~12
                    ushort Ms = ConvertToInteger2(byteArray, index + 11, 2); // start = 736 + 11 = 747 offset = 2
                    // Console.WriteLine(index + 11 + "=" + "Ms=" + Ms);

                    // 保留 (Reserved)	N/A	N/A			13~32

                    // 第一个库(BIN#1)	N/A(1)	N/A		第1个库数据(2)	
                    // 注：
                    // （1）采用编码则为整型，不采用编码则为浮点，字节数由表B.13中的“数据占用字节数”字段决定
                    // （2）数据编码说明参见表B.14

                    // 距离总库数=BinNumber，从第33字节开始
                    // （1）Scale=0为浮点数，	
                    //      对于不采用编码方式保存数据，而是直接保存浮点数据的方式来说。缺测或无效数据用-9999.0表示，不满足质控阈值要求的数据D用（-9999.0+D）表示。【这里-9999保留原值，绘图会自动处理】
                    // （2）Scale!=0则为整型且编码，解码方式：径向数据真实值 = （存储值-Offset）/Scale
                    //      对于采用编码保存数据的方式来说，5以下的值表示特殊意义，不应该被解码。在编码规则中，小于5的值表示的意义如下：
                    //      编码0：数据缺测
                    //      编码1：低于或高于质控阈值
                    //      编码2：保留
                    //      编码3：保留
                    //      编码4：保留

                    Object[] BINValue = new Object[BinNumber];

                    int BinNumberIndex = 0;

                    float height = 0;
                    float[] heightArr = new float[BinNumber];

                    Double temp = 0;
                    // 一共有BinNumber个库数，每个库数长度为BinLength个字节
                    for (int i = 0; i < BinNumber; i++)
                    {
                        BinNumberIndex = index + 33 + i * BinLength;
                        // Console.WriteLine("BinNumberIndex=" + BinNumberIndex);
                        if (0 == Scale && 4 == BinLength) // 单精度浮点数
                        {
                            // 10 ~ 19 载噪比 CNR
                            // 20 ~ 29 径向速度 V
                            // 30 ~ 39 谱宽 W
                            // 40 ~ 49 谱宽 W
                            // 50 ~ 59 可信度CL
                            temp = (Double)Math.Round(BitConverter.ToSingle(byteArray, BinNumberIndex), 3);
                            if (((10 <= ProductCodeHeader && ProductCodeHeader <= 19) || (30 <= ProductCodeHeader && ProductCodeHeader <= 49))
                                               && (temp < 0))
                            {
                                BINValue[i] = Double.NaN;
                            }
                            else if ((20 <= ProductCodeHeader && ProductCodeHeader <= 29) && (-50 > temp || temp > 50))
                            {
                                BINValue[i] = Double.NaN;
                            }
                            else
                            {
                                BINValue[i] = (Object)Convert.ChangeType(Math.Round(BitConverter.ToSingle(byteArray, BinNumberIndex), 3), typeof(Object)); // 保留3位小数
                            }

                            // Console.WriteLine(BinNumberIndex + "==" + i + "  " + BINValue[i]);
                        }
                        else if (0 == Scale && 8 == BinLength) // 单精度浮点数
                        {
                            temp = Math.Round(BitConverter.ToDouble(byteArray, BinNumberIndex), 3);
                            if (((10 <= ProductCodeHeader && ProductCodeHeader <= 19) || (30 <= ProductCodeHeader && ProductCodeHeader <= 49))
                                               && (temp < 0))
                            {
                                BINValue[i] = Double.NaN;
                            }
                            else if ((20 <= ProductCodeHeader && ProductCodeHeader <= 29) && (-50 > temp || temp > 50))
                            {
                                BINValue[i] = Double.NaN;
                            }
                            else
                            {
                                BINValue[i] = (Object)Convert.ChangeType(Math.Round(BitConverter.ToDouble(byteArray, BinNumberIndex), 3), typeof(Object)); // 保留3位小数
                            }
                        }
                        else // 整型，编码
                        {
                            if (4 == BinLength)
                            {
                                // (byte[] byteArray, uint Offset, uint Scale, int BinNumberIndex)
                                BINValue[i] = CalculateVaule(byteArray, Offset, Scale, BinNumberIndex);
                            }

                        }

                        if (0 == i)
                        {
                            height = StartRangeProductDataHeader; // 起始高度
                        }
                        else
                        {
                            height += Resolution;
                        }

                        heightArr[i] = height;

                    }
                    index = BinNumberIndex + BinLength;

                    // ----- Rang
                    range = new Range();
                    range.Start = StartRangeProductDataHeader;
                    range.GateResolution = Resolution;
                    //range.GatesNum = BinNumber; // ???
                    //range.PointsNumPerGate = BinNumber; // ???
                    range.Value = heightArr;

                    productsData.Range = range;

                    // ----- RadialInfo
                    radialInfo = new RadialInfo();
                    if (m == 0)
                    {
                        radialInfo.IsFirstRadial = true;
                    }
                    else
                    {
                        radialInfo.IsFirstRadial = false;
                    }

                    if (m == NumberOfRadials - 1)
                    {
                        radialInfo.IsLastRadial = true;
                    }
                    else
                    {
                        radialInfo.IsLastRadial = false;
                    }

                    radialInfo.SeqNumber = (ushort)m;
                    radialInfo.RadialNumber = NumberOfRadials;

                    radialInfo.Azimuth = AzimuthProductDataBody;   // 方位角
                    radialInfo.Elevation = ElevationProductDataBody; // 俯仰角
                    radialInfo.AngularResolution = AnglularRes;

                    // 转换为北京时间
                    DateTime dt = new DateTime(fileTime.Year, fileTime.Month, fileTime.Day, Hh, Mm, Ss, Ms);
                    radialInfo.StartTime = DateTimeUtil.CovertUTCToBeiJingTime(dt);

                    // 根据产品代码 (Product Code) 设置RadialData
                    radialData = new RadialData();

                    if (10 <= ProductCodeHeader && ProductCodeHeader <= 19)
                    {
                        // 载噪比CNR
                        radialData.CNR = BINValue;
                        radialInfo.MomentMask = 1;
                        productsData.ProductsType = DataTypeWindy.Carrier_To_NoiseRatio;
                    }
                    else if (20 <= ProductCodeHeader && ProductCodeHeader <= 29)
                    {
                        // 径向速度V
                        radialData.RadialSpeed = BINValue;
                        radialInfo.MomentMask = 2;
                        productsData.ProductsType = DataTypeWindy.Doppler_Velocity;
                    }
                    else if (30 <= ProductCodeHeader && ProductCodeHeader <= 39)
                    {
                        // 谱宽W
                        radialData.BandWidth = BINValue;
                        radialInfo.MomentMask = 3;
                        productsData.ProductsType = DataTypeWindy.Spectrum_Width;
                    }
                    else if (40 <= ProductCodeHeader && ProductCodeHeader <= 49)
                    {
                        // 谱强I
                        radialData.ProcessedSpectralData = BINValue;
                        radialInfo.MomentMask = 4;
                        productsData.ProductsType = DataTypeWindy.Spectrum_Intensity;
                    }
                    else if (50 <= ProductCodeHeader && ProductCodeHeader <= 59)
                    {
                        // 可信度CL
                        //radialData.ProcessedSpectralData = BINValue;
                        //radialInfo.MomentMask = 5;
                        //productsData.ProductsType = DataTypeWindy.Spectrum_Intensity;
                    }

                    radialData.RadialInfo = radialInfo;
                    radialInfo.MomentMask = ProductCodeHeader;

                    // ----- RadialData集合
                    RadialDataList.Add(radialData);

                }

                productsData.RadialDataList = RadialDataList;
            }
            else if (91 <= ProductCodeHeader && ProductCodeHeader <= 94) // 栅格格式
            {
                // 栅格格式数据包括两个部分，栅格头信息（见表B.16）和栅格数据体（见表B.17）。
                // 栅格数据以矩阵存储，雷达站位于矩阵中心。

                // 栅格头信息大小为64个字节。----- 64
                // Console.WriteLine("-------栅格格式：栅格头------"); // start = 32+128+256+128+64+64=672

                int rasterStartIndex = productHeaderShowStartIndex + 64;

                // 产品代码 (Product Code)	Integer×1   N / A 1~255   见表5 - 2中“产品代码”列   0
                byte ProductCodeProductDataHeader = ConvertToInteger1(byteArray, rasterStartIndex, 0); // offset = 0
                // Console.WriteLine("ProductCodeProductDataHeader=" + ProductCodeProductDataHeader);

                // 比例(Scale)	Integer×4	N/A	0~65535	数据编码的比例(1)	2~5 （这里错了一位）
                uint Scale = ConvertToInteger4(byteArray, rasterStartIndex + 1, 4); // offset = 4
                // Console.WriteLine("Scale=" + Scale);

                // 偏移量(Offset)	Integer×4	N/A	0~65535	数据编码的偏移	6~9
                uint Offset = ConvertToInteger4(byteArray, rasterStartIndex + 5, 4); // offset = 4
                // Console.WriteLine("Offset=" + Offset);

                // 库长(Bin Length)	Integer×1	字节	1~8	保存的数据占用的字节数	10
                byte BinLength = ConvertToInteger1(byteArray, rasterStartIndex + 9, 0); // offset = 0
                // Console.WriteLine("BinLength=" + BinLength);

                // 标志位(Flags)	Integer×1	N/A	N/A	数据掩码标志位，暂时保留	11

                // 横轴分辨率 (Row Resolution)	Integer×2   米   1~1000      12~13
                ushort RowResolution = ConvertToInteger2(byteArray, rasterStartIndex + 11, 2); // offset = 2
                // Console.WriteLine("RowResolution=" + RowResolution);

                // 纵轴分辨率 (Column Resolution)	Integer×2   米   1~1000      14~15
                float ColumnResolution = ConvertToInteger2(byteArray, rasterStartIndex + 13, 2); // offset = 2
                // Console.WriteLine("ColumnResolution=" + ColumnResolution);

                // 横轴格点数 (Number of grids in the horizontal axis)	Integer * 4   N / A         16~19
                uint NumberOfGridsInTheHorizontalAxis = ConvertToInteger4(byteArray, rasterStartIndex + 15, 4); // offset = 4
                // Console.WriteLine("NumberOfGridsInTheHorizontalAxis=" + NumberOfGridsInTheHorizontalAxis);

                // 纵轴格点数  (Number of grids in the vertical axis)	Integer * 4   N / A         20~23
                uint NumberOfGridsInTheVerticalAxis = ConvertToInteger4(byteArray, rasterStartIndex + 19, 4); // offset = 4
                // Console.WriteLine("NumberOfGridsInTheVerticalAxis=" + NumberOfGridsInTheVerticalAxis);

                // 最大值 (Maximum Value)	Real * 4  N / A     数据块中的最大值(2) 24~27
                float MaximumValue = BitConverter.ToSingle(byteArray, rasterStartIndex + 23); // offset = 4
                // Console.WriteLine("MaximumValue=" + MaximumValue);

                // 最大值横轴坐标 (The horizontal coordinate of the maximum value)	Integer * 4   米   1~100000        28~31
                uint MaximumValueHorizontal = ConvertToInteger4(byteArray, rasterStartIndex + 27, 4); // offset = 4
                // Console.WriteLine("MaximumValueHorizontal=" + MaximumValueHorizontal);

                // 最大值纵轴坐标 (The vertical coordinat of the maximum value)	Integer * 4   米   1~100000        32~34
                uint MaximumValueVertical = ConvertToInteger4(byteArray, rasterStartIndex + 31, 4); // offset = 4
                // Console.WriteLine("MaximumValueVertical=" + MaximumValueVertical);

                // 最小值 (Minimum Value)	Real * 4  N / A     数据块中的最小值(2) 35~38
                float MinimumValue = BitConverter.ToSingle(byteArray, rasterStartIndex + 35); // offset = 4
                // Console.WriteLine("MinimumValue=" + MinimumValue);

                // 最小值横轴坐标 (The horizontal coordinate of the minimum value)	Integer * 4   米   1~100000        39~42
                uint MinimumValueHorizontal = ConvertToInteger4(byteArray, rasterStartIndex + 39, 4); // offset = 4
                // Console.WriteLine("MinimumValueHorizontal=" + MinimumValueHorizontal);

                // 最小值纵轴坐标 (The vertical coordinat of the minimum value)	Integer * 4   米   1~100000        43~46
                float MinimumValueVertical = BitConverter.ToSingle(byteArray, rasterStartIndex + 43); // offset = 4
                                                                                                      // Console.WriteLine("MinimumValueVertical=" + MinimumValueVertical);

                // 保留(Reserved)	N/A	N/A			47~63

                // PPI模式取扫描模式的 起始方位角(Az Start)，结束方位角(Az End)角度分辨率(Angular Resolution)
                // 角度分辨率 * 横轴格点数 = az end - az start

                // 栅格RASTER的点数=横轴格点数 ×纵轴格点数；每个点位占库长(Bin Length)个字节
                int BinNumber = (int)(NumberOfGridsInTheHorizontalAxis * NumberOfGridsInTheVerticalAxis);
                Object[] BINValue = new Object[NumberOfGridsInTheHorizontalAxis * NumberOfGridsInTheVerticalAxis];
                Object[,] BINValueArr = new Object[NumberOfGridsInTheHorizontalAxis, NumberOfGridsInTheVerticalAxis];

                // int BinNumberIndex = rasterStartIndex + 64;

                // 一共有BinNumber个库数，每个库数长度为BinLength个字节
                int Index = 0; //rasterStartIndex + 64 + h * v * BinLength;
                int BinIndex = 0;
                Double temp = 0;
                for (int h = 0; h < NumberOfGridsInTheHorizontalAxis; h++) // 横坐标
                {
                    BINValue = new Object[BinNumber];

                    Index = rasterStartIndex + 64 + (h * (int)NumberOfGridsInTheVerticalAxis * BinLength);
                    for (int v = 0; v < NumberOfGridsInTheVerticalAxis; v++) // 纵坐标
                    {

                        BinIndex = Index + v * BinLength;
                        if (0 == Scale && 4 == BinLength) // 浮点数 单精度
                        {
                            temp = (Double)Math.Round(BitConverter.ToSingle(byteArray, BinIndex), 3);
                            if ((92 == ProductCodeHeader || 94 == ProductCodeHeader) && (-50 > temp || temp > 50))
                            {
                                BINValue[v] = Double.NaN;
                                BINValueArr[h, v] = Double.NaN;
                            }
                            else if (92 == ProductCodeHeader && temp < 0)
                            {
                                BINValue[v] = Double.NaN;
                                BINValueArr[h, v] = Double.NaN;
                            }
                            else
                            {
                                BINValue[v] = (Object)Convert.ChangeType(Math.Round(BitConverter.ToSingle(byteArray, BinIndex), 3), typeof(Object));
                                BINValueArr[h, v] = BINValue[v];
                            }
                            // Console.WriteLine(BinIndex + "==" + v + "  " + BINValue[v]);


                        }
                        else if (0 == Scale && 8 == BinLength)
                        {
                            temp = Math.Round(BitConverter.ToDouble(byteArray, BinIndex), 3);
                            if ((92 == ProductCodeHeader || 94 == ProductCodeHeader) && (-50 > temp || temp > 50))
                            {
                                BINValue[v] = Double.NaN;
                                BINValueArr[h, v] = Double.NaN;
                            }
                            else if (92 == ProductCodeHeader && temp < 0)
                            {
                                BINValue[v] = Double.NaN;
                                BINValueArr[h, v] = Double.NaN;
                            }
                            else
                            {
                                BINValue[v] = (Object)Convert.ChangeType(Math.Round(BitConverter.ToDouble(byteArray, BinIndex), 3), typeof(Object));

                                BINValueArr[h, v] = BINValue[v];
                                // Console.WriteLine(BinIndex + "==" + v + "  " + BINValue[v]);
                            }

                        }
                        else // 整型，编码
                        {

                        }

                    }

                    productsInfo = new ProductsInfo();
                    // WSH 091 --  栅格RASTER 综合风切变WSH  (Wind Shear)
                    // HWS 092 --  栅格RASTER 水平风速HWS (Horizontal Wind Speed)
                    // HWD 093 --  栅格RASTER 水平风向HWD (Horizontal Wind Direction)
                    // VWS 094 --  栅格RASTER 垂直风速VWS (Vertical Wind Speed)
                    if (91 == ProductCodeHeader)
                    {

                    }
                    else if (92 == ProductCodeHeader)
                    {
                        productsInfo.HorizontalSpeed = BINValue;
                        //productsInfo.PPIArray = BINValueArr;
                        productsData.ProductsType = DataTypeWindy.Horizontal_Wind_Speed;
                    }
                    else if (93 == ProductCodeHeader)
                    {
                        productsInfo.HorizontalDirection = BINValue;
                        //productsInfo.PPIArray = BINValueArr;
                        productsData.ProductsType = DataTypeWindy.Horizontal_Wind_Direction;
                    }
                    else if (94 == ProductCodeHeader)
                    {
                        productsInfo.VerticalSpeed = BINValue;
                        productsData.ProductsType = DataTypeWindy.Vertical_Wind_Speed;
                    }

                    // +++++++++++++++ 返回ProductsInfo对象 +++++++++++++++
                    //ProductsInfoList.Add(productsInfo);

                    radialInfo = new RadialInfo();
                    // 角度分辨率
                    radialInfo.AngularResolution = AngularResolution;
                    // 产品型号
                    radialInfo.MomentMask = ProductCodeHeader;

                    radialInfo.Azimuth = AzStart;   // 方位角
                    radialInfo.Elevation = Elevation; // 俯仰角

                    radialData = new RadialData();
                    radialData.RadialInfo = radialInfo;

                    RadialDataList.Add(radialData);

                }

                productsData.RadialDataList = RadialDataList;

                productsInfo.PPIArray = BINValueArr;
                productsInfo.PpiXResolution = RowResolution;
                productsInfo.PpiYResolution = ColumnResolution;
                // BINValue 在上面的逐行循环中只保留最后一行，不能作为完整栅格返回。
                // 与 PPIArray[x,y] 保持一致，使用 x*sizeY+y 的顺序展平。
                var rasterValues = new object[BinNumber];
                for (int x = 0; x < BINValueArr.GetLength(0); x++)
                    for (int y = 0; y < BINValueArr.GetLength(1); y++)
                        rasterValues[x * BINValueArr.GetLength(1) + y] = BINValueArr[x, y];
                if (ProductCodeHeader == 92) productsInfo.HorizontalSpeed = rasterValues;
                else if (ProductCodeHeader == 93) productsInfo.HorizontalDirection = rasterValues;
                else if (ProductCodeHeader == 94) productsInfo.VerticalSpeed = rasterValues;
                ProductsInfoList.Add(productsInfo);

                // ----- Rang
                range = new Range();
                range.Start = StartRangeCut;
                range.GateResolution = RowResolution; // 距离分辨率
                range.GatesNum = (int)NumberOfGridsInTheHorizontalAxis; // ???
                range.PointsNumPerGate = BinNumber; // ???
                float[] rangValue = { (float)StartRangeCut, (float)MaxRangeCut };
                range.Value = rangValue;
                productsData.Range = range;


                productsData.RawResolutionProducts = ProductsInfoList;

            }
            else if (95 <= ProductCodeHeader && ProductCodeHeader <= 98) // 列表格式
            {

                // 列表格式主要应用于测风激光雷达的垂直观测产品，产品类型包含：ROBS (实时廓线)、MOBS(分钟级廓线)、HOBS(半小时廓线)、OOBS(一小时廓线)。
                // 该格式的结构由列表头信息(见表B.18)和列表数据体(见表B.19)和列表尾(见表B.20)部分组成。

                // 列表头只有一条产品名信息，参见表B.11 产品类型说明。----- 7
                // <CR><LF> 095<CR><LF>

                // Console.WriteLine("------- 列表格式：列表头 ------");

                int tableStartIndex = productHeaderShowStartIndex + 64;

                // 分隔符	String	N/A	N/A	<CR><LF>	0~1

                // 产品代号	String	N/A	N/A	3个ASCII码表示	2~4
                string ProductCodeTable = ConvertToStringFromLowOffset(byteArray, tableStartIndex + 2, 3); // offset = 3
                // Console.WriteLine("ProductCodeTable=" + ProductCodeTable);

                // 记录行尾	String	N/A	N/A	<CR><LF>	5~6

                // Console.WriteLine("------- 列表格式：数据体 ------");
                int BinNumberIndex = tableStartIndex + 7;


                string endSymbol = "";

                string HeightStr = "";
                string HWDStr = "";
                string HWSStr = "";
                string VWSStr = "";

                List<float> HeightList = new List<float>();
                List<Object> HWDList = new List<Object>();
                List<Object> HWSList = new List<Object>();
                List<Object> VWSList = new List<Object>();

                float HeightStart = float.Parse(ConvertToStringFromLowOffset(byteArray, BinNumberIndex, 5)); // 起始高度值

                while (true)
                {
                    // 表尾标识 String  N / A N / A “NNNN”	0~3  结束符
                    endSymbol = ConvertToStringFromLowOffset(byteArray, BinNumberIndex, 4);

                    if ("NNNN".Equals(endSymbol))
                    {
                        break;
                    }

                    // <CR><LF>095<CR><LF>
                    // 00150 078.0 001.2 0004.2  <CR><LF>
                    // 00270 024.0 004.1 - 000.1 <CR><LF>
                    // 00390 ///// 004.4 -003.3  <CR><LF>
                    // NNNN<CR> < LF >
                    //（2）缺测组用该组对应的额定长度个‘/’表示

                    // 采样高度(Height)	String	米	N/A	五位整数	0x20(1)	0~5 
                    HeightStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex, 5); // offset = 5; 取5位，空格忽略
                    // Console.WriteLine("HeightStr=" + HeightStr);

                    float Height = 0;
                    if (!"/////".Equals(HeightStr))
                    {
                        Height = int.Parse(HeightStr);
                    }
                    else
                    {
                        Height = float.NaN;
                    }
                    HeightList.Add(Height);
                    // Console.WriteLine("HeightFloat=" + Height);

                    // Console.WriteLine("空格=" + byteArray[BinNumberIndex + 5].ToString("X"));
                    // 水平风向(HWD)	String	度	000.0~360.0	三位整数，一位小数	0x20	6~11
                    HWDStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex + 6, 5); // offset = 5
                    // Console.WriteLine("HWDStr=" + HWDStr);

                    Object HWD = (Object)Convert.ChangeType(0, typeof(Object));
                    if (!"/////".Equals(HWDStr))
                    {
                        HWD = (Object)Convert.ChangeType(float.Parse(HWDStr), typeof(Object));
                    }
                    else
                    {
                        HWD = Double.NaN;
                    }
                    HWDList.Add(HWD);

                    // 水平风速(HWS)	String	米/秒	000.0~200.0	三位整数，一位小数	0x20	12~17
                    HWSStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex + 12, 5); // offset = 5
                    // Console.WriteLine("HWSStr=" + HWSStr);

                    Object HWS = (Object)Convert.ChangeType(0, typeof(Object));
                    if (!"/////".Equals(HWSStr))
                    {
                        HWS = (Object)Convert.ChangeType(float.Parse(HWSStr), typeof(Object));
                    }
                    else
                    {
                        HWS = Double.NaN;
                    }
                    HWSList.Add(HWS);

                    // 垂直风速(VWS)	String	米/秒	-200.0～200.0	第一位为符号位，三位整数，一位小数	0x20	18~24
                    VWSStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex + 18, 6); // offset = 6
                    // Console.WriteLine("VWSStr=" + VWSStr);

                    Object VWS = (Object)Convert.ChangeType(0, typeof(Object));
                    if (!"//////".Equals(VWSStr))
                    {
                        VWS = (Object)Convert.ChangeType(float.Parse(VWSStr), typeof(Object));
                    }
                    else
                    {
                        VWS = Double.NaN;
                    }
                    VWSList.Add(VWS);

                    //// 记录行尾	String	N/A	N/A	<CR><LF>	无	25~26

                    BinNumberIndex = BinNumberIndex + 26;
                };

                range = new Range();
                range.Start = HeightList[0];
                range.GateResolution = HeightList[1] - HeightList[0];
                // range.GatesNum = BinNumber; // ???
                // range.PointsNumPerGate = BinNumber; // ???
                range.Value = HeightList.ToArray();
                productsData.Range = range;

                // ROBS	   095	--	列表TABLE 实时风廓线ROBS   (Real - time wind profile)
                // MOBS    096  --  列表TABLE 分钟级风廓线
                // HOBS    097  --  列表TABLE 半小时风廓线
                // OOBS    098  --  列表TABLE 一小时风廓线
                productsInfo = new ProductsInfo();


                productsInfo.HorizontalSpeed = HWSList.ToArray();
                productsInfo.HorizontalDirection = HWDList.ToArray();
                productsInfo.VerticalSpeed = VWSList.ToArray();

                productsData.ProductsType = DataTypeWindy.Horizontal_Wind_Speed | DataTypeWindy.Horizontal_Wind_Direction | DataTypeWindy.Vertical_Wind_Speed;


                // +++++++++++++++ 返回ProductsInfo对象 +++++++++++++++
                ProductsInfoList.Add(productsInfo);


                productsData.RawResolutionProducts = ProductsInfoList;
            }
            else if (99 == ProductCodeHeader) // 自定义可信度
            {

                // <CR><LF> 099<CR><LF>

                // Console.WriteLine("------- 列表格式：列表头 ------");

                int tableStartIndex = productHeaderShowStartIndex + 64;

                // 分隔符	String	N/A	N/A	<CR><LF>	0~1

                // 产品代号	String	N/A	N/A	3个ASCII码表示	2~4
                string ProductCodeTable = ConvertToStringFromLowOffset(byteArray, tableStartIndex + 2, 3); // offset = 3
                // Console.WriteLine("ProductCodeTable=" + ProductCodeTable);

                // 记录行尾	String	N/A	N/A	<CR><LF>	5~6

                // Console.WriteLine("------- 列表格式：数据体 ------");
                int BinNumberIndex = tableStartIndex + 7;


                string endSymbol = "";

                string HeightStr = "";
                string WindCredibilityStr = "";
                string VACredibilityStr = "";
                string StandardDevStr = "";

                // 风可信度(-1:无数据，0:数据不可信，1:数据可信) WindCredibility
                // 垂直气流可信度(-1:无数据，0:数据不可信，1:数据可信) VACredibility
                // 风速标准偏差 StandardDev

                List<float> HeightList = new List<float>();
                List<Object> WindCredibilityList = new List<Object>();
                List<Object> VACredibilityList = new List<Object>();
                Object StandardDevList = new object();

                float HeightStart = float.Parse(ConvertToStringFromLowOffset(byteArray, BinNumberIndex, 5)); // 起始高度值

                while (true)
                {
                    // 表尾标识 String  N / A N / A “NNNN”	0~3  结束符
                    endSymbol = ConvertToStringFromLowOffset(byteArray, BinNumberIndex, 4);

                    if ("NNNN".Equals(endSymbol))
                    {
                        break;
                    }

                    // <CR><LF>099<CR><LF>
                    // 1 1 -1 0  <CR><LF>
                    // -1 1 1 0  <CR><LF>
                    // 0.2 0.2 0.2 0.2  <CR><LF>
                    // NNNN<CR> < LF >
                    //（2）缺测组用该组对应的额定长度个‘/’表示

                    // 采样高度(Height)	String	米	N/A	五位整数	0x20(1)	0~5 
                    HeightStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex, 5); // offset = 5; 取5位，空格忽略
                    // Console.WriteLine("HeightStr=" + HeightStr);

                    float Height = 0;
                    if (!"/////".Equals(HeightStr))
                    {
                        Height = int.Parse(HeightStr);
                    }
                    else
                    {
                        Height = float.NaN;
                    }
                    HeightList.Add(Height);
                    // Console.WriteLine("HeightFloat=" + Height);

                    // Console.WriteLine("空格=" + byteArray[BinNumberIndex + 5].ToString("X"));
                    // 水平风向(HWD)	String	度	000.0~360.0	三位整数，一位小数	0x20	6~11
                    WindCredibilityStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex + 6, 5); // offset = 5
                    // Console.WriteLine("HWDStr=" + HWDStr);

                    Object WindCredibility = (Object)Convert.ChangeType(0, typeof(Object));
                    if (!"/////".Equals(WindCredibilityStr))
                    {
                        WindCredibility = (Object)Convert.ChangeType(float.Parse(WindCredibilityStr), typeof(Object));
                    }
                    else
                    {
                        WindCredibility = Double.NaN;
                    }
                    WindCredibilityList.Add(WindCredibility);

                    // 水平风速(HWS)	String	米/秒	000.0~200.0	三位整数，一位小数	0x20	12~17
                    VACredibilityStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex + 12, 5); // offset = 5
                    // Console.WriteLine("HWSStr=" + HWSStr);

                    Object VACredibility = (Object)Convert.ChangeType(0, typeof(Object));
                    if (!"/////".Equals(VACredibilityStr))
                    {
                        VACredibility = (Object)Convert.ChangeType(float.Parse(VACredibilityStr), typeof(Object));
                    }
                    else
                    {
                        VACredibility = Double.NaN;
                    }
                    VACredibilityList.Add(VACredibility);

                    // 垂直风速(VWS)	String	米/秒	-200.0～200.0	第一位为符号位，三位整数，一位小数	0x20	18~24
                    StandardDevStr = ConvertToStringFromLowOffset(byteArray, BinNumberIndex + 18, 6); // offset = 6
                    // Console.WriteLine("VWSStr=" + VWSStr);

                    Object VWS = (Object)Convert.ChangeType(0, typeof(Object));
                    if (!"//////".Equals(StandardDevStr))
                    {
                        VWS = (Object)Convert.ChangeType(float.Parse(StandardDevStr), typeof(Object));
                    }
                    else
                    {
                        VWS = Double.NaN;
                    }
                    StandardDevList= VWS;

                    //// 记录行尾	String	N/A	N/A	<CR><LF>	无	25~26

                    BinNumberIndex = BinNumberIndex + 27;
                };

                range = new Range();
                range.Start = HeightList[0];
                range.GateResolution = HeightList[1] - HeightList[0];
                // range.GatesNum = BinNumber; // ???
                // range.PointsNumPerGate = BinNumber; // ???
                range.Value = HeightList.ToArray();
                productsData.Range = range;

                // ROBS	   095	--	列表TABLE 实时风廓线ROBS   (Real - time wind profile)
                // MOBS    096  --  列表TABLE 分钟级风廓线
                // HOBS    097  --  列表TABLE 半小时风廓线
                // OOBS    098  --  列表TABLE 一小时风廓线
                // STCL    099  --  列表TABLE 风、垂直气流可信度、标准差
                productsInfo = new ProductsInfo();


                //productsInfo.WindCredibility = WindCredibilityList.ToArray();
                //productsInfo.VACredibility = VACredibilityList.ToArray();
                //productsInfo.StandardDev = StandardDevList;

                //productsData.ProductsType = DataTypeWindy.Wind_CL | DataTypeWindy.VWind_CL | DataTypeWindy.Standard_Dev;


                // +++++++++++++++ 返回ProductsInfo对象 +++++++++++++++
                ProductsInfoList.Add(productsInfo);


                productsData.RawResolutionProducts = ProductsInfoList;
            }


            switch (scanType)
            {
                case 1: // 1：体扫
                    productsData.ScanMode = SCAN_MODE.Body;
                    break;
                case 2: // 2：单层PPI
                    productsData.ScanMode = SCAN_MODE.PPI;
                    break;
                case 3: // 3：单层RHI
                    productsData.ScanMode = SCAN_MODE.RHI;
                    break;
                case 4: // 4：单层扇扫
                    productsData.ScanMode = SCAN_MODE.Sector;
                    break;
                case 5: // 5：扇体扫
                    productsData.ScanMode = SCAN_MODE.SectorBody;
                    break;
                case 6: // 6：多层RHI
                    productsData.ScanMode = SCAN_MODE.MulitRHI;
                    break;
                case 7: // 7：DBS
                    productsData.ScanMode = SCAN_MODE.DBS;
                    break;
                default: // 8：特殊扫描方式
                    productsData.ScanMode = SCAN_MODE.Another;
                    break;
            }
            productsData.CutNum = CutNumber; // 扫描层数

            // 转换为北京时间
            productsData.StartTime = ProductGenerationDateTime; // 产品生成时间
            // productsData.EndTime = ProductEndDateTime;          // 产品数据结束时间
            productsData.EndTime = fileTime;          // 产品数据结束时间

            if (7 != scanType) // DBS不用赋值
            {
                productsData.ProcessId = (fileTime - new DateTime(1970, 1, 1)).TotalSeconds.ToString();
            }

            return productsData;

        }

        /// <summary>
        /// 转字符串, 从高位解析
        /// </summary>
        /// <param name="byteArray"></param>
        /// <param name="low"></param>
        /// <param name="high"></param>
        /// <returns></returns>
        public static string ConvertToStringFromHigh(byte[] byteArray, int low, int high)
        {

            byte[] byteTemp = new byte[high - low + 1];
            int j = 0;
            for (int i = high; i >= low; i--)
            {
                if (0 == byteArray[i])
                {
                    byteTemp[j++] = 0x30;
                }
                else
                {
                    byteTemp[j++] = byteArray[i];
                }
            }
            string asciiString = Encoding.ASCII.GetString(byteTemp);

            return asciiString;
        }

        /// <summary>
        /// 转字符串, 从低位解析
        /// </summary>
        /// <param name="byteArray"></param>
        /// <param name="low"></param>
        /// <param name="high"></param>
        /// <returns></returns>
        public static string ConvertToStringFromLow(byte[] byteArray, int low, int high)
        {

            byte[] byteTemp = new byte[high - low + 1];
            int j = 0;
            for (int i = low; i <= high; i++)
            {
                if (0 == byteArray[i])
                {
                    byteTemp[j++] = 0x30;
                }
                else
                {
                    byteTemp[j++] = byteArray[i];
                }
            }
            string asciiString = Encoding.ASCII.GetString(byteTemp);

            return asciiString;
        }

        public static string ConvertToStringFromLowOffset(byte[] byteArray, int from, int offset)
        {

            byte[] byteTemp = new byte[offset];
            int j = 0;
            for (int i = from; i < from + offset; i++)
            {
                if (0 == byteArray[i])
                {
                    byteTemp[j++] = 0x30;
                }
                else
                {
                    byteTemp[j++] = byteArray[i];
                }
            }
            string asciiString = Encoding.ASCII.GetString(byteTemp);

            return asciiString;
        }

        /// <summary>
        /// 1个字节
        /// </summary>
        /// <param name="byteArray"></param>
        /// <param name="low"></param>
        /// <param name="high"></param>
        /// <returns></returns>
        public static byte ConvertToInteger1(byte[] byteArray, int startIndex, int offset)
        {
            return byteArray[startIndex];
        }

        /// <summary>
        /// 两个字节
        /// </summary>
        /// <param name="byteArray"></param>
        /// <param name="startIndex"></param>
        /// <param name="offset"></param>
        /// <returns></returns>
        public static ushort ConvertToInteger2(byte[] byteArray, int startIndex, int offset)
        {
            byte[] byteTemp = new byte[offset];
            int j = 0;
            for (int i = startIndex; i < startIndex + offset; i++)
            {
                byteTemp[j++] = byteArray[i];
            }

            return BitConverter.ToUInt16(byteTemp, 0);
        }

        public static uint ConvertToInteger4(byte[] byteArray, int startIndex, int offset)
        {

            byte[] byteTemp = new byte[offset];
            int j = 0;
            for (int i = startIndex; i < startIndex + offset; i++)
            {
                byteTemp[j++] = byteArray[i];
            }

            return BitConverter.ToUInt32(byteTemp, 0);
        }

        public static ulong ConvertToInteger8(byte[] byteArray, int startIndex, int offset)
        {
            byte[] byteTemp = new byte[offset];
            int j = 0;
            for (int i = startIndex; i < startIndex + offset; i++)
            {
                byteTemp[j++] = byteArray[i];
            }
            return BitConverter.ToUInt64(byteTemp, 0);
        }


        public static short ConvertToSInteger2(byte[] byteArray, int startIndex, int offset)
        {
            byte[] byteTemp = new byte[offset];
            int j = 0;
            for (int i = startIndex; i < startIndex + offset; i++)
            {
                byteTemp[j++] = byteArray[i];
            }
            return BitConverter.ToInt16(byteTemp, 0);
        }

        public static DateTime ConvertLongToDateTime(UInt64 timestamp)
        {
            DateTime time = System.DateTime.MinValue;
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0));
            time = startTime.AddMilliseconds(timestamp);
            return time;
        }

        public object CalculateVaule(byte[] byteArray, uint Offset, uint Scale, int BinNumberIndex)
        {
            Object valueObject;
            int valueSource = BitConverter.ToInt32(byteArray, BinNumberIndex);


            if (valueSource > 5)
            {
                int value = (int)((valueSource - Offset) / Scale);
                valueObject = (Object)Convert.ChangeType(value, typeof(Object));
            }
            else
            {
                if (0 == valueSource || 1 == valueSource) // 缺测或不满足质控阈值
                {
                    valueObject = (Object)Convert.ChangeType(-9999.0, typeof(Object));
                }
                else
                {
                    valueObject = (Object)Convert.ChangeType(0, typeof(Object));
                }
            }

            return valueObject;
        }


        private WriteFileService writeFileService = new WriteFileService();
        //string fileLevelO = string.Empty;

        public string DeviceWriteL0(WindyData windyData, string saveFilePath, object fileName)
        {

            try
            {
                List<byte> buffer = new List<byte>();
                // 数组下标
                int byte_id = 0;

                // ① 公共数据块(Common Block)
                writeFileService.CreateCommonBlock(windyData, buffer, byte_id, 1);
                // ② 径向数据块(Radial Block)
                writeFileService.CreateBaseRadialBlock(windyData, buffer, byte_id);

                //fileLevelO = writeFileService.CreateFilePath(saveFilePath, fileName);
                string fileLevelO = saveFilePath + "\\" + fileName;
                //Log.Debug("测试", DateTime.Now.ToString(), $"-------siteCode----- = {fileLevelO}");
                FileStream fs = new FileStream(fileLevelO, FileMode.OpenOrCreate);
                fs.Write(buffer.ToArray(), 0, buffer.Count);
                fs.Flush();
                fs.Close();

                return fileLevelO;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string DeviceWriteL1(WindyData windyData, string saveFilePath, object fileName)
        {
            try
            {
                List<byte> buffer = new List<byte>();
                // 数组下标
                int byte_id = 0;

                // ① 公共数据块(Common Block)
                writeFileService.CreateCommonBlock(windyData, buffer, byte_id, 2);

                //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"DeviceWriteL1 = 1 ==== {windyData.ProductCode}");

                // ② 产品数据头块(Product Header Block)
                writeFileService.CreateProductHeaderBlock(windyData, buffer, byte_id);


                // ③ 产品数据块（Product Data Block）
                if (95 == windyData.ProductCode || 96 == windyData.ProductCode || 97 == windyData.ProductCode || 98 == windyData.ProductCode) // 列表格式
                {
                    writeFileService.CreateProductDataBlockTable(windyData, buffer, byte_id);
                }
                else if (91 == windyData.ProductCode || 92 == windyData.ProductCode || 93 == windyData.ProductCode || 94 == windyData.ProductCode) // 栅格格式
                {
                    writeFileService.CreateProductDataBlockRaster(windyData, buffer, byte_id);
                }
                else if (10 <= windyData.ProductCode && windyData.ProductCode <= 61) // 径向格式
                {
                    writeFileService.CreateProductDataBlockRadial(windyData, buffer, byte_id);
                }
                else if (99 == windyData.ProductCode)
                {
                    writeFileService.CreateProductDataBlockTableCLSDev(windyData, buffer, byte_id);
                }


                //fileLevelO = writeFileService.CreateFilePath(saveFilePath, fileName);
                string fileLevel1 = saveFilePath + "\\" + fileName;

                //Log.Debug("标准文件\\L1\\Test", DateTime.Now.ToString(), $"fileLevelO = {fileLevelO}");

                FileStream fs = new FileStream(fileLevel1, FileMode.OpenOrCreate);
                fs.Write(buffer.ToArray(), 0, buffer.Count);
                fs.Flush();
                fs.Close();

                return fileLevel1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 写状态文件
        /// </summary>
        /// <param name="status"></param>
        /// <param name="saveFilePath"></param>
        /// <param name="fileName"></param>
        public Boolean DeviceWriteStatusXML(Status status, string saveFilePath, object fileName)
        {
            Boolean result = false;
            try
            {
                XMLService service = new XMLService();
                XmlDocument doc = service.CreateStatusXML(status);
                doc.Save(saveFilePath + "\\" + fileName);
                result = true;
            }
            catch (Exception ex)
            {
                result = false;
                throw ex;
            }
            return result;

        }

    }



}
