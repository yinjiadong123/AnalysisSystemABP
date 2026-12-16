
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

/* Add New Produce By GJJ*/
namespace AlgorithmEx.Model
{
    [Serializable]
    [RadarType(LIDARTYPE.O3)]
    public class AlgorithmO3 : AlgorithmBase
    {

        //边界层
        public Dictionary<DateTime, List<long>> Origional0 { get; private set; }
        public Dictionary<DateTime, List<long>> Origional1 { get; private set; }
        public Dictionary<DateTime, List<long>> Origional2 { get; private set; }
        public Dictionary<DateTime, List<long>> Origional3 { get; private set; }
        [AlgrithmAttribute(DataType.CO3)]
        public Dictionary<DateTime, List<float>> dataO3 { get; private set; }
        [AlgrithmAttribute(DataType.ExtinO3)]
        public Dictionary<DateTime, List<float>> dataExtinc { get; private set; }
        [AlgrithmAttribute(DataType.PBLHour)]
        public Dictionary<DateTime, float> PBLHour { get {
                return PBL.GroupBy(o => DateTime.Parse(o.Key.ToString("yyyy-MM-dd HH:00:00")))
                .Select((o) => { return new KeyValuePair<DateTime, float>(o.Key, o.Average(p => p.Value)); }).ToDictionary(x => x.Key, y => y.Value);
            } }
       

        
        

        public AlgorithmO3()
        {
            this.LidarType = LIDARTYPE.O3;
            Origional0 = new Dictionary<DateTime, List<long>>();
            Origional1 = new Dictionary<DateTime, List<long>>();
            Origional2 = new Dictionary<DateTime, List<long>>();
            Origional3 = new Dictionary<DateTime, List<long>>();
            dataO3 = new Dictionary<DateTime, List<float>>();
            dataExtinc = new Dictionary<DateTime, List<float>>();

        }
        /* Add New Produce By GJJ*/
        public  void DataVisualEnhancement()
        {
            if (dataExtinc.Count >= 16)
                dataExtinc = VisualEnhancement(dataExtinc);


        }

        public  Dictionary<DateTime, List<float>> VisualEnhancement(Dictionary<DateTime, List<float>> data)
        {
            Dictionary<DateTime, List<float>> datanew = new Dictionary<DateTime, List<float>>();
            int dataLength = data.First().Value.Count;
            double[,] hdata = new double[data.Count, dataLength];
            double[,] VE_output = new double[data.Count, dataLength];
            float[,] VE_outputtemp = new float[data.Count, dataLength];
            int j = 0;
            foreach (DateTime time in data.Keys)
            {
                int count = Math.Min(dataLength, data[time].Count);
                for (int i = 0; i < count; i++)
                {

                    hdata[j, i] = data[time][i];
                }
                j++;
            }
            j = 0;
            CPPDLL.VisualEnhancement(hdata, data.Count, dataLength, 0.01, 0.0, 0.0, VE_output);

            foreach (DateTime time in data.Keys)
            {
                List<float> dataY = new List<float>();
                int count = Math.Min(dataLength, data[time].Count);
                for (int i = 0; i < count; i++)
                {

                    dataY.Add((float)VE_output[j, i]);
                }
                datanew.Add(time, dataY);
                j++;
            }


            return datanew;

        }
        public override void DataSmooth()
        {
            if (dataExtinc.Count >= 3)
                dataExtinc = SmoothData(dataExtinc);
            //if (dataO3.Count > 3)
            //{
            //    //cols 对应高度
            //    int rowCount = dataO3.Count;
            //    int colCount = dataO3.First().Value.Count;
            //    double[,] ozone = new double[rowCount, colCount];
            //    double[,] outOzone = new double[rowCount, colCount];
            //    int index = 0;
            //    foreach (var time in dataO3.Keys)
            //    {
            //        for (int i = 0; i < dataO3[time].Count; i++)
            //        {
            //            ozone[index, i] = dataO3[time][i];
            //        }
            //        index++;
            //    }
            //    CPPDLL.OzoneSmooth(ozone, rowCount, colCount, outOzone);
            //    for (int i = 0; i < rowCount; i++)
            //    {
            //        dataO3.ElementAt(i).Value.Clear();
            //        for (int j = 0; j < colCount; j++)
            //        {
            //            dataO3.ElementAt(i).Value.Add((float)outOzone[i, j]);
            //        }
            //    }
            //}

        }
        public override void Sort()
        {
            dataExtinc = dataExtinc.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataO3 = dataO3.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            Origional0 = Origional0.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            Origional1 = Origional1.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            Origional2 = Origional2.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            base.Sort();
        }


