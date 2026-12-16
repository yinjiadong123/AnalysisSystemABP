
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
    [RadarType(LIDARTYPE.O3_2)]
    public class AlgorithmO3_2 : AlgorithmO3
    {
        const int out_parm_len = 2001;//取通道前2001个数，15Km
        public AlgorithmO3_2() : base()
        {
            this.LidarType = LIDARTYPE.O3_2;
        }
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
                OriginalDataBase Data = new OriginalDataO3_2(filename);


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
#if ZKGD
                HeightInverval = Data.ChannelInfo[0].SpatialResolution;
#else
                HeightInverval = Data.ChannelInfo[0].SpatialResolution;
#endif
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
                lock (PBL)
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
                    OriginalDataBase Data = new OriginalDataO3_2(fileNames[i]);
      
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
    }
}
