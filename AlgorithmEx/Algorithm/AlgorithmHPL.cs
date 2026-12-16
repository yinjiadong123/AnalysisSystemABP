using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AlgorithmEx.Model;


namespace AlgorithmEx.Model
{
    [RadarType(LIDARTYPE.HPL)]
    public class AlgorithmHPL : AlgorithmBase
    {
        public string SiteName { get; set; }
        public float Temperature { get; set; }

        public float Pressure { get; set; }

        public float Laser_Rate { get; set; }

        public float PluseNumber { get; set; }

        public float  seaLevel { get; set; }

        //原始信号通道数据  1，2，3是小信号，4，5，6是大信号
        /// <summary>
        /// 532P 小
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal1;
        /// <summary>
        /// 532P 拼接
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal11;
        /// <summary>
        /// 532S 小
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal2;
        /// <summary>
        /// 532S 拼接
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal22;
        /// <summary>
        /// 355 小
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal3;
        /// <summary>
        /// 355 拼接
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal33;
        /// <summary>
        /// 532P 大
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal4;
        /// <summary>
        /// 532S 大
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal5;
        /// <summary>
        /// 355 大
        /// </summary>
        public Dictionary<DateTime, List<float>> dataOriginal6;





        //信噪比
        public Dictionary<DateTime, List<float>> dataSNR1;
        Dictionary<DateTime, List<float>> dataSNR2;
        Dictionary<DateTime, List<float>> dataSNR3;


        //消光系数355波长数据
        public Dictionary<DateTime, List<float>> dataExtinc355;
        //后散系数532波长数据
        public Dictionary<DateTime, List<float>> dataScatter532;

        //后散系数355波长数据
        public Dictionary<DateTime, List<float>> dataScatter355;


        //消光系数梯度数据
        Dictionary<DateTime, List<float>> dataGradient;

        //消光系数梯度数据
        Dictionary<DateTime, List<float>> dataWaveLengthExponent;



        //边界层数据 
        Dictionary<DateTime, float> dataPBL;
        //532参考点
        Dictionary<DateTime, float> dataRef532;

        //355参考点
        Dictionary<DateTime, float> dataRef355;
        /// <summary>
        [AlgrithmAttribute(DataType.ChCPRR)]
        public Dictionary<DateTime, List<float>> dataEcho3 { get; private set; }


