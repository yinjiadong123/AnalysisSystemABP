
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
/* Add New Produce By GJJ*/
namespace AlgorithmEx.Model
{
    [Serializable]
    public class ParamaterO3 : ParamatersBase
    {
        #region version-old
        ///// <summary>
        ///// 消光532参考高度
        ///// </summary>
        //[Detail(ParamaterType.extin, "固定参考点高度", 2)]
        //public static float RefHeight532;
        ///// <summary>
        ///// 是否自动参考高度（true，自动参考点；false:读取配置文件的参考高度）
        ///// </summary>
        //[Detail(ParamaterType.extin, "自动参考点", true)]
        //public static bool FixReferHeight;

        ///// <summary>
        ///// 是否信号拼接
        ///// </summary>
        //[Detail(ParamaterType.extin, "是否信号拼接", false)]
        //public static bool SignalSplicing;

        ///// <summary>
        ///// 计算标准大气模式
        ///// </summary>
        //[Detail(ParamaterType.extin, "大气模式计算方法", "Atmo.model")]
        //public static string AtmosphericalMethod;

        ///// <summary>
        ///// 计算消光的方法
        ///// </summary>
        //[Detail(ParamaterType.extin, "计算方法", "Fernald_integral")]
        //public static string ExtinAlgorithmType;

        ///// <summary>
        ///// 云层消光
        ///// </summary>
        //[Detail(ParamaterType.extin, "云消光", 1)]
        //public static float CloudExtThresh;
        ///// <summary>
        ///// 信噪比去噪阈值
        ///// </summary>
        //[Detail(ParamaterType.extin, "去躁阈值", 5)]
        //public static float SNRThreshExtin;
        ///// <summary>
        ///// 是否去除噪声
        ///// </summary>
        //[Detail(ParamaterType.extin, "是否去躁", false)]
        //public static bool DenoisingExtin;
        ///// <summary>
        ///// 是否云下修正消光
        ///// </summary>
        //[Detail(ParamaterType.extin, "云下修正", false)]
        //public static bool FixUCloudyExtin;

        ///// <summary>
        ///// Pm10系数a
        ///// </summary>
        //[Detail(ParamaterType.pm10, "系数a", 200)]
        //public static int PM10RatioA;
        ///// <summary>
        ///// Pm10系数b
        ///// </summary>
        //[Detail(ParamaterType.pm10, "系数b", 1)]
        //public static int PM10RatioB;
        ///// <summary>
        ///// Pm10系数c
        ///// </summary>
        //[Detail(ParamaterType.pm10, "系数c", 1)]
        //public static int PM10RatioC;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>
        //[Detail(ParamaterType.pm10, "剔除云", false)]
        //public static bool IsPM10OutCloud;
        ///// <summary>
        ///// Pm25系数a
        ///// </summary>
        //[Detail(ParamaterType.pm25, "系数a", 40)]
        //public static int PM25RatioA;
        ///// <summary>
        ///// Pm25系数b
        ///// </summary>
        //[Detail(ParamaterType.pm25, "系数b", 1)]
        //public static int PM25RatioB;
        ///// <summary>
        ///// Pm25系数c
        ///// </summary>
        //[Detail(ParamaterType.pm25, "系数c", 16)]
        //public static int PM25RatioC;

        ///// <summary>
        ///// 是否剔除云
        ///// </summary>
        //[Detail(ParamaterType.pm25, "剔除云", false)]
        //public static bool IsPM25OutCloud;

        ///// <summary>
        ///// 能见度起始高度
        ///// </summary>
        //[Detail(ParamaterType.visible, "起始高度", 0.3f)]
        //public static float VisibilityStartH;
        ///// <summary>
        ///// 能见度结束高度
        ///// </summary>
        //[Detail(ParamaterType.visible, "结束高度", 3)]
        //public static float VisibilityEndH;

