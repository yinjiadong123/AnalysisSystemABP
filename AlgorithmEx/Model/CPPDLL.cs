using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace AlgorithmEx.Model
{
    public static class CPPDLL
    {
        public const string AlgorithmDllFullPath = @"dll/LidarDllPackaging.dll";
        #region 扫描雷达算法
        /// <summary>
        /// 中值滤波（平滑处理）
        /// </summary>
        /// <param name="AvgWidth"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static float[] AverageSmooth(int AvgWidth, float[] data)
        {
            float[] reData = new float[data.Length];
            Array.Copy(data, reData, data.Length);
            int len = data.Length;
            if (len > 5000) len = 5000;
            if (AvgWidth < data.Length && len > 2)
            {
                int leftwid = AvgWidth / 2;
                int rightwid = AvgWidth - leftwid - 1;
                for (int i = leftwid; i < len - rightwid; i++)
                {
                    float sum = 0;
                    float max = float.MinValue;
                    float min = float.MaxValue;
                    for (int k = 0; k < AvgWidth; k++)
                    {
                        if (data[i - leftwid + k] > max)
                            max = data[i - leftwid + k];
                        if (data[i - leftwid + k] < min)
                            min = data[i - leftwid + k];
                        sum = sum + data[i - leftwid + k];
                    }
                    reData[i] = (sum - max - min) / (AvgWidth - 2);
                }
            }
            return reData;
        }





        /// <summary>
        /// 莱茵达法则求出背景噪声
        /// </summary>
        /// <param name="data"></param>
        /// <param name="clip"></param>
        /// <returns></returns>
        private static List<float> GetDataAvg(List<float> data, float clip, bool isMin = false)
        {
            if (data == null) return data;
            float dealAvg = 0;
            double std = 0;
            double clipValue = 0;
            bool isEndSTD = true;
            List<float> dataIndex = new float[data.Count].ToList<float>();
            dealAvg = data.Average();

            while (isEndSTD)
            {
                std = 0;

                foreach (float item in data)
                {
                    std += Math.Pow(dealAvg - item, 2); //将平均值减去原始数据的平方求和
                }
                std = Math.Sqrt(std / data.Count);     //将求到的和除以原始数据不为零的个数开平方
                if (clip >= 0.5) clip -= 0.2f;
                clipValue = std * clip;       //将我们设置的clipValue值*clip(上面得到的数值)+原始数据平均数
                isEndSTD = false;
                for (int i = 0; i < data.Count; i++)
                {
                    if (Math.Abs(data[i] - dealAvg) > clipValue)//如果大于clipValue
                    {
                        data[i] = dealAvg;
                        dataIndex[i] = -1;
                        isEndSTD = true;
                    }
                    if (dataIndex[i] == -1 && isMin)
                    {
                        data[i] = dealAvg;
                    }
                }
                if (isMin)
                {
                    if (data.Where(x => x > 0).Count<float>() > 0)
                    {
                        dealAvg = data.Where(x => x > 0).Min();
                    }
                }
                else
                    dealAvg = data.Average();
            }

            return data;
        }

        public static float[] GetSNR(float[] Data, float bkstart_km, float bkend_km, float BinWidth_km)
        {
            //这是NSF方法求解真正的信噪比
            //现在要考虑的是数据输入和计算过程中的异常处理
            List<float> SNR = new List<float>();
            int startIndex = (int)(bkstart_km / BinWidth_km);
            int endIndex = (int)(bkend_km / BinWidth_km);
            int Point_Number = endIndex - startIndex;
            double Temp_1 = 0.0;
            double Temp_2 = 0.0;
            for (int i = startIndex; i < endIndex; i++)
            {
                Temp_1 += Data[i] * Data[i];
                Temp_2 += Data[i];
            }
            //注意该值可能为负值 考虑NSF_Squared的物理意义 衡量探测器的电子特性 将其变为绝对值
            double Average_bk = Temp_2 / Point_Number;
            //该结果摘自《实验误差原理与数据处理》1.3.2偏差关于标准偏差的分析
            double Standard_Error_bk_Squared = (Temp_1 - Temp_2 * Temp_2 / Point_Number) / (Point_Number - 1);
            double Temp_Average_bk = Math.Abs(Average_bk);
            double NSF_Squared = Standard_Error_bk_Squared / Temp_Average_bk;
            for (int i = 0; i < Data.Length; i++)
            {
                double Useful_Signal = Data[i] - Average_bk;
                //假若这个即将要开方的数值有可能为负值
                //因为这里的物理意义为噪声的幅度平方,假若为负值，那么直接abs
                double Random_Error_Squared = NSF_Squared * Useful_Signal + NSF_Squared * Average_bk + Standard_Error_bk_Squared / Point_Number;
                double Random_Error = Math.Sqrt(Math.Abs(Random_Error_Squared));
                float Temp_SNR = Convert.ToSingle(Useful_Signal / Random_Error);
                SNR.Add(Temp_SNR);
            }
            return SNR.ToArray();
        }



        #region 高洁新增算法 噪声优化


        ///进行几何重叠因子校正
        //函数说明:
        //输入说明：
        // PRR: 距离平方校正信号
        // CorrectionFactor：几何重叠因子（数组，外部获取）
        // NumofBins：数组长度
        //输出说明：
        // PRROutput:校正后的PRR
        [DllImport(AlgorithmDllFullPath)]
        public static extern void SignalOverlap(float[] PRR, float[] CorrectionFactor, float[] PRROutput, int NumofBins);


        /// <summary>
        /// 回波信号
        /// </summary>
        //Signal：输入的信号（数组，长度2001）
        //NumofBins：Signal的长度
        //BinWidth_km：空间分辨率 km
        //Start_km：背景扣除开始高度 km
        //End_km：背景扣除结束高度 km
        //Smoothornot：是否进行平滑（bool型，true则执行平滑，否则不执行）
        //Windowlength：单次平滑的窗口长度
        //Smoothtime：平滑的次数（大于等于1的整数）
        //输出参数说明：
        //PRR：输出的距离平方校正信号（数组，长度2001）
        //SNR:输出的信噪比（数组，长度2001）
        [DllImport(AlgorithmDllFullPath)]//新的PRR
        public static extern void GetPRR(long[] Signal, float[] PRR, float[] SNR, int NumofBins, float Uselessnum, float BinWidth_km, float Start_km, float End_km, bool Smoothornot, int Windowlength, int Smoothtime);


        [DllImport(AlgorithmDllFullPath, EntryPoint = "Extfun_Fernald")]
        //计算消光，目前提供两种方法，以后可能会增加
        //Fernald方法计算消光系数，并得到云层数组（第一种方法）
        //函数说明：
        //输入函数：
        //PRR：距离平方校正信号（数组）
        //NumofBins：输出的数组长度；
        //SNR:信噪比（数组）
        //Sa:气溶胶雷达比（数组，长度2001）默认数组全为50;支持外部获取
        //MolExtinction:大气分子的消光（km^-1）
        //MolScttering:大气分子后向散射（sr^-1 km^-1）
        // CloudExtThresh:云层的消光阈值，默认1.0
        // RefHeightkm：参考点高度（单位km）
        // BinWidth_km:空间分辨率（km）
        // wavelen_nm:波长（nm）
        // AngleDegree:与水平面的夹角，（度）
        // Denoise：是否去噪（true：执行去噪，false:不执行去噪）
        // CloudFixExt：是否进行低空云层下的消光修正（true：执行，false:不执行）
        //输出：
        // EXT：消光系数（数组，单位km^-1）
        // CloudBase :云底数组
        // CloudTop: 云顶数组
        public static extern void Extfun_Fernald(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolBkScattering, float[] MolExtinction, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, float AngleDegree, bool Denoise, bool CloudFixExt);

        [DllImport(AlgorithmDllFullPath, EntryPoint = "Extfun_Integral")]
        //计算消光，目前提供两种方法，以后可能会增加
        //Fernald方法计算消光系数，并得到云层数组（第一种方法）
        public static extern void Extfun_Integral(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolBkScattering, float[] MolExtinction, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, float AngleDegree, bool Denoise, bool CloudFixExt);

        //根据信噪比阈值得到参考点(目前仅提供一种方法，是动态参考点，需要支持静态，即输入一个定值，则不执行该函数；以后可能会增加其它的找参考点的方法)
        //输入说明：
        //PRR：距离平方校正信号（数组，长度2001）
        //SNR:信噪比（数组，长度2001）
        //NumofBins：输出的数组长度；
        // Snrthresh：信噪比阈值，默认为5；
        //BinWidth_km：空间分辨率 km
        //输出说明：
        //返回float类型的值，为参考点高度，单位km
        [DllImport(AlgorithmDllFullPath, EntryPoint = "GetRefHeightkmwithSNRthresh")]
        public static extern float GetRefHeightkmwithSNRthresh(float[] PRR, float[] SNR, int NumofBins, float Snrthresh, float BinWidth_km);


        //斜率法计算消光系数，并得到云层数组（第二种方法）
        //函数说明：
        //输入函数：
        //PRR：距离平方校正信号（数组）
        //NumofBins：输出的数组长度；
        //SNR:信噪比（数组）
        //Sa:气溶胶雷达比（数组，长度2001）默认数组全为50;支持外部获取
        //MolExtinction:大气分子的消光（km^-1）
        //MolScttering:大气分子后向散射（sr^-1 km^-1）
        // CloudExtThresh:云层的消光阈值，默认1.0
        // RefHeightkm：参考点高度（单位km）
        // BinWidth_km:空间分辨率（km）
        // wavelen_nm:波长（nm）
        // AngleDegree:与水平面的夹角，（度）
        // Denoise：是否去噪（true：执行去噪，false:不执行去噪）
        // CloudFixExt：是否进行低空云层下的消光修正（true：执行，false:不执行）
        //输出：
        // EXT：消光系数（数组，单位km^-1）
        // CloudBase :云底数组
        // CloudTop: 云顶数组
        [DllImport(AlgorithmDllFullPath, EntryPoint = "Extfun_Slope")]
        public static extern void Extfun_Slope(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolBkScattering, float[] MolExtinction, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, float AngleDegree, bool Denoise, bool CloudFixExt);

        //计算大气模式下的大气分子的消光和后散（现提供两种方法，需要同时支持外部获取）
        //用近地面温压等计算标准大气模式（第一种方法）
        //输入说明：
        //Sm:大气分子雷达比，8*pi/3;
        //NumofBins：输出的数组长度；
        //Temperature：近地面温度（单位摄氏度），需要获取；
        //Pressure:近地面压强，单位hPa，需要获取
        //rair：近地面绝对温度参考值：287.05
        //geart：近地面重力加速度，参考值9.80665；
        //Temgrd：温度梯度变化，参考值0.0065
        //BinWidth_km：雷达的空间分辨率(单位,km)；
        //AngleDegree:与水平面的夹角（俯仰角，单位度）；
        //wavelen_nm:波长，单位nm
        //输出说明：
        //MolExtinc:大气分子的消光（km^-1）
        //MolSctt:大气分子后向散射（sr^-1 km^-1）
        //Moldensity：大气分子数密度(目前用不到，以后也可能用得到)
        [DllImport(AlgorithmDllFullPath, EntryPoint = "AtmosphericalModelwithTemPre")]
        public static extern void AtmosphericalModelwithTemPre(float[] MolExtinc, float[] MolSctt, float[] Moldensity, float Sm, int NumofBins, float Temperature, float Pressure, float rair, float geart, float Temgrd, float BinWidth_km, float AngleDegree, float wavelen_nm);

        //默认情况下的计算标准大气模式，
        //输入说明：
        //Sm:大气分子雷达比，8*pi/3;
        //NumofBins：输出的数组长度；
        //BinWidth_km：雷达的空间分辨率(单位,km)；
        //AngleDegree:与水平面的夹角（俯仰角，单位度）；
        //wavelen_nm:波长，单位nm
        //输出说明：
        //MolExtinc:大气分子的消光（km^-1）
        //MolSctt:大气分子后向散射（sr^-1 km^-1）
        [DllImport(AlgorithmDllFullPath, EntryPoint = "AtmosphericalModel")]
        public static extern void AtmosphericalModel(float[] MolExtinc, float[] MolSctt, float Sm, int NumofBins, float BinWidth_km, float AngleDegree, float wavelen_nm);




        //public static extern void GetDepolarizationnew(float[] PRR_P, float[] PRR_S, float[] SNR_P, float[] SNR_S, float snrthresh, float[] pOutBins, int NumofBins, float GainR, bool denoiseornot);
        //PRR_P：P通道的距离校正信号
        //PRR_S：S通道的距离校正信号
        //SNR_P：P通道的信噪比
        //SNR_S：S通道的信噪比
        // Snrthresh:信噪比阈值
        //NumofBins:数组长度
        //GainFactor：增益比
        //Denoise：是否去噪（true 执行；false 不执行）
        //输出参数说明：
        //Depoldata:退偏振比
        [DllImport(AlgorithmDllFullPath)]//计算退偏
        public static extern void GetDepolarization(float[] PRR_P, float[] PRR_S, float[] Depoldata, float[] SNR_P, float[] SNR_S, float Snrthresh, int NumofBins, float GainFactor, bool Denoise);



        //计算PM10或PM2.5
        //根据消光计算PM，公式为PM0= indexa *消光系数^ indexb + indexc
        //输入：
        // Ext：532消光系数
        //NumofBins：数组长度
        // indexa：模型系数
        // indexb：模型系数
        // indexc：模型系数
        //CloudBase：层结底部位置(目前为空的输入)
        //CloudTop：层结顶位置（目前为空的输入）
        //NumCloud: 云层数目（目前为空的输入）
        //BinWidth_km：激光雷达分辨率
        // deletecloudornot：是否剔除云层影响（true:执行，false不执行）
        //输出：
        // PM：得到的PM质量浓度，单位是微克/立方米
        [DllImport(AlgorithmDllFullPath)]
        public static extern void GetPM(float[] Ext, float[] PM, int NumofBins, float indexa, float indexb, float indexc, float[] CloudBase, float[] CloudTop, int NumCloud, float BinWidth_km, bool deletecloudornot);
        // pExtinc532：输入的532消光；pOutBins：输出的参数；NumofBins：数组长度； fa：参数a;fb:参数b; CloudBase：输入的云底； CloudTop：输入的云顶； NumCloud：云层数目； BinWidth_km：空间分辨率；deletecloudornot：是否剔除云层，默认false,配置文件读取(false:不剔除云；true：剔除云)

        #region 边界层
        public static float[] GPRR(long[] Data)
        {
            double[] distan = new double[Data.Length];
            for (int i = 0; i < Data.Length; i++)
            {
                distan[i] = (i * 0.0075);
            }
            double sum;
            float averg;
            float prrDatatemp;
            float[] prrDatatempgroup = new float[Data.Length];
            sum = 0;
            for (int i = 1700; i < Data.Length; i++)
            {
                sum = sum + Data[i];
            }
            averg = (float)sum / 301;


            for (int i = 0; i < Data.GetLength(0); i++)
            {
                prrDatatemp = (float)(((Data[i]) - averg) * (distan[i]) * distan[i]);
                prrDatatempgroup[i] = (prrDatatemp);
            }
            return prrDatatempgroup;
        }
        public static Dictionary<DateTime, List<float>> GETPBLAPPLY(Dictionary<DateTime, List<float>> datapbl)
        {
            Dictionary<DateTime, List<float>> BOUNDARY = new Dictionary<DateTime, List<float>>();
            //实例化PBLproc
            PBLproc PBLAPPLY = new PBLproc();
            //调用类中GetPBL接口函数
            BOUNDARY = PBLAPPLY.GetPBL(datapbl, 27, 70);
            datapbl.Clear();
            return BOUNDARY;
        }
        #endregion

        #region 平滑算法
        [DllImport(AlgorithmDllFullPath)]
        //输入函数：
        //data：输入的矩阵
        //rownum：矩阵行数
        //columnnum：矩阵
        //indexnum:平滑的窗口点数 
        //timenum:每次平滑的次数，可默认输入1
        public static extern void Test_smoothfun(float[,] data, int rowcount, int colcount, int indexnum, int timenum);


        //退偏（扫描）修正函数
        //输入函数：
        //Depolar:输入的退偏的矩阵（带返回值）
        //rownum：矩阵的行数（默认为2001）
        //columnnum：矩阵的列数（即角度数组的长度）
        //cir：角度数组
        //initialphase：初始相位，需要输入 默认 0 - 6.28
        //initialfrequency：初始频率，跟呈现的周期数有关，默认四周期的话，输入0.07f
        [DllImport(AlgorithmDllFullPath)]
        public static extern void Test_fixfun(float[,] Depolar, int rownum, int columnnum, float cir, float initialphase, float initialfrequency);
        #endregion

        //函数说明：利用近地面消光系数（默认300m至500的平均值）求解能见度，公式为3.912/近地面平均消光系数
        //输入参数说明：
        // Ext：532消光系数
        //BinWidth_km：空间分辨率
        //NumofBins：数组长度
        //Hstart_km：默认取0.3 单位km
        //Hend_km：默认取0.5 单位km
        //CloudBase：层结底部位置(目前为空的输入)
        //CloudTop：层结顶位置（目前为空的输入）
        //NumCloud: 云层数目（目前为空的输入）
        // deletecloudornot：是否剔除云层影响（true:执行，false不执行）
        //输出参数说明：
        //返回近地面能见度（km）
        [DllImport(AlgorithmDllFullPath)]
        public static extern float GetVisibility(float[] Ext, float BinWidth_km, int NumofBins, float Hstart_km, float Hend_km, float[] CloudBase, float[] CloudTop, int NumCloud, bool deletecloudornot);

        //计算光学厚度新
        //函数说明：求解AOD，默认范围是0.3-3km 有效消光系数的积分
        //输入参数说明：
        // Ext：532消光系数
        // SNR:信噪比
        //BinWidth_km：空间分辨率
        //Hstart_km：默认取0.3 单位km
        //Hend_km：默认取3.0 单位km
        //CloudBase：层结底部位置(目前为空的输入)
        //CloudTop：层结顶位置（目前为空的输入）
        //NumCloud: 云层数目（目前为空的输入）
        // deletecloudornot：是否剔除云层影响（true:执行，false不执行）
        //输出参数说明：
        //返回0.3-3km高度范围内有效消光系数的光学厚度 并不剔除云层
        [DllImport(AlgorithmDllFullPath)]
        public static extern float GetOpticalDepth(float[] Ext, float[] SNR, float BinWidth_km, float Hstart_km, float Hend_km, float[] CloudBase, float[] CloudTop, int NumCloud, bool deletecloudornot);

        //函数说明：将P信号（大）与小望远镜信号拼接
        [DllImport(AlgorithmDllFullPath)]
        public static extern void MakePRRMatched(float[] PRR_Min, float[] PRR_Max, float[] SNR_Min, float BinWidth_km, int NumofBins);
        //输入参数说明：
        // PRR_Min：小望远镜PRR的信号（数组）
        // PRR_Max：大P通道PRR的信号（数组）
        // SNR_Min：小望远镜SNR的信号
        // BinWidth_km：空间分辨率 km
        // NumofBins：数组长度
        //输出参数说明：
        // PRR_Max：函数执行后更新即可用


        //一代拼接函数
        [DllImport(AlgorithmDllFullPath)]
        public static extern void GetMatchedPRRdata(float[] PRR_Min, float[] PRR_Max, float[] PRR_out, float BinWidth_km, int NumofBins);
        //参数说明：
        //输入说明：
        //PRR_Min：小望远镜对应的PRR
        //PRR_Max：P信号对应的PRR（对应outPRRArrayP）
        //BinWidth_km：空间分辨率（单位km）
        //NumofBins：数组长度
        //输出说明：
        //PRR_out：拼接后的PRR（用于后面反演消光）

        //函数说明：对指定信号进行平滑
        [DllImport(AlgorithmDllFullPath)]
        public static extern void MakePRRSmoothed(float[] PRR, int NumofBins, int Windowlength, int Smoothtime);
        //输入参数说明：
        // PRR：需要平滑的数组
        // NumofBins：数组长度
        //Windowlength：单次平滑的窗口长度
        //Smoothtime：平滑的次数（大于等于1的整数，一般最大取3）
        //输出参数说明：
        // PRR：函数执行后更新即可用

        [DllImport(AlgorithmDllFullPath)]
        public static extern void GetPRRforDel(long[] pmin, long[] pmax, float[] PRR, int NumofBins, float Uselessnum, float BinWidth_km, float Start_km, float End_km);
        //输入参数说明：
        // pmin：微脉冲0通道原始数据(数组)
        // pmax：微脉冲1通道原始数据(数组)
        // NumofBins：数组长度
        // Uselessnum：空采距离（单位：km）
        // BinWidth_km：空间分辨率（单位：km）
        // Start_km：扣背景开始高度（单位：km）
        // End_km：扣背景结束高度（单位：km）
        //输出参数说明：
        // PRR：输出的拼接P信号

        #endregion

        #endregion

        #region 臭氧雷达算法
        [DllImport(@".\LidarDllPackagingO3.dll")]
        //计算光学厚度
        /*
         * 说明：
输入：
pExtinc532：532消光（数组,长度2001）
Snr：532P对应的SNR(数组，长度2001）
BinWidth_km：空间分辨率（默认输入0.0075，单位km）
Hstart：有效起始高度（默认0.3，单位km）
Hend_km：有效结束高度（默认3，单位km）
CloudBase：云底高度（数组，若无则空）
CloudTop：云顶高度（数组，若无则空）
NumCloud：云层数目
deletecloudornot：是否扣除云层影响（默认true）
输出：
	该函数返回值即为光学厚度；

         */
        //  public static extern float GetOpticalDepth(float[] pExtinction, float[] snr, float BinWidth_km, float Hstart_km, float Hend_km);
        public static extern float GetOpticalDepthnew(float[] pExtinc532, float[] Snr, float BinWidth_km, float Hstart_km, float Hend_km, float[] CloudBase, float[] CloudTop, int NumCloud, bool deletecloudornot);
        [DllImport(@".\LidarDllPackagingO3.dll")]
        //获取最大值
        /*
         * 
         * 说明：
    输入：
    PRR：某通道回波信号（数组,长度2001）
    SNR：某通道信噪比（数组,长度2001）
    NumofBins：数组长度（默认2001）
    BinWidth_km：空间分辨率（默认输入0.0075，单位km）
    snrthresh：信噪比阈值（默认5）
    输出：
    MaxPRR：最大PRR值
    MaxSNR：最大SNR值
    AccIndexnumber：最大PRR索引

         * */
        public static extern void GetMax(float[] PRR, float[] SNR, int NumofBins, float BinWidth_km, float SNRThreshold, float[] MaxPRR, float[] MaxSNR, int[] AccIndex);
        [DllImport(@".\LidarDllPackagingO3.dll")]
        //计算边界层
        public static extern float GetPBL(float[] PRR_P, float[] pOutBins, float BinWidth_km, int NumofBins, float Hstart_km, float Hend_km);

        [DllImport(@".\LidarDllPackagingO3.dll")]
        //假设站点存在PM10数据 利用相关数据进行拟合得到线性系数
        //该消光系数为近地面300m处消光系数随时间的分布 时均值
        //第一个参数为消光系数数组 第二个参数为代入的PM10数组 第三个参数为二者数组长度 
        //PM10 = fa*pExtinc532 + fb  
        public static extern void ExtinctionToPM10(float[] pExtinc532, float[] PM10, int NumofBins, ref float fa, ref float fb);

        //计算消光316和臭氧浓度
        [DllImport(@".\computeOzone_wuxi_v20170801_001.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void computeOzone(
            double[] d_input_channel_2,
            double[] d_input_channel_3,
            double[] d_input_channel_4,
            double[] d_input_channel_5,
            int i_input_Len,
            double[] d_output_ozonepbb,
            double[] d_output_extinc,
            ref int i_output_Len
            );
        [DllImport(@".\LidarDllPackagingO3.dll")]
        //计算PRR
        /*  说明：
输入：
SmallSignal：小信号（数组,前2001个数）
  BigSignal：大信号（数组,前2001个数）
  NumofBins：数组长度（默认2001）
  BinWidth_km：空间分辨率（默认输入0.0075，单位km）
  Bk_Start_km：计算噪声开始高度（默认13，单位km）
  Bk_End_km：计算噪声结束高度（默认15，单位km）
  MatchOrNot：是否拼接（默认false）
输出：
  PRR：回波信号（数组，长度2001）
  SNR：信噪比（数组，长度2001）*/
        public static extern void GetPRRnew(float[] SmallSignal, float[] BigSignal, float[] PRR, float[] SNR, int NumofBins, float BinWidth_km, float Bk_Start_km, float Bk_End_km, bool MatchOrNot);
        #endregion

        #region 潘浩
        /// <summary>
        /// 计算污染团
        /// </summary>
        /// <param name="b_I_input"></param>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <param name="count"></param>
        [DllImport("dll/ConnectedDomaindll.dll")]
        public static extern void ConnectedDomain(double[,] b_I_input, double rows, double cols, ref double count);

        /// <summary>
        /// 污染物识别（将除污染物以外的值变为背景色）
        /// </summary>
        /// <param name="EXT_input">double 连续二维数；组原始反演信号</param>
        /// <param name="DATA_input">double 连续二维数组；用于反演的原始数据</param>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <param name="TM">分辨建筑物和污染</param>
        /// <param name="PSI_output"></param>
        [DllImport("dll/PollutionSourceIdentification.dll")]
        public static extern void PSI2DLL(double[,] EXT_input, int rows, int cols, double TM, double[,] PSI_output);
        //public static extern void PSI2DLL(double[,] EXT_input, double[,] DATA_input, int rows, int cols, double TM, double[,] PSI_output);


        #endregion

        #region 能见度雷达算法
        //输入
        // EXTIn：消光系数，数组，参考二代分析软件上的消光系数
        // cols：数组长度
        // EyeThresh：人眼阈值，默认0.02（需要开放参数接口，因为文献中提到的值不同）
        // WaveLen_nm：波长（单位nm）,默认1064
        // GainValue：增益值，默认1（需要开放参数接口，主要用于调试与对标）
        // mode ：模式数，默认1（预留接口，目前用不到，但需要开放参数接口）
        // UpStandard ：能见度最大阈值（km），默认10(需要开放参数接口，国标为10，但其他标准不同值)
        //输出
        // VisOut ： 能见度（单位km）,数组，格式与消光系数相同

        [DllImport("dll/LidarVis.dll")]

        public static extern void FindVisArray(double[] EXTIn, double[] VisOut, int cols, double EyeThresh, double WaveLen_nm, double GainValue, double mode, double UpStandard);
        #endregion

        /// <summary>
        /// 边界层计算
        /// </summary>
        /// <param name="b_I_input"></param>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <param name="count"></param>
        [DllImport("dll/FindPBL.dll")]
        public static extern double FindPBL(double[] prrdatainput, int cols, double PBLmax);

        /// <summary>
        /// 边界层计算
        /// </summary>
        /// <param name="b_I_input"></param>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <param name="count"></param>
        [DllImport("dll/findprrvalue.dll")]
        public static extern double FindPRROut(double[] ORGdataIn, int cols, double[] PRRdataOut);

        [DllImport("dll/VisualEnhancement.dll")]
        public static extern void VisualEnhancement(double[,] EXT_input, int rows, int cols, double ClipLimit, double Llimit, double Hlimit, double[,] VE_output);

        #region 高洁臭氧算法
        //        dll 名称，ozoneanalysisdll
        //dll内函数名：Fun_OzonePro Fun_DataPro
        [DllImport("dll/ozoneanalysis.dll")]
        public static extern void Fun_OzoneCal(double[] ozone_output, double[] ext_output, double[] bks_output, double[] prr_output, double[] snr_output, int arrlen, double[] height_input, double[] dataext_input, double[] dataon_input, double[] dataoff_input, double Vcir, double[] ozoneparameter_input, double[] dataparameter_input);

        [DllImport(@"ozoneanalysis.dll")]
        ///Dataout_output，默认长度是跟信号长度一样，里面的数据产品顺序是，［边界层pbl，云层数cldnum，(第1层)云底高cldtbase，(第1层)云顶高cldtop，(第2层)云底高cldtbase，(第2层)云顶高cldtop。。。。］
        public static extern void Fun_DataCal(double[] dataout_output, int arrlen, double[] Height_input, double[] dataext_input, double[] dataparameter_input);

        #endregion

        #region 能见度雷达算法
//        说明：
//输出：
//VIS_out：能见度（km），数组，长度和输入信号长度一致；
//EXT_out：消光系数（1/km），数组，长度和输入信号长度一致；
//RCS_out：距离平方校准信号（原PRR），数组，长度和输入信号长度一致；
//SNR_out：信噪比（无量纲），数组，长度和输入信号长度一致；

//输入：
//SigH_input：原始强信号，数组，长度和输入信号长度一致；
//SigL_input：原始弱信号，数组，长度和输入信号长度一致；
//Heightkm_input：高度（km）, 数组，长度和输入信号长度一致；
//ParameterSet_input：参数，数组，长度和输入信号长度一致；
//OL_input:OL校正，数组，长度和输入信号长度一致（此次增加小信号OL，需传入2个OL文件，OL1对应强信号OL，OL2对应弱信号OL）；

        [DllImport(@"dll/VISanalysis.dll", EntryPoint = "Fun_VISCal", CallingConvention = CallingConvention.Cdecl)]
        public static extern void Fun_VISCal(double[] VIS_out, double[] EXT_out, double[] RCS_out, double[] SNR_out, double[] SigH_input, double[] SigL_input, double[] Heightkm_input, double[] ParameterSet_input, double[] overlap, double[] overlap2);

        /// <summary>
        /// 海雾雷达算法
        /// </summary>
        /// <param name="VIS_out"></param>
        /// <param name="EXT_out"></param>
        /// <param name="RCS_out"></param>
        /// <param name="SNR_out"></param>
        /// <param name="SigH_input"></param>
        /// <param name="SigL_input"></param>
        /// <param name="Heightkm_input"></param>
        /// <param name="ParameterSet_input"></param>
        /// <param name="overlap"></param>
        /// <param name="overlap2"></param>
        [DllImport(@"dll/VISanalysis.dll", EntryPoint = "Fun_VISCal")]
        public static extern void Fun_VISCal2(double[] VIS_out, double[] EXT_out, double[] RCS_out, double[] SNR_out, double[] SigH_input, double[] Heightkm_input, double[] ParameterSet_input, double[] overlap);


        [DllImport(@"dll/VISanalysis.dll", EntryPoint = "Fun_VISCal_Pre", CallingConvention = CallingConvention.Cdecl)]
        public static extern double Fun_VISCal_Pre( double[] SigH_input, double[] SigL_input, double[] Heightkm_input, double[] ParameterSet_input, double[] OL1_input,double[] OL2_input);


        [DllImport(@"dll/VISanalysis.dll", EntryPoint = "FunFillMissing", CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunFillMissing(double[] dataout_output, double[] datain_input, double win_input,int arrayLen);
//说明：	需进行距离向的循环，消光和能见度均需处理
//输出：
//dataout_output：周期数据，数组，长度和周期数据条数一致；
//输入：
//datain_input：周期数据，数组，长度和周期数据条数一致；
//win_input：平滑窗口，数值

        #endregion

        #region 三波长雷达算法 已废弃
        /// <summary>
        /// 
        /// </summary>
        /// <param name="b_I_input"></param>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <param name="count"></param>
        //    [DllImport("dll/ramananalysis.dll")]
        //    public static extern void Fun_MieCal(double[] EXT355_output, double[] EXT532_output, double[] EXT1064_output, double[] BSC355_output, double[] BSC532_output, double[] BSC1064_output, double[] Height_input, double[] Sig355_input, double[] Sig532_input, double[] Sig1064_input, double[] Parameter_input, int Arrlen);
        //    [DllImport("dll/ramananalysis.dll")]
        //    public static extern void Fun_RamanCal(double[] EXT355raman_output, double[] EXT532raman_output, double[] BSC355raman_output, double[] BSC532raman_output, double[] LR355_output, double[] LR532_output, double[] Height_input, double[] Sig355_input, double[] Sig387_input, double[] Sig532_input, double[] Sig607_input, double[] Parameter_input, int Arrlen);
        //    [DllImport("dll/ramananalysis.dll")]
        //    public static extern void Fun_DEPCal(double[] DEP355_output, double[] DEP532_output, double[] Height_input, double[] Sig355_input, double[] Sig355S_input, double[] Sig532_input, double[] Sig532S_input, double[] Parameter_input, int Arrlen);
        //    [DllImport("dll/ramananalysis.dll")]
        //    public static extern void Fun_WVCal(double[] WVMR_output, double[] Height_input,
        //double[] Sig387_input, double[] Sig407_input, double[] Parameter_input, int Arrlen);
        //    [DllImport("dll/ramananalysis.dll")]
        //    public static extern void Fun_DataCal(double[] Dataout_output, double[] PM10_output, double[] PM25_output, double[] Height_input, double[] Sig_input, double[] EXT_input, double[] Parameter_input, int Arrlen);
        //    [DllImport("dll/ramananalysis.dll")]
        //    public static extern void Fun_ASDCal(double[] ASD_output, double[] Dsize_input, double[] Height_input, double[] EXT355_input, double[] EXT532_input, double[] EXT1064_input, double[] Parameter_input, int Dsizelen, int Arrlen);
        #endregion

        #region 三波长雷达算法 
        //预处理
        //inputs:
        //DistanceKM_input：距离，单位km，数组array（double）
        //RAW_input：原始信号，数组array（double）
        //ArrayLen：RAW_input的数组长度，数值value（int）
        //NoisekmMin：噪声区间的起始值，单位km，数值value（double）
        //NoisekmMax：噪声区间的结束值，单位km，数值value（double）
        //FixZerokm：零点修正，单位km，数值value（double）
        //LC：雷达常数，数值value（double）
        ////outputs:
        //Signal_out：背景校正值，数组array（double）
        //AtBsc_out：attenuated backscatter，单位1/(Sr•km)，数组array（double）
        //SNR_out：信噪比，数组array（double）
        //BG：（返回值）噪声水平，数值value（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern double FunCAL_PreProcessing(double[] Signal_out, double[] AtBsc_out, double[] SNR_out, double[] DistanceKM_input, double[] RAW_input, double[] Overlap_input, int ArrayLen, double NoisekmMin, double NoisekmMax, double FixZerokm, double LC);

        //边界层和云
        //inputs:
        //Signal_input：背景校正值，数组array（double）
        //DistanceKM_input：距离，单位km，数组array（double）
        //BG：噪声水平，数值value（double）
        //Vcir：垂直抬角（天顶角），单位°，数值value（double）
        //PBLMin_km：计算PBL范围的最小值，单位km，数值value（double）
        //PBLMax_km：计算PBL范围的最大值，单位km，数值value（double）
        //ArrayLen：数组长度，数值value（int）
        ////outputs:
        //CLDmask_out：云层标识（flag类型，即0/1），数组array（double）
        //Dataout_out：计算结果，数组array（double），具体如下：
        //Dataout_out[0]：PBL值，单位km，
        //Dataout_out[1]：云层数
        //Dataout_out[2]：第一层云底高，单位km
        //Dataout_out[3]：第一层云定高，单位km
        //Dataout_out[4]：第二层云底高，单位km
        //Dataout_out[5]：第二层云定高，单位km
        //……（依次类推，具体以云层数为依据，其他值记录为0）
        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_GetCLDPBL(double[] CLDmask_out, double[] Dataout_out, double[] Signal_input, double[] DistanceKM_input, double BG_input, double Vcir, double PBLMin_km, double PBLMax_km, int ArrayLen);

        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_GetCLDPBL2(double[] CLDmask_out, double[] Dataout_out, double[] Signal_input, double[] Signal1064_input, double[] DistanceKM_input, double BG_input, double BG1064_input, double Vcir, double PBLMin_km, double PBLMax_km, int ArrayLen);

        // 退偏
        //inputs:
        //        SignalP_input：P通道背景校正值，数组array（double）
        //SignalS_input：S通道背景校正值，数组array（double）
        //SNRS_input：S通道信噪比，数组array（double）
        //DepFactor：退偏增益因子，数值value（double）
        //MaskforLowSNRs：S通道低信噪比阈值，数值value（double）
        //DepMol：大气分子背景值，数值value（double）
        //SmoothLen：S通道平滑窗口长度，数值value（int）
        //ArrayLen：数组长度，数值value（int）
        ////outputs:
        //DEPout_out：退偏振比，数组array（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_GetDePolarization(double[] DEPout_out, double[] SignalP_input, double[] SignalS_input, double[] SNRS_input, double DepFactor, double DepBias, double MaskforLowSNRs, double DepMol, int SmoothLen, int ArrayLen);

        ////过渡区校正
        ////inputs:
        ////        Signal_input：背景校正值，数组array（double）
        ////OL_input：Overlap，数组array（double）
        ////ArrayLen：RAW_input的数组长度，数值value（int）
        //////outputs:
        ////SigOLCor_out：OL校正后的Signal，数组array（double）
        //[DllImport("dll/ramananalysis.dll")]
        //public static extern void FunCal_GetOLCor(double[] SigOLCor_out, double[] Signal_input, double[] OL_input, int ArrayLen);

        //米散射反演
        //inputs:
        //        DistanceKM_input：距离，单位km，数组array（double）
        //Signal_input：背景校正值，数组array（double）
        //SNR_input：与Signal_input相同通道的SNR，数组array（double）
        //CalPara_input：相关参数数组，数值value（int）
        ////outputs:
        //AerExt_out：消光系数，单位1/km，数组array（double）
        //AerSctt_out：后向散射系数，单位1/(Sr•km)，数组array（double）
        //LC_out：雷达常数（返回值），数值value（double）
        ////其他：
        //CalPara_input[0]：环境压强，单位hPa，数值value（double）
        //CalPara_input[1]：环境温度，单位℃，数值value（double）
        //CalPara_input[2]：米通道波长，单位nm，数值value（double）
        //CalPara_input[3]：对应拉曼通道波长，单位nm，数值value（double）
        //CalPara_input[4]：米通道低信噪比阈值，数值value（double）
        //CalPara_input[5]：对应拉曼通道低信噪比阈值，数值value（double）
        //CalPara_input[6]：米通道平滑窗口长度，数值value（double）
        //CalPara_input[7]：对应拉曼通道平滑窗口长度，数值value（double）
        //CalPara_input[8]：固定参考点高度，单位km，数值value（double）
        //CalPara_input[9]：自动参考点的信噪比阈值，数值value（double）
        //CalPara_input[10]：米通道消光的雷达比，数值value（double）
        //CalPara_input[11]：垂直抬角，单位°，数值value（double）
        //CalPara_input[12]：米通道背景噪声值，数值value（double）
        //CalPara_input[13]：对应拉曼通道背景噪声值，数值value（double）
        //CalPara_input[14]：数组长度，数值value（double）
        //备注：如无对应拉曼通道，则直接赋0，或者跟米通道一样值；
        [DllImport("dll/ramananalysis.dll")]
        public static extern double FunCal_CalMie(double[] AerExt_out, double[] AerSctt_out, double[] DistanceKM_input, double[] Signal_input, double[] SNR_input, double[] CalPara_input);


        // 拉曼反演
        //inputs:
        //        DistanceKM_input：距离，单位km，数组array（double）
        //Signal_E_input：Mie通道背景校正值，数组array（double）
        //Signal_R_input：对应拉曼通道背景校正值，数组array（double）
        //SNR_E_input：Mie通道SNR，数组array（double）
        //SNR_R_input：对应拉曼通道SNR，数组array（double）
        //CalPara_input：相关参数数组（与前面Mie的一样，是复用的），数值value（int）
        ////outputs:
        //AerExtRaman_out：消光系数，单位1/km，数组array（double）
        //AerScttRaman_out：后向散射系数，单位1/(Sr•km)，数组array（double）
        //LR_out：雷达比，单位Sr，数组array（double）
        ////其他：
        //CalPara_input[0]：环境压强，单位hPa，数值value（double）
        //CalPara_input[1]：环境温度，单位℃，数值value（double）
        //CalPara_input[2]：米通道波长，单位nm，数值value（double）
        //CalPara_input[3]：对应拉曼通道波长，单位nm，数值value（double）
        //CalPara_input[4]：米通道低信噪比阈值，数值value（double）
        //CalPara_input[5]：对应拉曼通道低信噪比阈值，数值value（double）
        //CalPara_input[6]：米通道平滑窗口长度，数值value（double）
        //CalPara_input[7]：对应拉曼通道平滑窗口长度，数值value（double）
        //CalPara_input[8]：固定参考点高度，单位km，数值value（double）
        //CalPara_input[9]：自动参考点的信噪比阈值，数值value（double）
        //CalPara_input[10]：米通道消光的雷达比，数值value（double）
        //CalPara_input[11]：垂直抬角，单位°，数值value（double）
        //CalPara_input[12]：米通道背景噪声值，数值value（double）
        //CalPara_input[13]：对应拉曼通道背景噪声值，数值value（double）
        //CalPara_input[14]：数组长度，数值value（double）
        //备注：如无对应拉曼通道，则直接赋0，或者跟米通道一样值；
        [DllImport("dll/ramananalysis.dll")]
        public static extern double FunCal_CalRaman(double[] AerExtRaman_out, double[] AerScttRaman_out, double[] LR_out, double[] DistanceKM_input, double[] Signal_E_input, double[] Signal_R_input, double[] SNR_E_input, double[] SNR_R_input, double[] CalPara_input);


        //quasi Retrival
        //inputs:
        //        DistanceKM_input：距离，单位km，数组array（double）
        //Signal_E_input：Mie通道背景校正值，数组array（double）
        //Signal_R_input：对应拉曼通道背景校正值，数组array（double）
        //SNR_E_input：Mie通道SNR，数组array（double）
        //SNR_R_input：对应拉曼通道SNR，数组array（double）
        //CalPara_input：相关参数数组（与前面Mie的一样，是复用的），数值value（int）
        ////outputs:
        //AerExtRaman_out：消光系数，单位1/km，数组array（double）
        //AerScttRaman_out：后向散射系数，单位1/(Sr•km)，数组array（double）
        //LR_out：雷达比，单位Sr，数组array（double）
        ////其他：
        //CalPara_input[0]：环境压强，单位hPa，数值value（double）
        //CalPara_input[1]：环境温度，单位℃，数值value（double）
        //CalPara_input[2]：米通道波长，单位nm，数值value（double）
        //CalPara_input[3]：对应拉曼通道波长，单位nm，数值value（double）
        //CalPara_input[4]：米通道低信噪比阈值，数值value（double）
        //CalPara_input[5]：对应拉曼通道低信噪比阈值，数值value（double）
        //CalPara_input[6]：米通道平滑窗口长度，数值value（double）
        //CalPara_input[7]：对应拉曼通道平滑窗口长度，数值value（double）
        //CalPara_input[8]：固定参考点高度，单位km，数值value（double）
        //CalPara_input[9]：自动参考点的信噪比阈值，数值value（double）
        //CalPara_input[10]：米通道消光的雷达比，数值value（double）
        //CalPara_input[11]：垂直抬角，单位°，数值value（double）
        //CalPara_input[12]：米通道背景噪声值，数值value（double）
        //CalPara_input[13]：对应拉曼通道背景噪声值，数值value（double）
        //CalPara_input[14]：数组长度，数值value（double）
        //备注：如无对应拉曼通道，则直接赋0，或者跟米通道一样值；


        //inputs:
        //DistanceKM_input：距离，单位km，数组array（double）
        //att_beta_input：attenuated backscatter(预处理函数得到的)，数组array（double）
        //SNR_input：Mie通道信噪比，数组array（double）
        //CalPara_input：相关参数数组（与前面Mie的一样，是复用的），数值value（int）
        ////outputs:
        //AersolExtincV2_out：消光系数，单位1/km，数组array（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_CalRetrievalV(double[] AersolExtincV2_out, double[] DitanceKM_input, double[] att_beta_input,double[] SNR_input, double[] CalPara_input);


        //水汽
        //inputs:
        //DistanceKM_input：距离，单位km，数组array（double）
        //Sig_L_input：386通道的背景校正信号，数组array（double），备注：386备注为L
        //Sig_H_input：386通道的背景校正信号，数组array（double），备注：407备注为H
        //SNR_H_input：407通道的信噪比，数组array（double）
        //wavelennm_L：386通道波长（即386），数值value（double）
        //wavelennm_H：407通道波长（即407），数值value（double）
        //wvconstUsed：水汽常数，单位g/kg，数值value（double）
        //Pressure_hPa0：环境压强，单位hPa，数值value（double）
        //Temperature_Cen0：环境温度，单位℃，数值value（double）
        //Vcir：垂直抬角，单位°，数值value（double）
        //MaskforLowSNR_H：407通道低信噪比阈值，数值value（double）
        //SmoothLen_H：407通道平滑窗口长度，数值value（int）
        //ArrayLen：数组长度，数值value（int）
        ////outputs:
        //WVMRD_out：水汽混合比，单位g/kg，数组array（double）
        //RH_out：相对湿度，范围0-100，单位%，数组array（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_GetVaporData(double[] WVMRD_out, double[] RH_out,double[] DistanceKM_input, double[] Sig_L_input, double[] Sig_H_input, double[] SNR_H_input, double wavelennm_L,double wavelennm_H, double wvconstUsed, double Pressure_hPa0, double Temperature_Cen0, double Vcir,double MaskforLowSNR_H, int SmoothLen_H, int ArrayLen);

        //AOD
        //inputs:
        //DistanceKM_input：距离，单位km，数组array（double）
        //AersolExtinc_input：消光系数，数组array（double）
        //CLDmask_input：云标识，数组array（double）
        //RH_input：相对湿度，单位%，数组array（double）
        //HKmMin：计算区间的最小高度，km，数值value（double）
        //HKmMax：计算区间的最大高度，km，数值value（double）
        //GainValue：增益修正值，数值value（double）
        //ArrayLen：数组长度，数值value（int）
        ////outputs:
        //AOD_out：（返回值）光学厚度，value（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern double FunCal_GetAOD(double[] DistanceKM_input, double[] AersolExtinc_input, double[] CLDmask_input, double[] RH_input,double HKmMin, double HKmMax, double GainValue, int ArrayLen);


        //VIS
        //inputs:
        //DistanceKM_input：距离，单位km，数组array（double）
        //AersolExtinc_input：消光系数，数组array（double）
        //CLDmask_input：云标识，数组array（double）
        //RH_input：相对湿度，单位%，数组array（double）
        //Wavelennm：通道波长，单位nm，数值value（double）
        //HKmMin：计算区间的最小高度，km，数值value（double）
        //HKmMax：计算区间的最大高度，km，数值value（double）
        //GainValue：增益修正值，数值value（double）
        //ArrayLen：数组长度，数值value（int）
        ////outputs:
        //VIS_out：（返回值）垂直能见度，value（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern double FunCal_GetVIS(double[] DistanceKM_input, double[] AersolExtinc_input, double[] CLDmask_input, double[] RH_input,double Wavelennm, double HKmMin, double HKmMax, double GainValue, int ArrayLen);


        //PM
        //inputs:
        //DistanceKM_input：距离，单位km，数组array（double）
        //AersolExtinc_input：消光系数，数组array（double）
        //CLDmask_input：云标识，数组array（double）
        //RH_input：相对湿度，单位%，数组array（double）
        //PMpara_input：相关参数数组，数组array（double）
        ////outputs:
        //PMdata_out：颗粒物浓度，数组array（double）
        ////其他：
        //PMpara_input[0]：PM参数a
        //PMpara_input[1]：PM参数b
        //PMpara_input[2]：PM参数c
        //PMpara_input[3]：数组长度，数值value（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_GetPMData(double[] PMdata_out, double[] AersolExtinc_input, double[] CLDmask_input, double[] RH_input, double[] PMpara_input);



        //线图平滑（绘图端，如PBL等）
        //inputs:
        //LidarData_input：线图数据，数组array（double）
        //Dz：空间分辨率，单位km，数值value（double）
        //ArrayLen：数组长度，数值value（int）
        ////outputs:
        //LineDraw_out：平滑后数据，数组array（double）
        [DllImport("dll/ramananalysis.dll")]
        public static extern void FunCal_DrawPBL(double[] LineDraw_out, double[] LidarData_input, double dzKM, int ArrayLen);



        #endregion

        #region 通量雷达算法
        /// <summary>
		/// 通量
		/// </summary>
		/// <param name="PMFlux_out"></param>
		/// <param name="WindHkm_in"></param>
		/// <param name="WindSpeed_in"></param>
		/// <param name="WindDirection_in"></param>
		/// <param name="WindArrayLen"></param>
		/// <param name="LidarHkm_in"></param>
		/// <param name="LidarPM_in"></param>
		/// <param name="LidarArrayLen"></param>
		/// <param name="TransDirection_in"></param>
		/// <param name="HRangeMin_in"></param>
		/// <param name="HRangeMax_in"></param>
		/// <returns></returns>
		[DllImport("dll/fluxanalysis.dll")]
        public static extern double Fun_CalFlux(double[] PMFlux_out, double[] WindHkm_in, double[] WindSpeed_in, double[] WindDirection_in, int WindArrayLen, double[] LidarHkm_in, double[] LidarPM_in, int LidarArrayLen, double TransDirection_in, double HRangeMin_in, double HRangeMax_in);
        #endregion


        #region 边界层算法
        [DllImport(@".\Dll\PBLkm.dll")]
        public static extern double _Fun_GetPBLkm_new2(double[] DistanceKM_input, double[] Signal_input, double[] PBLhistory, double[] a1, double[] a2, double[] a3, double[] a4, double[] timex, double distop, double timedot, int arrlen, int arrlen2);
        #endregion
    }
}
