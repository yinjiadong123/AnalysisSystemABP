using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    public class CPPDLL_Composite
    {
        public const string AlgorithmDllFullPath = @"dll/LidarDllPackaging.dll";
        public const string AlgorithmDllFullPath2 = @"dll/CompoundList.dll";

        [DllImport(AlgorithmDllFullPath2, EntryPoint = "EXTfun_Integral")]
        //计算消光，目前提供两种方法，以后可能会增加
        //Fernald方法计算消光系数，并得到云层数组（第一种方法）
        public static extern void Extfun_Integral(double[] Origional, double[] EXT, double[] BkScattering_out, double NumofBins, double[] SNR, double Snrthresh, double[] Sa, double[] MolBkScattering, double[] MolExtinction, double[] CloudBase, double[] CloudTop, double CloudExtThresh, double RefHeightkm, double BinWidth_km, double wavelen_nm, double AngleDegree, double Denoise, double CloudFixExt, double NoiseStartKM, double NoiseEndKM);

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
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "GetPRR")]//新的PRR
        public static extern void GetPRR(double[] Signal, double[] PRR, double[] SNR,  double BinWidth_km, double Start_km, double End_km, int NumofBins);

        //public static extern void GetDepolarizationnew(double[] PRR_P, double[] PRR_S, double[] SNR_P, double[] SNR_S, double snrthresh, double[] pOutBins, int NumofBins, double GainR, bool denoiseornot);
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
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "GetDepolarization")]//计算退偏
        public static extern void GetDepolarization(double[] PRR_P, double[] PRR_S,  double[] SNR_P, double[] SNR_S, double Snrthresh, double GainFactor, double Denoise,double[] Depoldata, int NumofBins);

        //函数说明：将P信号（大）与小望远镜信号拼接
        [DllImport(AlgorithmDllFullPath)]
        public static extern void MakePRRMatched(double[] PRR_Min, double[] PRR_Max, double[] SNR_Min, double BinWidth_km, int NumofBins);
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
        public static extern void GetMatchedPRRdata(double[] PRR_Min, double[] PRR_Max, double[] PRR_out, double BinWidth_km, int NumofBins);
        //参数说明：
        //输入说明：
        //PRR_Min：小望远镜对应的PRR
        //PRR_Max：P信号对应的PRR（对应outPRRArrayP）
        //BinWidth_km：空间分辨率（单位km）
        //NumofBins：数组长度
        //输出说明：
        //PRR_out：拼接后的PRR（用于后面反演消光）


        ///进行几何重叠因子校正
        //函数说明:
        //输入说明：
        // PRR: 距离平方校正信号
        // CorrectionFactor：几何重叠因子（数组，外部获取）
        // NumofBins：数组长度
        //输出说明：
        // PRROutput:校正后的PRR
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "SignalOverlap")]
        public static extern void SignalOverlap(double[] PRR, double[] CorrectionFactor, double[] PRROutput, int NumofBins);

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
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "GetPM")]
        public static extern void GetPM(double[] Ext, double NumofBins, double indexa, double indexb, double indexc, double[] CloudBase, double[] CloudTop, double NumCloud, double BinWidth_km, double deletecloudornot, double[] PM);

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
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "AtmosphericalModel")]
        public static extern void AtmosphericalModel(double Sm, double NumofBins, double BinWidth_km, double AngleDegree, double wavelen_nm, double[] MolExtinc, double[] MolSctt );


        //根据信噪比阈值得到参考点(目前仅提供一种方法，是动态参考点，需要支持静态，即输入一个定值，则不执行该函数；以后可能会增加其它的找参考点的方法)
        //输入说明：
        //PRR：距离平方校正信号（数组，长度2001）
        //SNR:信噪比（数组，长度2001）
        //NumofBins：输出的数组长度；
        // Snrthresh：信噪比阈值，默认为5；
        //BinWidth_km：空间分辨率 km
        //输出说明：
        //返回double类型的值，为参考点高度，单位km
        [DllImport(AlgorithmDllFullPath, EntryPoint = "GetRefHeightkmwithSNRthresh")]
        public static extern double GetRefHeightkmwithSNRthresh(double[] PRR, double[] SNR, int NumofBins, double Snrthresh, double BinWidth_km);

        //函数说明：对指定信号进行平滑
        [DllImport(AlgorithmDllFullPath)]
        public static extern void MakePRRSmoothed(double[] PRR, int NumofBins, int Windowlength, int Smoothtime);
        //输入参数说明：
        // PRR：需要平滑的数组
        // NumofBins：数组长度
        //Windowlength：单次平滑的窗口长度
        //Smoothtime：平滑的次数（大于等于1的整数，一般最大取3）
        //输出参数说明：
        // PRR：函数执行后更新即可用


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
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "GetVisibility")]
        public static extern double GetVisibility(double[] Ext, double BinWidth_km, double NumofBins, double Hstart_km, double Hend_km, double[] CloudBase, double[] CloudTop, double NumCloud, double deletecloudornot);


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
        [DllImport(AlgorithmDllFullPath2, EntryPoint = "GetOpticalDepth")]
        public static extern double GetOpticalDepth(double[] Ext, double[] SNR, double BinWidth_km, double Hstart_km, double Hend_km, double[] CloudBase, double[] CloudTop, double NumCloud, double deletecloudornot,int ArrayLen);
    }
}