        [AlgrithmAttribute(DataType.AOD355)]
        public Dictionary<DateTime, float> dataAOD355 { get; private set; }
        public AlgorithmHPL()
        {
            this.LidarType = LIDARTYPE.HPL;
            dataOriginal1 = new Dictionary<DateTime, List<float>>();
            dataOriginal2 = new Dictionary<DateTime, List<float>>();
            dataOriginal3 = new Dictionary<DateTime, List<float>>();
            dataOriginal4 = new Dictionary<DateTime, List<float>>();
            dataOriginal5 = new Dictionary<DateTime, List<float>>();
            dataOriginal6 = new Dictionary<DateTime, List<float>>();
            dataOriginal11 = new Dictionary<DateTime, List<float>>();
            dataOriginal22 = new Dictionary<DateTime, List<float>>();
            dataOriginal33 = new Dictionary<DateTime, List<float>>();
            dataSNR1 = new Dictionary<DateTime, List<float>>();
            dataSNR2 = new Dictionary<DateTime, List<float>>();
            dataSNR3 = new Dictionary<DateTime, List<float>>();
            
            dataExtinc355 = new Dictionary<DateTime, List<float>>();
            dataScatter532 = new Dictionary<DateTime, List<float>>();
            dataScatter355 = new Dictionary<DateTime, List<float>>();
           
            dataGradient = new Dictionary<DateTime, List<float>>();
            dataWaveLengthExponent = new Dictionary<DateTime, List<float>>();

            dataPBL = new Dictionary<DateTime, float>();
            dataRef532 = new Dictionary<DateTime, float>();
            dataRef355 = new Dictionary<DateTime, float>();
            dataEcho3 = new Dictionary<DateTime, List<float>>();
            dataAOD355 = new Dictionary<DateTime, float>();
        }
        public override void AnalysisPBL()
        {
            //throw new NotImplementedException();
        }
        public static float[] org1;
        public override void DataAnalsis(string filename)
        {

                try
                {
               var  paramaters_hpl = paramaters as ParamaterHPL;

                    OriginalDataHPL Data = new OriginalDataHPL(filename);
                SiteName = Data.SiteName;
                Temperature = Data.Temperature;
                Pressure = Data.Pa;
                seaLevel = Data.SeaLevel;
                PluseNumber = Data.LaserShots;
                Laser_Rate = Data.RepetitionRate;
                    float[] inArray1 = null;//0通道原始
                    float[] inArray2 = null;//2通道原始
                    float[] inArray3 = null;//4通道原始
                    float[] inArray11 = null;//1通道原始
                    float[] inArray22 = null;//3通道原始
                    float[] inArray33 = null;//5通道原始
                FileDates.Add(Data.StartDate);
                    if (Data.ChannelInfo == null) return ;
                    if (Data.ChannelInfo.Length > 0)//532P 小
                    {
                        DateTime a = Data.StartDate;
                       dataOriginal1.Add(Data.StartDate, Data.ChannelInfo[0].data);
                        inArray1 = Data.ChannelInfo[0].data.Select((o)=> { return (float)o; }).ToArray();
                        org1 = Data.ChannelInfo[0].data.Select((o) => { return (float)o; }).ToArray();
                    }
                    if (Data.ChannelInfo.Length > 1)//532P 大
                    {
                        dataOriginal4.Add(Data.StartDate, Data.ChannelInfo[1].data.Select((o) => { return (float)o; }).ToList());
                        inArray11 = Data.ChannelInfo[1].data.Select((o) => { return (float)o; }).ToArray();
                    }
                    if (Data.ChannelInfo.Length > 2)//532S 小
                    {
                       dataOriginal2.Add(Data.StartDate, Data.ChannelInfo[2].data);
                        inArray2 = Data.ChannelInfo[2].data.Select((o) => { return (float)o; }).ToArray();
                    }
                    if (Data.ChannelInfo.Length > 3)//532S 大
                    {
                        dataOriginal5.Add(Data.StartDate, Data.ChannelInfo[3].data.Select((o) => { return (float)o; }).ToList());
                    inArray22 = Data.ChannelInfo[3].data.Select((o) => { return (float)o; }).ToArray();
                    }
                    if (Data.ChannelInfo.Length > 4)//355 小
                    {
                    dataOriginal3.Add(Data.StartDate, Data.ChannelInfo[4].data);
                    inArray3 = Data.ChannelInfo[4].data.Select((o) => { return (float)o; }).ToArray();
                    }
                    if (Data.ChannelInfo.Length > 5)//355 大
                    {
                        dataOriginal6.Add(Data.StartDate, Data.ChannelInfo[5].data.Select((o) => { return (float)o; }).ToList());
                    inArray33 = Data.ChannelInfo[5].data.Select((o) => { return (float)o; }).ToArray();
                    }
                    if (inArray1 == null) return ;
                    if (inArray2 == null) return ;
                    float[] effectArray1 = new float[inArray1.Length];
                    float[] effectArray2 = new float[inArray1.Length];
                    float[] effectArray3 = new float[inArray1.Length];
                    float[] outputArrayLast = new float[inArray1.Length];//
                    float[] TeneffectArray1 = new float[inArray1.Length];
                    float[] TeneffectArray2 = new float[inArray1.Length];
                    float[] TeneffectArray3 = new float[inArray1.Length];

                    //输出回波信号，PRR
                    float[] outArray1 = new float[inArray1.Length];//
                    float[] outArray2 = new float[inArray1.Length];//
                    float[] outArray3 = new float[inArray1.Length];//
                    float[] TenoutArray1 = new float[inArray1.Length];//
                    float[] TenoutArray2 = new float[inArray1.Length];//
                    float[] TenoutArray3 = new float[inArray1.Length];//


                    float[] outputArray1 = new float[inArray1.Length];//
                    float[] outputArray2 = new float[inArray1.Length];//
                    float[] outputArray3 = new float[inArray1.Length];//
                    float[] TenoutputArray1 = new float[inArray1.Length];//
                    float[] TenoutputArray2 = new float[inArray1.Length];//
                    float[] TenoutputArray3 = new float[inArray1.Length];//


                    float[] outArray4 = new float[inArray1.Length];
                    //  float[] outArraypbl = new float[inArray1.Length];//用于计算导入查看边界层PRR（管云霞边界层修改）
                    //信噪比
                    float[] outRatioArray1 = new float[outArray1.Length];
                    float[] outRatioArray2 = new float[outArray1.Length];
                    float[] outRatioArray3 = new float[outArray1.Length];
                    float[] outExtin532Array = new float[outArray1.Length];
                    float[] outExtin355Array = new float[outArray3.Length];
                    float[] TenoutRatioArray1 = new float[outArray1.Length];
                    float[] TenoutRatioArray2 = new float[outArray1.Length];
                    float[] TenoutRatioArray3 = new float[outArray1.Length];
                    float[] TenoutExtin532Array = new float[outArray1.Length];
                    float[] TenoutExtin355Array = new float[outArray3.Length];

                    float[] outExtin355ArrayAtmo = new float[outArray3.Length];
                    float[] outExtin532ArrayAtmo = new float[outArray3.Length];

                    float[] outScatter532ArrayAtmo = new float[outArray1.Length];
                    float[] outScatter355ArrayAtmo = new float[outArray1.Length];

                    float[] outScatter355Array = new float[outArray1.Length];
                    float[] outScatter532Array = new float[outArray1.Length];
                    float[] TenoutScatter355Array = new float[outArray1.Length];
                    float[] TenoutScatter532Array = new float[outArray1.Length];

                    float[] outMoldensity532Array = new float[outArray1.Length];
                    float[] outMoldensity355Array = new float[outArray1.Length];
                    float[] ref532 = new float[1];
                    float[] ref355 = new float[1];
                    float[] Tenref532 = new float[1];
                    float[] Tenref355 = new float[1];

                    float[] outWaveLengthArray = new float[outExtin355Array.Length];//波长指数
                    float[] TenoutWaveLengthArray = new float[outExtin355Array.Length];//波长指数

                    float[] cloudbase = new float[20];
                    float[] cloudtop = new float[20];
                    float[] Tencloudbase = new float[20];
                    float[] Tencloudtop = new float[20];
                    List<float[]> cloud = new List<float[]>();
                    int cloudNumEx;
                    HeightInverval = Data.ChannelInfo[0].SpatialResolution;


                //雷达比  

                        float[] lidar532 = new float[outArray1.Length];
                        float[] lidar355 = new float[outArray1.Length];

                        for (int i = 0; i < outArray1.Length; i++)
                        {
                            lidar532[i] = 50;
                            lidar355[i] = 60;
                        }


                    #region 空间分辨率
                    dataSpatialResolution.Add(Data.StartDate, HeightInverval);
                    #endregion

                    #region 信号校正

                    //      double[] signal = new double[23] { 0.688618834587809, 0.688618834587809, 0.688618834587809, 0.688618834587809, 0.688618834587809, 0.688618834587809, 0.688618834587809, 0.688618834587809, 0.737551519097933, 0.780803147132215, 0.818869406457548, 0.852198904812065, 0.881198199136990, 0.906236222967852, 0.927648191857048, 0.945739055065126, 0.960786551966466, 0.973043923351459, 0.982742320814485, 0.990092951484137, 0.995288990305833, 0.998507287784234, 0.999909897415506 };
                    //      float[] signalk = new float[23];
                    //      for (int i = 0; i < 23; i++)
                    //      {
                    //          signalk[i] = (float)signal[i];
                    //      }


                    //      float[] signaloutput1 = new float[inArray1.Length];
                    //      float[] signaloutput11 = new float[inArray11.Length];
                    //      float[] signaloutput2 = new float[inArray2.Length];
                    //      float[] signaloutput22 = new float[inArray22.Length];
                    //      float[] signaloutput3 = new float[inArray3.Length];
                    //      float[] signaloutput33 = new float[inArray33.Length];

                    //      {
                    //          CPPDLL_HPL.SignalCorrection(inArray1, signalk, signaloutput1, inArray1.Length, signalk.Length);


                    //          inArray1 = signaloutput1;
                    //          CPPDLL_HPL.SignalCorrection(inArray11, signalk, signaloutput11, inArray11.Length, signalk.Length);
                    //          inArray11 = signaloutput11;

                    //          CPPDLL_HPL.SignalCorrection(inArray2, signalk, signaloutput2, inArray2.Length, signalk.Length);
                    //          inArray2 = signaloutput2;
                    //          CPPDLL_HPL.SignalCorrection(inArray22, signalk, signaloutput22, inArray22.Length, signalk.Length);
                    //          inArray22 = signaloutput22;
                    //          CPPDLL_HPL.SignalCorrection(inArray3, signalk, signaloutput3, inArray3.Length, signalk.Length);
                    //          inArray3 = signaloutput3;
                    //          CPPDLL_HPL.SignalCorrection(inArray33, signalk, signaloutput33, inArray33.Length, signalk.Length);
                    //          inArray33 = signaloutput33;
                    //      }

                    #endregion
                    //DataManager.GetInstance().InitLidarAlgorithm();

                    #region 回波信号 信噪比

                    CPPDLL_HPL.GetPRR(inArray1, inArray11, effectArray1, outArray1, outRatioArray1, inArray1.Length, 0, paramaters_hpl.A532P, HeightInverval, paramaters_hpl.EchoStart, paramaters_hpl.EchoEnd, paramaters_hpl.SignalSplicing, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength, paramaters_hpl.SmoothTimes);

                    float[] out1 = new float[inArray1.Length];
                    for (int i = 0; i < inArray1.Length; i++)//取绝对值
                    {
                        outArray1[i] = Math.Abs(outArray1[i]);
                    }
                 



                    CPPDLL_HPL.GetPRR(inArray2, inArray22, effectArray2, outArray2, outRatioArray2, inArray2.Length, 0, paramaters_hpl.A532S, HeightInverval, paramaters_hpl.EchoStart, paramaters_hpl.EchoEnd, paramaters_hpl.SignalSplicing, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength, paramaters_hpl.SmoothTimes);
                    

                    if (inArray3 != null)
                    {
                        CPPDLL_HPL.GetPRR(inArray3, inArray33, effectArray3, outArray3, outRatioArray3, inArray3.Length, 0, paramaters_hpl.A355, HeightInverval, paramaters_hpl.EchoStart, paramaters_hpl.EchoEnd, paramaters_hpl.SignalSplicing, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength, paramaters_hpl.SmoothTimes);

                    }
                    TeneffectArray1 = PingHua(effectArray1);
                    dataOriginal11.Add(Data.StartDate, TeneffectArray1.ToList());
                    TeneffectArray2 = PingHua(effectArray2);
                    dataOriginal22.Add(Data.StartDate, TeneffectArray2.ToList());
                    if (inArray3 != null)
                    {
                        TeneffectArray3 = PingHua(effectArray3);
                        dataOriginal33.Add(Data.StartDate, TeneffectArray3.ToList());
                    }


                    if (paramaters_hpl.OverlapCorrect)
                    {

                        CPPDLL_HPL.SignalOverlap(outArray1, paramaters_hpl.CorrectData532p.ToArray(), outputArray1, outArray1.Length);
                        CPPDLL_HPL.SignalOverlap(outArray2, paramaters_hpl.CorrectData532s.ToArray(), outputArray2, outArray2.Length);
                        CPPDLL_HPL.SignalOverlap(outArray3, paramaters_hpl.CorrectData355.ToArray(), outputArray3, outArray3.Length);
                        TenoutputArray1 = PingHua(outputArray1);
                        dataEcho1.Add(Data.StartDate, TenoutputArray1.ToList<float>());//回波信号
                        TenoutputArray2 = PingHua(outputArray2);
                        dataEcho2.Add(Data.StartDate, TenoutputArray2.ToList<float>());
                        if (inArray3 != null)
                        {
                            TenoutputArray3 = PingHua(outputArray3);
                            dataEcho3.Add(Data.StartDate, TenoutputArray3.ToList<float>());
                        }
                    }
                    else
                    {
                        TenoutArray1 = PingHua(outArray1);
                        dataEcho1.Add(Data.StartDate, TenoutArray1.ToList<float>());//回波信号
                        TenoutArray2 = PingHua(outArray2);
                        dataEcho2.Add(Data.StartDate, TenoutArray2.ToList<float>());
                        if (inArray3 != null)
                        {
                            TenoutArray3 = PingHua(outArray3);
                            dataEcho3.Add(Data.StartDate, TenoutArray3.ToList<float>());

                            outputArray3 = outArray3;
                        }
                        outputArray1 = outArray1;
                        outputArray2 = outArray2;

                    }

                    TenoutRatioArray1 = PingHua(outRatioArray1);
                    dataSNR1.Add(Data.StartDate, TenoutRatioArray1.ToList<float>());//信噪比
                    TenoutRatioArray2 = PingHua(outRatioArray2);
                    dataSNR2.Add(Data.StartDate, TenoutRatioArray2.ToList<float>());
                    if (inArray3 != null)
                    {
                        TenoutRatioArray3 = PingHua(outRatioArray3);
                        dataSNR3.Add(Data.StartDate, TenoutRatioArray3.ToList<float>());
                    }
                    //     outputArrayLast = PingHua(outArraypbl);
                    // datachopbl.Add(Data.StartDate, outputArrayLast.ToList<float>());//用于绘制导入查看边界层散点图（管云霞边界层修改）
                    #endregion

                    #region 消光532 355 云信息
                    //默认情况下的计算标准大气模式

                    float sm = Convert.ToSingle(8 * Math.PI / 3);
                    if (!paramaters_hpl.Atmo && !paramaters_hpl.AtmoPT)
                    {
                        CPPDLL_HPL.AtmosphericalModel(outExtin532ArrayAtmo, outScatter532ArrayAtmo, sm, outArray1.Length, HeightInverval, 532);//大气分子模式下的消光
                        if (inArray3 != null)

                            CPPDLL_HPL.AtmosphericalModel(outExtin355ArrayAtmo, outScatter355ArrayAtmo, sm, outArray1.Length, HeightInverval, 355);

                    }
                    else if (!paramaters_hpl.Atmo && paramaters_hpl.AtmoPT)
                    {
                        CPPDLL_HPL.AtmosphericalModelwithTemPre(outExtin532ArrayAtmo, outScatter532ArrayAtmo, outMoldensity532Array, sm, outArray1.Length, paramaters_hpl.LidarT, paramaters_hpl.LidarP, Convert.ToSingle(287.05), Convert.ToSingle(9.80665), Convert.ToSingle(0.0065), HeightInverval, 532);
                        if (inArray3 != null)

                            CPPDLL_HPL.AtmosphericalModelwithTemPre(outExtin355ArrayAtmo, outScatter355ArrayAtmo, outMoldensity355Array, sm, outArray1.Length, paramaters_hpl.LidarT, paramaters_hpl.LidarP, Convert.ToSingle(287.05), Convert.ToSingle(9.80665), Convert.ToSingle(0.0065), HeightInverval, 355);

                    }
                    else if (paramaters_hpl.Atmo && !paramaters_hpl.AtmoPT)
                    {
                        CPPDLL_HPL.GetInterpolationDataforAtmosphericalModel(paramaters_hpl.LidarAtmoHeight.ToArray(), paramaters_hpl.LidarAtmoExtin532.ToArray(), outArray1.Length, HeightInverval, outExtin532ArrayAtmo, outArray1.Length);
                        if (inArray3 != null)

                            CPPDLL_HPL.GetInterpolationDataforAtmosphericalModel(paramaters_hpl.LidarAtmoHeight.ToArray(), paramaters_hpl.LidarAtmoExtin355.ToArray(), outArray1.Length, HeightInverval, outExtin355ArrayAtmo, outArray1.Length);
                        CPPDLL_HPL.GetInterpolationDataforAtmosphericalModel(paramaters_hpl.LidarAtmoHeight.ToArray(), paramaters_hpl.LidarAtmoScatter532.ToArray(), outArray1.Length, HeightInverval, outScatter532ArrayAtmo, outArray1.Length);
                        if (inArray3 != null)

                            CPPDLL_HPL.GetInterpolationDataforAtmosphericalModel(paramaters_hpl.LidarAtmoHeight.ToArray(), paramaters_hpl.LidarAtmoScatter355.ToArray(), outArray1.Length, HeightInverval, outScatter355ArrayAtmo, outArray1.Length);

                    }

                    if (paramaters_hpl.RefMehod == "信噪比阈值")
                    {
                        ref532[0] = CPPDLL_HPL.GetRefHeightkmwithSNRthresh(outArray1, outRatioArray1, outArray1.Length, paramaters_hpl.SNRThreshExtin, HeightInverval);
                        if (inArray3 != null)

                            ref355[0] = CPPDLL_HPL.GetRefHeightkmwithSNRthresh(outArray3, outRatioArray3, outArray3.Length, paramaters_hpl.SNRThreshExtin, HeightInverval);

                    }
                    else if (paramaters_hpl.RefMehod == "大气模式")
                    {
                        ref532[0] = CPPDLL_HPL.GetRefHeightkmwithAtmospherical(outArray1, outExtin532ArrayAtmo, outMoldensity532Array, outArray1.Length, paramaters_hpl.EchoStart, paramaters_hpl.EchoEnd, HeightInverval);
                        if (inArray3 != null)

                            ref355[0] = CPPDLL_HPL.GetRefHeightkmwithAtmospherical(outArray3, outExtin355ArrayAtmo, outMoldensity355Array, outArray3.Length,  paramaters_hpl.EchoStart, paramaters_hpl.EchoEnd, HeightInverval);
                    }
                    else if (paramaters_hpl.RefMehod == "固定参考点")
                    {
                        ref532[0] = paramaters_hpl.RefHeight532;
                        if (inArray3 != null)

                            ref355[0] = paramaters_hpl.RefHeight355;

                    }

                    float Ref532 = Convert.ToSingle(CPPDLL_HPL.FindIndex(outArray1.Select(o => (double)o).ToArray(), outArray1.Length, Convert.ToDouble(ref532[0] / HeightInverval)));
                    Ref532 = Ref532 * HeightInverval;
                    Tenref532[0] = PingHua(Ref532);
                    dataRef532.Add(Data.StartDate, Tenref532[0]);//参考点
                    float Ref355 = 0.0f;
                    if (inArray3 != null)
                    {
                        Ref355 = Convert.ToSingle(CPPDLL_HPL.FindIndex(outArray3.Select(o => (double)o).ToArray(), outArray3.Length, Convert.ToDouble(ref355[0] / HeightInverval)));
                        Ref355 = Ref355 * HeightInverval;
                        if (Ref355 == null) Ref355 = ref355[0];
                        Tenref355[0] = PingHua(Ref355);
                        dataRef355.Add(Data.StartDate, Tenref355[0]);



                    }
                    float[] cloudbase355 = new float[20];
                    float[] cloudtop355 = new float[20];
                    if (paramaters_hpl.InvertionMethod == "积分法")
                    {
                        CPPDLL_HPL.Extfun_Integral(outputArray1, outExtin532Array, outArray1.Length, outRatioArray1, paramaters_hpl.SNRThreshDepol, lidar532, outScatter532ArrayAtmo, outExtin532ArrayAtmo, cloudbase, cloudtop, Convert.ToSingle(1.0), Ref532, HeightInverval, 532, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength, paramaters_hpl.SmoothTimes);
                        if (inArray3 != null)

                            CPPDLL_HPL.Extfun_Integral(outputArray3, outExtin355Array, outArray3.Length, outRatioArray3,  paramaters_hpl.SNRThreshDepol, lidar355, outScatter355ArrayAtmo, outExtin355ArrayAtmo, cloudbase355, cloudtop355, Convert.ToSingle(2.0), Ref355, HeightInverval, 355, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength, paramaters_hpl.SmoothTimes);

                    }

                    else if (paramaters_hpl.InvertionMethod == "迭代法")
                    {
                        CPPDLL_HPL.Extfun_Fernald(outputArray1, outExtin532Array, outArray1.Length, outRatioArray1,  paramaters_hpl.SNRThreshDepol, lidar532, outScatter532ArrayAtmo, outExtin532ArrayAtmo, cloudbase, cloudtop, Convert.ToSingle(1.0), Ref532, HeightInverval, 532, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength,  paramaters_hpl.SmoothTimes);
                        if (inArray3 != null)

                            CPPDLL_HPL.Extfun_Fernald(outputArray3, outExtin355Array, outArray3.Length, outRatioArray3,  paramaters_hpl.SNRThreshDepol, lidar355, outScatter355ArrayAtmo, outExtin355ArrayAtmo, cloudbase355, cloudtop355, Convert.ToSingle(2.0), Ref355, HeightInverval, 355, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength,  paramaters_hpl.SmoothTimes);
                    }
                    else if (paramaters_hpl.InvertionMethod == "斜率法")
                    {
                        CPPDLL_HPL.Extfun_Slope(outputArray1, outExtin532Array, outArray1.Length, outRatioArray1,  paramaters_hpl.SNRThreshDepol, lidar532, outScatter532ArrayAtmo, outExtin532ArrayAtmo, cloudbase, cloudtop, Convert.ToSingle(1.0), Ref532, HeightInverval, 532, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength,  paramaters_hpl.SmoothTimes);
                        if (inArray3 != null)

                            CPPDLL_HPL.Extfun_Slope(outputArray3, outExtin355Array, outArray3.Length, outRatioArray3,  paramaters_hpl.SNRThreshDepol, lidar355, outScatter355ArrayAtmo, outExtin355ArrayAtmo, cloudbase355, cloudtop355, Convert.ToSingle(2.0), Ref355, HeightInverval, 355, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength,  paramaters_hpl.SmoothTimes);

                    }
                    else if (paramaters_hpl.InvertionMethod == "RF法")
                    {
                        CPPDLL_HPL.Extfun_RF(outputArray1, outExtin532Array, outArray1.Length, outRatioArray1,  paramaters_hpl.SNRThreshDepol, lidar532, outScatter532ArrayAtmo, outExtin532ArrayAtmo, cloudbase, cloudtop, Convert.ToSingle(1.0), Ref532, HeightInverval, 532, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength,  paramaters_hpl.SmoothTimes);
                        if (inArray3 != null)
                            CPPDLL_HPL.Extfun_RF(outputArray3, outExtin355Array, outArray3.Length, outRatioArray3,  paramaters_hpl.SNRThreshDepol, lidar355, outScatter355ArrayAtmo, outExtin355ArrayAtmo, cloudbase355, cloudtop355, Convert.ToSingle(2.0), Ref355, HeightInverval, 355, paramaters_hpl.Denoising, paramaters_hpl.FixUCloudyExtin, paramaters_hpl.IsSmooth, paramaters_hpl.WindowLength,  paramaters_hpl.SmoothTimes);

                    }
                    for (int i = 0; i < outExtin532Array.Length; i++)
                    {
                        if (paramaters_hpl.exta532 > 0)
                            outExtin532Array[i] = outExtin532Array[i] * paramaters_hpl.exta532 + paramaters_hpl.extb532;
                        if (inArray3 != null)
                            if (paramaters_hpl.exta355 > 0)
                                outExtin355Array[i] = outExtin355Array[i] * paramaters_hpl.exta355 + paramaters_hpl.extb355;

                    }
                    cloudNumEx = 0;
                    for (int i = 0; i < 10; i++)
                    {
                        if (cloudbase[i] == 0)
                            break;
                        cloudbase[2] = 0.03f;
                        cloudtop[2] = 0.03f;
                        cloudNumEx += 1;
                    }

                    TenoutExtin532Array = PingHua(outExtin532Array);
                    dataExtinc532.Add(Data.StartDate, TenoutExtin532Array.ToList<float>());//消光系数

                    if (inArray3 != null)
                    {
                        TenoutExtin355Array = PingHua(outExtin355Array);
                        dataExtinc355.Add(Data.StartDate, TenoutExtin355Array.ToList<float>());//消光系数
                    }
                    cloud = PingHuaOne(cloudbase, cloudtop);
                    Tencloudbase = cloud[0];
                    CloudBase.Add(Data.StartDate, Tencloudbase[0]);//云信息
                    Tencloudtop = cloud[1];
                    CloudTop.Add(Data.StartDate, Tencloudtop[0]);
                    #endregion

                    #region 退偏比
                    float[] outDepolArray = new float[outArray1.Length];
                    float[] outDepolArray1 = new float[outArray1.Length];
                    float[] TenoutDepolArray1 = new float[outArray1.Length];

                    CPPDLL_HPL.GetDepolarization(outArray1, outArray2, outDepolArray, outRatioArray1, outRatioArray2,  paramaters_hpl.SNRThreshDepol, outArray1.Length, paramaters_hpl.DepolFactor, paramaters_hpl.Denoising);
                    if (outDepolArray != null)
                        for (int i = 0; i < outDepolArray.Length; i++)
                        {
                            if (outDepolArray[i] < 0)
                                outDepolArray1[i] = 0;
                            else outDepolArray1[i] = outDepolArray[i];
                        }
                    outDepolArray = null;

                    TenoutDepolArray1 = PingHua(outDepolArray1);
                    dataDepol.Add(Data.StartDate, TenoutDepolArray1.ToList<float>());
               

                #endregion

                #region PM10  pm2.5
                float[] outPmConcentration = new float[outExtin532Array.Length];
                    float[] outPm25Concentration = new float[outExtin532Array.Length];
                    float[] TenoutPmConcentration = new float[outExtin532Array.Length];
                    float[] TenoutPm25Concentration = new float[outExtin532Array.Length];


                    CPPDLL_HPL.GetPM(outExtin532Array, outPmConcentration, outExtin532Array.Length, paramaters_hpl.PM10RatioA, paramaters_hpl.PM10RatioB, paramaters_hpl.PM10RatioC, cloudbase, cloudtop, cloudNumEx, HeightInverval, paramaters_hpl.IsPM10OutCloud);
                    CPPDLL_HPL.GetPM(outExtin532Array, outPm25Concentration, outExtin532Array.Length, (float)paramaters_hpl.PM25RatioA,paramaters_hpl.PM25RatioB,paramaters_hpl.PM25RatioC, cloudbase, cloudtop, cloudNumEx, HeightInverval, paramaters_hpl.IsPM25OutCloud);
                    TenoutPm25Concentration = PingHua(outPm25Concentration);
                    dataPm25Concentration.Add(Data.StartDate, TenoutPm25Concentration.ToList<float>());
                    TenoutPmConcentration = PingHua(outPmConcentration);
                    dataPmConcentration.Add(Data.StartDate, TenoutPmConcentration.ToList<float>());

                    #endregion


                    #region 能见度

                    //能见度


                    float visibilityValue = CPPDLL_HPL.GetVisibility(outExtin532Array, Data.ChannelInfo[0].SpatialResolution, outExtin532Array.Length, paramaters_hpl.VisibilityStartH, paramaters_hpl.VisibilityEndH, cloudbase, cloudtop, cloudNumEx, paramaters_hpl.IsVisibilityOutCloud /* endVisibility*/);
                    //visibilityValue = visibilityValue * paramaters_hpl.visibilitya + paramaters_hpl.visibilityb;
                    float TenvisibilityValue = PingHua(visibilityValue);
                    dataVisibility.Add(Data.StartDate, TenvisibilityValue);


                    #endregion


                    #region 光学厚度


                    //光学厚度
                    float fAodData = CPPDLL_HPL.GetOpticalDepth(outExtin532Array, outRatioArray1, Data.ChannelInfo[0].SpatialResolution, paramaters_hpl.AODStartLimit, paramaters_hpl.AODEndLimit, cloudbase, cloudtop, cloudNumEx, paramaters_hpl.IsAODOutCloud);//CPPDLL_HPL.GetOpticalDepth(outExtin532Array, Data.ChannelInfo[0].SpatialResolution, AODStartLimit, endAOD);
                    //fAodData = fAodData * paramaters_hpl.aoda + paramaters_hpl.aodb;
                    float TenfAodData = PingHua(fAodData);
                    dataAOD.Add(Data.StartDate, TenfAodData);
                float fAodData355 = CPPDLL_HPL.GetOpticalDepth(outExtin355Array, outRatioArray3, Data.ChannelInfo[5].SpatialResolution, paramaters_hpl.AODStartLimit, paramaters_hpl.AODEndLimit, cloudbase, cloudtop, cloudNumEx, paramaters_hpl.IsAODOutCloud);//CPPDLL_HPL.GetOpticalDepth(outExtin532Array, Data.ChannelInfo[0].SpatialResolution, AODStartLimit, endAOD);
                                                                                                                                                                                                                                                              //fAodData = fAodData * paramaters_hpl.aoda + paramaters_hpl.aodb;
                float TenfAodData355 = PingHua(fAodData355);
                dataAOD355.Add(Data.StartDate, TenfAodData355);


                #endregion




                #region 后散
                CPPDLL_HPL.GetBkScattering(outExtin532Array, outScatter532Array,lidar532, outExtin532Array.Length);
                    if (inArray3 != null)

                        CPPDLL_HPL.GetBkScattering(outExtin355Array, outScatter355Array,lidar355, outExtin355Array.Length);

                    TenoutScatter532Array = PingHua(outScatter532Array);
                    dataScatter532.Add(Data.StartDate, TenoutScatter532Array.ToList<float>());//后散系数
                    if (inArray3 != null)
                    {
                        TenoutScatter355Array = PingHua(outScatter355Array);
                        dataScatter355.Add(Data.StartDate, TenoutScatter355Array.ToList<float>());//后散系数
                    }

                    #endregion

                    #region 波长指数
                    if (inArray3 != null)
                    {
                        CPPDLL_HPL.WaveIndex(outWaveLengthArray, outExtin532Array, outExtin355Array, outExtin532Array.Length, 532.0f, 355.0f);
                        TenoutWaveLengthArray = PingHua(outWaveLengthArray);
                    }
                    dataWaveLengthExponent.Add(Data.StartDate, TenoutWaveLengthArray.ToList<float>());
                    #endregion



                    #region 边界层 

                    double PBL = CPPDLL_HPL.FindPBL(outArray1.Select(o => (double)o).ToArray(), outArray1.Length, paramaters_hpl.PBLMax);
                    float PBLhight = PingHua(Convert.ToSingle(PBL));
                    PBLhight = Convert.ToSingle(PBL) * HeightInverval;

                    dataPBL.Add(Data.StartDate, PBLhight);
                 
                    #endregion
                }
                catch (Exception ex)
            {
                throw ex;
            }
        }

