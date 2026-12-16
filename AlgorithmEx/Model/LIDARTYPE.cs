using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    public enum LIDARTYPE
    {
        AGHJ,
        HPL,
        MPL,
        O3,
        O3_2,
        VIS,
        Flux,
        Multi,
        Windy
    }
    /// <summary>
    /// 扫描模式
    /// </summary>
    public enum SCAN_MODE
    {
        /// <summary>
        /// 定点探测
        /// </summary>
        STILL = 0,
        /// <summary>
        /// 垂直车载探测
        /// </summary>
        V_VEHICLE = 1,
        /// <summary>
        /// 垂直扫描
        /// </summary>
        V_SCAN = 2,
        /// <summary>
        /// 水平扫描
        /// </summary>
        H_SCAN = 3,

        /// <summary>
        /// 未知模式
        /// </summary>
        UNKOWN = 4,

        Body,
        PPI,
        RHI,
        Sector,
        SectorBody,
        MulitRHI,
        DBS,
        Another,
    }

    [Flags]
    public enum DataType : long
    {
        None = 0,
        PBL = 1L << 0,
        CloudBase = 1L << 1,
        ChAPRR = 1L << 2,
        ChBPRR = 1L << 3,
        PM10 = 1L << 4,
        PM2dot5 = 1L << 5,
        Extin532 = 1L << 6,
        Depol = 1L << 7,
        ChASNR = 1L << 8,
        ChBSNR = 1L << 9,
        OrigionalA = 1L << 10,
        OrigionalB = 1L << 11,
        Visibility = 1L << 12,
        AOD = 1L << 13,
        Visibilities = 1L << 14,
        Feature = 1L << 15,
        BackScatter = 1L << 16,
        CO3 = 1L << 17,
        ExtinO3 = 1L << 18,
        PM10Flux = 1L << 19,
        PM25Flux = 1L << 20,
        ext355_mi = 1L << 21,
        ext1064_mi = 1L << 22,
        bsc355_mi = 1L << 23,
        bsc1064_mi = 1L << 24,
        depol355 = 1L << 25,
        ext355_raman = 1L << 26,
        ext532_raman = 1L << 27,
        bsc355_raman = 1L << 28,
        bsc532_raman = 1L << 29,
        LR355 = 1L << 30,
        LR532 = 1L << 31,
        WVMR = 1L << 32,
        Asd = 1L << 33,
        ext355_miV2 = 1L << 34,
        ext532_miV2 = 1L << 35,
        ext1064_miV2 = 1L << 36,
        PM10FluxSum = 1L << 37,
        PM25FluxSum = 1L << 38,
        Wind = 1L << 39,
        RCS355 = 1L << 40,
        RCS532 = 1L << 41,
        RCS1064 = 1L << 42,
        PM10FluxHour = 1L << 43,
        PM25FluxHour = 1L << 44,
        PBLHour = 1L << 45,
        ChCPRR = 1L << 46,
        RCS355S = 1L << 47,
        RCS532S = 1L << 48,
        RCS386 = 1L << 49,
        RCS407 = 1L << 50,
        RCS607 = 1L << 51,
        AOD355 = 1L << 52,
        AOD532 = 1L << 53,
        AOD1064 = 1L << 54,
        CloudCategory= 1L << 55,
        AerosolCategory = 1L << 56
    }

    [Flags]
    public enum DataTypeWindy : long
    {
        None = 0,
        Carrier_To_NoiseRatio = 1L << 0,//载噪比
        Doppler_Velocity = 1L << 1,//径向速度
        Horizontal_Wind_Direction = 1L << 2,//水平风向
        Horizontal_Wind_Speed = 1L << 3,//水平风速
        Spectrum_Intensity = 1L << 4,//谱强
        Spectrum_Width = 1L << 5,//谱宽
        Vertical_Wind_Speed = 1L << 6,//垂直风速
        Barb = 1L << 7,//风羽
        Extin = 1L << 8,//消光系数
        Bsc = 1L << 9,//后向散射系数
        PBL = 1L << 10,//边界层
        CloudBase = 1L << 11,//云底高
        HWind_Intensity = 1L << 12,//水平风速湍流强度
        HWind_Shear = 1L << 13,//水平风速/高度 风切变
        PM10 = 1L << 14,
        PM25 = 1L << 15,
        Visibilities = 1L << 16,//能见度
        Wind_CL = 1L << 17,
        VWind_CL = 1L << 18,
        Standard_Dev = 1L << 19,
        Turdis = 1L << 20//湍流动能耗消散率
    }
}
