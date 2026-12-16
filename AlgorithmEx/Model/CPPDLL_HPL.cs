using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace AlgorithmEx.Model
{
    public static class CPPDLL_HPL
    {
        [DllImport(@".\Dll\FindRefIndex.dll")]//计算波长指数

        public static extern double FindIndex(double[] prrdatainput, int cols, double RefIndexinput);


        [DllImport(@".\Dll\FindPBL.dll")]//计算波长指数

        public static extern double FindPBL(double[] prrdatainput, int cols, double PBLmax);

        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]//计算波长指数
        public static extern void WaveIndex(float[] Waveindexout, float[] Ext532, float[] Ext355, int NumofBins, float wavelen532, float wavelen355);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]//计算波长指数
        public static extern void Extfun_RF(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolSctt, float[] MolExtinc, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, bool Denoise, bool CloudFixExt, bool Smoothornot, int Windowlength, int Smoothtime);
        [DllImport(@".\dll\LidarDllPackagingHPL.dll")]
        //输入参数说明：
        // SignalSmall：输入的小信号（数组，长度2001）
        // SignalBig：输入的小信号（数组，长度2001）
        //NumofBins：Signal的长度
        //BinWidth_km：空间分辨率 km
        //Start_km：背景扣除开始高度 km
        //End_km：背景扣除结束高度 km
        // Matchornot：是否进行大小信号拼接
        //Smoothornot：是否进行平滑（bool型，true则执行平滑，否则不执行）
        //Windowlength：单次平滑的窗口长度
        //Smoothtime：平滑的次数（大于等于1的整数）
        //输出参数说明：
        //PRR：输出的距离平方校正信号（数组，长度2001）
        //SNR:输出的信噪比（数组，长度2001）

        public static extern void GetPRR(float[] SignalSmall, float[] SignalBig, float[] SignalEffect, float[] PRR, float[] SNR, int NumofBins, float Uselesskm, float EnlargeF, float BinWidth_km, float Start_km, float End_km, bool Matchornot, bool Smoothornot, int Windowlength, int Smoothtime);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明:
        //输入说明：
        // PRR: 距离平方校正信号
        // CorrectionFactor：几何重叠因子（数组，外部获取）
        // NumofBins：数组长度
        //输出说明：
        // PRROutput:校正后的PRR

        public static extern void SignalOverlap(float[] PRR, float[] CorrectionFactor, float[] PRROutput, int NumofBins);

        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入说明：
        //Sm:大气分子雷达比，8*pi/3;
        //NumofBins：输出的数组长度；
        //Temperature：近地面温度（单位摄氏度），需要获取；
        //Pressure:近地面压强，单位hPa，需要获取
        //rair：近地面绝对温度参考值：287.05
        //geart：近地面重力加速度，参考值9.80665；
        //Temgrd：温度梯度变化，参考值0.0065
        //BinWidth_km：雷达的空间分辨率(单位,km)；
        //wavelen_nm:波长，单位nm
        //输出说明：
        //MolExtinc:大气分子的消光（km^-1）
        //MolSctt:大气分子后向散射（sr^-1 km^-1）
        //Moldensity：大气分子数密度(目前用不到，以后也可能用得到)
        public static extern void AtmosphericalModelwithTemPre(float[] MolExtinc, float[] MolSctt, float[] Moldensity, float Sm, int NumofBins, float Temperature, float Pressure, float rair, float geart, float Temgrd, float BinWidth_km, float wavelen_nm);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入说明：
        //Sm:大气分子雷达比，8*pi/3;
        //NumofBins：输出的数组长度；
        //BinWidth_km：雷达的空间分辨率(单位,km)；
        //wavelen_nm:波长，单位nm
        //输出说明：
        //MolExtinc:大气分子的消光（km^-1）
        //MolSctt:大气分子后向散射（sr^-1 km^-1）


        public static extern void AtmosphericalModel(float[] MolExtinc, float[] MolSctt, float Sm, int NumofBins, float BinWidth_km, float wavelen_nm);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入说明：
        // indatax：读取的外部数据的高度数组（单位为km）;
        // indatay：读取的外部数据的大气分子消光数组（单位为km^-1）或后散数组（单位为sr^-1 km^-1）；
        // Numofindata：读取的外部数据的大气分子消光数组或后散数组的长度；
        // BinWidth_km: 雷达的空间分辨率(单位,km)；
        // Numofoutdata:输出的消光数组或后散数组的长度，默认2001
        //输出说明：
        // outdatay: 输出的消光数组（单位为km^-1）或后散数组（单位为sr^-1 km^-1）


        public static extern void GetInterpolationDataforAtmosphericalModel(float[] indatax, float[] indatay, int Numofindata, float BinWidth_km, float[] outdatay, int Numofoutdata);

        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入说明：
        // indatax：读取的外部数据的高度数组（单位为km）;
        // indatay：读取的外部数据的雷达比数组（单位为sr^-1）；
        // Numofindata：读取的外部数据的雷达比的长度；
        // BinWidth_km: 雷达的空间分辨率(单位,km)；
        // Numofoutdata:输出的雷达比的长度，默认2001
        //输出说明：
        // outdatay: 输出的雷达比数组（单位为sr^-1）



        public static extern void GetInterpolationDataforlidarradio(float[] indatax, float[] indatay, int Numofindata, float BinWidth_km, float[] outdatay, int Numofoutdata);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入说明：
        //PRR：距离平方校正信号（数组，长度2001）
        //SNR:信噪比（数组，长度2001）
        //NumofBins：输出的数组长度；
        // Snrthresh：信噪比阈值，默认为5；
        //BinWidth_km：空间分辨率 km
        //输出说明：
        //返回float类型的值，为参考点高度，单位km


        public static extern float GetRefHeightkmwithSNRthresh(float[] PRR, float[] SNR, int NumofBins, float Snrthresh, float BinWidth_km);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入说明：
        //PRR：距离平方校正信号（数组，长度2001）
        // MolExtinc: 前面计算出的大气分子的消光（长度2001）
        // Moldensity：前面计算出的大气分子数密度（长度2001）；
        // NumofBins：数组长度，默认2001；
        //Hstart_km：默认取2 单位km
        //Hend_km：默认取6 单位km
        //BinWidth_km：空间分辨率 km
        //输出说明：
        //返回float类型的值，为参考点高度，单位km


        public static extern float GetRefHeightkmwithAtmospherical(float[] PRR, float[] MolExtinc, float[] Moldensity, int NumofBins, float Hstart_km, float Hend_km, float BinWidth_km);

        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明：
        //输入函数：
        //PRR：距离平方校正信号（数组）
        //NumofBins：输出的数组长度；
        //SNR:信噪比（数组）
        //Sa:气溶胶雷达比（数组，长度2001）默认数组全为50;支持外部获取
        // MolExtinc:大气分子的消光（km^-1）
        // MolSctt:大气分子后向散射（sr^-1 km^-1）
        // CloudExtThresh:云层的消光阈值，默认1.0
        // RefHeightkm：参考点高度（单位km）
        // BinWidth_km:空间分辨率（km）
        // wavelen_nm:波长（nm）
        // Denoise：是否去噪（true：执行去噪，false:不执行去噪）
        // CloudFixExt：是否进行低空云层下的消光修正（true：执行，false:不执行）
        //输出：
        // EXT：消光系数（数组，单位km^-1）
        // CloudBase :云底数组
        // CloudTop: 云顶数组


        public static extern void Extfun_Fernald(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolSctt, float[] MolExtinc, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, bool Denoise, bool CloudFixExt, bool Smoothornot, int Windowlength, int Smoothtime);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明：(与上个函数相同)
        //输入函数：
        //PRR：距离平方校正信号（数组）
        //NumofBins：输出的数组长度；
        //SNR:信噪比（数组）
        //Sa:气溶胶雷达比（数组，长度2001）默认数组全为50;支持外部获取
        // MolExtinc:大气分子的消光（km^-1）
        // MolSctt:大气分子后向散射（sr^-1 km^-1）
        // CloudExtThresh:云层的消光阈值，默认1.0
        // RefHeightkm：参考点高度（单位km）
        // BinWidth_km:空间分辨率（km）
        // wavelen_nm:波长（nm）
        // Denoise：是否去噪（true：执行去噪，false:不执行去噪）
        // CloudFixExt：是否进行低空云层下的消光修正（true：执行，false:不执行）
        //输出：
        // EXT：消光系数（数组，单位km^-1）
        // CloudBase :云底数组
        // CloudTop: 云顶数组


        public static extern void Extfun_Integral(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolSctt, float[] MolExtinc, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, bool Denoise, bool CloudFixExt, bool Smoothornot, int Windowlength, int Smoothtime);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明：(与上个函数相同)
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
        // Denoise：是否去噪（true：执行去噪，false:不执行去噪）
        // CloudFixExt：是否进行低空云层下的消光修正（true：执行，false:不执行）
        //输出：
        // EXT：消光系数（数组，单位km^-1）
        // CloudBase :云底数组
        // CloudTop: 云顶数组



        public static extern void Extfun_Slope(float[] PRR, float[] EXT, int NumofBins, float[] SNR, float Snrthresh, float[] Sa, float[] MolBkScattering, float[] MolExtinction, float[] CloudBase, float[] CloudTop, float CloudExtThresh, float RefHeightkm, float BinWidth_km, float wavelen_nm, bool Denoise, bool CloudFixExt, bool Smoothornot, int Windowlength, int Smoothtime);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]

        //输入参数说明：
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


        public static extern void GetDepolarization(float[] PRR_P, float[] PRR_S, float[] Depoldata, float[] SNR_P, float[] SNR_S, float Snrthresh, int NumofBins, float GainFactor, bool Denoise);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //参数说明：
        //输入参数：
        //EXT：消光系数（小时均值）
        //PM：近地面PM值（小时均值）
        //NumofBins：数组长度
        //输出参数：
        //Indexa：拟合系数a;
        //Indexb:拟合系数b;
        //Indexc:拟合系数c;

        public static extern void ExtToPMIndex(float[] EXT, float[] PM, int NumofBins, float Indexa, float Indexb, float Indexc);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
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

        public static extern void GetPM(float[] Ext, float[] PM, int NumofBins, float indexa, float indexb, float indexc, float[] CloudBase, float[] CloudTop, int NumCloud, float BinWidth_km, bool deletecloudornot);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明：利用近地面消光系数（默认300m至500的平均值）求解能见度，公式为3.912/近地面平均消光系数
        //输入参数说明：
        // Ext：532消光系数
        //BinWidth_km：空间分辨率
        //NumofBins：数组长度
        //Hstart_km：默认取0.3 单位km
        //Hend_km：默认取5 单位km
        //CloudBase：层结底部位置(目前为空的输入)
        //CloudTop：层结顶位置（目前为空的输入）
        //NumCloud: 云层数目（目前为空的输入）
        // deletecloudornot：是否剔除云层影响（true:执行，false不执行）
        //输出参数说明：
        //返回近地面能见度（km）


        public static extern float GetVisibility(float[] Ext, float BinWidth_km, int NumofBins, float Hstart_km, float Hend_km, float[] CloudBase, float[] CloudTop, int NumCloud, bool deletecloudornot);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //输入参数说明：
        // Ext：532消光系数
        // SNR:信噪比
        //BinWidth_km：空间分辨率
        //Hstart_km：默认取0.3 单位km
        //Hend_km：默认取5 单位km
        //CloudBase：层结底部位置(目前为空的输入)
        //CloudTop：层结顶位置（目前为空的输入）
        //NumCloud: 云层数目（目前为空的输入）
        // deletecloudornot：是否剔除云层影响（true:执行，false不执行）
        //输出参数说明：
        //返回0.3-5km高度范围内有效消光系数的光学厚度 并不剔除云层

        public static extern float GetOpticalDepth(float[] Ext, float[] SNR, float BinWidth_km, float Hstart_km, float Hend_km, float[] CloudBase, float[] CloudTop, int NumCloud, bool deletecloudornot);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明：
        //输入：
        //EXT:气溶胶消光系数
        // Sa：气溶胶雷达比（数组，长度2001）默认数组全为50;支持外部获取
        // NumofBins：数组长度
        //输出：
        // BkScattering：气溶胶后向散射系数（数组，sr^-1 km^-1）



        public static extern void GetBkScattering(float[] EXT, float[] BkScattering, float[] Sa, int NumofBins);
        [DllImport(@".\Dll\LidarDllPackagingHPL.dll")]
        //函数说明：
        //输入：
        //PRR：距离校正信号
        //SNR：信噪比
        //NumofBins:数组长度
        //BinWidth_km：空间分辨率
        // Snrthresh:信噪比阈值
        //CloudBase：层结底部位置
        //CloudTop：层结顶位置
        //NumCloud: 云层数目
        //输出参数说明：
        // MaxPRR: PRR最大值
        // MaxSNR: SNR最大值
        // AccIndexnumber: 数据有效索引

        public static extern void GetMax(float[] PRR, float[] SNR, int NumofBins, float BinWidth_km, float SNRThreshold, float[] CloudBase, float[] CloudTop, int NumCloud, float[] MaxPRR, float[] MaxSNR, int[] AccIndexnumber);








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
        /// 信噪比滤波
        /// </summary>
        /// <param name="PRR"></param>
        /// <param name="SNR"></param>
        /// <param name="thresh">阈值</param>
        /// <returns></returns>
        public static float[] SNRData(float[] PRR, float[] SNR, float thresh)
        {
            float[] data = new float[PRR.Length];
            for (int i = 0; i < PRR.Length; i++)
            {
                if (SNR[i] > thresh || i < 80)
                {
                    data[i] = PRR[i];
                }
                else
                {
                    if (i + 15 > PRR.Length) break;
                    float[] dataTemp = new float[15];
                    Array.Copy(PRR, i, dataTemp, 0, 15);
                    GetDataAvg(dataTemp.ToList<float>(), 2f, true).CopyTo(data, i);
                    if (i + 23 > PRR.Length) break;
                    dataTemp = new float[23];
                    Array.Copy(PRR, i, dataTemp, 0, 23);
                    GetDataAvg(dataTemp.ToList<float>(), 1.5f, true).CopyTo(data, i);
                    i += 13;
                }
            }





            //for (int i = 80; i < data.Length; i += 10)
            //{
            //    if (SNR[i] < thresh)
            //    {
            //        if (i + 50 > data.Length) break;
            //        float[] dataTemp = new float[50];
            //        Array.Copy(data, i - 30, dataTemp, 0, 50);
            //        GetDataAvg(dataTemp.ToList<float>(), 1f).CopyTo(30, data, i, 20);
            //        //dataTemp = new float[30];
            //        //Array.Copy(data, i+85, dataTemp, 0, 30);
            //        //GetDataAvg(dataTemp.ToList<float>(), 1f).CopyTo(0, data, i+85, 30);
            //    }
            //}
            return data;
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


        /// <summary>
        /// 消光、退偏根据信噪比渐进式去噪
        /// </summary>
        /// <param name="PRR"></param>
        /// <param name="SNR"></param>
        /// <param name="thresh">阈值</param>
        /// <returns></returns>
        public static void ExtinDepolDenoising(float[] monitorValue, float[] SNR, float thresh)
        {
            //int start_correction = 0;
            //float start_correction_value = 0f;
            //int correction_bins = 500;
            //for (int i = 0; i < SNR.Length; i++)
            //{
            //    if (SNR[i] <= thresh && i > 106)
            //    {
            //        start_correction = i;
            //        start_correction_value = monitorValue[i];
            //        break;
            //    }
            //}
            //for (int j = start_correction; j < monitorValue.Length; j++)
            //{
            //    if (j < correction_bins)
            //        monitorValue[j] = start_correction_value - (j - start_correction) * start_correction_value / correction_bins;

            //}
        }

        /// <summary>
        /// 修正AOD反演结果
        /// </summary>
        /// <param name="aod"></param>
        /// <returns></returns>
        public static float AODCorrect(float aod)
        {
            return 1.3947f - 6.7261f * aod;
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


        //public static void GetPRRExtern(float[] pInBins, float[] pOutBins, int NumofBins, float BinWidth_km, float bkstart_km, float bkend_km)
        //{
        //    int temp_1 = (int)(bkstart_km / BinWidth_km);
        //    int temp_2 = (int)(bkend_km / BinWidth_km);//从15.0km到20.0km作为背景扣除

        //    float bk = 0.0f;
        //    float sum = 0.0f;
        //    int counter = 0;
        //    for (int i = temp_1; i < temp_2; i++)
        //    {
        //        sum += pInBins[i];
        //        ++counter;
        //    }

        //    bk = sum / counter;

        //    for (int i = 0; i < NumofBins; i++)
        //    {
        //        float temp = pInBins[i] - bk;
        //        float Dis = BinWidth_km * i;
        //        pOutBins[i] = temp * Dis * Dis;
        //    }
        //}

        //public static void GetDepolarization(float[] PRR_P, float[] PRR_S, float[] pOutBins, int NumofBins, float GainR)
        //{
        //   float min= PRR_S.Min ();
        //    for (int i = 0; i < NumofBins; i++)
        //    {
        //        pOutBins[i] = Math.Abs(GainR * PRR_S[i] / PRR_P[i]);
        //        if (pOutBins[i] > 1) pOutBins[i] = min;
        //    }
        //}



    }
}
