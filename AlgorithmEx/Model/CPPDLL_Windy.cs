using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    public class CPPDLL_Windy
    {
        public const string AlgorithmDllFullPath = @".\Dll\WindAerosolAnalysis.dll";
        public const string AlgorithmDllFullPathWind = @".\Dll\Wind.dll";
        public const string AlgorithmDllFullPathInter = @".\Dll\inter.dll";
        public const string AlgorithmDllFullPathPPI = @".\Dll\PPIWindanalysis.dll";
        //预处理
        //inputs:
        //LidarDataInput: L0数据产品的谱强或SNR（可先以谱强作为输入），数组array（double），根据之前的需求输入，需计算8个方向的平均值作为输入
        //DistanceKMInput: 距离，单位km，数组array（double）
        //OverlapInput: OL文件，保留，同三波长，数组array（double）
        //NoisekmMinInput：背景计算起点，单位km，数值（double）
        //NoisekmMaxInput：背景计算终点，单位km，数值（double）
        //FixZerokmInput：延迟距离校正，保留，默认0，数值（double）
        //LCInput：雷达常数，数值（double）
        //ArrayLen：数组长度，数值（double）


        ////outputs:
        //SignalOutput：扣背景后的有效信号，数组array（double）
        //RCSOutput：RCS，数组array（double）
        //RAWOutput:原始信号，数组array（double）

        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunPreProcessing(double[] SignalOutput, double[] RCSOutput, double[] RAWOutput, double[] DistanceKMInput, double[] LidarDataInput, double[] OverlapInput, double NoisekmMinInput, double NoisekmMaxInput, double FixZerokmInput, double LCInput, int ArrayLen);

        //边界层和云
        //inputs:
        //        SignalInput：预处理后的SignalOutput值，数组array（double）
        //DistanceKMInput：距离，单位km，数组array（double）
        //BGInput：噪声水平，默认0，数值value（double）
        //SNRinput：信噪比（从L0数据获取），数组array（double）
        //VcirInput：垂直抬角（天顶角），单位°，数值value（double）
        //PBLMinKmInput：计算PBL范围的最小值，单位km，数值value（double）
        //PBLMaxKmInput：计算PBL范围的最大值，单位km，数值value（double）
        //OverlapInput:OL文件，数组 array(double)
        //ArrayLen：数组长度，数值value（int）

        ////outputs:
        //CLDmaskOutput：云层标识（flag类型，即0/1），数组array（double）
        //DataoutOutput：计算结果，数组array（double），具体如下：
        //Dataout_out[0]：PBL值，单位km，
        //Dataout_out[1]：云层数
        //Dataout_out[2]：第一层云底高，单位km
        //Dataout_out[3]：第一层云定高，单位km
        //Dataout_out[4]：第二层云底高，单位km
        //Dataout_out[5]：第二层云定高，单位km
        //……（依次类推，具体以云层数为依据，其他值记录为0）
        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunGetCLDPBL(double[] CLDmaskOutput, double[] DataoutOutput, double[] DistanceKMInput, double[] SignalInput, double BGInput, double[] SNRInput,
            double VcirInput, double PBLMinKmInput, double PBLMaxKmInput, double[] overlapInput, int ArrayLen);

        //消光及后散
        //inputs:
        //        DistanceKMInput：距离，单位km，数组array（double）
        //SignalInput: 预处理后的SignalOutput值，数组array（double）
        //SNRInput：信噪比（从L0数据获取），数组array（double）
        //CalParaInput[0]：环境压强，单位hPa，数值value（double）
        //CalParaInput[1]：环境温度，单位℃，数值value（double）
        //CalParaInput[2]：波长，默认1050，单位nm，数值value（double）
        //CalParaInput[3]：信噪比阈值，3，数值value（double）
        //CalParaInput[4]：平滑窗口长度，5，数值value（double）
        //CalParaInput[5]：固定参考点高度，单位km，数值value（double）
        //CalParaInput[6]：自动参考点的信噪比阈值，数值value（double）
        //CalParaInput[7]：雷达比，数值value（double）
        //CalParaInput[8]：垂直抬角，单位°，数值value（double）
        //CalParaInput[9]：校正常数，数值value（double）
        //ArrayLen:数组长度，数值value（int）

        ////outputs:
        //AerExtOutput：消光，数组array（double）
        //AerScttOutput：后散，数组array（double）
        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunGetExtAndSctt(double[] AerExtOutput, double[] AerScttOutput, double[] DistanceKMInput, double[] SignalInput, double[] SNRInput, double[] CalParaInput, int ArrayLen);

        //能见度
        //inputs:
        //        DistanceKMInput：距离，单位km，数组array（double）
        //AersolExtincInput：消光，函数FunGetExtAndSctt 输出结果AerExtOutput，数组array（double）
        //CLDornotInput：是否进行云层校正，1为校正，0不校正，数值value（double）
        //CLDmaskInput：云层mask, 函数FunGetCLDPBL输出结果CLDmaskOutput，数组array（double）
        //WavelenInput：波长，默认1050，单位nm，数值value（double）
        //GainValueInput：增益值，数值value（double）

        //ArrayLen：数组长度，数值value（int）

        ////outputs:
        //VISOutput：能见度，数组array（double）
        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunGetVIS(double[] VISOutput, double[] DistanceKMInput, double[] AersolExtincInput, double CLDornotInput, double[] CLDmaskInput, double WavelenInput, double GainValueInput, int ArrayLen);

        //PM
        //注：PM2.5、pm10需要调用2次，校正系数有差异；
        //inputs:
        //        AersolExtincInput：消光，函数FunGetExtAndSctt 输出结果AerExtOutput，数组array（double）
        //CLDornotInput：是否进行云层校正，1为校正，0不校正，数值value（double）
        //CLDmaskInput：云层mask, 函数FunGetCLDPBL输出结果CLDmaskOutput，数组array（double）
        //PMparaInput：校正系数，数组array（double），长度为3；
        //ArrayLen：数组长度，数值value（int）

        ////outputs: 
        //PMoutPut：PM值，数组array（double）
        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunGetPMData(double[] PMoutPut, double[] AersolExtincInput, double CLDornotInput, double[] CLDmaskInput, double[] PMparaInput, int ArrayLen);


        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Fun_L0Cal(double[] radialSpeedOutput, double[] fsWidthOutput, double[] fsIntensityOutput, double[] fsSNROutput,
            double[,] fftDataInput, double cardFreqInput, double lambdaInput, double pointNumsInput, double binNumsInput, double aoFsInput, double peakIntervalInput, double iswinInput, double winInput, double isdenoiseInput, double SNRthInput);

        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Fun_L1Cal(double[] HWindSpeedOutput, double[] HWindDirectOutput, double[] VWindSpeedOutput,
            double[] azimuthInput, double[,] radialSpeedInput, double pitchInput, double binNumsInput);

        


        /// <summary>
        /// 湍流风切变计算
        /// </summary>
        /// <param name="Distance_input"></param>
        /// <param name="HWind_TI_input"></param>
        /// <param name="TIntensity_out"></param>
        /// <param name="WShear_out"></param>
        /// <param name="arrlen"></param>
        /// <param name="timelen"></param>
        [DllImport(AlgorithmDllFullPathWind, CallingConvention = CallingConvention.Cdecl)]
        public static extern void _Fun_CalWind(double[] Distance_input, double[,] HWind_TI_input, double[] TIntensity_out, double[] WShear_out, int arrlen, int timelen);


        /// <summary>
        /// 三维风道转换栅格风场
        /// </summary>
        /// <param name="Wspesd">水平风速(二维数组，尺寸:[arrlen1,arrlen2])</param>
        /// <param name="Wspesd">水平风向(二维数组，尺寸:[arrlen1,arrlen2])</param>
        /// <param name="Azimuth">方位角(数组，长度:arrlen2)</param>
        /// <param name="dis">距离(数组，长度:arrlen1)</param>
        /// <param name="grid resolution">高度数据长度</param>
        /// <param name="arrlen1">高度数据长度</param>
        /// <param name="arrlen2">角度数据长度</param>
        [DllImport(AlgorithmDllFullPathInter, CallingConvention = CallingConvention.Cdecl)]
        public static extern void _Fun_inter(double[,] interspeed, double[,] interdirect, double[,] Wspeed, double[,] Wdirect, double[] Azimuth, double[] dis, double grid_resolution, int arrlen1, int arrlen2);


        //函数说明：求湍流动能耗消散率
        [DllImport(AlgorithmDllFullPathWind, CallingConvention = CallingConvention.Cdecl)]
        public static extern void _Fun_Turdis(double[] OutTD_out, double[,] WindSpeed_input, double dis, int arrlen, int timelen);
        //        说明：
        //输出：
        //OutTD_out：输出的湍流动能消耗率，数组，长度：arrlen；



        // //输入参数说明：
        // azimuthInput：方位角（一维数组，长度为angleNumsInput*1）
        // radialwindInput：径向风速（二维数组，angleNumsInput * rangeNumsInput，按一维处理）
        // pitchInput：步进（step）
        // angleNumsInput：方位角库长度
        // rangeNumsInput：距离库长度

        // 输出参数说明：
        // HWindSpeedOutput：水平风速（二维数组，angleNumsInput * rangeNumsInput，按一维输出）
        // HWindDirectOutput：水平风向（二维数组，angleNumsInput * rangeNumsInput，按一维输出）
        [DllImport(AlgorithmDllFullPathPPI, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Fun_PPIL1Cal(double[,] HWindSpeedOutput, double[,] HWindDirectOutput,
            double[] azimuthInput, double[,] radialwindInput, double pitchInput, int angleNumsInput, int rangeNumsInput);

        // overlap计算（2025/12/03新增）
        //inputs:
        //OrgOverlapInput：原始overlap，数组，长度为ArrayLen1，以30m分辨率为基准；
        //DistanceKMInput：当前高度，数组，长度为ArrayLen2；
        //ArrayLen1：原始的overlap长度；
        //ArrayLen2：需要计算的overlap长度，同DistanceKMInput；

        ////outputs:
        //NewOverlapOutput：输出新的overlap,数组，长度为ArrayLen2；
        //说明：此函数只有在切换为非30m分辨率时在预处理前调用生成新的overlap文件作为FunPreProcessing的输入，所以预先需要进行采集模式的判断；
        [DllImport(AlgorithmDllFullPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FunPreOverlap(double[] NewOverlapOutput, double[] OrgOverlapInput, double[] DistanceKMInput, int ArrayLen1, int ArrayLen2);




    }
}