        private float[] PingHua(float[] array)
        {
            float[] arrayLast = new float[array.Length];
           var  paramaters_hpl = paramaters as ParamaterHPL;
            if (paramaters_hpl.times >= 0)
            {
                for (int j = 0; j < paramaters_hpl.times; j++)
                {
                    arrayLast[j] = 0;
                }
                for (int i = paramaters_hpl.times; i < array.Length; i++)
                {

                    arrayLast[i] = array[i - paramaters_hpl.times];
                }
            }
            else
            {
                for (int i = 0; i < array.Length + paramaters_hpl.times; i++)
                {

                    arrayLast[i] = array[i - paramaters_hpl.times];
                }
                for (int j = array.Length + paramaters_hpl.times; j < array.Length; j++)
                {
                    arrayLast[j] = 0;
                }

            }

            return arrayLast;
        }
        private float PingHua(float array)
        {
            var paramaters_hpl = paramaters as ParamaterHPL;
            float arrayLast = array + paramaters_hpl.times * 7.5f / 1000.0f;
            return arrayLast;
        }

        private List<float[]> PingHuaOne(float[] array1, float[] array2)
        {
            var paramaters_hpl = paramaters as ParamaterHPL;
            List<float[]> arrayLast = new List<float[]>();
            float[] array11 = new float[array1.Length];
            float[] array22 = new float[array2.Length];

            for (int i = 0, j = 0; i < array1.Length; i++)
            {
                if (array1[i] != 0 && array1[i] >= 0.5f)
                {
                    array11[j] = array1[i] + paramaters_hpl.times * 7.5f / 1000.0f;
                    array22[j] = array2[i] + paramaters_hpl.times * 7.5f / 1000.0f;
                    j++;
                }
                else continue;
            }
            arrayLast.Add(array11);
            arrayLast.Add(array22);
            return arrayLast;
        }

