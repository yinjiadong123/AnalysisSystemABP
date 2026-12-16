
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    [Serializable]
    [RadarType(LIDARTYPE.VIS)]
    public class AlgorithmVIS : AlgorithmBase
    {
        public override void AnalysisPBL()
        {
            //throw new NotImplementedException();
        }

        public override void SetOverlap(double[] overlap)
        {
            this.overlap = overlap;
            this.overlap2 = overlap;
        }
        private double[] overlap;
        private double[] overlap2;
        public AlgorithmVIS() : base()
        {
            this.LidarType = LIDARTYPE.VIS;

        }
        //        数据产品
        //RCS(距离平方校正信号)，对应原来的PRR；
        //SNR(信噪比)；
        //EXT(消光系数)；
        //VIS（区域能见度）;

        //原数据产品 退偏、PM10、PM2.5 删掉
        [System.Runtime.ExceptionServices.HandleProcessCorruptedStateExceptions]
        public override void DataAnalsis(string filename)
        {
            if (string.IsNullOrEmpty(filename)) return;
            if (!File.Exists(filename)) return;
            Thread.Sleep(50);
            try
            {
                var paramaters_vis = paramaters as ParamaterVIS;
                //if (filename.Contains("H_SCAN"))
                //    ScanModel = SCAN_MODE.H_SCAN;
                //else if (filename.Contains("V_SCAN"))
                //    ScanModel = SCAN_MODE.V_SCAN;
                ////else if (filename.Contains("T_STILL"))
                ////    ScanModel = SCAN_MODE.T_STILL;
                //else if (filename.Contains("VEHICLE"))
                //    ScanModel = SCAN_MODE.V_VEHICLE;
                //else
                //    ScanModel = SCAN_MODE.STILL;
                OriginalDataBase Data;
                if (!filename.ToLower().EndsWith(".bin"))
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
                    Data = new OriginalDataMPL(filename);
                    //DetectMode=
                }
                else
                {
                    Data = new OrigionalDataStandard(filename);
                    if (Data.DetectMode == 0)
                        ScanModel = SCAN_MODE.STILL;
                    else if (Data.DetectMode == 1)
                        ScanModel = SCAN_MODE.V_SCAN;
                    else if (Data.DetectMode == 2)
                        ScanModel = SCAN_MODE.H_SCAN;
                }


                if (Data.Longitude < Data.Latitude)
                {
                    //经纬度互换
                    Data.Longitude = Data.Latitude - Data.Longitude;
                    Data.Latitude = Data.Latitude - Data.Longitude;
                    Data.Longitude = Data.Latitude + Data.Longitude;
                }
                if (ScanModel == SCAN_MODE.STILL)
                {
                    PROCESSID = "0000000000";
                }
                else
                {
                    PROCESSID = Data.ProcessId.ToString();
                }
                Sealevel = Data.SeaLevel;
                NorthAngle = (int)Data.CompassAngle;
                int out_parm_len = Data.ChannelInfo[0].data.Count();
                //float PluseNumber = Data.ChannelInfo[0].ShotsNum;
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
                SetOverlap(out_parm_len);

                if (out_parm_len > overlap.Length)
                {
                    out_parm_len = overlap.Length;
                    Array.ForEach(Data.ChannelInfo, c => c.data = c.data.Take(out_parm_len).ToList());
                    //throw new Exception($"原始数据点数不能超过{overlap.Length}！");
                }
                else if (out_parm_len < overlap.Length)
                {
                    overlap = overlap.Take(out_parm_len).ToArray();
                }



                int index = 0;
                foreach (var channel in Data.ChannelInfo)
                {
                    string waveType = channel.WaveLength.ToString() + channel.WaveType;
                    waveType = waveType.ToLower();
                    bool isActive = channel.Active > 0 ? true : false;
                    //if (!isActive) continue;
                    if (waveType.Contains("p"))
                    {
                        if (!Origional532P.ContainsKey(Data.StartDate))
                        {
                            Origional532P.Add(Data.StartDate, channel.data);
                        }
                    }
                    else if (waveType.Contains("s"))
                    {
                        if (!Origional532S.ContainsKey(Data.StartDate))
                        {
                            Origional532S.Add(Data.StartDate, channel.data);
                        }
                    }
                    else if (waveType.Contains("min"))
                    {
                        if (!Origional532Min.ContainsKey(Data.StartDate))
                        {
                            Origional532Min.Add(Data.StartDate, channel.data);
                        }
                    }

                    else if (waveType.Contains("n"))
                    {
                        if (!Origional532N.ContainsKey(Data.StartDate))
                        {
                            Origional532N.Add(Data.StartDate, channel.data);
                        }
                    }
                    else
                    {
                        if (index == 0)
                        {
                            if (!Origional532P.ContainsKey(Data.StartDate))
                            {
                                Origional532P.Add(Data.StartDate, channel.data);
                            }
                        }
                        else if (index == 1)
                        {
                            if (!Origional532S.ContainsKey(Data.StartDate))
                            {
                                Origional532S.Add(Data.StartDate, Data.ChannelInfo[1].data);
                            }
                        }
                        else if (index == 2)
                        {
                            if (!Origional532Min.ContainsKey(Data.StartDate))
                            {
                                Origional532Min.Add(Data.StartDate, Data.ChannelInfo[2].data);
                            }

                        }
                        else if (index == 3)
                        {
                            if (!Origional532N.ContainsKey(Data.StartDate))
                            {
                                Origional532N.Add(Data.StartDate, Data.ChannelInfo[3].data);
                            }
                        }
                    }
                    index++;
                }

                //输出回波信号，PRR
                double[] outSNR = new double[out_parm_len];
                float[] outSNR_P = new float[out_parm_len];
                float[] outSNR_S = new float[out_parm_len];
                double[] outVis = new double[out_parm_len];
                double[] outExtin = new double[out_parm_len];
                float[] outDepolArray = new float[out_parm_len];
                double[] outRCS = new double[out_parm_len];
                float[] outPRRArrayP = new float[out_parm_len];
                float[] outPRRArrayS = new float[out_parm_len];
                HeightInverval = Data.ChannelInfo[0].SpatialResolution;
                float _heightInverval = HeightInverval / 1000;
                #region 空间分辨率
                lock (dataSpatialResolution)
                {
                    dataSpatialResolution.Add(Data.StartDate, HeightInverval);
                }

                #endregion
                double[] heightArray = new double[out_parm_len];
                for (int i = 0; i < out_parm_len; i++)
                {
                    heightArray[i] = _heightInverval * i;
                }
                var visParamaterArray = GetVisParamaterArray(out_parm_len, _heightInverval, Data.VertAngle, (double)Data.ChannelInfo[(paramaters as ParamaterVIS).HChannelIndex].ShotsNum, false, 0);
                //new double[] {0,ParamaterO3.ExtRefHeight, ParamaterO3.ExtDenoise, ParamaterO3.OzoneOnWave, ParamaterO3.OzoneOffWave, ParamaterO3.ExtWaveLength, ParamaterO3.OzoneGain, ParamaterO3.CorrectDistance, ParamaterO3.ExtDenoise, ParamaterO3.OzoneDenoise, ParamaterO3.ExtLidarRate};

                try
                {

                    //CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, Origional532S[Data.StartDate].Select((o)=> { return (double)o; }).ToArray(),  heightArray, visParamaterArray,overlap);
                    #region 能见度产业化调用接口
                    CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, Data.ChannelInfo[(paramaters as ParamaterVIS).HChannelIndex].data.Select((o) => { return (double)o; }).ToArray(), Data.ChannelInfo[(paramaters as ParamaterVIS).LChannelIndex].data.Select((o) => { return (double)o; }).ToArray(), heightArray, visParamaterArray, overlap, overlap2);
                    #endregion

                    #region 海雾雷达专项调用接口 
                    //CPPDLL.Fun_VISCal2(outVis, outExtin, outRCS, outSNR, Data.ChannelInfo[(paramaters as ParamaterVIS).HChannelIndex].data.Select((o) => { return (double)o; }).ToArray(),  heightArray, visParamaterArray,overlap);
                    #endregion
                    //CPPDLL._Fun_GetVISpro(Origional532N[Data.StartDate].Select((o) => { return (double)o; }).ToArray(), heightArray,  overlap,visParamaterArray, outVis, outExtin, outRCS, outSNR);

                    lock (dataEcho1)
                    {
                        dataEcho1.Add(Data.StartDate, Array.ConvertAll(outRCS, o => Convert.ToSingle(o)).Skip(paramaters_vis.RemovePoint).ToList());
                    }
                    lock (dataSnrP)
                    {
                        dataSnrP.Add(Data.StartDate, Array.ConvertAll(outSNR, o => Convert.ToSingle(o)).Skip(paramaters_vis.RemovePoint).ToList());
                    }
                    lock (dataExtinc532)
                    {
                        dataExtinc532.Add(Data.StartDate, Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).Skip(paramaters_vis.RemovePoint).ToList());
                    }
                    lock (dataVisibilities)
                    {
                        dataVisibilities.Add(Data.StartDate, Array.ConvertAll(outVis, o => Convert.ToSingle(o)).Skip(paramaters_vis.RemovePoint).ToList());
                    }
                    //lock (Feature)
                    //{
                    //    Feature.Add(Data.StartDate, (float)outVis.Take(2000).Where(o => !double.IsNaN(o)).Average());
                    //}
                   
                    #region 颗粒物浓度算法
                    float[] outPmConcentration = new float[outExtin.Length];
                    float[] outPm25Concentration = new float[outExtin.Length];

                    CPPDLL.GetPM(Array.ConvertAll(outExtin, o => (float)o), outPmConcentration, outExtin.Length, paramaters_vis.PM10RatioA, paramaters_vis.PM10RatioB, paramaters_vis.PM10RatioC, new float[0], new float[0], 0, _heightInverval, false);
                    CPPDLL.GetPM(Array.ConvertAll(outExtin, o => (float)o), outPm25Concentration, outExtin.Length, paramaters_vis.PM25RatioA, paramaters_vis.PM25RatioB, paramaters_vis.PM25RatioC, new float[0], new float[0], 0, _heightInverval, false);
                    //CPPDLL.GetPM(outExtin532Array, outPmConcentration, outExtin532Array.Length, PmFA, PmFB, cloudbaseEx, cloudtopEx, cloudNumEx, _heightInverval, false);
                    //CPPDLL.GetPM(outExtin532Array, outPm25Concentration, outExtin532Array.Length, PmFA25, PmFB25, cloudbaseEx, cloudtopEx, cloudNumEx, _heightInverval, false);
                    lock (dataPmConcentration)
                    {
                        dataPmConcentration.Add(Data.StartDate, outPmConcentration.Skip(paramaters_vis.RemovePoint).Select((o) => { return o * paramaters_vis.PM10COE; }).ToList());
                    }
                    lock (dataPm25Concentration)
                    {
                        dataPm25Concentration.Add(Data.StartDate, outPm25Concentration.Skip(paramaters_vis.RemovePoint).Select((o) => { return o * paramaters_vis.PM25COE; }).ToList());
                    }
                    #endregion
                    //Data.Dispose();
                }
                catch (Exception e)
                {
                    throw new Exception($"目录：{AppDomain.CurrentDomain.BaseDirectory}--Fun_VISCal参数visParamaterArray：{string.Join(",", visParamaterArray.Take(40))}-overlap:{overlap?.Length}-overlap2:{overlap2?.Length}", e);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"文件{filename}解析错误！{ex.Message}", ex);
                //LogHelper.Error(ex.StackTrace);
            }
        }

        /// <summary>
        /// 配置overlap参数
        /// </summary>
        /// <param name="datalen"></param>
        private void SetOverlap(int datalen)
        {
            if (overlap == null)
            {
                if (File.Exists($"{AppDomain.CurrentDomain.BaseDirectory}\\Overlap.txt"))
                {
                    try
                    {
                        overlap = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}\\Overlap.txt").Split(new string[] { ",", " ", "\t" }, StringSplitOptions.RemoveEmptyEntries).Take(datalen).Select((o) => { return Convert.ToDouble(o); }).ToArray();

                    }
                    catch
                    {
                        overlap = new double[datalen];
                        overlap = overlap.Select(o => 1d).ToArray();
                    }
                }
                else
                {
                    overlap = new double[datalen];
                    overlap = overlap.Select(o => 1d).ToArray();
                }
            }
            else
            {
                if (overlap.Length > datalen)
                {
                    overlap = overlap.Take(datalen).ToArray();
                }
                else if (overlap.Length < datalen)
                {
                    double[] array = new double[datalen];
                    Array.Copy(overlap, array, overlap.Length);
                    for (int i = overlap.Length; i < datalen; i++)
                    {
                        array[i] = 1;
                    }
                    overlap = array;
                }
            }
            if (overlap2 == null)
            {
                if (File.Exists($"{AppDomain.CurrentDomain.BaseDirectory}\\Overlap_min.txt"))
                {
                    try
                    {
                        overlap2 = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}\\Overlap_min.txt").Split(new string[] { ",", " ", "\t" }, StringSplitOptions.RemoveEmptyEntries).Take(datalen).Select((o) => { return Convert.ToDouble(o); }).ToArray();

                    }
                    catch
                    {
                        overlap2 = new double[datalen];
                        overlap2 = overlap2.Select(o => 1d).ToArray();
                    }
                }
                else
                {
                    overlap2 = new double[datalen];
                    overlap2 = overlap2.Select(o => 1d).ToArray();
                }
            }
            else
            {
                if (overlap2.Length > datalen)
                {
                    overlap2 = overlap2.Take(datalen).ToArray();
                }
                else if (overlap2.Length < datalen)
                {
                    double[] array = new double[datalen];
                    Array.Copy(overlap2, array, overlap2.Length);
                    for (int i = overlap2.Length; i < datalen; i++)
                    {
                        array[i] = 1;
                    }
                    overlap2 = array;
                }
            }
        }


      /// <summary>
      /// 获取能见度算法参数数组
      /// </summary>
      /// <param name="out_parm_len"></param>
      /// <param name="interval"></param>
      /// <param name="vangle"></param>
      /// <param name="shotsNum"></param>
      /// <param name="isCycle"></param>
      /// <param name="extforRefkm"></param>
      /// <returns></returns>
        private double[] GetVisParamaterArray(int out_parm_len, double interval, double vangle, double shotsNum,bool isCycle,double extforRefkm)
        {
            double[] visParamaterArray = new double[out_parm_len];
            visParamaterArray[0] = out_parm_len;
            visParamaterArray[1] = paramaters.RemovePoint * interval;
            visParamaterArray[2] = (double)(paramaters as ParamaterVIS)?.EchoStart;
            visParamaterArray[3] = (double)(paramaters as ParamaterVIS)?.EchoEnd;
            visParamaterArray[4] = 0;
            visParamaterArray[5] = 1;
            visParamaterArray[6] = 1064;
            visParamaterArray[7] = vangle;
            visParamaterArray[8] = (double)(paramaters as ParamaterVIS)?.RefHeight532;
            visParamaterArray[9] = (double)(paramaters as ParamaterVIS)?.SNRforRefkm;
            visParamaterArray[10] = (double)(paramaters as ParamaterVIS)?.SNRThreshExtin;
            visParamaterArray[11] = 25;
            visParamaterArray[12] = 1009;
            visParamaterArray[13] = (double)(paramaters as ParamaterVIS)?.EyeThresh;
            visParamaterArray[14] = (double)(paramaters as ParamaterVIS)?.GainValue;
            visParamaterArray[15] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).ValueMax : 20;
            visParamaterArray[16] = (double)(paramaters as ParamaterVIS)?.WindowLength;
            visParamaterArray[17] = paramaters.LR;
            visParamaterArray[18] = (bool)((paramaters as ParamaterVIS)?.OverlapCorrect) ? 1 : 0;
            visParamaterArray[19] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).VISRaz : 0.079e16d;

            #region 新增参数
            visParamaterArray[20] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).IfMerge : 0;
            visParamaterArray[21] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).MergeRangeStart : 1;
            visParamaterArray[22] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).MergeRangeEnd : 1.5;
            visParamaterArray[23] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).IfFixedCoef : 0;
            visParamaterArray[24] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).MergeCoef : 100;
            visParamaterArray[25] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).IfDTCorrect : 0;
            visParamaterArray[26] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).DeadTime : 22;
            visParamaterArray[27] = shotsNum;
            visParamaterArray[28] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).ExtforRefkm : -1;
            visParamaterArray[28] = isCycle ? extforRefkm : visParamaterArray[28];
            visParamaterArray[29] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).MinOLRefkm : -1;
            visParamaterArray[30] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).InverseAlgorithm : 1;
            visParamaterArray[31] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).Merge_LowDetectKm : 1.5;
            visParamaterArray[32] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).Calibration_Contant : 1.22e6;
            visParamaterArray[33] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).LimitDetect : 2;
            #endregion

            #region 遮挡物恢复
            visParamaterArray[34] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).IsRefCorrect : 0;
            visParamaterArray[35] = paramaters is ParamaterVIS ? ((ParamaterVIS)paramaters).BlockWindowLength : 0;
            #endregion
            return visParamaterArray;
        }

        public void ReAnalysis(ParamatersBase paramatersBase = null)
        {
            try
            {
                ParamatersBase paramaters1 = paramatersBase == null ? paramaters : paramatersBase;

                dataExtinc532.Clear();
                dataVisibilities.Clear();
                int index = (paramaters1 as ParamaterVIS).HChannelIndex;
                int index2 = (paramaters1 as ParamaterVIS).LChannelIndex;
                for (int n = 0; n < this.FileDates.Count(); n++)
                {

                    DateTime date = this.FileDates[n];
                    var origionalData = GetOrigionalData(index, date);
                    var origionalDataL = GetOrigionalData(index2, date);
                    int out_parm_len = origionalData.Count;
                    //FileDates.Add(this.Origional532P.ElementAt(i).Key);
                   
                    SetOverlap(out_parm_len);

                    if (out_parm_len > overlap.Length)
                    {
                        out_parm_len = overlap.Length;
                        origionalData = origionalData.Take(out_parm_len).ToList();

                        //throw new Exception($"原始数据点数不能超过{overlap.Length}！");
                    }
                    else if (out_parm_len < overlap.Length)
                    {
                        overlap = overlap.Take(out_parm_len).ToArray();
                    }



                    //输出回波信号，PRR
                    double[] outSNR = new double[out_parm_len];
                    double[] outVis = new double[out_parm_len];
                    double[] outExtin = new double[out_parm_len];
                    //double[] outExtinBak = new double[out_parm_len];
                    double[] outRCS = new double[out_parm_len];
                    //HeightInverval = Data.ChannelInfo[0].SpatialResolution;
                    float _heightInverval = HeightInverval / 1000;
                    #region 空间分辨率
                    lock (dataSpatialResolution)
                    {
                        dataSpatialResolution.Add(date, HeightInverval);
                    }

                    #endregion
                    double[] heightArray = new double[out_parm_len];
                    for (int i = 0; i < out_parm_len; i++)
                    {
                        heightArray[i] = _heightInverval * i;
                    }
                    double[] visParamaterArray = new double[out_parm_len];
                    visParamaterArray[0] = out_parm_len;
                    visParamaterArray[1] = paramaters1.RemovePoint * _heightInverval;
                    visParamaterArray[2] = (double)(paramaters1 as ParamaterVIS)?.EchoStart;
                    visParamaterArray[3] = (double)(paramaters1 as ParamaterVIS)?.EchoEnd;
                    visParamaterArray[4] = 0;
                    visParamaterArray[5] = 0;
                    visParamaterArray[6] = 1064;
                    visParamaterArray[7] = 3;
                    visParamaterArray[8] = (double)(paramaters1 as ParamaterVIS)?.RefHeight532;
                    visParamaterArray[9] = (double)(paramaters1 as ParamaterVIS)?.SNRforRefkm;
                    visParamaterArray[10] = (double)(paramaters1 as ParamaterVIS)?.SNRThreshExtin;
                    visParamaterArray[11] = 25;
                    visParamaterArray[12] = 1009;
                    visParamaterArray[13] = (double)(paramaters1 as ParamaterVIS)?.EyeThresh;
                    visParamaterArray[14] = (double)(paramaters1 as ParamaterVIS)?.GainValue;
                    visParamaterArray[15] = paramaters1 is ParamaterVIS ? ((ParamaterVIS)paramaters1).ValueMax : 20;
                    visParamaterArray[16] = (double)(paramaters1 as ParamaterVIS)?.WindowLength;
                    visParamaterArray[17] = paramaters1.LR;
                    visParamaterArray[18] = (bool)((paramaters1 as ParamaterVIS)?.OverlapCorrect) ? 1 : 0;
                    visParamaterArray[19] = paramaters1 is ParamaterVIS ? ((ParamaterVIS)paramaters1).VISRaz : 0.079e16d;
                    //new double[] {0,ParamaterO3.ExtRefHeight, ParamaterO3.ExtDenoise, ParamaterO3.OzoneOnWave, ParamaterO3.OzoneOffWave, ParamaterO3.ExtWaveLength, ParamaterO3.OzoneGain, ParamaterO3.CorrectDistance, ParamaterO3.ExtDenoise, ParamaterO3.OzoneDenoise, ParamaterO3.ExtLidarRate};

                    try
                    {
                        CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, origionalData.Select((o) => { return (double)o; }).ToArray(), origionalDataL.Select((o) => { return (double)o; }).ToArray(), heightArray, visParamaterArray, overlap, overlap2);

                        //CPPDLL._Fun_GetVISpro(Origional532N[Data.StartDate].Select((o) => { return (double)o; }).ToArray(), heightArray,  overlap,visParamaterArray, outVis, outExtin, outRCS, outSNR);
                        lock (dataEcho1)
                        {
                            dataEcho1.Add(date, Array.ConvertAll(outRCS, o => Convert.ToSingle(o)).ToList());
                        }
                        lock (dataSnrP)
                        {
                            dataSnrP.Add(date, Array.ConvertAll(outSNR, o => Convert.ToSingle(o)).ToList());
                        }
                        lock (dataExtinc532)
                        {
                            dataExtinc532.Add(date, Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).ToList());
                        }
                        lock (dataVisibilities)
                        {
                            dataVisibilities.Add(date, Array.ConvertAll(outVis, o => Convert.ToSingle(o)).ToList());
                        }
                    }
                    catch (Exception e)
                    {
                        throw new Exception($"Fun_VISCal参数visParamaterArray：{string.Join(",", visParamaterArray)}-overlap:{overlap?.Length}-overlap2:{overlap2?.Length}", e);
                    }
                }



            }
            catch
            {
                throw;
                //LogHelper.Error(ex.StackTrace);
            }
        }

        public override void DataAnalsis(string[] files)
        {
            Dictionary<DateTime, double[]> hDatas = new Dictionary<DateTime, double[]>();
            Dictionary<DateTime, double[]> lDatas = new Dictionary<DateTime, double[]>();
            double[] heightArray=new double[0];
            int out_parm_len=0;
            double shots = 10000;
            this.ClearCache();
            double[] RefExt_outArray = new double[files.Length];
            for (int j = 0; j < files.Length; j++)
            {
                OriginalDataBase Data;
                string filename = files[j];
                if (!filename.ToLower().EndsWith(".bin"))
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
                    Data = new OriginalDataMPL(filename);
                    //DetectMode=
                }
                else
                {
                    Data = new OrigionalDataStandard(filename);
                    if (Data.DetectMode == 0)
                        ScanModel = SCAN_MODE.STILL;
                    else if (Data.DetectMode == 1)
                        ScanModel = SCAN_MODE.V_SCAN;
                    else if (Data.DetectMode == 2)
                        ScanModel = SCAN_MODE.H_SCAN;
                }


                if (Data.Longitude < Data.Latitude)
                {
                    //经纬度互换
                    Data.Longitude = Data.Latitude - Data.Longitude;
                    Data.Latitude = Data.Latitude - Data.Longitude;
                    Data.Longitude = Data.Latitude + Data.Longitude;
                }
                if (ScanModel == SCAN_MODE.STILL)
                {
                    PROCESSID = "0000000000";
                }
                else
                {
                    PROCESSID = Data.ProcessId.ToString();
                }
                Sealevel = Data.SeaLevel;
                NorthAngle = (int)Data.CompassAngle;
                out_parm_len = Data.ChannelInfo[0].data.Count();
                //float PluseNumber = Data.ChannelInfo[0].ShotsNum;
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
                SetOverlap(out_parm_len);

                if (out_parm_len > overlap.Length)
                {
                    out_parm_len = overlap.Length;
                    Array.ForEach(Data.ChannelInfo, c => c.data = c.data.Take(out_parm_len).ToList());
                    //throw new Exception($"原始数据点数不能超过{overlap.Length}！");
                }
                else if (out_parm_len < overlap.Length)
                {
                    overlap = overlap.Take(out_parm_len).ToArray();
                }



                int index = 0;
                foreach (var channel in Data.ChannelInfo)
                {
                    string waveType = channel.WaveLength.ToString() + channel.WaveType;
                    waveType = waveType.ToLower();
                    bool isActive = channel.Active > 0 ? true : false;
                    //if (!isActive) continue;
                    if (waveType.Contains("p"))
                    {
                        if (!Origional532P.ContainsKey(Data.StartDate))
                        {
                            Origional532P.Add(Data.StartDate, channel.data);
                        }
                    }
                    else if (waveType.Contains("s"))
                    {
                        if (!Origional532S.ContainsKey(Data.StartDate))
                        {
                            Origional532S.Add(Data.StartDate, channel.data);
                        }
                    }
                    else if (waveType.Contains("min"))
                    {
                        if (!Origional532Min.ContainsKey(Data.StartDate))
                        {
                            Origional532Min.Add(Data.StartDate, channel.data);
                        }
                    }

                    else if (waveType.Contains("n"))
                    {
                        if (!Origional532N.ContainsKey(Data.StartDate))
                        {
                            Origional532N.Add(Data.StartDate, channel.data);
                        }
                    }
                    else
                    {
                        if (index == 0)
                        {
                            if (!Origional532P.ContainsKey(Data.StartDate))
                            {
                                Origional532P.Add(Data.StartDate, channel.data);
                            }
                        }
                        else if (index == 1)
                        {
                            if (!Origional532S.ContainsKey(Data.StartDate))
                            {
                                Origional532S.Add(Data.StartDate, Data.ChannelInfo[1].data);
                            }
                        }
                        else if (index == 2)
                        {
                            if (!Origional532Min.ContainsKey(Data.StartDate))
                            {
                                Origional532Min.Add(Data.StartDate, Data.ChannelInfo[2].data);
                            }

                        }
                        else if (index == 3)
                        {
                            if (!Origional532N.ContainsKey(Data.StartDate))
                            {
                                Origional532N.Add(Data.StartDate, Data.ChannelInfo[3].data);
                            }
                        }
                    }
                    index++;
                }

                //输出回波信号，PRR
                double[] outSNR = new double[out_parm_len];
                double[] outVis = new double[out_parm_len];
                double[] outExtin = new double[out_parm_len];
                //double[] outExtinBak = new double[out_parm_len];
                double[] outRCS = new double[out_parm_len];
                HeightInverval = Data.ChannelInfo[0].SpatialResolution;
                float _heightInverval = HeightInverval / 1000;
                #region 空间分辨率
                lock (dataSpatialResolution)
                {
                    dataSpatialResolution.Add(Data.StartDate, HeightInverval);
                }

                #endregion
                if (heightArray.Length==0)
                {
                    heightArray = new double[out_parm_len];
                    for (int i = 0; i < out_parm_len; i++)
                    {
                        heightArray[i] = _heightInverval * i;
                    }
                }
                shots = (double)Data.ChannelInfo[(paramaters as ParamaterVIS).HChannelIndex].ShotsNum;
                var visParamaterArray = GetVisParamaterArray(out_parm_len, _heightInverval, Data.VertAngle, shots, false,0);
                
                try
                {
                    //CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, Origional532S[Data.StartDate].Select((o)=> { return (double)o; }).ToArray(),  heightArray, visParamaterArray,overlap);
                    #region 能见度产业化调用接口
                    //CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, Data.ChannelInfo[(paramaters as ParamaterVIS).HChannelIndex].data.Select((o) => { return (double)o; }).ToArray(), Data.ChannelInfo[(paramaters as ParamaterVIS).LChannelIndex].data.Select((o) => { return (double)o; }).ToArray(), heightArray, visParamaterArray, overlap, overlap2);
                    hDatas.Add(Data.StartDate, Data.ChannelInfo[(paramaters as ParamaterVIS).HChannelIndex].data.Select((o) => { return (double)o; }).ToArray());
                    lDatas.Add(Data.StartDate, Data.ChannelInfo[(paramaters as ParamaterVIS).LChannelIndex].data.Select((o) => { return (double)o; }).ToArray());
                    RefExt_outArray[j] = CPPDLL.Fun_VISCal_Pre(hDatas[Data.StartDate], lDatas[Data.StartDate], heightArray, visParamaterArray, overlap, overlap2);
                    
                    #endregion
                }
                catch(Exception e)
                {
                    throw e;
                }
            }
            var RefExt_out = RefExt_outArray.OrderBy(o=>o).ElementAt(RefExt_outArray.Count()/2);

            Dictionary<DateTime, List<float>> dataEcho1_o = new Dictionary<DateTime, List<float>>();
            Dictionary<DateTime, List<float>> dataSnrP_o = new Dictionary<DateTime, List<float>>();
            Dictionary<DateTime, List<float>> dataExtinc532_o = new Dictionary<DateTime, List<float>>();
            Dictionary<DateTime, List<float>> dataVisibilities_o = new Dictionary<DateTime, List<float>>();
            Dictionary<DateTime, float> Feature_o = new Dictionary<DateTime, float>();


            for (int j = 0; j < FileDates.Count; j++)
            {
                //输出回波信号，PRR
                double[] outSNR = new double[out_parm_len];
                double[] outVis = new double[out_parm_len];
                double[] outExtin = new double[out_parm_len];
                //double[] outExtinBak = new double[out_parm_len];
                double[] outRCS = new double[out_parm_len];
                
                var visParamaterArray = GetVisParamaterArray(out_parm_len, HeightInverval / 1000, V_Angles[FileDates[j]], shots, true, RefExt_out);
                try
                {
                    List<float> colum1;
                    List<float> colum2;
                    //CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, Origional532S[Data.StartDate].Select((o)=> { return (double)o; }).ToArray(),  heightArray, visParamaterArray,overlap);
                    #region 能见度产业化调用接口
                    CPPDLL.Fun_VISCal(outVis, outExtin, outRCS, outSNR, hDatas[FileDates[j]], lDatas[FileDates[j]], heightArray, visParamaterArray, overlap, overlap2);
                    #endregion
                    if (j <=1)
                    {
                        lock (dataEcho1)
                        {
                            dataEcho1.Add(FileDates[j], Array.ConvertAll(outRCS, o => Convert.ToSingle(o)).ToList());
                            dataEcho1_o.Add(FileDates[j], Array.ConvertAll(outRCS, o => Convert.ToSingle(o)).ToList());
                        }
                        lock (dataSnrP)
                        {
                            dataSnrP.Add(FileDates[j], Array.ConvertAll(outSNR, o => Convert.ToSingle(o)).ToList());
                            dataSnrP_o.Add(FileDates[j], Array.ConvertAll(outSNR, o => Convert.ToSingle(o)).ToList());
                        }
                        lock (dataExtinc532)
                        {
                            dataExtinc532.Add(FileDates[j], Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).ToList());
                            dataExtinc532_o.Add(FileDates[j], Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).ToList());
                        }
                        lock (dataVisibilities)
                        {
                            dataVisibilities.Add(FileDates[j], Array.ConvertAll(outVis, o => Convert.ToSingle(o)).ToList());
                            dataVisibilities_o.Add(FileDates[j], Array.ConvertAll(outVis, o => Convert.ToSingle(o)).ToList());
                        }
                        //lock (Feature)
                        //{
                        //    Feature.Add(FileDates[j], (float)outVis.Take(2000).Where(o => !double.IsNaN(o)).Average());
                        //    Feature_o.Add(FileDates[j], (float)outVis.Take(2000).Where(o => !double.IsNaN(o)).Average());
                        //}
                    }
                    else
                    {
                        lock (dataEcho1)
                        {
                            colum1 = dataEcho1.Last().Value;
                            colum2 = dataEcho1.ElementAt(dataEcho1.Count - 2).Value;
                            dataEcho1_o.Add(FileDates[j], Array.ConvertAll(outRCS, o => Convert.ToSingle(o)).ToList());
                            dataEcho1.Add(FileDates[j], outRCS.Select((o, index) => (Convert.ToSingle(o) + colum1[index] + colum2[index]) / 3).ToList());
                            
                        }
                        lock (dataSnrP)
                        {
                            colum1 = dataSnrP_o.Last().Value;
                            colum2 = dataSnrP_o.ElementAt(dataSnrP.Count - 1).Value;
                            dataSnrP_o.Add(FileDates[j], Array.ConvertAll(outSNR, o => Convert.ToSingle(o)).ToList());
                            dataSnrP.Add(FileDates[j], outSNR.Select((o, index) => (Convert.ToSingle(o) + colum1[index] + colum2[index]) / 3).ToList());
                        }
                        lock (dataExtinc532)
                        {
                            colum1 = dataExtinc532_o.Last().Value;
                            colum2 = dataExtinc532_o.ElementAt(dataExtinc532.Count - 1).Value;
                            dataExtinc532_o.Add(FileDates[j], Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).ToList());
                            dataExtinc532.Add(FileDates[j], outExtin.Select((o, index) => (Convert.ToSingle(o) + colum1[index] + colum2[index]) / 3).ToList());
                        }
                        lock (dataVisibilities)
                        {
                            colum1 = dataVisibilities_o.Last().Value;
                            colum2 = dataVisibilities_o.ElementAt(dataVisibilities.Count - 1).Value;
                            dataVisibilities_o.Add(FileDates[j], Array.ConvertAll(outVis, o => Convert.ToSingle(o)).ToList());
                            dataVisibilities.Add(FileDates[j], outVis.Select((o, index) => (Convert.ToSingle(o) + colum1[index] + colum2[index]) / 3).ToList());
                        }
                        //lock (Feature)
                        //{
                        //   var p1 = Feature.Last().Value;
                        //   var p2 = Feature.ElementAt(Feature.Count - 1).Value;
                        //    Feature_o.Add(FileDates[j], (float)outVis.Take(2000).Where(o => !double.IsNaN(o)).Average());
                        //    Feature.Add(FileDates[j], ((float)outVis.Take(2000).Where(o => !double.IsNaN(o)).Average()+p1+p2)/3);
                        //}
                        colum1.Clear();
                        colum2.Clear();

                    }
                    
                }
                catch(Exception e)
                {
                    //LogHelper.Error($"时间：{FileDates[j]}解析失败！{e.Message}");
                }
                
            }
            var paramaterVIS= paramaters as ParamaterVIS;
            if (paramaterVIS.IsBlockCorrect)
            {
                //double[,] extinMatrix = Get2DMatrix<float>(dataExtinc532);
                //List<double[]> extinMatrixOut = new List<double[]>();
                //for (int i = 0; i < extinMatrix.GetLength(1); i++)
                //{
                //    double[] dataIn = new Double[extinMatrix.GetLength(0)];
                //    double[] dataOut= new Double[extinMatrix.GetLength(0)];
                //    for (int j = 0; j < extinMatrix.GetLength(0); j++)
                //    {
                //        dataIn[j] = extinMatrix[i,j];
                //    }
                //    CPPDLL.FunFillMissing(dataOut, dataIn, paramaterVIS.BlockWindowLength, dataIn.Length);
                //    extinMatrixOut.Add(dataOut);
                //}
                FillData(dataExtinc532, paramaterVIS.BlockWindowLength);

                FillData(dataVisibilities, paramaterVIS.BlockWindowLength);

            }
            hDatas.Clear();
            lDatas.Clear();
            dataEcho1_o.Clear();
            dataSnrP_o.Clear();
            dataExtinc532_o.Clear();
            dataVisibilities_o.Clear();
            Feature_o.Clear();
        }

        /// <summary>
        /// 遮挡数据补全
        /// </summary>
        /// <param name="data"></param>
        /// <param name="windowlen"></param>
        private void FillData(Dictionary<DateTime, List<float>> data,int windowlen)
        {
            try
            {
                double[,] extinMatrix = Get2DMatrix<float>(data);
                List<double[]> extinMatrixOut = new List<double[]>();
                for (int i = 0; i < extinMatrix.GetLength(1); i++)
                {
                    double[] dataIn = new Double[extinMatrix.GetLength(0)];
                    double[] dataOut = new Double[extinMatrix.GetLength(0)];
                    for (int j = 0; j < extinMatrix.GetLength(0); j++)
                    {
                        dataIn[j] = extinMatrix[j, i];
                    }
                    CPPDLL.FunFillMissing(dataOut, dataIn, windowlen, dataIn.Length);
                    extinMatrixOut.Add(dataOut);
                }
                int index = 0;
                foreach (var time in data.Keys)
                {
                    for (int i = 0; i < data[time].Count; i++)
                    {
                        data[time][i] = (float)extinMatrixOut[i][index];
                    }
                    index++;
                }
                extinMatrix = null;
                extinMatrixOut.Clear();
            }
            catch (Exception e)
            {
                //LogHelper.Error($"数据填充失败！原因：{e.Message}");
            }
        }

        /// <summary>
        /// 将数据转化为2纬数组
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="datas"></param>
        /// <returns></returns>
        private double[,] Get2DMatrix<T>(Dictionary<DateTime, List<T>> datas)
        {
            double[,] matrix = new double[datas.Count, datas.First().Value.Count];
            int index = 0;
            foreach (var time in datas.Keys)
            {
                for (int i = 0; i < datas[time].Count; i++)
                {
                    matrix[index, i] = Convert.ToDouble( datas[time][i]);
                }
                index++;
            }
            return matrix;
        }

        private List<long> GetOrigionalData(int index, DateTime date)
        {
            List<long> ori = new List<long>();
            switch (index)
            {
                case 0:
                    ori = Origional532P[date];
                    break;
                case 1:
                    ori = Origional532S[date];
                    break;
                case 2:
                    ori = Origional532Min[date];
                    break;
                case 3:
                    ori = Origional532N[date];
                    break;
            }
            return ori;
        }
    }
}
