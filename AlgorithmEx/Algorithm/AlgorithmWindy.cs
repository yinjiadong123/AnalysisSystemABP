using AlgorithmEx.Model;
using AlgorithmEx.Paramater;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AlgorithmEx.Algorithm
{
    [Serializable]
    [RadarType(LIDARTYPE.Windy)]
    public static class AlgorithmWindy
    {
        internal static ParamatersBase paramaters = ParamatersBase.GetInstance(LIDARTYPE.Windy);
        //public AlgorithmWindy() : base()
        //{
        //    paramaters = ParamatersBase.GetInstance(LIDARTYPE.Windy);
        //}
        private static readonly Lazy<double[]> CorrectionFactor = new Lazy<double[]>(GetOverlap);
        private static readonly object AerosolLock = new object();

        /// <summary>从测风基数据反演气溶胶产品。DBS 历史周期按四径向的整组取平均，PPI/RHI 逐径向反演。</summary>
        public static void DataAnalsis(this ProductsData productsData)
        {
            if (productsData == null) throw new ArgumentNullException(nameof(productsData));
            var radials = productsData.RadialDataList;
            if (radials == null || radials.Count == 0) return;

            bool dbs = productsData.ScanMode == SCAN_MODE.DBS || productsData.ScanMode == SCAN_MODE.UNKOWN;
            if (dbs ? radials.Count % 4 != 0 : productsData.ScanMode != SCAN_MODE.PPI && productsData.ScanMode != SCAN_MODE.RHI)
                return;
            var range = productsData.Range;
            var n = range?.Value?.Length ?? 0;
            if (n < 4 || !(range.GateResolution > 0) || float.IsInfinity(range.GateResolution)
                || range.Value.Any(x => float.IsNaN(x) || float.IsInfinity(x))
                || radials.Any(x => x?.SpectralData?.Length != n || x.CNR?.Length != n))
                throw new ArgumentException("气溶胶反演需要有效距离轴，以及与距离库数一致的谱强和载噪比。", nameof(productsData));

            var ranges = range.Value.Select(x => x / 1000d).ToArray();
            var intensity = radials.Select(r => r.SpectralData.Select(Convert.ToDouble).ToArray()).ToList();
            var cnr = radials.Select(r => r.CNR.Select(Convert.ToDouble).ToArray()).ToList();
            var parameters = (ParamaterWindy)paramaters;
            var results = new List<ProductsInfo>();
            lock (AerosolLock)
            {
                var overlap = new double[n];
                var correction = CorrectionFactor.Value;
                if (range.GateResolution > 30)
                    WindAerosolNative.FunPreOverlap(overlap, correction, ranges, correction.Length, n);
                else
                    for (int i = 0; i < n; i++) overlap[i] = i < correction.Length ? correction[i] : 1d;

                for (int i = 0; i < (dbs ? 1 : radials.Count); i++)
                {
                    var echo = dbs ? CalculateAverages(intensity) : intensity[i];
                    var snr = dbs ? CalculateAverages(cnr) : cnr[i];
                    results.Add(CalculateAerosolProfile(echo, snr, ranges, overlap, range.GateResolution, parameters));
                }
            }

            // 同索引合并，保留已有风速、风向等产品，并且不改变当前径向索引。
            var products = productsData.RawResolutionProducts ?? (productsData.RawResolutionProducts = new List<ProductsInfo>());
            for (int i = 0; i < results.Count; i++)
            {
                if (i == products.Count) { products.Add(results[i]); continue; }
                var target = products[i];
                var source = results[i];
                target.PBL = source.PBL;
                target.CloudBase = source.CloudBase;
                target.CloudTop = source.CloudTop;
                target.EXT = source.EXT;
                target.BCS = source.BCS;
                target.Visibilities = source.Visibilities;
                target.PM10 = source.PM10;
                target.PM25 = source.PM25;
            }
        }

        private static ProductsInfo CalculateAerosolProfile(double[] echo, double[] snr, double[] ranges,
            double[] overlap, double gateResolution, ParamaterWindy p)
        {
            int n = ranges.Length;
            for (int i = 0; i < n; i++)
            {
                if (double.IsNaN(echo[i]) || double.IsInfinity(echo[i])) echo[i] = 0;
                if (double.IsNaN(snr[i]) || double.IsInfinity(snr[i])) snr[i] = 0;
            }
            var signal = new double[n];
            WindAerosolNative.FunPreProcessing(signal, new double[n], new double[n], ranges, echo, overlap,
                p.NoisekmMinInput, p.NoisekmMaxInput, p.FixZerokmInput, p.LCInput, n);
            var cloudMask = new double[n];
            var cloud = new double[checked(2 * n + 4)];
            WindAerosolNative.FunGetCLDPBL(cloudMask, cloud, ranges, signal, p.BGInput, snr, 90,
                p.PBLMinKmInput, p.PBLMaxKmInput, overlap, n);
            var ext = new double[n];
            var bcs = new double[n];
            var settings = new[] { p.Atmospheric_Pressure, p.Temperature, p.Wave_Length, p.SNR_Threshold,
                p.Smooth_Window_Lenght, p.FixZerokmInput, p.Auto_Ref_SNR_Threshold, p.LR,
                p.Vertical_Angle, p.ModeType, GetCorrect(gateResolution), p.GainValueInput };
            WindAerosolNative.FunGetExtAndSctt(ext, bcs, ranges, signal, snr, settings, n);
            var visibility = new double[n];
            WindAerosolNative.FunGetVIS(visibility, ranges, ext, p.CLDornotInput, cloudMask, p.Wave_Length, p.GainValueInput, n);
            var pm10 = new double[n];
            var pm25 = new double[n];
            WindAerosolNative.FunGetPMData(pm10, ext, p.CLDornotInput, cloudMask, new[] { p.PMparaInputA, p.PMparaInputB, p.PMparaInputC }, n);
            WindAerosolNative.FunGetPMData(pm25, ext, p.CLDornotInput, cloudMask, new[] { p.PM25paraInputA, p.PM25paraInputB, p.PM25paraInputC }, n);
            return new ProductsInfo
            {
                PBL = cloud[0], CloudBase = cloud[2] > 0 ? cloud[2] : 0, CloudTop = cloud[3] > 0 ? cloud[3] : 0,
                EXT = BoxAerosolProfile(ext), BCS = BoxAerosolProfile(bcs), Visibilities = BoxAerosolProfile(visibility),
                PM10 = BoxAerosolProfile(pm10), PM25 = BoxAerosolProfile(pm25)
            };
        }

        private static object[] BoxAerosolProfile(double[] values) =>
            values.Select(x => (object)(double.IsNaN(x) || double.IsInfinity(x) ? -9999d : x)).ToArray();

        private static double GetCorrect(double space)
        {
            if (space <= 30)
            {
                return 2800000000d;
            }
            else if (space < 90)
            {
                return 10000000000;
            }
            else
            {
                return 12000000000;
            }

        }

        /// <summary>
        /// DBS 风速、风向计算
        /// </summary>
        /// <param name="baseList">8根径向数据</param>
        /// <param name="Sample"></param>
        /// <param name="pitch"></param>
        /// <param name="HWindSpeedArr"></param>
        /// <param name="HWindDirectArr"></param>
        /// <param name="VWindSpeedArr"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void DBS_L1_Fun(this ProductsData productsData)
        {
            // 产品数据
            //函数说明：一级数据产品算法函数
            //public static extern void FunL1Cal(double[] HWindSpeedOutput, double[] HWindDirectOutput, double[] VWindSpeedOutput,
            //double[] azimuthInput, double[] radialSpeedInput, double pitchInput，, double binNumsInput);
            //输入参数说明：
            // azimuthInput：方位角（数组，长度为8)）
            // radialSpeedInput：径向风速（二维数组，8*binNumslnput）
            // pitchInput：仰角(数值)
            // binNumsInput：数据长度

            //输出参数说明：
            // HWindSpeedOutput：水平风速（数组，1* binNumsInput）
            // HWindDirectOutput：水平风向（数组，1* binNumsInput）
            // VWindSpeedOutput：垂直风速（数组，1* binNumsInput）
            var Sample = productsData.Range.GatesNum;
            double[] azimuthInput = new double[8];
            //double[,] radialSpeedInput = new double[8, Sample];//Array.ConvertAll(windBaseData.wrapWindSpeed.ToArray(), x => (double)x);
            double[,] radialSpeedInput = new double[Sample, 8];
            for (int i = 0; i < productsData.RadialDataList.Count(); i++)
            {
                //Log.Debug("调试", DateTime.Now.ToString(), $"FunL1Cal---begin---{calType}, azimuth={baseList[i].azimuth}, azimuth={baseList[i].time.ToString(yyyyMMddHHmmssfff)}, wrapWindSpeed={string.Join(",", baseList[i].wrapWindSpeed.ToArray())}");
                azimuthInput[i] = Convert.ToDouble(productsData.DBSDirections[i]);
                var radialSpeed = productsData.RadialDataList[i].RadialSpeed;
                for (int j = 0; j < radialSpeed.Length; j++)
                {
                    //radialSpeedInput[i, j] = Math.Round(baseList[i].wrapWindSpeed[j], 7);
                    radialSpeedInput[j, i] = Math.Round(Convert.ToDouble(radialSpeed[j]), 7);
                }
            }

            double pitchInput = productsData.RadialDataList.First().RadialInfo.Elevation;
            double binNumsInput = productsData.Range.GatesNum;

            double[] HWindSpeedOutput = new double[Sample];
            double[] HWindDirectOutput = new double[Sample];
            double[] VWindSpeedOutput = new double[Sample];

            CPPDLL_Windy.Fun_L1Cal(HWindSpeedOutput, HWindDirectOutput, VWindSpeedOutput, azimuthInput, radialSpeedInput, pitchInput, binNumsInput);
            //HWindSpeedArr = Array.ConvertAll(HWindSpeedOutput, x => (float)(double.IsNaN(x) || double.IsInfinity(x) ? -9999 : x));
            //HWindDirectArr = Array.ConvertAll(HWindDirectOutput, x => (float)(double.IsNaN(x) || double.IsInfinity(x) ? -9999 : x));
            //VWindSpeedArr = Array.ConvertAll(VWindSpeedOutput, x => (float)(double.IsNaN(x) || double.IsInfinity(x) ? -9999 : x));
            ProductsInfo productsInfo = new ProductsInfo();
            productsInfo.HorizontalSpeed = Array.ConvertAll(HWindSpeedOutput, x => (object)(double.IsNaN(x) || double.IsInfinity(x) ? -9999 : x));
            productsInfo.HorizontalDirection = Array.ConvertAll(HWindDirectOutput, x => (object)(double.IsNaN(x) || double.IsInfinity(x) ? -9999 : x));
            productsInfo.VerticalSpeed = Array.ConvertAll(VWindSpeedOutput, x => (object)(double.IsNaN(x) || double.IsInfinity(x) ? -9999 : x));
            productsData.RawResolutionProducts = new List<ProductsInfo>() { productsInfo };
        }

        /// <summary>
        /// PPI 风速、风向计算
        /// </summary>
        /// <param name="productsData"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void PPI_L1_Fun(this ProductsData productsData)
        {
            int xlen = productsData.RadialDataList.Count;
            int ylen = productsData.Range.GatesNum;
            double[,] rectSpeed = new double[xlen, ylen];

        }

        /// <summary>
        /// 谱数据计算 L0
        /// </summary>
        /// <param name="productsData"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void Fun_L0Cal(this ProductsData productsData, Dictionary<int, int[]> preDatas)
        {


        }
        private static double[] GetOverlap()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Overlap.txt");
            if (!File.Exists(path)) return Enumerable.Repeat(1d, 2001).ToArray();
            return File.ReadAllText(path).Split(new[] { ',', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }
        public static double[] CalculateAverages(List<double[]> list)
        {

            int length = list[0].Length;
            double[] result = new double[length];

            for (int i = 0; i < length; i++)
            {
                result[i] = list.Select(arr => arr[i]).Average();
            }

            return result;
        }
        /// <summary>
        /// 湍流风切变 PPI
        /// </summary>
        /// <param name="productsData"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void TIntensityWShear(this ProductsData productsDatas)
        {
            try
            {
                //int sumMinute = 10;
                //DateTime start = productsDatas.Min(p => p.EndTime);
                for (int i = 0; i < productsDatas.RadialDataList.Count; i++)
                {
                   
                    //List<float[]> hWindspeedList = new List<float[]>();
                    //List<float[]> vWindspeedList = new List<float[]>();
                    //for (int j = 0; j < sumProductDatas.Length; j++)
                    //{
                    //    hWindspeedList.Add(Array.ConvertAll(sumProductDatas[j].HorizontalSpeed, x => x.Equals(-9999) ? 0 : Convert.ToSingle(x)));
                    //    vWindspeedList.Add(Array.ConvertAll(sumProductDatas[j].VerticalSpeed, x => x.Equals(-9999) ? 0 : Convert.ToSingle(x)));
                    //}

                    // 高度
                    double[] Distance_input = productsDatas.Range.Value.Select((o) => { return (double)o; }).ToArray();

                    #region 计算水平风速 计算风切变
                    //// 水平风速二维数组
                    //double[,] HWind_TI_input = new double[Distance_input.Length, 1];

                    //// 垂直风速二维数组
                    //double[,] VWind_TI_input = new double[Distance_input.Length, 1];

                    //// 将ppi一维风速数据转换成二维数组
                    //for (int j = 0; j < productsDatas.RawResolutionProducts[i].HorizontalSpeed.Length; j++)
                    //{
                    //    HWind_TI_input[j, 0] =Convert.ToDouble( productsDatas.RawResolutionProducts[i].HorizontalSpeed[j]);
                    //    VWind_TI_input[j, 0] = Convert.ToDouble(productsDatas.RawResolutionProducts[i].HorizontalDirection[j]);
                    //} 

                    //int arrlen = Distance_input.Length;
                    ////int timelen = hWindspeedList.Count;
                    //double[] TIntensity_out = new double[arrlen]; // 湍流强度(无量纲) 数组，长度:arrlen；
                    //double[] WShear_out = new double[arrlen]; // 风切变强度(1/s) 数组，长度:arrlen；


                    //CPPDLL_Windy._Fun_CalWind(Distance_input, HWind_TI_input, TIntensity_out, WShear_out, arrlen, 1);
                    #endregion
                    #region 使用径向风速作为风切变算法的输入
                    int arrlen = Distance_input.Length;
                    double[] TIntensity_out = new double[arrlen]; // 湍流强度(无量纲) 数组，长度:arrlen；
                    double[] WShear_out = new double[arrlen]; // 风切变强度(1/s) 数组，长度:arrlen；
                    double[,] HWind_TI_input = new double[Distance_input.Length, 1];
                    // 将ppi一维径向风速数据转换成二维数组
                    for (int j = 0; j < productsDatas.RadialDataList[i].RadialSpeed.Length ; j++)
                    {
                        HWind_TI_input[j, 0] = Convert.ToDouble(productsDatas.RadialDataList[i].RadialSpeed[j]);
                        //HWind_TI_input[j, 0] = double.IsNaN(HWind_TI_input[j, 0]) ? -9999d : HWind_TI_input[j, 0];
                        //VWind_TI_input[j, 0] = Convert.ToDouble(productsDatas.RawResolutionProducts[i].HorizontalDirection[j]);
                    }
                    CPPDLL_Windy._Fun_CalWind(Distance_input, HWind_TI_input, TIntensity_out, WShear_out, arrlen, 1);
                    #endregion
                    //double[] Turdis_out = new double[Distance_input.Length];
                    //CPPDLL_Windy._Fun_Turdis(Turdis_out, VWind_TI_input, productsDatas.Range.GateResolution, Distance_input.Length, 1);
                    //ProductsInfo product = new ProductsInfo();
                    //RawResolutionProducts.First().TIntensity = TIntensity_out.Select((o) => { return (object)o; }).ToArray();
                    //RawResolutionProducts.First().WShear = WShear_out.Select((o) => { return (object)o; }).ToArray();
                    if (productsDatas.RawResolutionProducts.Count > i)
                    {
                        productsDatas.RawResolutionProducts[i].TIntensity = TIntensity_out.Select((o) => { return (object)o; }).ToArray();
                        productsDatas.RawResolutionProducts[i].WShear = WShear_out.Select((o) => { return (object)o; }).ToArray();
                    }
                    else
                    {
                        ProductsInfo productsInfo = new ProductsInfo() {
                            TIntensity= TIntensity_out.Select((o) => { return (object)o; }).ToArray(),
                            WShear = WShear_out.Select((o) => { return (object)o; }).ToArray()
                        };
                        productsDatas.RawResolutionProducts.Add(productsInfo);
                    }
                    //productsDatas.RawResolutionProducts[i].Turdis = Turdis_out.Select((o) => { return (object)o; }).ToArray();
                    //hWindspeedList.Clear();
                    //vWindspeedList.Clear();
                    HWind_TI_input = null;
                    //VWind_TI_input = null;
                }





                //productsData.RawResolutionProducts.Add(product);
            }
            catch (Exception ex)
            {
                //throw ex;
            }

        }
        /// <summary>
        /// 湍流风切变 dbs
        /// </summary>
        /// <param name="productsData"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void TIntensityWShear(this List<ProductsData> productsDatas)
        {
            try
            {
                int sumMinute = 10;
                //DateTime start = productsDatas.Min(p => p.EndTime);
                for (int i = 0; i < productsDatas.Count; i++)
                {
                    var sumProductDatas = productsDatas.Take(i + 1).Where(p => (productsDatas[i].EndTime - p.EndTime).TotalMinutes <= sumMinute).ToArray();
                    List<float[]> hWindspeedList = new List<float[]>();
                    List<float[]> vWindspeedList = new List<float[]>();
                    for (int j = 0; j < sumProductDatas.Length; j++)
                    {
                        hWindspeedList.Add(Array.ConvertAll(sumProductDatas[j].HorizontalSpeed, x => x.Equals(-9999) ? 0 : Convert.ToSingle(x)));
                        vWindspeedList.Add(Array.ConvertAll(sumProductDatas[j].VerticalSpeed, x => x.Equals(-9999) ? 0 : Convert.ToSingle(x)));
                    }

                    // 高度
                    double[] Distance_input = productsDatas[i].Range.Value.Select((o) => { return (double)o; }).ToArray();

                    // 水平风速二维数组
                    double[,] HWind_TI_input = new double[hWindspeedList[0].Length, hWindspeedList.Count];

                    // 垂直风速二维数组
                    double[,] VWind_TI_input = new double[vWindspeedList[0].Length, vWindspeedList.Count];

                    // 将10分钟内的风速数据转换成二维数组
                    int index = 0;
                    foreach (float[] item in hWindspeedList)
                    {
                        for (int j = 0; j < item.Length; j++)
                        {
                            HWind_TI_input[j, index] = item[j];
                            VWind_TI_input[j, index] = vWindspeedList[index][j];
                        }

                        index++;
                    }

                    int arrlen = Distance_input.Length;
                    int timelen = hWindspeedList.Count;
                    double[] TIntensity_out = new double[arrlen]; // 湍流强度(无量纲) 数组，长度:arrlen；
                    double[] WShear_out = new double[arrlen]; // 风切变强度(1/s) 数组，长度:arrlen；

                    double[] Turdis_out = new double[arrlen];
                    CPPDLL_Windy._Fun_CalWind(Distance_input, HWind_TI_input, TIntensity_out, WShear_out, arrlen, timelen);
                    CPPDLL_Windy._Fun_Turdis(Turdis_out, VWind_TI_input, productsDatas[i].Range.GateResolution, arrlen, timelen);
                    //ProductsInfo product = new ProductsInfo();
                    //RawResolutionProducts.First().TIntensity = TIntensity_out.Select((o) => { return (object)o; }).ToArray();
                    //RawResolutionProducts.First().WShear = WShear_out.Select((o) => { return (object)o; }).ToArray();
                    productsDatas[i].RawResolutionProducts.First().TIntensity = TIntensity_out.Select((o) => { return (object)o; }).ToArray();
                    productsDatas[i].RawResolutionProducts.First().WShear = WShear_out.Select((o) => { return (object)o; }).ToArray();
                    productsDatas[i].RawResolutionProducts.First().Turdis = Turdis_out.Select((o) => { return (object)o; }).ToArray();
                    hWindspeedList.Clear();
                    vWindspeedList.Clear();
                    HWind_TI_input = null;
                    VWind_TI_input = null;
                }





                //productsData.RawResolutionProducts.Add(product);
            }
            catch (Exception ex)
            {
                //throw ex;
            }

        }


        /// <summary>
        /// 湍流风切变，DBS 一个时间窗口计算一个风切变
        /// </summary>
        /// <param name="productsData"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void TIntensityWShear_DBS(this ProductsData productsData)
        {
            try
            {
                List<ProductsInfo> RawResolutionProducts = productsData.RawResolutionProducts;
                List<float[]> hWindspeedList = new List<float[]>();
                for (int i = 0; i < RawResolutionProducts.Count; i++)
                {
                    hWindspeedList.Add(Array.ConvertAll(RawResolutionProducts[i].HorizontalSpeed, x => x.Equals(-9999) ? 0 : Convert.ToSingle(x)));
                }

                List<float> heightList = productsData.Range.Value.ToList();

                // 高度
                double[] Distance_input = new double[heightList.Count];
                for (int i = 0; i < heightList.Count; i++)
                {
                    Distance_input[i] = Convert.ToDouble(heightList[i]);
                }

                // 水平风速二维数组
                double[,] HWind_TI_input = new double[hWindspeedList[0].Length, hWindspeedList.Count];

                // 将10分钟内的风速数据转换成二维数组
                int index = 0;
                foreach (float[] item in hWindspeedList)
                {
                    for (int j = 0; j < item.Length; j++)
                    {
                        HWind_TI_input[j, index] = item[j];
                    }

                    index++;
                }

                // ------------------- 调用算法
                // 说明：
                // 输出
                // TIntensity_out： 湍流强度(无量纲) 数组，长度: arrlen；
                // WShear_out： 风切变强度(1 / s) 数组，长度: arrlen；
                // 输入：
                // Distance_input：高度（m）, 数组，长度: arrlen；
                // HWind_TI_input：水平风速（m / s），二维数组，尺寸:[arrlen, timelen]；
                // arrlen：高度长度，数值；
                // timelen：时间长度，数值；
                // public static void _Fun_CalWind(double[] Distance_input, double[,] HWind_TI_input, double[] TIntensity_out, double[] WShear_out, int arrlen, int timelen);
                int arrlen = Distance_input.Length;
                int timelen = hWindspeedList.Count;
                double[] TIntensity_out = new double[arrlen]; // 湍流强度(无量纲) 数组，长度:arrlen；
                double[] WShear_out = new double[arrlen]; // 风切变强度(1/s) 数组，长度:arrlen；

                CPPDLL_Windy._Fun_CalWind(Distance_input, HWind_TI_input, TIntensity_out, WShear_out, arrlen, timelen);

                //ProductsInfo product = new ProductsInfo();
                RawResolutionProducts.First().TIntensity = TIntensity_out.Select((o) => { return (object)o; }).ToArray();
                RawResolutionProducts.First().WShear = WShear_out.Select((o) => { return (object)o; }).ToArray();

                //productsData.RawResolutionProducts.Add(product);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// 暂时先取垂直风速（20251017）
        /// </summary>
        /// <param name="productsData"></param>
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public static void Turdis_DBS(this ProductsData productsData)
        {

            try
            {
                List<ProductsInfo> RawResolutionProducts = productsData.RawResolutionProducts;
                List<float[]> WindspeedList = new List<float[]>();
                for (int i = 0; i < RawResolutionProducts.Count; i++)
                {
                    WindspeedList.Add(Array.ConvertAll(RawResolutionProducts[i].VerticalSpeed, x => x.Equals(-9999) ? 0 : Convert.ToSingle(x)));
                }

                List<float> heightList = productsData.Range.Value.ToList();

                // 高度
                //double[] Distance_input = new double[heightList.Count];
                //for (int i = 0; i < heightList.Count; i++)
                //{
                //    Distance_input[i] = Convert.ToDouble(heightList[i]);
                //}

                // 风速二维数组
                double[,] WindSpeed_input = new double[WindspeedList[0].Length, WindspeedList.Count];

                // 将10分钟内的风速数据转换成二维数组
                int index = 0;
                foreach (float[] item in WindspeedList)
                {
                    for (int j = 0; j < item.Length; j++)
                    {
                        WindSpeed_input[j, index] = item[j];
                    }

                    index++;
                }


                double dis = productsData.Range.GateResolution; // 距离分辨率
                int arrlen = WindspeedList[0].Length;
                int timelen = WindspeedList.Count;
                double[] OutTD_out = new double[arrlen]; // 湍流动能消耗率
                double[] WShear_out = new double[arrlen]; // 风切变强度(1/s) 数组，长度:arrlen；

                // 说明：
                // 输出：
                // OutTD_out：输出的湍流动能消耗率，数组，长度：arrlen；

                // 输入：
                // WindSpeed_input：风速，二维数组，尺寸：[arrlen, timelen]； 
                // dis：距离分辨率；
                // arrlen：高度长度，数值；
                // timelen：时间长度，数值；
                // public static extern void _Fun_Turdis(double[] OutTD_out, double[,] WindSpeed_input, double dis, int arrlen, int timelen)
                CPPDLL_Windy._Fun_Turdis(OutTD_out, WindSpeed_input, dis, arrlen, timelen);

                RawResolutionProducts.First().Turdis = OutTD_out.Select((o) => { return (object)o; }).ToArray();

            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        /// <summary>
        /// PPI算法 计算L1数据 水平风速，水平风向
        /// </summary>
        /// <param name="windBaseData"></param>
        /// <returns></returns>
        public static void PPIProductDataCalc(this ProductsData productsDatas)
        {
            float horizontalSpeedMin = -100;
            float horizontalSpeedMax = 100;

            float horizontalDirectMin = -400;
            float horizontalDirectMax = 400;

            //PPI 径向数量
            int radialCount = productsDatas.RadialDataList.Count;
            if (radialCount < 3)
            {
                return;
            }
            // 计算L1
            // 角度×点数------------
            double[,] HWindSpeedOutput = new double[radialCount, productsDatas.Range.GatesNum];
            double[,] HWindDirectOutput = new double[radialCount, productsDatas.Range.GatesNum];

            double[] azimuthInput = new double[radialCount];
            double[,] radialwindInput = new double[radialCount, productsDatas.Range.GatesNum];
            double step = productsDatas.RadialDataList[1].RadialInfo.Azimuth - productsDatas.RadialDataList[0].RadialInfo.Azimuth;
            for (int i = 0; i < radialCount; i++)
            {
                azimuthInput[i] = productsDatas.RadialDataList[i].RadialInfo.Azimuth;
                for (int j = 0; j < productsDatas.Range.GatesNum; j++)
                {
                    double speed = double.MinValue;
                    if (double.TryParse(productsDatas.RadialDataList[i].RadialSpeed[j].ToString(), out speed))
                    {
                        radialwindInput[i, j] = speed;
                    }
                    else
                    {
                        radialwindInput[i, j] = double.MinValue;
                    }

                }
            }

            CPPDLL_Windy.Fun_PPIL1Cal(HWindSpeedOutput, HWindDirectOutput, azimuthInput, radialwindInput, step, radialCount, productsDatas.Range.GatesNum);

            for (int i = 0; i < HWindSpeedOutput.GetLength(0); i++)
            {
                ProductsInfo productsInfo = productsDatas.RawResolutionProducts.Count>i? productsDatas.RawResolutionProducts[i]: new ProductsInfo();
                productsInfo.HorizontalSpeed = new object[HWindSpeedOutput.GetLength(1)];
                productsInfo.HorizontalDirection = new object[HWindSpeedOutput.GetLength(1)];
                bool findErrorData = false;
                for (int j = 0; j < HWindSpeedOutput.GetLength(1); j++)
                {
                    if (!findErrorData)
                    {
                        var speed = double.IsNaN(HWindSpeedOutput[i, j]) || double.IsInfinity(HWindSpeedOutput[i, j]) || HWindSpeedOutput[i, j] < horizontalSpeedMin || HWindSpeedOutput[i, j] > horizontalSpeedMax ? -9999 : Math.Round(HWindSpeedOutput[i, j], 2);
                        var dir = double.IsNaN(HWindDirectOutput[i, j]) || double.IsInfinity(HWindDirectOutput[i, j]) || HWindDirectOutput[i, j] < horizontalDirectMin || HWindDirectOutput[i, j] > horizontalDirectMax ? -9999 : Math.Round(DirectCalc(HWindDirectOutput[i, j]), 2);
                        // 风场出现第一个-9999后面全置无效值
                        if (-9999 == speed)
                            findErrorData = true;
                        productsInfo.HorizontalSpeed[j] = speed;
                        productsInfo.HorizontalDirection[j] = dir;
                    }
                    else
                    {
                        productsInfo.HorizontalSpeed[j] = -9999;
                        productsInfo.HorizontalDirection[j] = -9999;
                    }
                }
                //productsDatas.RawResolutionProducts.Add(productsInfo);
            }


        }



        private static double DirectCalc(double x)
        {
            //方位修正角从算法参数paramaters_windy获取
            var correctAngle = 0;
            if (0 != correctAngle)
            {
                double value = x + correctAngle;
                return value > 360 ? value - 360 : value;
            }
            else
            {
                return x;
            }

        }

    }
}
