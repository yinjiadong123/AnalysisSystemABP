using AlgorithmEx.OrigionalData;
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
    public class AlgorithmComposite : AlgorithmBase
    {
        public AlgorithmComposite()
        {
        }

        public override void AnalysisPBL()
        {
        }

        public override void ClearCache()
        {
            base.ClearCache();
            if (base.dataPollution != null)
            {
                base.dataPollution.Clear();
            }
            base.dataPollution = null;
        }


        public override void DataAnalsis(string filename)
        {
            bool flag = string.IsNullOrEmpty(filename);
            if (!flag)
            {
                bool flag2 = !File.Exists(filename);
                if (!flag2)
                {
                    Thread.Sleep(50);
                    try
                    {
                        ParamaterMPL paramaters_mpl = base.paramaters as ParamaterMPL;
                        bool flag3 = filename.Contains("H_SCAN");
                        if (flag3)
                        {
                            base.ScanModel = SCAN_MODE.H_SCAN;
                        }
                        else
                        {
                            bool flag4 = filename.Contains("V_SCAN");
                            if (flag4)
                            {
                                base.ScanModel = SCAN_MODE.V_SCAN;
                            }
                            else
                            {
                                bool flag5 = filename.Contains("VEHICLE");
                                if (flag5)
                                {
                                    base.ScanModel = SCAN_MODE.V_VEHICLE;
                                }
                                else
                                {
                                    base.ScanModel = SCAN_MODE.STILL;
                                }
                            }
                        }
                        bool flag6 = false;
                        bool flag7 = base.LidarType == LIDARTYPE.AGHJ;
                        OriginalDataBase originalDataBase;
                        if (flag7)
                        {
                            bool flag8 = base.ScanModel == SCAN_MODE.V_VEHICLE;
                            if (flag8)
                            {
                                originalDataBase = new OriginalDataAGHJ(filename, 2001);
                            }
                            else
                            {
                                originalDataBase = new OriginalDataAGHJ(filename);
                            }
                        }
                        else
                        {
                            bool flag9 = filename.ToLower().EndsWith(".bin");
                            if (flag9)
                            {
                                originalDataBase = new OrigionalDataStandard(filename);
                            }
                            else
                            {
                                bool flag10 = base.ScanModel == SCAN_MODE.V_VEHICLE;
                                if (flag10)
                                {
                                    originalDataBase = new OriginalDataMPL(filename, 2001);
                                }
                                else
                                {
                                    originalDataBase = new OriginalDataMPL(filename);
                                }
                                bool flag11 = originalDataBase.Longitude < originalDataBase.Latitude;
                                if (flag11)
                                {
                                    flag6 = true;
                                    originalDataBase.Longitude = originalDataBase.Latitude - originalDataBase.Longitude;
                                    originalDataBase.Latitude -= originalDataBase.Longitude;
                                    originalDataBase.Longitude = originalDataBase.Latitude + originalDataBase.Longitude;
                                }
                            }
                        }
                        base.NorthAngle = (int)originalDataBase.CompassAngle;
                        int num = originalDataBase.ChannelInfo[0].data.Count<long>() - paramaters_mpl.RemovePoint;
                        double num2 = (double)((originalDataBase.ChannelInfo[0].ShotsNum > 0f) ? originalDataBase.ChannelInfo[0].ShotsNum : 10000f);
                        lock (base.FileDates)
                        { base.FileDates.Add(originalDataBase.StartDate); }

                        Dictionary<DateTime, PointF> gps_Points = base.GPS_Points;
                        lock (gps_Points)
                        {
                            if (base.GPS_Points.ContainsKey(originalDataBase.StartDate))
                                return;
                            else
                            {
                                base.GPS_Points.Add(originalDataBase.StartDate, new PointF(originalDataBase.Longitude, originalDataBase.Latitude));
                            }
                            
                        }
                        base.SiteName = originalDataBase.SiteName;
                        Dictionary<DateTime, float> h_Angles = base.H_Angles;
                        lock (h_Angles)
                        {
                            base.H_Angles.Add(originalDataBase.StartDate, originalDataBase.HoriAngle);
                        }
                        Dictionary<DateTime, float> v_Angles = base.V_Angles;
                        lock (v_Angles)
                        {
                            base.V_Angles.Add(originalDataBase.StartDate, originalDataBase.VertAngle);
                        }
                        bool flag15 = base.LidarType == LIDARTYPE.MPL;
                        if (flag15)
                        {
                            foreach (ChannelType channelType in originalDataBase.ChannelInfo)
                            {
                                string text = channelType.WaveLength.ToString() + channelType.WaveType;
                                text = text.ToLower();
                                int num3 = (channelType.Active > 0) ? 1 : 0;
                                bool flag16 = text.Contains("p");
                                if (flag16)
                                {
                                    Dictionary<DateTime, List<long>> origional532P = base.Origional532P;
                                    lock (origional532P)
                                    {
                                        base.Origional532P.Add(originalDataBase.StartDate, channelType.data);
                                    }
                                }
                                else
                                {
                                    bool flag18 = text.Contains("s");
                                    if (flag18)
                                    {
                                        Dictionary<DateTime, List<long>> origional532S = base.Origional532S;
                                        lock (origional532S)
                                        {
                                            base.Origional532S.Add(originalDataBase.StartDate, channelType.data);
                                        }
                                    }
                                    else
                                    {
                                        bool flag20 = text.Contains("min");
                                        if (flag20)
                                        {
                                            Dictionary<DateTime, List<long>> origional532Min = base.Origional532Min;
                                            lock (origional532Min)
                                            {
                                                base.Origional532Min.Add(originalDataBase.StartDate, channelType.data);
                                            }
                                        }
                                        else
                                        {
                                            bool flag22 = text.Contains("n");
                                            if (flag22)
                                            {
                                                Dictionary<DateTime, List<long>> origional532N = base.Origional532N;
                                                lock (origional532N)
                                                {
                                                    base.Origional532N.Add(originalDataBase.StartDate, channelType.data.Skip(paramaters_mpl.RemovePoint).ToList<long>());
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            Dictionary<DateTime, List<long>> origional532P2 = base.Origional532P;
                            lock (origional532P2)
                            {
                                base.Origional532P.Add(originalDataBase.StartDate, originalDataBase.ChannelInfo[0].data);
                            }
                            Dictionary<DateTime, List<long>> origional532S2 = base.Origional532S;
                            lock (origional532S2)
                            {
                                base.Origional532S.Add(originalDataBase.StartDate, originalDataBase.ChannelInfo[2].data);
                            }
                        }
                        double[] array = new double[num];
                        double[] array2 = new double[num];
                        double[] array3 = new double[num];
                        double[] array4 = new double[num];
                        base.HeightInverval = originalDataBase.ChannelInfo[0].SpatialResolution;
                        double num4 = (double)(base.HeightInverval / 1000f);
                        Dictionary<DateTime, float> dataSpatialResolution = base.dataSpatialResolution;
                        lock (dataSpatialResolution)
                        {
                            base.dataSpatialResolution.Add(originalDataBase.StartDate, base.HeightInverval);
                        }
                        bool isEchoDefault = paramaters_mpl.IsEchoDefault;
                        double start_km;
                        double end_km;
                        if (isEchoDefault)
                        {
                            start_km = (double)Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_echoStart"));
                            end_km = (double)Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_echoEnd"));
                        }
                        else
                        {
                            start_km = (double)paramaters_mpl.EchoStart;
                            end_km = (double)paramaters_mpl.EchoEnd;
                        }
                        CPPDLL_Composite.GetPRR((from o in base.Origional532N[originalDataBase.StartDate]
                                                 select (double)o).ToArray<double>(), array, array3, num4, start_km, end_km, num);
                        CPPDLL_Composite.GetPRR((from o in base.Origional532S[originalDataBase.StartDate]
                                                 select (double)o).ToArray<double>(), array2, array4, num4, start_km, end_km, num);
                        Dictionary<DateTime, List<float>> dataEcho = base.dataEcho1;
                        lock (dataEcho)
                        {
                            base.dataEcho1.Add(originalDataBase.StartDate, (from o in array
                                                                            select (float)o).ToList<float>());
                        }
                        Dictionary<DateTime, List<float>> dataEcho2 = base.dataEcho2;
                        lock (dataEcho2)
                        {
                            base.dataEcho2.Add(originalDataBase.StartDate, (from o in array2
                                                                            select (float)o).ToList<float>());
                        }
                        Dictionary<DateTime, List<float>> dataSnrP = base.dataSnrP;
                        lock (dataSnrP)
                        {
                            base.dataSnrP.Add(originalDataBase.StartDate, (from o in array3
                                                                           select (float)o).ToList<float>());
                        }
                        Dictionary<DateTime, List<float>> dataSnrS = base.dataSnrS;
                        lock (dataSnrS)
                        {
                            base.dataSnrS.Add(originalDataBase.StartDate, (from o in array4
                                                                           select (float)o).ToList<float>());
                        }
                        double[] array5 = new double[num];
                        double[] array6 = new double[num];
                        bool flag31 = base.LidarType == LIDARTYPE.MPL || base.LidarType == LIDARTYPE.VIS;
                        if (flag31)
                        {
                            bool flag32 = !flag6 && base.Origional532N.Count > 0;
                            if (flag32)
                            {
                                double[] snr = new double[num];
                                CPPDLL_Composite.GetPRR((from o in base.Origional532N[originalDataBase.StartDate]
                                                         select (double)o).ToArray<double>(), array6, snr, num4, (double)paramaters_mpl.EchoStart, (double)paramaters_mpl.EchoEnd, num);
                                CPPDLL_Composite.GetDepolarization(array6, array2, array3, array4, (double)paramaters_mpl.SNRThreshDepol, (double)paramaters_mpl.DepolFactor, paramaters_mpl.Denoising ? 1.0 : 0.0, array5, num);
                            }
                            else
                            {
                                CPPDLL_Composite.GetDepolarization(array, array2, array3, array4, (double)paramaters_mpl.SNRThreshDepol, (double)paramaters_mpl.DepolFactor, paramaters_mpl.Denoising ? 1.0 : 0.0, array5, num);
                            }
                        }
                        Dictionary<DateTime, List<float>> dataDepol = base.dataDepol;
                        lock (dataDepol)
                        {
                            base.dataDepol.Add(originalDataBase.StartDate, (from o in array5.Skip(paramaters_mpl.RemovePoint)
                                                                            select (float)o).ToList<float>());
                        }
                        bool signalSplicing = paramaters_mpl.SignalSplicing;
                        if (signalSplicing)
                        {
                            bool flag34 = base.LidarType == LIDARTYPE.MPL || base.LidarType == LIDARTYPE.VIS;
                            if (flag34)
                            {
                                double[] array7 = new double[num];
                                double[] array8 = new double[num];
                                CPPDLL_Composite.GetPRR((from o in base.Origional532Min[originalDataBase.StartDate]
                                                         select (double)o).ToArray<double>(), array7, array8, num4, start_km, end_km, num);
                                bool flag35 = !flag6;
                                if (flag35)
                                {
                                    CPPDLL_Composite.MakePRRMatched(array7, array, array8, num4, num);
                                }
                                else
                                {
                                    CPPDLL_Composite.GetMatchedPRRdata(array7, array, array, num4, num);
                                }
                            }
                        }
                        for (int j = 0; j < num; j++)
                        {
                            array[j] /= num2;
                            array2[j] /= num2;
                        }
                        bool overlapCorrect = paramaters_mpl.OverlapCorrect;
                        if (overlapCorrect)
                        {
                            CPPDLL_Composite.SignalOverlap(array, (from o in base.CorrectionFactor
                                                                   select (double)o).ToArray<double>(), array, Math.Min(array.Length, base.CorrectionFactor.Length));
                        }
                        bool isSmooth = paramaters_mpl.IsSmooth;
                        if (isSmooth)
                        {
                            CPPDLL_Composite.MakePRRSmoothed(array, num, paramaters_mpl.WindowLength, paramaters_mpl.SmoothTimes);
                        }
                        double[] array9 = new double[array.Length];
                        double[] array10 = new double[array.Length];
                        double[] array11 = new double[array.Length];
                        bool flag36 = paramaters_mpl.AtmosphericalMethod == "Amend.Atmo.model";
                        if (!flag36)
                        {
                            bool flag37 = paramaters_mpl.AtmosphericalMethod == "Atmo.model";
                            if (flag37)
                            {
                                CPPDLL_Composite.AtmosphericalModel(Convert.ToDouble(8.3775804095727811), (double)array.Length, num4, (double)originalDataBase.VertAngle, 532.0, array9, array10);
                            }
                        }
                        float refHeightkmwithSNRthresh = CPPDLL.GetRefHeightkmwithSNRthresh((from o in array
                                                                                             select (float)o).ToArray<float>(), (from o in array3
                                                                                                                                 select (float)o).ToArray<float>(), array.Length, paramaters_mpl.SNRThreshExtin, (float)num4);
                        bool fixReferHeight = paramaters_mpl.FixReferHeight;
                        if (fixReferHeight)
                        {
                            paramaters_mpl.RefHeight532 = refHeightkmwithSNRthresh;
                        }
                        double[] array12 = new double[array.Length];
                        double[] bkScattering_out = new double[array.Length];
                        double[] array13 = new double[20];
                        double[] array14 = new double[20];
                        double[] array15 = new double[20];
                        int num5 = 0;
                        double[] array16 = new double[2];
                        double[] array17 = new double[array.Length];
                        for (int k = 0; k < array17.Length; k++)
                        {
                            array17[k] = 50.0;
                        }
                        double num6 = (double)paramaters_mpl.SNRThreshExtin;
                        CPPDLL_Composite.Extfun_Integral((from o in base.Origional532N[originalDataBase.StartDate]
                                                          select (double)o).ToArray<double>(), array12, bkScattering_out, (double)array.Length, array3, (double)paramaters_mpl.SNRThreshExtin, array17, array10, array9, array13, array15, (double)paramaters_mpl.CloudExtThresh, (double)paramaters_mpl.RefHeight532, num4, 532.0, (double)originalDataBase.VertAngle, (double)(paramaters_mpl.DenoisingExtin ? 1 : 0), (double)(paramaters_mpl.FixUCloudyExtin ? 1 : 0), (double)paramaters_mpl.EchoStart, (double)paramaters_mpl.EchoEnd);
                        for (int l = 0; l < array15.Length; l++)
                        {
                            bool flag38 = array15[l] <= 9.9999999747524271E-07;
                            if (flag38)
                            {
                                break;
                            }
                            num5++;
                        }
                        Dictionary<DateTime, float> cloudBase = base.CloudBase;
                        lock (cloudBase)
                        {
                            base.CloudBase.Add(originalDataBase.StartDate, (float)array13[0]);
                        }
                        Dictionary<DateTime, float> cloudPeak = base.CloudPeak;
                        lock (cloudPeak)
                        {
                            base.CloudPeak.Add(originalDataBase.StartDate, (float)array14[0]);
                        }
                        Dictionary<DateTime, float> cloudTop = base.CloudTop;
                        lock (cloudTop)
                        {
                            base.CloudTop.Add(originalDataBase.StartDate, (float)array15[0]);
                        }
                        Dictionary<DateTime, List<float>> dataExtinc = base.dataExtinc532;
                        lock (dataExtinc)
                        {
                            base.dataExtinc532.Add(originalDataBase.StartDate, (from o in array12.Skip(paramaters_mpl.RemovePoint)
                                                                                select Convert.ToSingle(o * (double)paramaters_mpl.ExtinCOE + (double)paramaters_mpl.ExtinCOE2)).ToList<float>());
                        }
                        double[] array18 = new double[array12.Length];
                        double[] array19 = new double[array12.Length];
                        CPPDLL_Composite.GetPM(array12, (double)array12.Length, (double)paramaters_mpl.PM10RatioA, (double)paramaters_mpl.PM10RatioB, (double)paramaters_mpl.PM10RatioC, array13, array15, (double)num5, num4, (double)(paramaters_mpl.IsPM10OutCloud ? 1 : 0), array18);
                        CPPDLL_Composite.GetPM(array12, (double)array12.Length, (double)paramaters_mpl.PM25RatioA, (double)paramaters_mpl.PM25RatioB, (double)paramaters_mpl.PM25RatioC, array13, array15, (double)num5, num4, (double)(paramaters_mpl.IsPM25OutCloud ? 1 : 0), array19);
                        Dictionary<DateTime, List<float>> dataPmConcentration = base.dataPmConcentration;
                        lock (dataPmConcentration)
                        {
                            base.dataPmConcentration.Add(originalDataBase.StartDate, (from o in array18.Skip(paramaters_mpl.RemovePoint)
                                                                                      select Convert.ToSingle(o * (double)paramaters_mpl.PM10COE)).ToList<float>());
                        }
                        Dictionary<DateTime, List<float>> dataPm25Concentration = base.dataPm25Concentration;
                        lock (dataPm25Concentration)
                        {
                            base.dataPm25Concentration.Add(originalDataBase.StartDate, (from o in array19.Skip(paramaters_mpl.RemovePoint)
                                                                                        select Convert.ToSingle(o * (double)paramaters_mpl.PM25COE)).ToList<float>());
                        }
                        bool isVisibilityDefault = paramaters_mpl.IsVisibilityDefault;
                        double hstart_km;
                        double hend_km;
                        if (isVisibilityDefault)
                        {
                            hstart_km = (double)Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_visibilityStartH"));
                            hend_km = (double)Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_visibilityEndH"));
                        }
                        else
                        {
                            hstart_km = (double)paramaters_mpl.VisibilityStartH;
                            hend_km = (double)paramaters_mpl.VisibilityEndH;
                        }
                        double visibility = CPPDLL_Composite.GetVisibility(array12, num4, (double)array12.Length, hstart_km, hend_km, array13, array15, (double)num5, (double)(paramaters_mpl.IsVisibilityOutCloud ? 1 : 0));
                        Dictionary<DateTime, float> dataVisibility = base.dataVisibility;
                        lock (dataVisibility)
                        {
                            base.dataVisibility.Add(originalDataBase.StartDate, (float)visibility);
                        }
                        bool isAODDefault = paramaters_mpl.IsAODDefault;
                        double hstart_km2;
                        double hend_km2;
                        if (isAODDefault)
                        {
                            hstart_km2 = (double)Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_aodStartLimit"));
                            hend_km2 = (double)Convert.ToSingle(paramaters_mpl.GetFieldDefaultValue("_aodEndLimit"));
                        }
                        else
                        {
                            hstart_km2 = (double)paramaters_mpl.AODStartLimit;
                            hend_km2 = (double)paramaters_mpl.AODEndLimit;
                        }
                        double opticalDepth = CPPDLL_Composite.GetOpticalDepth(array12, array3, num4, hstart_km2, hend_km2, array13, array15, (double)num5, (double)(paramaters_mpl.IsAODOutCloud ? 1 : 0), array12.Length);
                        Dictionary<DateTime, float> dataAOD = base.dataAOD;
                        lock (dataAOD)
                        {
                            base.dataAOD.Add(originalDataBase.StartDate, (float)opticalDepth);
                        }
                        //base.Feature.Add(originalDataBase.StartDate, refHeightkmwithSNRthresh);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
        }
    }
}
