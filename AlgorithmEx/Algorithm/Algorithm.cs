using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;


namespace AlgorithmEx.Model
{
    [Serializable]
    [RadarType(LIDARTYPE.AGHJ)]
    public class Algorithm : AlgorithmBase
    {
        public Algorithm() : base()
        {

        }
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public override void DataAnalsis(string filename)
        {

            if (string.IsNullOrEmpty(filename)) return;
            if (!File.Exists(filename)) return;
            Thread.Sleep(50);
            //LogHelper.Debug($"开始解析文件{filename}");
            //LogHelper.Debug($"paramaters_mpl-AODEndLimit:{paramaters_mpl.AODEndLimit}");
            try
            {
                var paramaters_mpl = paramaters as ParamaterAGHJ;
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
                //paramaters_mplBase paramaters_mpl = paramaters_mplBase.GetInstance(LidarType);

                OriginalDataBase Data;
                bool isGenerationLidar = false;//是否一代微脉冲雷达
                if (LidarType == LIDARTYPE.AGHJ)
                {
                    if (ScanModel == SCAN_MODE.V_VEHICLE)
                        Data = new OriginalDataAGHJ(filename, 2001);
                    else
                        Data = new OriginalDataAGHJ(filename);
                }
                else// if (LidarType == LIDARTYPE.MPL|| LidarType == LIDARTYPE.VIS)
                {
                    if (filename.ToLower().EndsWith(".bin"))
                        Data = new OrigionalDataStandard(filename);
                    else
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
                    
                }


                //LogHelper.Debug($"解析二进制文件完成!");
                NorthAngle = (int)Data.CompassAngle;
                int DataNumber = Data.ChannelInfo[0].data.Count();
                float PluseNumber = Data.ChannelInfo[0].ShotsNum>0? Data.ChannelInfo[0].ShotsNum:10000;
                FileDates.Add(Data.StartDate);
                lock (GPS_Points)
                {
                    GPS_Points.Add(Data.StartDate, new PointF(Data.Longitude, Data.Latitude));
                }
                SiteName = Data.SiteName;
                lock (H_Angles)
                {
                    H_Angles.Add(Data.StartDate, Data.HoriAngle);
                }
                lock (V_Angles)
                {
                    V_Angles.Add(Data.StartDate, Data.VertAngle);
                }
                if (LidarType == LIDARTYPE.MPL)
                {

                    foreach (var channel in Data.ChannelInfo)
                    {
                        string waveType = channel.WaveLength.ToString() + channel.WaveType;
                        waveType = waveType.ToLower();
                        //bool isActive = channel.Active > 0 ? true : false;
                        //if (!isActive) continue;

                        if (waveType.Contains("p"))
                        {
                            lock (Origional532P)
                            {
                                Origional532P.Add(Data.StartDate, channel.data);
                            }
                        }

                        else if (waveType.Contains("s"))
                        {
                            lock (Origional532S)
                            {
                                Origional532S.Add(Data.StartDate, channel.data);
                            }
                        }

                        else if (waveType.Contains("min"))
                        {
                            lock (Origional532Min)
                            {
                                Origional532Min.Add(Data.StartDate, channel.data);
                            }
                        }

                        else if (waveType.Contains("n"))
                        {
                            lock (Origional532N)
                            {
                                Origional532N.Add(Data.StartDate, channel.data);
                            }
                        }
                    }
                }
                //else if (LidarType == LIDARTYPE.VIS)
                //{

                //    foreach (var channel in Data.ChannelInfo)
                //    {
                //        string waveType = channel.WaveLength.ToString() + channel.WaveType;
                //        waveType = waveType.ToLower();
                //        bool isActive = channel.Active > 0 ? true : false;
                //        if (waveType == "1064p")
                //            Origional532P.Add(Data.StartDate, channel.data);
                //        else if (waveType == "1064s")
                //            Origional532S.Add(Data.StartDate, channel.data);
                //        else if (waveType == "1064min")
                //            Origional532Min.Add(Data.StartDate, channel.data);
                //        else if (waveType == "1064n")
                //            Origional532N.Add(Data.StartDate, channel.data);
                //    }
                //}
                //lock (Origional532P)
                //{
                //    Origional532P.Add(Data.StartDate, Data.ChannelInfo[1].data);
                //}
                //lock (Origional532S)
                //{
                //    Origional532S.Add(Data.StartDate, Data.ChannelInfo[2].data);
                //}
                //lock (Origional532Min)
                //{
                //    Origional532Min.Add(Data.StartDate, Data.ChannelInfo[3].data);
                //}
                //lock (Origional532N)
                //{
                //    Origional532N.Add(Data.StartDate, Data.ChannelInfo[0].data);
                //}

                else
                {
                    lock (Origional532P)
                    {
                        Origional532P.Add(Data.StartDate, Data.ChannelInfo[0].data);
                    }
                    lock (Origional532S)
                    {
                        Origional532S.Add(Data.StartDate, Data.ChannelInfo[2].data);
                    }
                }
                //输出回波信号，PRR
                float[] outPRRArrayP = new float[DataNumber];//回波532P
                float[] outPRRArrayS = new float[DataNumber];//回波532S

                //信噪比
                float[] outSnrP = new float[DataNumber];
                float[] outSnrS = new float[DataNumber];

                HeightInverval = Data.ChannelInfo[0].SpatialResolution;
                float _heightInverval = HeightInverval / 1000;
                #region 空间分辨率
                lock (dataSpatialResolution)
                {
                    dataSpatialResolution.Add(Data.StartDate, HeightInverval);
                }

                #endregion

                #region 回波信号
                float echoStart, echoEnd;
                if (paramaters_mpl.IsEchoDefault)
                {
                    echoStart = Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_echoStart"));
                    echoEnd = Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_echoEnd"));
                }
                else
                {
                    echoStart = paramaters_mpl.EchoStart;
                    echoEnd = paramaters_mpl.EchoEnd;
                }
                //if (LidarType == LIDARTYPE.VIS)
                //{
                //    double[] orgIn = Origional532P[Data.StartDate].ConvertAll(o => Convert.ToDouble(o)).ToArray();
                //    double[] orgOut = new double[orgIn.Length];
                //    CPPDLL.FindPRROut(orgIn, orgIn.Length, orgOut);
                //    outPRRArrayP = orgOut.Select(o => Convert.ToSingle(o)).ToArray();
                //}
                //else
                //{
                if (LidarType == LIDARTYPE.AGHJ)
                {
                    CPPDLL.GetPRR(Origional532P[Data.StartDate].ToArray(), outPRRArrayP, outSnrP, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, echoStart, echoEnd, false, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
                }
                else
                {
#if ModelS //带振镜的走航
                    CPPDLL.GetPRR(Origional532N[Data.StartDate].ToArray(), outPRRArrayP, outSnrP, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, echoStart, echoEnd, false, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
#endif
#if !ModelS
                    CPPDLL.GetPRR(Origional532P[Data.StartDate].ToArray(), outPRRArrayP, outSnrP, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, echoStart, echoEnd, false, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
#endif

                }
                // }



                CPPDLL.GetPRR(Origional532S[Data.StartDate].ToArray(), outPRRArrayS, outSnrS, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, echoStart, echoEnd, false, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);//退偏通道的数据输出

                #region 边界层
                //float[] outArraypbl = CPPDLL.GPRR(inArray1);
                //datachopbl.Add(Data.StartDate, outArraypbl.ToList<float>());
                #endregion
                lock (dataEcho1)
                {
                    dataEcho1.Add(Data.StartDate, outPRRArrayP.ToList<float>());
                }
                lock (dataEcho2)
                {
                    dataEcho2.Add(Data.StartDate, outPRRArrayS.ToList<float>());
                }
                lock (dataSnrP)
                {
                    dataSnrP.Add(Data.StartDate, outSnrP.ToList<float>());
                }
                lock (dataSnrS)
                {
                    dataSnrS.Add(Data.StartDate, outSnrS.ToList<float>());
                }
                #endregion

                #region 云信息


                const float PRECISION = 0.000001f;
                //for (int i = 0; i < cloudbase.Length; i++)
                //{
                //    if (cloudbase[i] <= PRECISION)
                //        break;
                //    cloudNum += 1;datachopbl
                //}
                //CloudBase.Add(Data.StartDate, cloudbase);
                //CloudPeak.Add(Data.StartDate, cloudpeak);
                //CloudTop.Add(Data.StartDate, cloudtop);
                #endregion

                #region 退偏振比
                float[] outDepolArray = new float[DataNumber];
                float[] outPRR_P2 = new float[DataNumber];
                if (LidarType == LIDARTYPE.MPL || LidarType == LIDARTYPE.VIS)
                {
                    if (!isGenerationLidar&& Origional532N.Count>0)
                    {

                        #region 版本1
                        float[] outSNR_P2 = new float[DataNumber];
                        CPPDLL.GetPRR(Origional532N[Data.StartDate].ToArray(), outPRR_P2, outSNR_P2, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, paramaters_mpl.EchoStart, paramaters_mpl.EchoEnd, false, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
                        #endregion
                        #region 版本2
                        //CPPDLL.GetPRRforDel(Origional532N[Data.StartDate].ToArray(), Origional532P[Data.StartDate].ToArray(), outPRR_P2, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, paramaters_mpl.EchoStart, paramaters_mpl.EchoEnd);
                        #endregion
                        CPPDLL.GetDepolarization(outPRR_P2, outPRRArrayS, outDepolArray, outSnrP, outSnrS, paramaters_mpl.SNRThreshDepol, DataNumber, paramaters_mpl.DepolFactor, paramaters_mpl.Denoising);
                    }
                    else
                    {
                        // 一代 outPRR_P2 换成 outPRRArrayP
                        CPPDLL.GetDepolarization(outPRRArrayP, outPRRArrayS, outDepolArray, outSnrP, outSnrS, paramaters_mpl.SNRThreshDepol, DataNumber, paramaters_mpl.DepolFactor, paramaters_mpl.Denoising);
                    }

                }
                else if (LidarType == LIDARTYPE.AGHJ)
                {
                    //退偏
                    CPPDLL.GetDepolarization(outPRRArrayP, outPRRArrayS, outDepolArray, outSnrP, outSnrS, paramaters_mpl.SNRThreshDepol, outDepolArray.Length, paramaters_mpl.DepolFactor, paramaters_mpl.Denoising);
                }
                lock (dataDepol)
                {
                    dataDepol.Add(Data.StartDate, outDepolArray.Skip(paramaters_mpl.RemovePoint).ToList<float>());
                }
                #endregion

                #region 拼接
                if (paramaters_mpl.SignalSplicing)
                {
                    if (LidarType == LIDARTYPE.MPL || LidarType == LIDARTYPE.VIS)
                    {

                        float[] outPRR_Min = new float[DataNumber];
                        float[] outSNR_Min = new float[DataNumber];
                        CPPDLL.GetPRR(Origional532Min[Data.StartDate].ToArray(), outPRR_Min, outSNR_Min, DataNumber, paramaters_mpl.EmptyDistance, _heightInverval, echoStart, echoEnd, false, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
                        if (!isGenerationLidar)
                        {
#if !ModelS
                            CPPDLL.MakePRRMatched(outPRR_Min, outPRRArrayP, outSNR_Min, _heightInverval, DataNumber);
#endif
                        }
                        else
                        {

                            // 一代 拼接函数不一样 开放是否拼接
                            CPPDLL.GetMatchedPRRdata(outPRR_Min, outPRRArrayP, outPRRArrayP, _heightInverval, DataNumber);
                        }

                    }
                }

                #endregion

                #region 脉冲平均
                for (int i = 0; i < DataNumber; i++)
                {
                    outPRRArrayP[i] = outPRRArrayP[i] / PluseNumber;
                    outPRRArrayS[i] = outPRRArrayS[i] / PluseNumber;
                }
                #endregion
                #region 过渡区校正
                if (paramaters_mpl.OverlapCorrect)
                {

                    CPPDLL.SignalOverlap(outPRRArrayP, base.CorrectionFactor, outPRRArrayP, Math.Min(outPRRArrayP.Length, base.CorrectionFactor.Length));
                    //CPPDLL.SignalOverlap(outPRRArrayS, CorrectionFactor, outPRRArrayS, outPRRArrayS.Length);
                }
                #endregion
                #region PRR平滑
                if (paramaters_mpl.IsSmooth)
                {
                    CPPDLL.MakePRRSmoothed(outPRRArrayP, DataNumber, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
                }
                #endregion
                #region 消光532
                float[] MolExtinc = new float[outPRRArrayP.Length];
                float[] MolSctt = new float[outPRRArrayP.Length];
                float[] Moldensity = new float[outPRRArrayP.Length];
                if (paramaters_mpl.AtmosphericalMethod == "Amend.Atmo.model")
                {
                    //CPPDLL.AtmosphericalModelwithTemPre(MolExtinc, MolSctt, Moldensity, Convert.ToSingle(8 * Math.PI / 3), outPRRArrayP.Length, paramaters_mpl.TemperatureAtmosphericalModelWithTemPre, paramaters_mpl.PressureAtmosphericalModelWithTemPre, paramaters_mpl.RairAtmosphericalModelWithTemPre, paramaters_mpl.GeartAtmosphericalModelWithTemPre, paramaters_mpl.TemgrdAtmosphericalModelWithTemPre, HeightInverval, Data.VertAngle, 532f);
                }
                else if (paramaters_mpl.AtmosphericalMethod == "Atmo.model")
                {
                    CPPDLL.AtmosphericalModel(MolExtinc, MolSctt, Convert.ToSingle(8 * Math.PI / 3), outPRRArrayP.Length, _heightInverval, Data.VertAngle, 532f);
                }
                var refHeight532 = CPPDLL.GetRefHeightkmwithSNRthresh(outPRRArrayP, outSnrP, outPRRArrayP.Length, paramaters_mpl.SNRThreshExtin, _heightInverval);
                if (paramaters_mpl.FixReferHeight)
                    paramaters_mpl.RefHeight532 = refHeight532;

                float[] outExtin532Array = new float[outPRRArrayP.Length];
                float[] cloudbaseEx = new float[20];
                float[] cloudpeakEx = new float[20];
                float[] cloudtopEx = new float[20];
                //计算消光
                //原来计算云的部分隐掉添加如下部分：
                int cloudNumEx = 0;

                float[] ReferHeightOut = new float[2];
                float[] sa = new float[outPRRArrayP.Length];
                for (int lk = 0; lk < sa.Length; lk++)
                {
                    sa[lk] = 50;
                }
                float refdata = paramaters_mpl.SNRThreshExtin;
                if (paramaters_mpl.ExtinAlgorithmType == "Collis")
                {
                    CPPDLL.Extfun_Slope(outPRRArrayP, outExtin532Array, outPRRArrayP.Length, outSnrP, paramaters_mpl.SNRThreshExtin, sa, MolSctt, MolExtinc, cloudbaseEx, cloudtopEx, paramaters_mpl.CloudExtThresh, paramaters_mpl.RefHeight532, _heightInverval, 532f, Data.VertAngle, paramaters_mpl.DenoisingExtin, paramaters_mpl.FixUCloudyExtin);
                }
                else if (paramaters_mpl.ExtinAlgorithmType == "Fernald_iteration")
                {
                    CPPDLL.Extfun_Fernald(outPRRArrayP, outExtin532Array, outPRRArrayP.Length, outSnrP, paramaters_mpl.SNRThreshExtin, sa, MolSctt, MolExtinc, cloudbaseEx, cloudtopEx, paramaters_mpl.CloudExtThresh, paramaters_mpl.RefHeight532, _heightInverval, 532f, Data.VertAngle, paramaters_mpl.DenoisingExtin, paramaters_mpl.FixUCloudyExtin);

                }
                else
                {
                    CPPDLL.Extfun_Integral(outPRRArrayP, outExtin532Array, outPRRArrayP.Length, outSnrP, paramaters_mpl.SNRThreshExtin, sa, MolSctt, MolExtinc, cloudbaseEx, cloudtopEx, paramaters_mpl.CloudExtThresh, paramaters_mpl.RefHeight532, _heightInverval, 532f, Data.VertAngle, paramaters_mpl.DenoisingExtin, paramaters_mpl.FixUCloudyExtin);

                }

                //CPPDLL.GetExtinctionandcloud(outPRRArrayP, outExtin532Array, outPRRArrayP.Length, outSnrP, cloudbaseEx, cloudtopEx, _heightInverval, Rzc, S1, 532.0f, Data.VertAngle, RefHeight532, ReferHeightOut, SNRThresh,Denoising, FixReferHeight, true, Prrtoext);
                #region 信阳消光信号校正
                //string correctstring = File.ReadAllText(string.Format(@"{0}\DLL\correct0.txt", System.Windows.Forms.Application.StartupPath));
                //float[] correct = correctstring.Split(',').Take(2001).Select(o => { return Convert.ToSingle(o); }).ToArray();
                //outExtin532Array=outExtin532Array.Select((o, i) => { return o * correct[i]; }).ToArray();
                #endregion

                //CPPDLL.GetExtinctionandcloud(outPRRArrayS, outExtin532Array, outPRRArrayS.Length, outSnrS, cloudbaseEx, cloudtopEx, _heightInverval, Rzc, S1, 532.0f, Data.VertAngle, RefHeight532, ReferHeightOut, SNRThresh,Denoising, FixReferHeight, true,Prrtoext);


                for (int i = 0; i < cloudtopEx.Length; i++)
                {
                    if (cloudtopEx[i] <= PRECISION)
                        break;
                    cloudNumEx += 1;
                }
                lock (CloudBase)
                {
                    CloudBase.Add(Data.StartDate, cloudbaseEx[0]);
                }
                lock (CloudPeak)
                {
                    CloudPeak.Add(Data.StartDate, cloudpeakEx[0]);
                }
                lock (CloudTop)
                {
                    CloudTop.Add(Data.StartDate, cloudtopEx[0]);

                }
                lock (dataExtinc532)
                {

                    dataExtinc532.Add(Data.StartDate, outExtin532Array.Skip(paramaters_mpl.RemovePoint).Select((o) => { return o * paramaters_mpl.ExtinCOE + paramaters_mpl.ExtinCOE2; }).ToList());


                }

                #endregion
                //if (LidarType == LIDARTYPE.VIS)
                //{
                //    #region 区域能见度算法
                //    double[] outVisArray = new double[outPRRArrayP.Length];
                //    CPPDLL.FindVisArray(Array.ConvertAll(outExtin532Array, o => Convert.ToDouble(o)), outVisArray, outVisArray.Length, paramaters_mpl.EyeThresh, 1064f, paramaters_mpl.GainValue, paramaters_mpl.Mode, 60);
                //    lock (dataVisibilities)
                //    {
                //        //消光增加B参数
                //        dataVisibilities.Add(Data.StartDate, Array.ConvertAll(outVisArray, o => Convert.ToSingle(o)).ToList());
                //    }
                //    #endregion
                //}

                #region 后向散射系数 消光值除50
                //dataReflectExtion532.Add(Data.StartDate, outExtin532Array.Select(o => { return o * 0.02f; }).ToList());
                #endregion

                #region 颗粒物质量浓度时空分布
                float[] outPmConcentration = new float[outExtin532Array.Length];
                float[] outPm25Concentration = new float[outExtin532Array.Length];

                CPPDLL.GetPM(outExtin532Array, outPmConcentration, outExtin532Array.Length, paramaters_mpl.PM10RatioA, paramaters_mpl.PM10RatioB, paramaters_mpl.PM10RatioC, cloudbaseEx, cloudtopEx, cloudNumEx, _heightInverval, paramaters_mpl.IsPM10OutCloud);
                CPPDLL.GetPM(outExtin532Array, outPm25Concentration, outExtin532Array.Length, paramaters_mpl.PM25RatioA, paramaters_mpl.PM25RatioB, paramaters_mpl.PM25RatioC, cloudbaseEx, cloudtopEx, cloudNumEx, _heightInverval, paramaters_mpl.IsPM25OutCloud);
                //CPPDLL.GetPM(outExtin532Array, outPmConcentration, outExtin532Array.Length, PmFA, PmFB, cloudbaseEx, cloudtopEx, cloudNumEx, _heightInverval, false);
                //CPPDLL.GetPM(outExtin532Array, outPm25Concentration, outExtin532Array.Length, PmFA25, PmFB25, cloudbaseEx, cloudtopEx, cloudNumEx, _heightInverval, false);
                lock (dataPmConcentration)
                {
                    dataPmConcentration.Add(Data.StartDate, outPmConcentration.Skip(paramaters_mpl.RemovePoint).Select((o) => { return o * paramaters_mpl.PM10COE; }).ToList());
                }
                lock (dataPm25Concentration)
                {
                    dataPm25Concentration.Add(Data.StartDate, outPm25Concentration.Skip(paramaters_mpl.RemovePoint).Select((o) => { return o * paramaters_mpl.PM25COE; }).ToList());
                }
                #endregion

                #region
                //float[] outPm25Concentration = new float[outExtin532Array.Length];
                ////计算PM2.5
                ////PmFA=40, PmFB=16
                //CPPDLL.GetPM10(outExtin532Array, outPm25Concentration, outExtin532Array.Length, 40f, 16f);
                //dataPm25Concentration.Add(Data.StartDate, outPm25Concentration.Select(o => o * 1.5f).ToList());
                #endregion
                #region 能见度
                float visStart, visEnd;
                if (paramaters_mpl.IsVisibilityDefault)
                {
                    visStart = Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_visibilityStartH"));
                    visEnd = Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_visibilityEndH"));
                }
                else
                {
                    visStart = paramaters_mpl.VisibilityStartH;
                    visEnd = paramaters_mpl.VisibilityEndH;
                }
                float visibilityValue = CPPDLL.GetVisibility(outExtin532Array, _heightInverval, outExtin532Array.Length, visStart, visEnd, cloudbaseEx, cloudtopEx, cloudNumEx, paramaters_mpl.IsVisibilityOutCloud);
                lock (dataVisibility)
                {
                    dataVisibility.Add(Data.StartDate, visibilityValue);
                }


                #endregion

                #region 光学厚度
                float aodStart, aodEnd;
                if (paramaters_mpl.IsAODDefault)
                {
                    aodStart = Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_aodStartLimit"));
                    aodEnd = Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_aodEndLimit"));
                }
                else
                {
                    aodStart = paramaters_mpl.AODStartLimit;
                    aodEnd = paramaters_mpl.AODEndLimit;
                }
                float aod = CPPDLL.GetOpticalDepth(outExtin532Array, outSnrP, _heightInverval, aodStart, aodEnd, cloudbaseEx, cloudtopEx, cloudNumEx, paramaters_mpl.IsAODOutCloud);
                lock (dataAOD)
                {
                    dataAOD.Add(Data.StartDate, aod);
                }

                #endregion

                #region 边界层
                //边界层接口存在内存泄漏 2023/8/3
                double pblvalue = CPPDLL.FindPBL(dataEcho1[Data.StartDate].Select(o => (double)o).ToArray(), dataEcho1[Data.StartDate].Count, 500);
                ////double pblvalue = CPPDLL.FindPBL(outPRR_P2.Select(o => (double)o).ToArray(), dataEcho1[Data.StartDate].Count, 500);
                float PBLhight = Convert.ToSingle(pblvalue) * _heightInverval;

                if (PBLhight > 0)
                {
                    PBL.Add(Data.StartDate, PBLhight);
                }
                else
                {
                    PBL.Add(Data.StartDate, 0);
                }
                #endregion

                #region 特征值
                //取消光400个点的均值
                //Feature.Add(Data.StartDate,outExtin532Array.Take(400).Sum()/400);
                Feature.Add(Data.StartDate, refHeight532);
                #endregion
                //FillData(Data.StartDate, FileMovePath, Data.IsPcolorDataExist, Data.IsPgraphDataExist);
                //RemoveItem(Data.StartDate);
                //Data.Dispose();
                //LogHelper.Debug($"解析完成！");
            }
            catch (Exception ex)
            {
                //LogHelper.Error(ex.Message);
                //return false;
                //throw ex;
            }
        }

        public override void ClearCache()
        {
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
                    PBL.Add(date, pbl[date].Last());
                }
                pbl.Clear();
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
    }
}