        ///// <summary>
        ///// 能见度缺省值
        ///// </summary>
        //[Detail(ParamaterType.visible, "缺省值", true)]
        //public static bool IsVisibilityDefault;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>
        //[Detail(ParamaterType.visible, "剔除云", false)]
        //public static bool IsVisibilityOutCloud;
        ///// <summary>
        ///// 光学厚度起始高度
        ///// </summary>
        //[Detail(ParamaterType.aod, "起始高度", 0.3f)]
        //public static float AODStartLimit;

        ///// <summary>
        ///// 光学厚度结束高度
        ///// </summary>
        //[Detail(ParamaterType.aod, "结束高度", 0.5f)]
        //public static float AODEndLimit;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>
        //[Detail(ParamaterType.aod, "剔除云", false)]
        //public static bool IsAODOutCloud;
        ///// <summary>
        ///// AOD缺省值
        ///// </summary>
        //[Detail(ParamaterType.aod, "缺省值", true)]
        //public static bool IsAODDefault;
        ///// <summary>
        ///// 回波背景范围起始
        ///// </summary>
        //[Detail(ParamaterType.prr, "起始高度", 13)]
        //public static float EchoStart;

        ///// <summary>
        ///// 回波背景范围结束
        ///// </summary>
        //[Detail(ParamaterType.prr, "结束高度", 15)]
        //public static float EchoEnd;

        ///// <summary>
        ///// 回波背景范围结束
        ///// </summary>
        //[Detail(ParamaterType.prr, "缺省值", true)]
        //public static bool IsEchoDefault;
        ///// <summary>
        ///// 是否平滑
        ///// </summary>
        //[Detail(ParamaterType.prr, "是否平滑", false)]
        //public static bool IsSmooth;
        ///// <summary>
        ///// 空采距离
        ///// </summary>
        //[Detail(ParamaterType.prr, "空采距离", 0)]
        //public static float EmptyDistance;

        ///// <summary>
        ///// 平滑窗口长度
        ///// </summary>
        //[Detail(ParamaterType.prr, "窗口长度", 3)]
        //public static int WindowLength;

        ///// <summary>
        ///// 平滑次数
        ///// </summary>
        //[Detail(ParamaterType.prr, "平滑次数", 1)]
        //public static int SmoothTimes;

        ///// <summary>
        ///// 是否去除噪声
        ///// </summary>
        //[Detail(ParamaterType.depol, "是否去躁", true)]
        //public static bool Denoising;

        ///// <summary>
        ///// 退偏因子
        ///// </summary>
        //[Detail(ParamaterType.depol, "退偏因子", 0.3f)]
        //public static float DepolFactor;

        ///// <summary>
        ///// 信噪比去噪阈值
        ///// </summary>
        //[Detail(ParamaterType.depol, "去躁阈值", 5)]
        //public static float SNRThreshDepol;

        ///// <summary>
        ///// 无效点个数
        ///// </summary>
        //[Detail(ParamaterType.correct, "无效点个数", 0)]
        //public static int RemovePoint;

        ///// <summary>
        ///// 消光校正系数A
        ///// </summary>
        //[Detail(ParamaterType.correct, "消光校正系数A", 1)]
        //public static float ExtinCOE;

        ///// <summary>
        ///// 消光校正系数B
        ///// </summary>
        //[Detail(ParamaterType.correct, "消光校正系数B", 0)]
        //public static float ExtinCOE2;

        ///// <summary>
        ///// pm10校正系数
        ///// </summary>
        //[Detail(ParamaterType.correct, "PM10校正系数", 1)]
        //public static float PM10COE;

        ///// <summary>
        ///// pm25校正系数
        ///// </summary>
        //[Detail(ParamaterType.correct, "PM25校正系数", 1)]
        //public static float PM25COE;

        ///// <summary>
        ///// 过渡区校正
        ///// </summary>
        //[Detail(ParamaterType.correct, "过渡区校正", false)]
        //public static bool OverlapCorrect;




        #endregion
        public  string DefaultFilename
        {
            get { return _defaultFilename; }
            set { _defaultFilename = value; }
        }
        private string _defaultFilename = string.Format("{0}\\paramaters-o3.ini", AppDomain.CurrentDomain.BaseDirectory);

