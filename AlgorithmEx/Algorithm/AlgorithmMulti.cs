using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    [Serializable]
    [RadarType(LIDARTYPE.Multi)]
    public class AlgorithmMulti : AlgorithmBase
    {
        [AlgrithmAttribute(DataType.ext355_mi)]
        public Dictionary<DateTime, List<double>> ext355_mi
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.ext355_miV2)]
        public Dictionary<DateTime, List<double>> ext355_miV2
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.ext532_miV2)]
        public Dictionary<DateTime, List<double>> ext532_miV2
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.ext1064_mi)]
        public Dictionary<DateTime, List<double>> ext1064_mi
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.ext1064_miV2)]
        public Dictionary<DateTime, List<double>> ext1064_miV2
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.bsc355_mi)]
        public Dictionary<DateTime, List<double>> bsc355_mi
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.BackScatter)]
        public Dictionary<DateTime, List<double>> bsc532_mi
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.bsc1064_mi)]
        public Dictionary<DateTime, List<double>> bsc1064_mi
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.depol355)]
        public Dictionary<DateTime, List<double>> depol355
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.Depol)]
        public Dictionary<DateTime, List<double>> depol532
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.ext355_raman)]
        public Dictionary<DateTime, List<double>> ext355_raman
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.ext532_raman)]
        public Dictionary<DateTime, List<double>> ext532_raman
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.bsc355_raman)]
        public Dictionary<DateTime, List<double>> bsc355_raman
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.bsc532_raman)]
        public Dictionary<DateTime, List<double>> bsc532_raman
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.LR355)]
        public Dictionary<DateTime, List<double>> LR355
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.LR532)]
        public Dictionary<DateTime, List<double>> LR532
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.WVMR)]
        public Dictionary<DateTime, List<double>> WVMR
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.Asd)]
        public Dictionary<DateTime, Dictionary<int, List<double>>> Asd
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS355)]
        public Dictionary<DateTime, List<double>> RCS355
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS532)]
        public Dictionary<DateTime, List<double>> RCS532
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS1064)]
        public Dictionary<DateTime, List<double>> RCS1064
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS355S)]
        public Dictionary<DateTime, List<double>> RCS355S
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS532S)]
        public Dictionary<DateTime, List<double>> RCS532S
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS386)]
        public Dictionary<DateTime, List<double>> RCS386
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS407)]
        public Dictionary<DateTime, List<double>> RCS407
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.RCS607)]
        public Dictionary<DateTime, List<double>> RCS607
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.AOD355)]
        public Dictionary<DateTime, float> AOD355
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.AOD532)]
        public Dictionary<DateTime, float> AOD532
        {
            get; set;
        }
        [AlgrithmAttribute(DataType.AOD1064)]
        public Dictionary<DateTime, float> AOD1064
        {
            get; set;
        }

        //public Dictionary<DateTime, List<float>> dataPollution
        //{
        //    get; set;
        //}

        public Dictionary<string, Dictionary<DateTime, List<long>>> OriginalSingals;
        protected double[] OL355P { get; set; }
        protected double[] OL355S { get; set; }
        protected double[] OL386 { get; set; }
        protected double[] OL407 { get; set; }
        protected double[] OL532P { get; set; }
        protected double[] OL532S { get; set; }

        protected double[] OL607 { get; set; }
        protected double[] OL1064 { get; set; }

        bool isTest = false;
        public AlgorithmMulti() : base()
        {
            ext355_mi = new Dictionary<DateTime, List<double>>();
            ext355_miV2 = new Dictionary<DateTime, List<double>>();
            ext532_miV2 = new Dictionary<DateTime, List<double>>();
            ext1064_miV2 = new Dictionary<DateTime, List<double>>();
            //ext532_mi = new Dictionary<DateTime, List<double>>();
            ext1064_mi = new Dictionary<DateTime, List<double>>();
            bsc355_mi = new Dictionary<DateTime, List<double>>();
            bsc532_mi = new Dictionary<DateTime, List<double>>();
            bsc1064_mi = new Dictionary<DateTime, List<double>>();
            depol355 = new Dictionary<DateTime, List<double>>();
            depol532 = new Dictionary<DateTime, List<double>>();
            ext355_raman = new Dictionary<DateTime, List<double>>();
            ext532_raman = new Dictionary<DateTime, List<double>>();
            bsc355_raman = new Dictionary<DateTime, List<double>>();
            bsc532_raman = new Dictionary<DateTime, List<double>>();
            LR355 = new Dictionary<DateTime, List<double>>();
            LR532 = new Dictionary<DateTime, List<double>>();
            WVMR = new Dictionary<DateTime, List<double>>();
            Asd = new Dictionary<DateTime, Dictionary<int, List<double>>>();
            OriginalSingals = new Dictionary<string, Dictionary<DateTime, List<long>>>();
            RCS355 = new Dictionary<DateTime, List<double>>();
            RCS532 = new Dictionary<DateTime, List<double>>();
            RCS1064 = new Dictionary<DateTime, List<double>>();
            RCS355S = new Dictionary<DateTime, List<double>>();
            RCS532S = new Dictionary<DateTime, List<double>>();
            RCS386 = new Dictionary<DateTime, List<double>>();
            RCS407 = new Dictionary<DateTime, List<double>>();
            RCS607 = new Dictionary<DateTime, List<double>>();
            AOD355 = new Dictionary<DateTime, float>(); 
            AOD532 = new Dictionary<DateTime, float>();
            AOD1064 = new Dictionary<DateTime, float>();
        }

        public override void DataAnalsis(string filename)
        {
            if (string.IsNullOrEmpty(filename)) return;
            if (!File.Exists(filename)) return;
            Thread.Sleep(50);
            //LogHelper.Debug($"开始解析文件{filename}");

            try
            {
                if (filename.Contains("H_SCAN"))
                    ScanModel = SCAN_MODE.H_SCAN;
                else if (filename.Contains("V_SCAN"))
                    ScanModel = SCAN_MODE.V_SCAN;
                //else if (filename.Contains("T_STILL"))
                //    ScanModel = SCAN_MODE.T_STILL;
                else if (filename.Contains("VEHICLE"))
                    ScanModel = SCAN_MODE.V_VEHICLE;
                else
                    ScanModel = SCAN_MODE.STILL;
                //ParamatersBase paramaters = ParamatersBase.GetInstance(LidarType);

                OriginalDataBase Data;
                bool isGenerationLidar = false;//是否一代微脉冲雷达
                if (LidarType == LIDARTYPE.MPL)
                {
                    if (ScanModel == SCAN_MODE.V_VEHICLE)
                        Data = new OriginalDataMPL(filename, 2001);
                    else
                        Data = new OriginalDataMPL(filename);
                    if (Data.Longitude < Data.Latitude)
                    {
                        isGenerationLidar = true;
                        //经纬度互换
                        Data.Longitude = Data.Latitude - Data.Longitude;
                        Data.Latitude = Data.Latitude - Data.Longitude;
                        Data.Longitude = Data.Latitude + Data.Longitude;
                    }
                }
                else if (LidarType == LIDARTYPE.Multi)
                {
                    Data = new OriginalDataMulti(filename);
                }
                else//(LidatType == LIDARTYPE.AGHJ)
                {
                    if (ScanModel == SCAN_MODE.V_VEHICLE)
                        Data = new OriginalDataAGHJ(filename, 2001);
                    else
                        Data = new OriginalDataAGHJ(filename);
                }
                for (int i = 0; i < Data.ChannelInfo.Length; i++)
                {
					lock (OriginalSingals)
					{
                        if (OriginalSingals.Keys.Contains(Data.ChannelInfo[i].WaveType))
                        {
                            OriginalSingals[Data.ChannelInfo[i].WaveType].Add(Data.StartDate, Data.ChannelInfo[i].data);
                        }
                        else
                        {
                            Dictionary<DateTime, List<long>> orgDatas = new Dictionary<DateTime, List<long>>();
                            orgDatas.Add(Data.StartDate, Data.ChannelInfo[i].data);
                            OriginalSingals.Add(Data.ChannelInfo[i].WaveType, orgDatas);
                        }
                    }
                }


                //LogHelper.Debug($"解析二进制文件完成!");
                //NorthAngle = (int)Data.CompassAngle;

                int DataNumber = Data.ChannelInfo[0].data.Count();
                float PluseNumber = Data.ChannelInfo[0].ShotsNum;
                FileDates.Add(Data.StartDate);
                lock (GPS_Points)
                {
                    GPS_Points.Add(Data.StartDate, new PointF(Data.Longitude, Data.Latitude));
                }
                //SiteName = Data.SiteName;
                //lock (H_Angles)
                //{
                //    H_Angles.Add(Data.StartDate, Data.HoriAngle);
                //}
                lock (V_Angles)
                {
                    V_Angles.Add(Data.StartDate, 90);
                }

                //输出回波信号，PRR
                float[] outPRRArrayP = new float[DataNumber];//回波532P
                float[] outPRRArrayS = new float[DataNumber];//回波532S

                //信噪比
                float[] outSnrP = new float[DataNumber];
                float[] outSnrS = new float[DataNumber];

                HeightInverval = 15f;//Data.ChannelInfo[0].SpatialResolution;
                float _heightInverval = HeightInverval / 1000;

                #region 空间分辨率
                lock (dataSpatialResolution)
                {
                    dataSpatialResolution.Add(Data.StartDate, _heightInverval);
                }

                #endregion
                if (paramaters is ParamaterMulti)
                {
                    var paramaterMulti = paramaters as ParamaterMulti;
                    double[] heights = new double[DataNumber];
                    for (int i = 0; i < DataNumber; i++)
                    {
                        heights[i] = _heightInverval * i;
                    }

                    //预处理
                    //原始数据读出的数据分别标记为RAW355P、RAW355S、RAW386、RAW407
                    //定义overlap数组分别为OL355P、OL355S、OL386、OL407
                    //定义雷达常数分别为：LC355P、LC355S、LC386、LC407
                    //定义数组长度为DataNumber
                    //定义高度数据组为heights
                    //未声明的参数为配置项参数，不一一说明
                    double[] RAW355P = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("355p")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW355S = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("355s")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW532P = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("532p")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW532S = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("532s")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW386 = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("386")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW407 = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("407")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW607 = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("607")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();
                    double[] RAW1064 = Data.ChannelInfo.FirstOrDefault(o => o.WaveType.ToLower().Contains("1064")).data.Select((o) => { return Convert.ToDouble(o); }).ToArray();

                    double[] Sig355P = new double[DataNumber];
                    double[] Sig355S = new double[DataNumber];
                    double[] Sig532P = new double[DataNumber];
                    double[] Sig532S = new double[DataNumber];
                    double[] Sig386 = new double[DataNumber];
                    double[] Sig407 = new double[DataNumber];
                    double[] Sig607 = new double[DataNumber];
                    double[] Sig1064 = new double[DataNumber];
                    double[] AttBSc355 = new double[DataNumber];
                    double[] AttBSc532 = new double[DataNumber];
                    double[] AttBSc1064 = new double[DataNumber];
                    double[] AttBSc355S = new double[DataNumber];
                    double[] AttBSc532S = new double[DataNumber];
                    double[] AttBSc386 = new double[DataNumber];
                    double[] AttBSc407 = new double[DataNumber];
                    double[] AttBSc607 = new double[DataNumber];
                    double[] Snr355P = new double[DataNumber];
                    double[] Snr355S = new double[DataNumber];
                    double[] Snr532P = new double[DataNumber];
                    double[] Snr532S = new double[DataNumber];
                    double[] Snr386 = new double[DataNumber];
                    double[] Snr407 = new double[DataNumber];
                    double[] Snr607 = new double[DataNumber];
                    double[] Snr1064 = new double[DataNumber];
                    double[] datatemp = new double[DataNumber];//中间过程参数，后面用不到


                    #region Overlap校正
                    //OL校正，如果对应通道没有OL文件，则不需要执行此步骤
                    if (paramaterMulti.IsOL355P)
                    {
                        string temp355P = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_E355P.txt";
                        if (File.Exists(temp355P))
                        {
                            OL355P = File.ReadAllText(temp355P).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    if (paramaterMulti.IsOL355S)
                    {
                        string temp355S = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_E355S.txt";
                        if (File.Exists(temp355S))
                        {
                            OL355S = File.ReadAllText(temp355S).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }
                    if (paramaterMulti.IsOL532P)
                    {
                        string temp532P = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_E532P.txt";
                        if (File.Exists(temp532P))
                        {
                            OL532P = File.ReadAllText(temp532P).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    if (paramaterMulti.IsOL532S)
                    {
                        string temp532S = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_E532S.txt";
                        if (File.Exists(temp532S))
                        {
                            OL532S = File.ReadAllText(temp532S).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    if (paramaterMulti.IsOL386)
                    {
                        string temp386 = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_R386.txt";
                        if (File.Exists(temp386))
                        {
                            OL386 = File.ReadAllText(temp386).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    if (paramaterMulti.IsOL407)
                    {
                        string temp407 = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_R407.txt";
                        if (File.Exists(temp407))
                        {
                            OL407 = File.ReadAllText(temp407).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    if (paramaterMulti.IsOL607)
                    {
                        string temp607 = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_R607.txt";
                        if (File.Exists(temp607))
                        {
                            OL607 = File.ReadAllText(temp607).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    if (paramaterMulti.IsOL1064)
                    {
                        string temp1064_2 = AppDomain.CurrentDomain.BaseDirectory + "\\OLfile_E1064.txt";
                        if (File.Exists(temp1064_2))
                        {
                            OL1064 = File.ReadAllText(temp1064_2).Split(',').ToList().Select(o => Convert.ToDouble(o)).ToList().ToArray();
                        }
                    }

                    #endregion

                    //预处理
                    double BG355P = CPPDLL.FunCAL_PreProcessing(Sig355P, AttBSc355, Snr355P, heights, RAW355P, OL355P, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero355p, paramaterMulti.LC355);

                    double BG355S = CPPDLL.FunCAL_PreProcessing(Sig355S, AttBSc355S, Snr355S, heights, RAW355S, OL355S, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero355s, paramaterMulti.LC355S);

                    double BG532P = CPPDLL.FunCAL_PreProcessing(Sig532P, AttBSc532, Snr532P, heights, RAW532P, OL532P, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero532p, paramaterMulti.LC532);

                    double BG532S = CPPDLL.FunCAL_PreProcessing(Sig532S, AttBSc532S, Snr532S, heights, RAW532S, OL532S, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero532s, paramaterMulti.LC532S);

                    double BG386 = CPPDLL.FunCAL_PreProcessing(Sig386, AttBSc386, Snr386, heights, RAW386, OL386, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero386, paramaterMulti.LC386);

                    double BG407 = CPPDLL.FunCAL_PreProcessing(Sig407, AttBSc407, Snr407, heights, RAW407, OL407, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero407, paramaterMulti.LC407);

                    double BG607 = CPPDLL.FunCAL_PreProcessing(Sig607, AttBSc607, Snr607, heights, RAW607, OL607, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero607, paramaterMulti.LC607);

                    double BG1064 = CPPDLL.FunCAL_PreProcessing(Sig1064, AttBSc1064, Snr1064, heights, RAW1064, OL1064, DataNumber, paramaterMulti.NoisekmMin, paramaterMulti.NoisekmMax, paramaterMulti.FixZero1064, paramaterMulti.LC1064);

                    #region RCS
                    lock (RCS355)
                    {
                        RCS355.Add(Data.StartDate, AttBSc355.ToList());
                    }
                    lock (RCS532)
                    {
                        RCS532.Add(Data.StartDate, AttBSc532.ToList());
                    }
                    lock (RCS1064)
                    {
                        RCS1064.Add(Data.StartDate, AttBSc1064.ToList());
                    }
                    lock (RCS355S)
                    {
                        RCS355S.Add(Data.StartDate, AttBSc355S.ToList());
                    }
                    lock (RCS532S)
                    {
                        RCS532S.Add(Data.StartDate, AttBSc532S.ToList());
                    }
                    lock (RCS386)
                    {
                        RCS386.Add(Data.StartDate, AttBSc386.ToList());
                    }
                    lock (RCS407)
                    {
                        RCS407.Add(Data.StartDate, AttBSc407.ToList());
                    }
                    lock (RCS607)
                    {
                        RCS607.Add(Data.StartDate, AttBSc607.ToList());
                    }
                    #endregion
                    #region 退偏
                    // 退偏
                    double[] DEP355 = new double[DataNumber];
                    CPPDLL.FunCal_GetDePolarization(DEP355, Sig355P, Sig355S, Snr355S, paramaterMulti.DepolFactor355, paramaterMulti.DepolFactor355_2, paramaterMulti.MaskforLowSNR355S, paramaterMulti.DepMol355, paramaterMulti.SmoothLen355S, DataNumber);
                    lock (depol355)
                    {
                        depol355.Add(Data.StartDate, DEP355.ToList());
                    }
                    double[] DEP532 = new double[DataNumber];
                    CPPDLL.FunCal_GetDePolarization(DEP532, Sig532P, Sig532S, Snr532S, paramaterMulti.DepolFactor532, paramaterMulti.DepolFactor532_2, paramaterMulti.MaskforLowSNR532S, paramaterMulti.DepMol532, paramaterMulti.SmoothLen532S, DataNumber);
                    lock (depol532)
                    {
                        depol532.Add(Data.StartDate, DEP532.ToList());
                    }
                    #endregion
                    #region 云和边界层
                    //云和边界层（这块需要用532P计算）
                    double[] dataPBLcld = new double[DataNumber];
                    double[] CLDmask = new double[DataNumber];
                    double[] BGData;
                    if (paramaterMulti.CNPBL == "E355P")
                        BGData = Sig355P;
                    if (paramaterMulti.CNPBL == "E355P")
                        BGData = Sig532P;
                    else
                        BGData = Sig1064;

					if (isTest)
					{
                        CPPDLL.FunCal_GetCLDPBL2(CLDmask, dataPBLcld, BGData, Sig1064, heights, BG532P, BG1064, 90, paramaterMulti.PblMinHeight, paramaterMulti.PblMaxHeight, DataNumber);
                    }
					else
					{
                        CPPDLL.FunCal_GetCLDPBL(CLDmask, dataPBLcld, BGData, heights, BG532P, 90, paramaterMulti.PblMinHeight, paramaterMulti.PblMaxHeight, DataNumber);
                    }

                    //double PBL = dataPBLcld[0];
                    lock (PBL)
                    {
                        PBL.Add(Data.StartDate, Convert.ToSingle(dataPBLcld[0]));
                    }
                    long CLDnum = Convert.ToInt64(dataPBLcld[1]);
                    if (CLDnum > 0)
                    {//分别取云底云顶高度

                        lock (CloudBase)
                        {
                            CloudBase.Add(Data.StartDate, Convert.ToSingle(dataPBLcld[2]));
                        }
                    }
                    #endregion

                    #region 消光系数、后散
                    //Mie
                    Dictionary<string, double[]> extinMieDics = new Dictionary<string, double[]>();
                    double[] Ext355_Mie = new double[DataNumber];
                    double[] BSc355_Mie = new double[DataNumber];
                    double[] DataParameter355 = new double[DataNumber];
                    double[] temp355 = new double[] { paramaterMulti.Pressure_hPa0, paramaterMulti.Temperature_Cen0, 355d, 386d, paramaterMulti.MaskforLowSNR355P, paramaterMulti.MaskforLowSNR386, paramaterMulti.SmoothLen355P, paramaterMulti.SmoothLen386, paramaterMulti.Refkm355, paramaterMulti.SNRforRef355, paramaterMulti.extinRac355, 90, BG355P, BG386, DataNumber };
                    Array.Copy(temp355, DataParameter355, temp355.Length);
                    double LC355P = CPPDLL.FunCal_CalMie(Ext355_Mie, BSc355_Mie, heights, Sig355P, Snr355P, DataParameter355);
                    lock (ext355_mi)
                    {
                        ext355_mi.Add(Data.StartDate, Ext355_Mie.ToList());
                        extinMieDics.Add("E355P", Ext355_Mie);
                    }

                    lock (bsc355_mi)
                    {
                        bsc355_mi.Add(Data.StartDate, BSc355_Mie.ToList());
                    }
                    double[] Ext532_Mie = new double[DataNumber];
                    double[] BSc532_Mie = new double[DataNumber];
                    double[] DataParameter532 = new double[DataNumber];
                    double[] temp532 = new double[] { paramaterMulti.Pressure_hPa0, paramaterMulti.Temperature_Cen0, 532d, 607d, paramaterMulti.MaskforLowSNR532P, paramaterMulti.MaskforLowSNR607, paramaterMulti.SmoothLen532P, paramaterMulti.SmoothLen532P, paramaterMulti.Refkm532, paramaterMulti.SNRforRef532, paramaterMulti.extinRac532, 90, BG532P, BG607, DataNumber };
                    Array.Copy(temp532, DataParameter532, temp532.Length);
                    double LC532P = CPPDLL.FunCal_CalMie(Ext532_Mie, BSc532_Mie, heights, Sig532P, Snr532P, DataParameter532);
                    lock (dataExtinc532)
                    {
                        dataExtinc532.Add(Data.StartDate, Array.ConvertAll(Ext532_Mie, o => Convert.ToSingle(o)).ToList());
                        extinMieDics.Add("E532P", Ext532_Mie);
                    }
                    lock (bsc355_mi)
                    {
                        bsc532_mi.Add(Data.StartDate, BSc532_Mie.ToList());
                    }
                    double[] Ext1064_Mie = new double[DataNumber];
                    double[] BSc1064_Mie = new double[DataNumber];
                    double[] DataParameter1064 = new double[DataNumber];
                    double[] temp1064 = new double[] { paramaterMulti.Pressure_hPa0, paramaterMulti.Temperature_Cen0, 1064d, 1064d, paramaterMulti.MaskforLowSNR1064, paramaterMulti.MaskforLowSNR1064, paramaterMulti.SmoothLen1064, paramaterMulti.SmoothLen1064, paramaterMulti.Refkm1064, paramaterMulti.SNRforRef1064, paramaterMulti.extinRac1064, 90, BG1064, BG1064, DataNumber };
                    Array.Copy(temp1064, DataParameter1064, temp1064.Length);
                    double LC1064P = CPPDLL.FunCal_CalMie(Ext1064_Mie, BSc1064_Mie, heights, Sig1064, Snr1064, DataParameter1064);
                    lock (ext1064_mi)
                    {
                        ext1064_mi.Add(Data.StartDate, Ext1064_Mie.ToList());
                        extinMieDics.Add("E1064", Ext1064_Mie);
                    }
                    lock (bsc1064_mi)
                    {
                        bsc1064_mi.Add(Data.StartDate, BSc1064_Mie.ToList());
                    }
                    #region 拉曼
                    //Raman
                    double[] Ext355_Raman = new double[DataNumber];
                    double[] BSc355_Raman = new double[DataNumber];
                    double[] lr355 = new double[DataNumber];

                    CPPDLL.FunCal_CalRaman(Ext355_Raman, BSc355_Raman, lr355, heights, Sig355P, Sig386, Snr355P, Snr386, DataParameter355);
                    lock (ext355_raman)
                    {
                        ext355_raman.Add(Data.StartDate, Ext355_Raman.ToList());
                    }
                    lock (bsc355_raman)
                    {
                        bsc355_raman.Add(Data.StartDate, BSc355_Raman.ToList());
                    }
                    lock (LR355)
                    {
                        LR355.Add(Data.StartDate, lr355.ToList());
                    }
                    //Raman 532 355-386,532-607
                    double[] Ext532_Raman = new double[DataNumber];
                    double[] BSc532_Raman = new double[DataNumber];
                    double[] lr532 = new double[DataNumber];

                    CPPDLL.FunCal_CalRaman(Ext532_Raman, BSc532_Raman, lr532, heights, Sig532P, Sig607, Snr532P, Snr607, DataParameter532);
                    lock (ext532_raman)
                    {
                        ext532_raman.Add(Data.StartDate, Ext532_Raman.ToList());
                    }
                    lock (bsc532_raman)
                    {
                        bsc532_raman.Add(Data.StartDate, BSc532_Raman.ToList());
                    }
                    lock (LR532)
                    {
                        LR532.Add(Data.StartDate, lr532.ToList());
                    }
                    #endregion
                    //消光V2版本
                    //double[] Ext355V2_Mie = new double[DataNumber];
                    //CPPDLL.FunCal_CalRetrievalV(Ext355V2_Mie, heights, AttBSc355, Snr355P, DataParameter355);
                    //lock (ext355_miV2)
                    //{
                    //    ext355_miV2.Add(Data.StartDate, Ext355V2_Mie.ToList());
                    //}
                    //double[] Ext532V2_Mie = new double[DataNumber];
                    //CPPDLL.FunCal_CalRetrievalV(Ext532V2_Mie, heights, AttBSc532, Snr532P, DataParameter532);
                    //lock (ext532_miV2)
                    //{
                    //    ext532_miV2.Add(Data.StartDate, Ext532V2_Mie.ToList());
                    //}
                    //double[] Ext1064V2_Mie = new double[DataNumber];
                    //CPPDLL.FunCal_CalRetrievalV(Ext1064V2_Mie, heights, AttBSc1064, Snr1064, DataParameter1064);
                    //lock (ext1064_miV2)
                    //{
                    //    ext1064_miV2.Add(Data.StartDate, Ext1064V2_Mie.ToList());
                    //}

                    #endregion
                    #region 3级产品
                    //水汽 水汽就是386-407
                    double[] wvmr = new double[DataNumber];
                    double[] RH = new double[DataNumber];
                    CPPDLL.FunCal_GetVaporData(wvmr, RH, heights, Sig386, Sig407, Snr407, 387.0, 407.0, paramaterMulti.Wvconst, paramaterMulti.Pressure_hPa0, paramaterMulti.Temperature_Cen0, paramaterMulti.Vcir, paramaterMulti.MaskforLowSNR407, paramaterMulti.SmoothLen407, DataNumber);
                    lock (WVMR)
                    {
                        WVMR.Add(Data.StartDate, wvmr.ToList());
                    }

                    //AOD
                    CLDmask[CLDmask.Length - 1] = paramaterMulti.IsAODOutCloud ? 1 : 0;
                    RH[RH.Length - 1] = paramaterMulti.RHornotAOD ? 1 : 0;
                    double AOD = CPPDLL.FunCal_GetAOD(heights, extinMieDics[paramaterMulti.CNAOD], CLDmask, RH, paramaterMulti.HKmMinAOD, paramaterMulti.HKmMaxAOD, paramaterMulti.GainValueAOD, DataNumber);
                    lock (dataAOD)
                    {
                        dataAOD.Add(Data.StartDate, (float)AOD);
                    }
                    double aod355 = CPPDLL.FunCal_GetAOD(heights, extinMieDics["E355P"], CLDmask, RH, paramaterMulti.HKmMinAOD, paramaterMulti.HKmMaxAOD, paramaterMulti.GainValueAOD, DataNumber);
                    double aod532 = CPPDLL.FunCal_GetAOD(heights, extinMieDics["E532P"], CLDmask, RH, paramaterMulti.HKmMinAOD, paramaterMulti.HKmMaxAOD, paramaterMulti.GainValueAOD, DataNumber);
                    double aod1064 = CPPDLL.FunCal_GetAOD(heights, extinMieDics["E1064"], CLDmask, RH, paramaterMulti.HKmMinAOD, paramaterMulti.HKmMaxAOD, paramaterMulti.GainValueAOD, DataNumber);
                    lock (AOD355)
                    {
                        AOD355.Add(Data.StartDate, (float)aod355);
                    }
                    lock (AOD532)
                    {
                        AOD532.Add(Data.StartDate, (float)aod532);
                    }
                    lock (AOD1064)
                    {
                        AOD1064.Add(Data.StartDate, (float)aod1064);
                    }

                    //VIS
                    CLDmask[CLDmask.Length - 1] = paramaterMulti.IsVisibilityOutCloud ? 1 : 0;
                    RH[RH.Length - 1] = paramaterMulti.RHornotVIS ? 1 : 0;

                    double VISout = CPPDLL.FunCal_GetVIS(heights, extinMieDics[paramaterMulti.CNVIS], CLDmask, RH, 532.0, paramaterMulti.HKmMinVIS, paramaterMulti.HKmMaxVIS, paramaterMulti.GainValueVIS, DataNumber);
                    lock (dataVisibility)
                    {
                        dataVisibility.Add(Data.StartDate, (float)VISout);
                    }
                    paramaterMulti.PM25RatioA = float.Parse(paramaterMulti.GainValuePM25.Split(',')[0]);
                    paramaterMulti.PM25RatioB = float.Parse(paramaterMulti.GainValuePM25.Split(',')[1]);
                    paramaterMulti.PM25RatioC = float.Parse(paramaterMulti.GainValuePM25.Split(',')[2]);


                    paramaterMulti.PM10RatioA = float.Parse(paramaterMulti.GainValuePM10.Split(',')[0]);
                    paramaterMulti.PM10RatioB = float.Parse(paramaterMulti.GainValuePM10.Split(',')[1]);
                    paramaterMulti.PM10RatioC = float.Parse(paramaterMulti.GainValuePM10.Split(',')[2]);

                    //PM
                    double[] PM25 = new double[DataNumber];
                    double[] PM10 = new double[DataNumber];
                    double[] PMpara25 = new double[] { paramaterMulti.PM25RatioA, paramaterMulti.PM25RatioB, paramaterMulti.PM25RatioC, DataNumber };
                    double[] PMpara10 = new double[] { paramaterMulti.PM10RatioA, paramaterMulti.PM10RatioB, paramaterMulti.PM10RatioC, DataNumber };

                    CLDmask[CLDmask.Length - 1] = paramaterMulti.IsPM25OutCloud ? 1 : 0;
                    RH[RH.Length - 1] = paramaterMulti.RHornotPM25 ? 1 : 0;
                    CPPDLL.FunCal_GetPMData(PM25, extinMieDics[paramaterMulti.CNPM10], CLDmask, RH, PMpara25);

                    CLDmask[CLDmask.Length - 1] = paramaterMulti.IsPM10OutCloud ? 1 : 0;
                    RH[RH.Length - 1] = paramaterMulti.RHornotPM10 ? 1 : 0;
                    CPPDLL.FunCal_GetPMData(PM10, extinMieDics[paramaterMulti.CNPM25], CLDmask, RH, PMpara10);
                    lock (dataPm25Concentration)
                    {
                        dataPm25Concentration.Add(Data.StartDate, Array.ConvertAll(PM25, o => Convert.ToSingle(o)).ToList());
                    }
                    lock (dataPmConcentration)
                    {
                        dataPmConcentration.Add(Data.StartDate, Array.ConvertAll(PM10, o => Convert.ToSingle(o)).ToList());
                    }
                    #endregion
                    //LineDraw（绘图端线图平滑，可参考PBL AOD VIS等）也可现不使用
                    //CPPDLL.FunCal_DrawLine(PBL, PBL, HeightInverval, DataNumber);
                    extinMieDics.Clear();

                    //平移
                    if(paramaterMulti.FigFix > 0)
					{
                        FigFix(RCS355, paramaterMulti.FigFix);
                        FigFix(RCS355S, paramaterMulti.FigFix);
                        FigFix(RCS532, paramaterMulti.FigFix);
                        FigFix(RCS532S, paramaterMulti.FigFix);
                        FigFix(RCS386, paramaterMulti.FigFix);
                        FigFix(RCS407, paramaterMulti.FigFix);
                        FigFix(RCS607, paramaterMulti.FigFix);
                        FigFix(RCS1064, paramaterMulti.FigFix);
                        FigFix(depol355, paramaterMulti.FigFix);
                        FigFix(depol532, paramaterMulti.FigFix);
                        FigFix(ext355_mi, paramaterMulti.FigFix);
                        FigFix(dataExtinc532, paramaterMulti.FigFix);
                        FigFix(ext1064_mi, paramaterMulti.FigFix);
                        FigFix(bsc355_mi, paramaterMulti.FigFix);
                        FigFix(bsc532_mi, paramaterMulti.FigFix);
                        FigFix(bsc1064_mi, paramaterMulti.FigFix);
                        FigFix(WVMR, paramaterMulti.FigFix);
                        FigFix(dataPm25Concentration, paramaterMulti.FigFix);
                        FigFix(dataPmConcentration, paramaterMulti.FigFix);
                    }


                    //LogHelper.Debug($"{Path.GetFileName(filename)}解析完成！");
                }
            }
            catch (Exception ex)
            {
                //LogHelper.Error(ex.Message);
                //return false;
            }
        }

        private void FigFix<T>(Dictionary<DateTime,List<T>> data,int figFix)
        {
            for (int i = 0; i < data.Count; i++)
            {
                var temp = data[FileDates[i]].ToArray();
                for (int j = 0; j < figFix; j++)
                {
                    temp[j] = temp[j + figFix];
                }          
                data[FileDates[i]] = temp.ToList();
            }
        }

        public override void ClearCache()
        {
            if (ext355_mi != null) ext355_mi.Clear();
            if (ext355_miV2 != null) ext355_miV2.Clear();
            if (ext532_miV2 != null) ext532_miV2.Clear();
            if (ext1064_miV2 != null) ext1064_miV2.Clear();
            //if (ext532_mi != null) ext532_mi.Clear();
            if (ext1064_mi != null) ext1064_mi.Clear();
            if (bsc355_mi != null) bsc355_mi.Clear();
            if (bsc532_mi != null) bsc532_mi.Clear();
            if (bsc1064_mi != null) bsc1064_mi.Clear();
            if (depol355 != null) depol355.Clear();
            if (depol532 != null) depol532.Clear();
            if (ext355_raman != null) ext355_raman.Clear();
            if (ext532_raman != null) ext532_raman.Clear();
            if (bsc355_raman != null) bsc355_raman.Clear();
            if (bsc532_raman != null) bsc532_raman.Clear();
            if (LR355 != null) LR355.Clear();
            if (LR532 != null) LR532.Clear();
            if (WVMR != null) WVMR.Clear();
            if (Asd != null) Asd.Clear();
            if (RCS355 != null) RCS355.Clear();
            if (RCS532 != null) RCS532.Clear();
            if (RCS1064 != null) RCS1064.Clear();
            if (RCS355S != null) RCS355S.Clear();
            if (RCS532S != null) RCS532S.Clear();
            if (RCS386 != null) RCS386.Clear();
            if (RCS407 != null) RCS407.Clear();
            if (RCS607 != null) RCS607.Clear();
            if (AOD355 != null) AOD355.Clear(); 
            if (AOD532 != null) AOD532.Clear();
            if (AOD1064 != null) AOD1064.Clear();

            if (OriginalSingals != null) OriginalSingals.Clear();
            base.ClearCache();
            if (dataPollution != null) dataPollution.Clear();
            dataPollution = null;
        }


        public override void AnalysisPBL()
        {

            if (dataEcho1.Count > 1)
            {
                Dictionary<DateTime, List<float>> pbl = GETPBLAPPLY(dataEcho1);
                pbl = pbl.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
                PBL.Clear();
                foreach (var date in pbl.Keys)
                {
                    PBL.Add(date, pbl[date][0]);
                }
            }
            else
            {
                //单条实时数据出边界层，需要从数据库获取前3个小时的数据进行计算
                //Dictionary<DateTime, List<float>> prrchPBL = DataManager.GetInstance(LIDARTYPE.MPL).GetSingleProductByPeriod(FileDates.First().AddHours(-3), FileDates.First());
                //prrchPBL.Add(dataEcho1.First().Key, dataEcho1.First().Value);
                //Dictionary<DateTime, List<float>> pbl = GETPBLAPPLY(prrchPBL);
                //PBL.Add(pbl.Last().Key, pbl.Last().Value[0]);
            }
        }

        public override void Sort()
        {
            base.Sort();
            Asd = Asd.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext355_mi = ext355_mi.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext355_miV2 = ext355_miV2.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext532_miV2 = ext532_miV2.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext1064_miV2 = ext1064_miV2.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            //ext532_mi.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext1064_mi = ext1064_mi.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            bsc355_mi = bsc355_mi.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            bsc532_mi = bsc532_mi.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            bsc1064_mi = bsc1064_mi.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            bsc355_raman = bsc355_raman.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            bsc532_raman = bsc532_raman.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            depol355 = depol355.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            depol532 = depol532.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext355_raman = ext355_raman.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            ext532_raman = ext532_raman.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            LR355 = LR355.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            LR532 = LR532.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            WVMR = WVMR.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS355 = RCS355.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS532 = RCS532.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS1064 = RCS1064.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS355S = RCS355S.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS532S = RCS532S.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS386 = RCS386.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS407 = RCS407.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            RCS607 = RCS607.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value); 
            AOD355 = AOD355.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value); 
            AOD532 = AOD532.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            AOD1064 = AOD1064.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
        }

        public override async Task DataSmoothAsync()
        {
            Task[] smoothTasks = new Task[]
           {
                Task.Factory.StartNew(() => { base.DataSmooth(); }),
                Task.Factory.StartNew(() =>
                {
                    if (ext355_mi.Count >= 3)
                        ext355_mi = SmoothData(ext355_mi);
                    if (ext355_miV2.Count >= 3)
                        ext355_miV2 = SmoothData(ext355_miV2);
                    if (ext532_miV2.Count >= 3)
                        ext532_miV2 = SmoothData(ext532_miV2);
                    if (ext1064_miV2.Count >= 3)
                        ext1064_miV2 = SmoothData(ext1064_miV2);
                }),
                Task.Factory.StartNew(() =>
                {
                    if (bsc355_mi.Count >= 3)
                        bsc355_mi = SmoothData(bsc355_mi);
                    if (bsc532_mi.Count >= 3)
                        bsc532_mi = SmoothData(bsc532_mi);
                    if (bsc1064_mi.Count >= 3)
                        bsc1064_mi = SmoothData(bsc1064_mi);
                }),
                Task.Factory.StartNew(() =>
                {
                    if (depol355.Count >= 3)
                        depol355 = SmoothData(depol355);
                    if (depol532.Count >= 3)
                        depol532 = SmoothData(depol532);
                    if (ext355_raman.Count >= 3)
                        ext355_raman = SmoothData(ext355_raman);
                    if (ext532_raman.Count >= 3)
                        ext532_raman = SmoothData(ext532_raman);
                }),
                Task.Factory.StartNew(() =>
                {
                    if (bsc355_raman.Count >= 3)
                        bsc355_raman = SmoothData(bsc355_raman);
                    if (bsc532_raman.Count >= 3)
                        bsc532_raman = SmoothData(bsc532_raman);
                    if (LR355.Count >= 3)
                        LR355 = SmoothData(LR355);
                    if (LR532.Count >= 3)
                        LR532 = SmoothData(LR532);
                }),
                Task.Factory.StartNew(() =>
                {
                    if (WVMR.Count >= 3)
                        WVMR = SmoothData(WVMR);
                    if (RCS355.Count >= 3)
                        RCS355 = SmoothData(RCS355);
                    if (RCS532.Count >= 3)
                        RCS532 = SmoothData(RCS532);
                    if (RCS1064.Count >= 3)
                        RCS1064 = SmoothData(RCS1064);
                }),
                Task.Factory.StartNew(() =>
                {
                    if (RCS355S.Count >= 3)
                        RCS355S = SmoothData(RCS355S);
                    if (RCS532S.Count >= 3)
                        RCS532S = SmoothData(RCS532S);
                    if (RCS386.Count >= 3)
                        RCS386 = SmoothData(RCS386);
                    if (RCS407.Count >= 3)
                        RCS407 = SmoothData(RCS407);
                    if (RCS607.Count >= 3)
                        RCS607 = SmoothData(RCS607);
                }),
           };

            await Task.WhenAll(smoothTasks);

            if (isTest)
                DrawPBL();
        }
		public override void DataSmooth()
        {
            base.DataSmooth();
            if (ext355_mi.Count >= 3)
                ext355_mi = SmoothData(ext355_mi);
            if (ext355_miV2.Count >= 3)
                ext355_miV2 = SmoothData(ext355_miV2);
            if (ext532_miV2.Count >= 3)
                ext532_miV2 = SmoothData(ext532_miV2);
            if (ext1064_miV2.Count >= 3)
                ext1064_miV2 = SmoothData(ext1064_miV2);

            if (bsc355_mi.Count >= 3)
                bsc355_mi = SmoothData(bsc355_mi);
            if (bsc532_mi.Count >= 3)
                bsc532_mi = SmoothData(bsc532_mi);
            if (bsc1064_mi.Count >= 3)
                bsc1064_mi = SmoothData(bsc1064_mi);

            if (depol355.Count >= 3)
                depol355 = SmoothData(depol355);
            if (depol532.Count >= 3)
                depol532 = SmoothData(depol532);
            if (ext355_raman.Count >= 3)
                ext355_raman = SmoothData(ext355_raman);
            if (ext532_raman.Count >= 3)
                ext532_raman = SmoothData(ext532_raman);

            if (bsc355_raman.Count >= 3)
                bsc355_raman = SmoothData(bsc355_raman);
            if (bsc532_raman.Count >= 3)
                bsc532_raman = SmoothData(bsc532_raman);
            if (LR355.Count >= 3)
                LR355 = SmoothData(LR355);
            if (LR532.Count >= 3)
                LR532 = SmoothData(LR532);

            if (WVMR.Count >= 3)
                WVMR = SmoothData(WVMR);
            if (RCS355.Count >= 3)
                RCS355 = SmoothData(RCS355);
            if (RCS532.Count >= 3)
                RCS532 = SmoothData(RCS532);
            if (RCS1064.Count >= 3)
                RCS1064 = SmoothData(RCS1064);
            if (RCS386.Count >= 3)
                RCS386 = SmoothData(RCS386);
            if (RCS407.Count >= 3)
                RCS407 = SmoothData(RCS407);
            if (RCS607.Count >= 3)
                RCS607 = SmoothData(RCS607);
            //if (Asd.Count >= 3)
            //    Asd = SmoothData(Asd);

            if (isTest)
                DrawPBL();
        }

        /// <summary>
        /// PBL绘图处理项目
        /// </summary>
        /// <returns></returns>
        public void DrawPBL()
        {
            if (PBL.Count > 0)
            {
                double[] pbl = new double[PBL.Count];
                pbl = PBL.Select(o => Convert.ToDouble(o.Value)).ToArray();
                double[] pblNew = new double[pbl.Length];
                CPPDLL.FunCal_DrawPBL(pblNew, pbl, HeightInverval / 1000.0f, pbl.Length);
                for (int j = 0; j < PBL.Count; j++)
                {
                    PBL[FileDates[j]] = (float)pblNew[j];
                }
            }
        }
    }
}
