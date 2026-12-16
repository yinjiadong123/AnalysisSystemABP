
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{

    [Serializable]
    public class ParamaterHPL :  ParamatersBase
    {
        public ParamaterHPL() : base()
        {
            DefaultFilename = string.Format("{0}\\paramaters-hpl.ini", AppDomain.CurrentDomain.BaseDirectory);
            LoadParamaters(DefaultFilename);
        }
      

        #region 属性
     
        /// <summary>
        /// 无效高度（km）
        /// </summary>
        public float InvalidHeight
        {
            get { return _invalidHeight; }
            set { _invalidHeight = value; }
        }
        [Detail(ParamaterType.extin, "无效高度", 0.075f)]
        public float _invalidHeight;
        /// <summary>
        /// 校准点
        /// </summary>
        public float CorrectPoint
        {
            get { return _correctPoint; }
            set { _correctPoint = value; }
        }
        [Detail(ParamaterType.extin, "校准点", 0)]
        public float _correctPoint;


        public  float RefHeight532
        {
            get { return _refHeight532; }
            set { _refHeight532 = value; }
        }
        /// <summary>
        /// 消光532参考高度
        /// </summary>
        [Detail(ParamaterType.extin, "固定参考点高度", 2)]
        public float _refHeight532;
        /// <summary>
        /// 是否自动参考高度（true，自动参考点；false:读取配置文件的参考高度）
        /// </summary>
        public  bool FixReferHeight
        {
            get { return _fixReferHeight; }
            set { _fixReferHeight = value; }
        }
        [Detail(ParamaterType.extin, "自动参考点", true)]

        public bool _fixReferHeight;

        /// <summary>
        /// 是否信号拼接
        /// </summary>

        public  bool SignalSplicing
        {
            get { return _signalSplicing; }
            set { _signalSplicing = value; }
        }
        [Detail(ParamaterType.extin, "是否信号拼接", false)]
        public bool _signalSplicing;
        /// <summary>
        /// 计算标准大气模式
        /// </summary>
        public  string AtmosphericalMethod
        {
            get { return _atmosphericalMethod; }
            set { _atmosphericalMethod = value; }
        }
        [Detail(ParamaterType.extin, "大气模式计算方法", "Atmo.model")]
        public string _atmosphericalMethod;
        /// <summary>
        /// 计算消光的方法
        /// </summary>
        public  string ExtinAlgorithmType
        {
            get { return _extinAlgorithmType; }
            set { _extinAlgorithmType = value; }
        }
        [Detail(ParamaterType.extin, "计算方法", "Fernald_integral")]
        public string _extinAlgorithmType;
        /// <summary>
        /// 云层消光
        /// </summary>

        public  float CloudExtThresh
        {
            get { return _cloudExtThresh; }
            set { _cloudExtThresh = value; }
        }
        [Detail(ParamaterType.extin, "云消光", 1)]
        public float _cloudExtThresh;
        /// <summary>
        /// 信噪比去噪阈值
        /// </summary>

        public  float SNRThreshExtin
        {
            get { return _snrThreshExtin; }
            set { _snrThreshExtin = value; }
        }
        [Detail(ParamaterType.extin, "去躁阈值", 5)]
        public float _snrThreshExtin;
        /// <summary>
        /// 是否去除噪声
        /// </summary>

        public  bool DenoisingExtin
        {
            get { return _denoisingExtin; }
            set { _denoisingExtin = value; }
        }
        [Detail(ParamaterType.extin, "是否去躁", false)]
        public bool _denoisingExtin;
        /// <summary>
        /// 是否云下修正消光
        /// </summary>

        public  bool FixUCloudyExtin
        {
            get { return _fixUCloudyExtin; }
            set { _fixUCloudyExtin = value; }
        }
        [Detail(ParamaterType.extin, "云下修正", false)]
        public bool _fixUCloudyExtin;
        /// <summary>
        /// Pm10系数a
        /// </summary>

        public  float PM10RatioA
        {
            get { return _pm10RatioA; }
            set { _pm10RatioA = value; }
        }
        [Detail(ParamaterType.pm10, "系数a", 200)]
        public float _pm10RatioA;
        /// <summary>
        /// Pm10系数b
        /// </summary>

        public  float PM10RatioB
        {
            get { return _pm10RatioB; }
            set { _pm10RatioB = value; }
        }
        [Detail(ParamaterType.pm10, "系数b", 1)]
        public float _pm10RatioB;
        /// <summary>
        /// Pm10系数c
        /// </summary>

        public  float PM10RatioC
        {
            get { return _pm10RatioC; }
            set { _pm10RatioC = value; }
        }
        [Detail(ParamaterType.pm10, "系数c", 1)]
        public float _pm10RatioC;
        /// <summary>
        /// 是否剔除云
        /// </summary>

        public  bool IsPM10OutCloud
        {
            get { return _isPM10OutCloud; }
            set { _isPM10OutCloud = value; }
        }
        [Detail(ParamaterType.pm10, "剔除云", false)]
        public bool _isPM10OutCloud;
        /// <summary>
        /// Pm25系数a
        /// </summary>

        public  float PM25RatioA
        {
            get { return _pm25RatioA; }
            set { _pm25RatioA = value; }
        }
        [Detail(ParamaterType.pm25, "系数a", 40)]
        public float _pm25RatioA;
        /// <summary>
        /// Pm25系数b
        /// </summary>

        public  float PM25RatioB
        {
            get { return _pm25RatioB; }
            set { _pm25RatioB = value; }
        }
        [Detail(ParamaterType.pm25, "系数b", 1)]
        public float _pm25RatioB;
        /// <summary>
        /// Pm25系数c
        /// </summary>

        public  float PM25RatioC
        {
            get { return _pm25RatioC; }
            set { _pm25RatioC = value; }
        }
        [Detail(ParamaterType.pm25, "系数c", 16)]
        public float _pm25RatioC;
        /// <summary>
        /// 是否剔除云
        /// </summary>

        public  bool IsPM25OutCloud
        {
            get { return _isPM25OutCloud; }
            set { _isPM25OutCloud = value; }
        }
        [Detail(ParamaterType.pm25, "剔除云", false)]
        public bool _isPM25OutCloud;
        /// <summary>
        /// 能见度起始高度
        /// </summary>

        public  float VisibilityStartH
        {
            get { return _visibilityStartH; }
            set { _visibilityStartH = value; }
        }
        [Detail(ParamaterType.visible, "起始高度", 0.3f)]
        public float _visibilityStartH;
        /// <summary>
        /// 能见度结束高度
        /// </summary>

        public  float VisibilityEndH
        {
            get { return _visibilityEndH; }
            set { _visibilityEndH = value; }
        }
        [Detail(ParamaterType.visible, "结束高度", 3)]
        public float _visibilityEndH;
        /// <summary>
        /// 能见度缺省值
        /// </summary>

        public  bool IsVisibilityDefault
        {
            get { return _isVisibilityDefault; }
            set { _isVisibilityDefault = value; }
        }
        [Detail(ParamaterType.visible, "缺省值", true)]
        public bool _isVisibilityDefault;
        /// <summary>
        /// 是否剔除云
        /// </summary>

        public  bool IsVisibilityOutCloud
        {
            get { return _isVisibilityOutCloud; }
            set { _isVisibilityOutCloud = value; }
        }
        [Detail(ParamaterType.visible, "剔除云", false)]
        public bool _isVisibilityOutCloud;
        /// <summary>
        /// 光学厚度起始高度
        /// </summary>

        public  float AODStartLimit
        {
            get { return _aodStartLimit; }
            set { _aodStartLimit = value; }
        }
        [Detail(ParamaterType.aod, "起始高度", 0.3f)]
        public float _aodStartLimit;
        /// <summary>
        /// 光学厚度结束高度
        /// </summary>

        public  float AODEndLimit
        {
            get { return _aodEndLimit; }
            set { _aodEndLimit = value; }
        }
        [Detail(ParamaterType.aod, "结束高度", 0.5f)]
        public float _aodEndLimit;
        /// <summary>
        /// 是否剔除云
        /// </summary>

        public  bool IsAODOutCloud
        {
            get { return _isAODOutCloud; }
            set { _isAODOutCloud = value; }
        }
        [Detail(ParamaterType.aod, "剔除云", false)]
        public bool _isAODOutCloud;
        /// <summary>
        /// AOD缺省值
        /// </summary>

        public  bool IsAODDefault
        {
            get { return _isAODDefault; }
            set { _isAODDefault = value; }
        }
        [Detail(ParamaterType.aod, "缺省值", true)]
        public bool _isAODDefault;
        /// <summary>
        /// 回波背景范围起始
        /// </summary>

        public  float EchoStart
        {
            get { return _echoStart; }
            set { _echoStart = value; }
        }
        [Detail(ParamaterType.prr, "起始高度", 13)]
        public float _echoStart;
        /// <summary>
        /// 回波背景范围结束
        /// </summary>

        public  float EchoEnd
        {
            get { return _echoEnd; }
            set { _echoEnd = value; }
        }
        [Detail(ParamaterType.prr, "结束高度", 15)]
        public float _echoEnd;
        /// <summary>
        /// 回波背景范围结束
        /// </summary>

        public  bool IsEchoDefault
        {
            get { return _isEchoDefault; }
            set { _isEchoDefault = value; }
        }
        [Detail(ParamaterType.prr, "缺省值", true)]
        public bool _isEchoDefault;
        /// <summary>
        /// 是否平滑
        /// </summary>

        public  bool IsSmooth
        {
            get { return _isSmooth; }
            set { _isSmooth = value; }
        }
        [Detail(ParamaterType.prr, "是否平滑", false)]
        public bool _isSmooth;
        /// <summary>
        /// 空采距离
        /// </summary>

        public  float EmptyDistance
        {
            get { return _emptyDistance; }
            set { _emptyDistance = value; }
        }
        [Detail(ParamaterType.prr, "空采距离", 0f)]
        public float _emptyDistance;
        /// <summary>
        /// 平滑窗口长度
        /// </summary>

        public  int WindowLength
        {
            get { return _windowLength; }
            set { _windowLength = value; }
        }
        [Detail(ParamaterType.prr, "窗口长度", 3)]
        public int _windowLength;
        /// <summary>
        /// 平滑次数
        /// </summary>

        public  int SmoothTimes
        {
            get { return _smoothTimes; }
            set { _smoothTimes = value; }
        }
        [Detail(ParamaterType.prr, "平滑次数", 1)]
        public int _smoothTimes;
        /// <summary>
        /// 是否去除噪声
        /// </summary>

        public  bool Denoising
        {
            get { return _denoising; }
            set { _denoising = value; }
        }
        [Detail(ParamaterType.depol, "是否去躁", true)]
        public bool _denoising;
        /// <summary>
        /// 退偏因子
        /// </summary>

        public  float DepolFactor
        {
            get { return _depolFactor; }
            set { _depolFactor = value; }
        }
        [Detail(ParamaterType.depol, "退偏因子", 0.3f)]
        public float _depolFactor;
        /// <summary>
        /// 信噪比去噪阈值
        /// </summary>

        public  float SNRThreshDepol
        {
            get { return _snrThreshDepol; }
            set { _snrThreshDepol = value; }
        }
        [Detail(ParamaterType.depol, "去躁阈值", 5)]
        public float _snrThreshDepol;
        /// <summary>
        /// 无效点个数
        /// </summary>

        public  int RemovePoint
        {
            get { return _removePoint; }
            set { _removePoint = value; }
        }
        [Detail(ParamaterType.correct, "无效点个数", 0)]
        public int _removePoint;
        /// <summary>
        /// 消光校正系数A
        /// </summary>

        public  float ExtinCOE
        {
            get { return _extinCOE; }
            set { _extinCOE = value; }
        }
        [Detail(ParamaterType.correct, "消光校正系数A", 1)]
        public float _extinCOE;
        /// <summary>
        /// 消光校正系数B
        /// </summary>

        public  float ExtinCOE2
        {
            get { return _extinCOE2; }
            set { _extinCOE2 = value; }
        }
        [Detail(ParamaterType.correct, "消光校正系数B", 0)]
        public float _extinCOE2;
        /// <summary>
        /// pm10校正系数
        /// </summary>

        public  float PM10COE
        {
            get { return _pm10COE; }
            set { _pm10COE = value; }
        }
        [Detail(ParamaterType.correct, "PM10校正系数", 1)]
        public float _pm10COE;
        /// <summary>
        /// pm25校正系数
        /// </summary>
        public  float PM25COE
        {
            get { return _pm25COE; }
            set { _pm25COE = value; }
        }
        [Detail(ParamaterType.correct, "PM25校正系数", 1)]
        public float _pm25COE;
        /// <summary>
        /// 过渡区校正
        /// </summary>

        public  bool OverlapCorrect
        {
            get { return _overlapCorrect; }
            set { _overlapCorrect = value; }
        }
        [Detail(ParamaterType.correct, "过渡区校正", false)]
        public bool _overlapCorrect;

        /// <summary>
        /// 人眼阈值
        /// </summary>
        public  float EyeThresh
        {
            get { return _eyeThresh; }
            set { _eyeThresh = value; }
        }
        [Detail(ParamaterType.visible, "人眼阈值", 0.02f)]
        public float _eyeThresh;

        /// <summary>
        /// 增益值
        /// </summary>
        public  float GainValue
        {
            get { return _gainValue; }
            set { _gainValue = value; }
        }

        [Detail(ParamaterType.visible, "增益值", 1f)]
        public float _gainValue;

        /// <summary>
        /// 模式数
        /// </summary>
        public  float Mode
        {
            get { return _mode; }
            set { _mode = value; }
        }
        [Detail(ParamaterType.visible, "模式数", 1f)]
        public float _mode;
        #endregion
        public virtual float RefHeight355
        {
            get { return _refHeight355; }
            set { _refHeight355 = value; RaisePropertyChanged("RefHeight355"); }
        }
        /// <summary>
        /// 消光355参考高度
        /// </summary>
        [Detail(ParamaterType.extin, "固定参考点高度(355)", 2)]
        private float _refHeight355;
        /// <summary>
        /// 回波信号532P放大倍数
        /// </summary>
        public  float A532P
        {
            get { return _a532P; }
            set { _a532P = value; }
        }
        [Detail(ParamaterType.extin, "532P放大倍数", 1)]
        public float _a532P;

        /// <summary>
        /// 回波信号532P放大倍数
        /// </summary>
        public  float A532S
        {
            get { return _a532S; }
            set { _a532S = value; }
        }
        [Detail(ParamaterType.extin, "532S放大倍数", 1)]
        public float _a532S;

        /// <summary>
        /// 回波信号532P放大倍数
        /// </summary>
        public  float A355
        {
            get { return _a355P; }
            set { _a355P = value; }
        }
        [Detail(ParamaterType.extin, "355P放大倍数", 1)]
        public float _a355P;

        /// <summary>
        /// 边界层最大值
        /// </summary>
        public  float PBLMax
        {
            get { return _pBLMax; }
            set { _pBLMax = value; }
        }
        [Detail(ParamaterType.pbl, "边界层最大值", 400)]
        public float _pBLMax;
        /// <summary>
        /// 校正因子532p
        /// </summary>
        public  List<float> CorrectData532p { get; set; }
        /// <summary>
        /// 校正因子532s
        /// </summary>
        public  List<float> CorrectData532s { get; set; }
        /// <summary>
        /// 校正因子355
        /// </summary>
        public  List<float> CorrectData355 { get; set; }

        /// <summary>
        /// 大气分子模式
        /// </summary>
        [Detail(ParamaterType.extin, "大气分子模式", false)]
        public bool _atmo;

        public  bool Atmo
        {
            get { return _atmo; }
            set { _atmo = value; }
        }

        /// <summary>
        /// 大气分子模式路径
        /// </summary>
        [Detail(ParamaterType.extin, "大气分子模式路径", "")]
        public string _atmoPath;

        public  string AtmoPath
        {
            get { return _atmoPath; }
            set { _atmoPath = value; }
        }

        /// <summary>
        /// 温度压强计算大气分子
        /// </summary>
        [Detail(ParamaterType.extin, "温度压强计算大气分子", false)]
        public  bool _atmoPT;

        public  bool AtmoPT
        {
            get { return _atmoPT; }
            set { _atmoPT = value; }
        }


        /// <summary>
        /// 温度压强计算大气分子路径
        /// </summary>
        [Detail(ParamaterType.extin, "温度压强计算大气分子路径", "")]
        public  string _atmoPTPath;

        public  string AtmoPTPath
        {
            get { return _atmoPTPath; }
            set { _atmoPTPath = value; }
        }
        /// <summary>
        /// 参考点方法
        /// </summary>
        [Detail(ParamaterType.extin, "参考点方法", "")]
        public  string _refMehod;

        public  string RefMehod
        {
            get { return _refMehod; }
            set { _refMehod = value; }
        }

        /// <summary>
        /// 迭代方法
        /// </summary>
        [Detail(ParamaterType.extin, "迭代方法", "积分法")]
        public  string _invertionMethod;

        public  string InvertionMethod
        {
            get { return _invertionMethod; }
            set { _invertionMethod = value; }
        }


        public  float exta532 { get; set; }
        public  float extb532 { get; set; }
        public  float exta355 { get; set; }
        public  float extb355 { get; set; }

        /// <summary>
        /// 温度
        /// </summary>
        [Detail(ParamaterType.extin, "温度",30)]
        public  float _lidarT;
        /// <summary>
        /// 温度
        /// </summary>
        public  float LidarT
        {
            get { return _lidarT; }
            set { _lidarT = value; }
        }


        /// <summary>
        /// 压强
        /// </summary>
        [Detail(ParamaterType.extin, "压强", 1000)]
        public  float _lidarP;
        /// <summary>
        /// 温度
        /// </summary>
        public  float LidarP
        {
            get { return _lidarP; }
            set { _lidarP = value; }
        }

        /// <summary>
        /// 大气分子模式高度
        /// </summary>
        public  List<float> LidarAtmoHeight { get; set; }
        /// <summary>
        /// 大气分子模式消光系数532
        /// </summary>
        public  List<float> LidarAtmoExtin532 { get; set; }
        /// <summary>
        /// 大气分子模式消光系数355
        /// </summary>
        public  List<float> LidarAtmoExtin355 { get; set; }
        /// <summary>
        /// 大气分子模式后散532
        /// </summary>
        public  List<float> LidarAtmoScatter532 { get; set; }

        /// <summary>
        /// 大气分子模式后散355
        /// </summary>
        public  List<float> LidarAtmoScatter355 { get; set; }

        public  int times { get; set; }
        
    }
}