        const int out_parm_len = 2001;//取通道前2001个数，15Km
        public override void DataAnalsis(string filename)
        {
            if (string.IsNullOrEmpty(filename)) return;
            if (!File.Exists(filename)) return;
            Thread.Sleep(50);
            try
            {
                if (filename.ToUpper().Contains("H_SCAN"))
                    ScanModel = SCAN_MODE.H_SCAN;
                else if (filename.ToUpper().Contains("V_SCAN"))
                    ScanModel = SCAN_MODE.V_SCAN;
                else if (filename.ToUpper().Contains("VEHICLE"))
                    ScanModel = SCAN_MODE.V_VEHICLE;
                else
                    ScanModel = SCAN_MODE.STILL;
                OriginalDataBase Data = new OriginalDataMPL(filename);


                if (ScanModel == SCAN_MODE.V_VEHICLE)
                {
                    Data.VertAngle = 90;
                }
                float PluseNumber = Data.ChannelInfo[0].ShotsNum;
                lock (H_Angles)
                {
                    FileDates.Add(Data.StartDate);
                }
                lock (H_Angles)
                {
                    H_Angles.Add(Data.StartDate, Data.HoriAngle);
                }
                lock (V_Angles)
                {
                    V_Angles.Add(Data.StartDate, Data.VertAngle);
                }
                lock (GPS_Points)
                {
                    GPS_Points.Add(Data.StartDate, new PointF(Data.Longitude, Data.Latitude));
                }
                SiteName = Data.SiteName;


                lock (Origional0)
                {
                    //Origional560.Add(Data.StartDate, (from data1 in Data.ChannelInfo[0].data select data1).Take(out_parm_len).ToList());
                    Origional0.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel0].data select data1).Take(out_parm_len).ToList());
                }
                lock (Origional1)
                {
                    //Origional590.Add(Data.StartDate, (from data1 in Data.ChannelInfo[1].data select data1).Take(out_parm_len).ToList());
                    Origional1.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel1].data select data1).Take(out_parm_len).ToList());
                }
                lock (Origional2)
                {
                    Origional2.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel2].data select data1).Take(out_parm_len).ToList());
                    //安广所二代//Origional280.Add(Data.StartDate, (from data1 in Data.ChannelInfo[0].data select data1).Take(out_parm_len).ToList());

                }
                //lock (Origional3)
                //{
                //    Origional3.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel3].data select data1).Take(out_parm_len).ToList());
                //    //安广所二代//Origional295.Add(Data.StartDate, (from data1 in Data.ChannelInfo[1].data select data1).Take(out_parm_len).ToList());
                //}

                //输出回波信号，PRR
                double[] outPRRArray = new double[out_parm_len];//回波532P
                double[] outRatioArraySNR = new double[out_parm_len];
                double[] outOzone = new double[out_parm_len];
                double[] outExtin = new double[out_parm_len];
                double[] outExtinBak = new double[out_parm_len];
                HeightInverval = Data.ChannelInfo[0].SpatialResolution;
                float _heightInverval = HeightInverval / 1000;
                double[] heightArray = new double[out_parm_len];
                for (int i = 0; i < out_parm_len; i++)
                {
                    heightArray[i] = _heightInverval * i;
                }
                double[] ozoneParamaterArray = new double[out_parm_len];
                ozoneParamaterArray[0] = ParamaterO3.CorrectDistance;
                ozoneParamaterArray[1] = ParamaterO3.ExtRefHeight;
                ozoneParamaterArray[2] = ParamaterO3.ExtDenoise;
                ozoneParamaterArray[3] = ParamaterO3.OzoneOnWave;
                ozoneParamaterArray[4] = ParamaterO3.OzoneOffWave;
                ozoneParamaterArray[5] = ParamaterO3.ExtWaveLength;
                ozoneParamaterArray[6] = ParamaterO3.OzoneGain;
                ozoneParamaterArray[7] = ParamaterO3.CorrectDistance;
                ozoneParamaterArray[8] = ParamaterO3.ExtinctionDenoise;
                ozoneParamaterArray[9] = ParamaterO3.OzoneDenoise;
                ozoneParamaterArray[10] = ParamaterO3.ExtLidarRate;

                //new double[] {0,ParamaterO3.ExtRefHeight, ParamaterO3.ExtDenoise, ParamaterO3.OzoneOnWave, ParamaterO3.OzoneOffWave, ParamaterO3.ExtWaveLength, ParamaterO3.OzoneGain, ParamaterO3.CorrectDistance, ParamaterO3.ExtDenoise, ParamaterO3.OzoneDenoise, ParamaterO3.ExtLidarRate};

                double[] dataParamaterArray = new double[out_parm_len];
                dataParamaterArray[0] = ParamaterO3.NoiseStart;
                dataParamaterArray[1] = ParamaterO3.NoiseEnd;
                dataParamaterArray[2] = ParamaterO3.PblMax;
                dataParamaterArray[3] = ParamaterO3.CloudMax;
                dataParamaterArray[4] = ParamaterO3.CorrectDistance;

                //new double[] { ParamaterO3.NoiseStart, ParamaterO3.NoiseEnd, ParamaterO3.PblMax, ParamaterO3.CloudMax, ParamaterO3.CorrectDistance };
                CPPDLL.Fun_OzoneCal(outOzone, outExtin, outExtinBak, outPRRArray, outRatioArraySNR, out_parm_len, heightArray, Array.ConvertAll(Origional0[Data.StartDate].ToArray(), d => (double)d), Array.ConvertAll(Origional1[Data.StartDate].ToArray(), d => (double)d), Array.ConvertAll(Origional2[Data.StartDate].ToArray(), d => (double)d), 90, ozoneParamaterArray, dataParamaterArray);


                lock (dataEcho1)
                {
                    dataEcho1.Add(Data.StartDate, Array.ConvertAll(outPRRArray, o => Convert.ToSingle(o)).ToList());
                }
                lock (dataSnrP)
                {
                    dataSnrP.Add(Data.StartDate, Array.ConvertAll(outRatioArraySNR, o => Convert.ToSingle(o)).ToList());
                }


                var outOzoneArray = Array.ConvertAll(outOzone, d => Convert.ToSingle(d));
                //DrawHight = outOzone.Length;
                outOzoneArray = outOzoneArray.Select(o =>
                {
                    if (!double.IsNaN(o))
                    {
                        if (o > 500)
                            return o = 500f;
                        else if (o < 0) return o = 0f;
                        else
                            return o;
                    }
                    else { return 0; }

                }).ToArray();

                lock (dataO3)
                {
                    //  dataExtinc532.Add(Data.StartDate, outOzoneArray.ToList<float>());
                    dataO3.Add(Data.StartDate, outOzoneArray.Skip(ParamaterO3.RemovePoint).ToList());
                }
                lock (dataExtinc)
                {
                    // dataDepol.Add(Data.StartDate, outExtin316Array.ToList<float>());
                    dataExtinc.Add(Data.StartDate, Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).Skip(ParamaterO3.RemovePoint).ToList());
                }
                //计算边界层
                double[] outData = new double[out_parm_len];
                CPPDLL.Fun_DataCal(outData, outData.Length, heightArray, Array.ConvertAll(Origional0[Data.StartDate].ToArray(), d => (double)d), dataParamaterArray);
                lock (dataO3)
                {
                    PBL.Add(Data.StartDate, (float)outData[0]);
                }

                //FillData(Data.StartDate, FileMovePath, Data.IsPcolorDataExist, Data.IsPgraphDataExist);
                //RemoveItem(Data.StartDate);
                Data.Dispose();

            }
            catch (Exception ex)
            {
                //LogHelper.Error(ex.Message);
                //return false;
                throw ex;
            }
        }
        public override void DataAnalsisOrigional(string[] fileNames)
        {
            try
            {
                for (int i = 0; i < fileNames.Length; i++)
                {
                    if (string.IsNullOrEmpty(fileNames[i])) return;
                    if (!File.Exists(fileNames[i])) return;
                    Thread.Sleep(50);

                    if (fileNames[i].ToUpper().Contains("H_SCAN"))
                        ScanModel = SCAN_MODE.H_SCAN;
                    else if (fileNames[i].ToUpper().Contains("V_SCAN"))
                        ScanModel = SCAN_MODE.V_SCAN;
                    else if (fileNames[i].ToUpper().Contains("VEHICLE"))
                        ScanModel = SCAN_MODE.V_VEHICLE;
                    else
                        ScanModel = SCAN_MODE.STILL;
                    OriginalDataBase Data = new OriginalDataMPL(fileNames[i]);


                    if (ScanModel == SCAN_MODE.V_VEHICLE)
                    {
                        Data.VertAngle = 90;
                    }
                    float PluseNumber = Data.ChannelInfo[0].ShotsNum;
                    lock (H_Angles)
                    {
                        FileDates.Add(Data.StartDate);
                    }
                    lock (H_Angles)
                    {
                        H_Angles.Add(Data.StartDate, Data.HoriAngle);
                    }
                    lock (V_Angles)
                    {
                        V_Angles.Add(Data.StartDate, Data.VertAngle);
                    }
                    lock (GPS_Points)
                    {
                        GPS_Points.Add(Data.StartDate, new PointF(Data.Longitude, Data.Latitude));
                    }
                    SiteName = Data.SiteName;


                    lock (Origional0)
                    {
                        //Origional560.Add(Data.StartDate, (from data1 in Data.ChannelInfo[0].data select data1).Take(out_parm_len).ToList());
                        Origional0.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel0].data select data1).Take(out_parm_len).ToList());
                    }
                    lock (Origional1)
                    {
                        //Origional590.Add(Data.StartDate, (from data1 in Data.ChannelInfo[1].data select data1).Take(out_parm_len).ToList());
                        Origional1.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel1].data select data1).Take(out_parm_len).ToList());
                    }
                    lock (Origional2)
                    {
                        Origional2.Add(Data.StartDate, (from data1 in Data.ChannelInfo[ParamaterO3.Channel2].data select data1).Take(out_parm_len).ToList());
                        //安广所二代//Origional280.Add(Data.StartDate, (from data1 in Data.ChannelInfo[0].data select data1).Take(out_parm_len).ToList());

                    }

                    HeightInverval = Data.ChannelInfo[0].SpatialResolution;
                }
            }
            catch (Exception ex)
            {

            }
        }

        public override void DataAnalsisProduct(Dictionary<DateTime, long[]> origional0, Dictionary<DateTime, long[]> origional1, Dictionary<DateTime,long[]> origional2)
        {
            for (int i = 0; i < FileDates.Count; i++)
            {
                Origional0.Add(FileDates[i],origional0[FileDates[i]].ToList());
                Origional1.Add(FileDates[i], origional1[FileDates[i]].ToList());
                Origional2.Add(FileDates[i], origional2[FileDates[i]].ToList());

                //输出回波信号，PRR
                double[] outPRRArray = new double[out_parm_len];//回波532P
                double[] outRatioArraySNR = new double[out_parm_len];
                double[] outOzone = new double[out_parm_len];
                double[] outExtin = new double[out_parm_len];
                double[] outExtinBak = new double[out_parm_len];

                float _heightInverval = HeightInverval / 1000;
                double[] heightArray = new double[out_parm_len];
                for (int j = 0; j < out_parm_len; j++)
                {
                    heightArray[j] = _heightInverval * j;
                }
                double[] ozoneParamaterArray = new double[out_parm_len];
                ozoneParamaterArray[0] = ParamaterO3.CorrectDistance;
                ozoneParamaterArray[1] = ParamaterO3.ExtRefHeight;
                ozoneParamaterArray[2] = ParamaterO3.ExtDenoise;
                ozoneParamaterArray[3] = ParamaterO3.OzoneOnWave;
                ozoneParamaterArray[4] = ParamaterO3.OzoneOffWave;
                ozoneParamaterArray[5] = ParamaterO3.ExtWaveLength;
                ozoneParamaterArray[6] = ParamaterO3.OzoneGain;
                ozoneParamaterArray[7] = ParamaterO3.CorrectDistance;
                ozoneParamaterArray[8] = ParamaterO3.ExtinctionDenoise;
                ozoneParamaterArray[9] = ParamaterO3.OzoneDenoise;
                ozoneParamaterArray[10] = ParamaterO3.ExtLidarRate;

                //new double[] {0,ParamaterO3.ExtRefHeight, ParamaterO3.ExtDenoise, ParamaterO3.OzoneOnWave, ParamaterO3.OzoneOffWave, ParamaterO3.ExtWaveLength, ParamaterO3.OzoneGain, ParamaterO3.CorrectDistance, ParamaterO3.ExtDenoise, ParamaterO3.OzoneDenoise, ParamaterO3.ExtLidarRate};

                double[] dataParamaterArray = new double[out_parm_len];
                dataParamaterArray[0] = ParamaterO3.NoiseStart;
                dataParamaterArray[1] = ParamaterO3.NoiseEnd;
                dataParamaterArray[2] = ParamaterO3.PblMax;
                dataParamaterArray[3] = ParamaterO3.CloudMax;
                dataParamaterArray[4] = ParamaterO3.CorrectDistance;

                //new double[] { ParamaterO3.NoiseStart, ParamaterO3.NoiseEnd, ParamaterO3.PblMax, ParamaterO3.CloudMax, ParamaterO3.CorrectDistance };
                CPPDLL.Fun_OzoneCal(outOzone, outExtin, outExtinBak, outPRRArray, outRatioArraySNR, out_parm_len, heightArray, Array.ConvertAll(origional0[FileDates[i]].ToArray(), d => (double)d), Array.ConvertAll(origional1[FileDates[i]].ToArray(), d => (double)d), Array.ConvertAll(origional2[FileDates[i]].ToArray(), d => (double)d), 90, ozoneParamaterArray, dataParamaterArray);


                lock (dataEcho1)
                {
                    dataEcho1.Add(FileDates[i], Array.ConvertAll(outPRRArray, o => Convert.ToSingle(o)).ToList());
                }
                lock (dataSnrP)
                {
                    dataSnrP.Add(FileDates[i], Array.ConvertAll(outRatioArraySNR, o => Convert.ToSingle(o)).ToList());
                }


                var outOzoneArray = Array.ConvertAll(outOzone, d => Convert.ToSingle(d));
                //DrawHight = outOzone.Length;
                outOzoneArray = outOzoneArray.Select(o =>
                {
                    if (!double.IsNaN(o))
                    {
                        if (o > 500)
                            return o = 500f;
                        else if (o < 0) return o = 0f;
                        else
                            return o;
                    }
                    else { return 0; }

                }).ToArray();

                lock (dataO3)
                {
                    //  dataExtinc532.Add(Data.StartDate, outOzoneArray.ToList<float>());
                    dataO3.Add(FileDates[i], outOzoneArray.Skip(ParamaterO3.RemovePoint).ToList());
                }
                lock (dataExtinc)
                {
                    // dataDepol.Add(Data.StartDate, outExtin316Array.ToList<float>());
                    dataExtinc.Add(FileDates[i], Array.ConvertAll(outExtin, o => Convert.ToSingle(o)).Skip(ParamaterO3.RemovePoint).ToList());
                }
                //计算边界层
                double[] outData = new double[out_parm_len];
                CPPDLL.Fun_DataCal(outData, outData.Length, heightArray, Array.ConvertAll(origional0[FileDates[i]].ToArray(), d => (double)d), dataParamaterArray);
                lock (PBL)
                {
                    PBL.Add(FileDates[i], (float)outData[0]);
                }
            }
        }


        public override void AnalysisPBL()
        {
            if (dataEcho1.Count > 1)
            {
                Dictionary<DateTime, List<float>> pbl = GETPBLAPPLY(dataEcho1);
                pbl = pbl.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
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

        public override void ClearCache()
        {
            base.ClearCache();
            if (Origional0 != null) Origional0.Clear();
            if (Origional1 != null) Origional1.Clear();
            if (Origional2 != null) Origional2.Clear();
            if (Origional3 != null) Origional3.Clear();
            if (dataO3 != null) dataO3.Clear();
            if (dataExtinc != null) dataExtinc.Clear();
        }
    }
}