        public override void ClearCache()
        {
            base.ClearCache();
            if (dataOriginal1 != null) dataOriginal1.Clear();
            if (dataOriginal2 != null) dataOriginal2.Clear();
            if (dataOriginal3 != null) dataOriginal3.Clear();
            if (dataOriginal11 != null) dataOriginal1.Clear();
            if (dataOriginal22 != null) dataOriginal2.Clear();
            if (dataOriginal33 != null) dataOriginal3.Clear();
            if (dataOriginal4 != null) dataOriginal4.Clear(); 
            if (dataOriginal5 != null) dataOriginal5.Clear();
            if (dataOriginal6 != null) dataOriginal6.Clear();
            if (dataEcho1 != null) dataEcho1.Clear();
            if (dataEcho2 != null) dataEcho2.Clear();
            if (dataEcho3 != null) dataEcho3.Clear();
            if (dataSNR1 != null) dataSNR1.Clear();
            if (dataSNR2 != null) dataSNR2.Clear();
            if (dataSNR3 != null) dataSNR3.Clear();
            if (dataExtinc532 != null) dataExtinc532.Clear();
            if (dataExtinc355 != null) dataExtinc355.Clear();
            if (dataScatter532 != null) dataScatter532.Clear();
            if (dataScatter355 != null) dataScatter355.Clear();
            if (dataDepol != null) dataDepol.Clear();
            if (dataGradient != null) dataGradient.Clear();
            if (dataWaveLengthExponent != null) dataWaveLengthExponent.Clear();
            if (dataPmConcentration != null) dataPmConcentration.Clear();
            if (dataPm25Concentration != null) dataPm25Concentration.Clear();
            if (dataPBL != null) dataPBL.Clear();
            if (dataRef532 != null) dataRef532.Clear();
            if (dataRef355 != null) dataRef355.Clear();
            if (dataAOD != null) dataAOD.Clear();
            if (dataAOD355 != null) dataAOD355.Clear();
            if (dataSpatialResolution != null) dataSpatialResolution.Clear();
            if (dataVisibility != null) dataVisibility.Clear();
        }
    }
}