        public ParamaterO3() : base()
        {
            LoadParamaters(DefaultFilename);
        }

        /// <summary>
        /// 校正距离
        /// </summary>
        [Detail(ParamaterType.extin, "校正距离", 1)]
        public static double CorrectDistance;

        /// <summary>
        /// 扣点数
        /// </summary>
        [Detail(ParamaterType.extin, "扣点数", 0)]
        public static int RemovePoint;

        /// <summary>
        /// 默认参考距离
        /// </summary>
        [Detail(ParamaterType.extin, "默认参考距离", 4)]
        public static double ExtRefHeight;

        /// <summary>
        /// 消光滤噪信噪比
        /// </summary>
        [Detail(ParamaterType.extin, "消光滤噪信噪比", 0)]
        public static double ExtDenoise;

        /// <summary>
        /// 消光波长
        /// </summary>
        [Detail(ParamaterType.extin, "消光波长", 295)]
        public static double ExtWaveLength;

        /// <summary>
        /// 雷达比
        /// </summary>
        [Detail(ParamaterType.extin, "雷达比", 40)]
        public static double ExtLidarRate;

        /// <summary>
        /// 臭氧on波长(nm)
        /// </summary>
        [Detail(ParamaterType.o3, "臭氧on波长(nm)", 280)]
        public static double OzoneOnWave;
        /// <summary>
        /// 臭氧off波长(nm)
        /// </summary>
        [Detail(ParamaterType.o3, "臭氧off波长(nm)", 295)]
        public static double OzoneOffWave;
        /// <summary>
        /// 臭氧增益
        /// </summary>
        [Detail(ParamaterType.o3, "臭氧增益", 2)]
        public static double OzoneGain;
        /// <summary>
        /// 气溶胶校正
        /// </summary>
        [Detail(ParamaterType.extin, "气溶胶校正", 1)]
        public static double CorrectRate;
        /// <summary>
        /// 臭氧滤噪信噪比
        /// </summary>
        [Detail(ParamaterType.extin, "臭氧滤噪信噪比", 0)]
        public static double OzoneDenoise;

        /// <summary>
        /// 消光滤噪阈值
        /// </summary>
        [Detail(ParamaterType.extin, "消光滤噪阈值", 5)]
        public static double ExtinctionDenoise;

        /// <summary>
        /// 背景噪声起始距离（km）
        /// </summary>
        [Detail(ParamaterType.extin, "背景噪声起始距离（km）", 18)]
        public static double NoiseStart;
        /// <summary>
        /// 背景噪声结束距离（km）
        /// </summary>
        [Detail(ParamaterType.extin, "背景噪声结束距离（km）", 20)]
        public static double NoiseEnd;

        /// <summary>
        /// 计算边界层最大高度（km）
        /// </summary>
        [Detail(ParamaterType.extin, "边界层最大高度（km）", 3.75)]
        public static double PblMax;

        /// <summary>
        /// 云层最大高度（km）
        /// </summary>
        [Detail(ParamaterType.extin, "云层最大高度（km）", 12)]
        public static double CloudMax;

        /// <summary>
        /// 原始通道0
        /// </summary>
        [Detail(ParamaterType.correct, "消光反演", 3)]
        public static int Channel0;
        /// <summary>
        /// 原始通道1
        /// </summary>
        [Detail(ParamaterType.correct, "臭氧ON", 2)]
        public static int Channel1;
        /// <summary>
        /// 原始通道2
        /// </summary>
        [Detail(ParamaterType.correct, "臭氧OFF", 3)]
        public static int Channel2;

        /// <summary>
        /// 原始通道3
        /// </summary>
        //[Detail(ParamaterType.correct, "原始通道3", 3)]
        //public static int Channel3;
        #region Instance
        private static ParamaterO3 _instance;
        public static ParamaterO3 GetInstance()
        {
            if (_instance == null)
                _instance = new ParamaterO3();
            return _instance;
        }
        #endregion
    }
}
