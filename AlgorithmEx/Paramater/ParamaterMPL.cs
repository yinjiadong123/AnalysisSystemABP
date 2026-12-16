
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    [Serializable]
    public class ParamaterMPL : ParamaterAGHJ
    {
        public ParamaterMPL() : base()
        {
            DefaultFilename = string.Format("{0}\\paramaters-mpl.ini", AppDomain.CurrentDomain.BaseDirectory);
            LoadParamaters(DefaultFilename);
        }
        #region 属性
       
        ///// <summary>
        ///// 无效高度（km）
        ///// </summary>
        //public float InvalidHeight
        //{
        //    get { return _invalidHeight; }
        //    set { _invalidHeight = value; }
        //}
        //[Detail(ParamaterType.extin, "无效高度", 0.075f)]
        //public float _invalidHeight;
        ///// <summary>
        ///// 校准点
        ///// </summary>
        //public float CorrectPoint
        //{
        //    get { return _correctPoint; }
        //    set { _correctPoint = value; }
        //}
        //[Detail(ParamaterType.extin, "校准点", 0)]
        //public float _correctPoint;



        ///// <summary>
        ///// 是否自动参考高度（true，自动参考点；false:读取配置文件的参考高度）
        ///// </summary>
        //public override bool FixReferHeight
        //{
        //    get { return _fixReferHeight; }
        //    set { _fixReferHeight = value; }
        //}
        //[Detail(ParamaterType.extin, "自动参考点", true)]

        //public bool _fixReferHeight;

        ///// <summary>
        ///// 是否信号拼接
        ///// </summary>

        //public override bool SignalSplicing
        //{
        //    get { return _signalSplicing; }
        //    set { _signalSplicing = value; }
        //}
        //[Detail(ParamaterType.extin, "是否信号拼接", false)]
        //public bool _signalSplicing;
        ///// <summary>
        ///// 计算标准大气模式
        ///// </summary>
        //public override string AtmosphericalMethod
        //{
        //    get { return _atmosphericalMethod; }
        //    set { _atmosphericalMethod = value; }
        //}
        //[Detail(ParamaterType.extin, "大气模式计算方法", "Atmo.model")]
        //public string _atmosphericalMethod;
        ///// <summary>
        ///// 计算消光的方法
        ///// </summary>
        //public override string ExtinAlgorithmType
        //{
        //    get { return _extinAlgorithmType; }
        //    set { _extinAlgorithmType = value; }
        //}
        //[Detail(ParamaterType.extin, "计算方法", "Fernald_integral")]
        //public string _extinAlgorithmType;
        ///// <summary>
        ///// 云层消光
        ///// </summary>

        //public override float CloudExtThresh
        //{
        //    get { return _cloudExtThresh; }
        //    set { _cloudExtThresh = value; }
        //}
        //[Detail(ParamaterType.extin, "云消光", 1)]
        //public float _cloudExtThresh;
        ///// <summary>
        ///// 信噪比去噪阈值
        ///// </summary>

        //public override float SNRThreshExtin
        //{
        //    get { return _snrThreshExtin; }
        //    set { _snrThreshExtin = value; }
        //}
        //[Detail(ParamaterType.extin, "去躁阈值", 5)]
        //public float _snrThreshExtin;
        ///// <summary>
        ///// 是否去除噪声
        ///// </summary>

        //public override bool DenoisingExtin
        //{
        //    get { return _denoisingExtin; }
        //    set { _denoisingExtin = value; }
        //}
        //[Detail(ParamaterType.extin, "是否去躁", false)]
        //public bool _denoisingExtin;
        ///// <summary>
        ///// 是否云下修正消光
        ///// </summary>

        //public override bool FixUCloudyExtin
        //{
        //    get { return _fixUCloudyExtin; }
        //    set { _fixUCloudyExtin = value; }
        //}
        //[Detail(ParamaterType.extin, "云下修正", false)]
        //public bool _fixUCloudyExtin;
        ///// <summary>
        ///// Pm10系数a
        ///// </summary>

        //public override float PM10RatioA
        //{
        //    get { return _pm10RatioA; }
        //    set { _pm10RatioA = value; }
        //}
        //[Detail(ParamaterType.pm10, "系数a", 200)]
        //public float _pm10RatioA;
        ///// <summary>
        ///// Pm10系数b
        ///// </summary>

        //public override float PM10RatioB
        //{
        //    get { return _pm10RatioB; }
        //    set { _pm10RatioB = value; }
        //}
        //[Detail(ParamaterType.pm10, "系数b", 1)]
        //public float _pm10RatioB;
        ///// <summary>
        ///// Pm10系数c
        ///// </summary>

        //public override float PM10RatioC
        //{
        //    get { return _pm10RatioC; }
        //    set { _pm10RatioC = value; }
        //}
        //[Detail(ParamaterType.pm10, "系数c", 1)]
        //public float _pm10RatioC;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public override bool IsPM10OutCloud
        //{
        //    get { return _isPM10OutCloud; }
        //    set { _isPM10OutCloud = value; }
        //}
        //[Detail(ParamaterType.pm10, "剔除云", false)]
        //public bool _isPM10OutCloud;
        ///// <summary>
        ///// Pm25系数a
        ///// </summary>

        //public override float PM25RatioA
        //{
        //    get { return _pm25RatioA; }
        //    set { _pm25RatioA = value; }
        //}
        //[Detail(ParamaterType.pm25, "系数a", 40)]
        //public float _pm25RatioA;
        ///// <summary>
        ///// Pm25系数b
        ///// </summary>

        //public override float PM25RatioB
        //{
        //    get { return _pm25RatioB; }
        //    set { _pm25RatioB = value; }
        //}
        //[Detail(ParamaterType.pm25, "系数b", 1)]
        //public float _pm25RatioB;
        ///// <summary>
        ///// Pm25系数c
        ///// </summary>

        //public override float PM25RatioC
        //{
        //    get { return _pm25RatioC; }
        //    set { _pm25RatioC = value; }
        //}
        //[Detail(ParamaterType.pm25, "系数c", 16)]
        //public float _pm25RatioC;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public override bool IsPM25OutCloud
        //{
        //    get { return _isPM25OutCloud; }
        //    set { _isPM25OutCloud = value; }
        //}
        //[Detail(ParamaterType.pm25, "剔除云", false)]
        //public bool _isPM25OutCloud;
        ///// <summary>
        ///// 能见度起始高度
        ///// </summary>

        //public override float VisibilityStartH
        //{
        //    get { return _visibilityStartH; }
        //    set { _visibilityStartH = value; }
        //}
        //[Detail(ParamaterType.visible, "起始高度", 0.3f)]
        //public float _visibilityStartH;
        ///// <summary>
        ///// 能见度结束高度
        ///// </summary>

        //public override float VisibilityEndH
        //{
        //    get { return _visibilityEndH; }
        //    set { _visibilityEndH = value; }
        //}
        //[Detail(ParamaterType.visible, "结束高度", 3)]
        //public float _visibilityEndH;
        ///// <summary>
        ///// 能见度缺省值
        ///// </summary>

        //public override bool IsVisibilityDefault
        //{
        //    get { return _isVisibilityDefault; }
        //    set { _isVisibilityDefault = value; }
        //}
        //[Detail(ParamaterType.visible, "缺省值", true)]
        //public bool _isVisibilityDefault;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public override bool IsVisibilityOutCloud
        //{
        //    get { return _isVisibilityOutCloud; }
        //    set { _isVisibilityOutCloud = value; }
        //}
        //[Detail(ParamaterType.visible, "剔除云", false)]
        //public bool _isVisibilityOutCloud;
        ///// <summary>
        ///// 光学厚度起始高度
        ///// </summary>

        //public override float AODStartLimit
        //{
        //    get { return _aodStartLimit; }
        //    set { _aodStartLimit = value; }
        //}
        //[Detail(ParamaterType.aod, "起始高度", 0.3f)]
        //public float _aodStartLimit;
        ///// <summary>
        ///// 光学厚度结束高度
        ///// </summary>

        //public override float AODEndLimit
        //{
        //    get { return _aodEndLimit; }
        //    set { _aodEndLimit = value; }
        //}
        //[Detail(ParamaterType.aod, "结束高度", 0.5f)]
        //public float _aodEndLimit;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public override bool IsAODOutCloud
        //{
        //    get { return _isAODOutCloud; }
        //    set { _isAODOutCloud = value; }
        //}
        //[Detail(ParamaterType.aod, "剔除云", false)]
        //public bool _isAODOutCloud;
        ///// <summary>
        ///// AOD缺省值
        ///// </summary>

        //public override bool IsAODDefault
        //{
        //    get { return _isAODDefault; }
        //    set { _isAODDefault = value; }
        //}
        //[Detail(ParamaterType.aod, "缺省值", true)]
        //public bool _isAODDefault;
        ///// <summary>
        ///// 回波背景范围起始
        ///// </summary>

        //public override float EchoStart
        //{
        //    get { return _echoStart; }
        //    set { _echoStart = value; }
        //}
        //[Detail(ParamaterType.prr, "起始高度", 18)]
        //public float _echoStart;
        ///// <summary>
        ///// 回波背景范围结束
        ///// </summary>

        //public override float EchoEnd
        //{
        //    get { return _echoEnd; }
        //    set { _echoEnd = value; }
        //}
        //[Detail(ParamaterType.prr, "结束高度", 20)]
        //public float _echoEnd;
        ///// <summary>
        ///// 回波背景范围结束
        ///// </summary>

        //public override bool IsEchoDefault
        //{
        //    get { return _isEchoDefault; }
        //    set { _isEchoDefault = value; }
        //}
        //[Detail(ParamaterType.prr, "缺省值", true)]
        //public bool _isEchoDefault;
        ///// <summary>
        ///// 是否平滑
        ///// </summary>

        //public override bool IsSmooth
        //{
        //    get { return _isSmooth; }
        //    set { _isSmooth = value; }
        //}
        //[Detail(ParamaterType.prr, "是否平滑", false)]
        //public bool _isSmooth;
        ///// <summary>
        ///// 空采距离
        ///// </summary>

        //public override float EmptyDistance
        //{
        //    get { return _emptyDistance; }
        //    set { _emptyDistance = value; }
        //}
        //[Detail(ParamaterType.prr, "空采距离", 0f)]
        //public float _emptyDistance;
        ///// <summary>
        ///// 平滑窗口长度
        ///// </summary>

        //public override int WindowLength
        //{
        //    get { return _windowLength; }
        //    set { _windowLength = value; }
        //}
        //[Detail(ParamaterType.prr, "窗口长度", 3)]
        //public int _windowLength;
        ///// <summary>
        ///// 平滑次数
        ///// </summary>

        //public override int SmoothTimes
        //{
        //    get { return _smoothTimes; }
        //    set { _smoothTimes = value; }
        //}
        //[Detail(ParamaterType.prr, "平滑次数", 1)]
        //public int _smoothTimes;
        ///// <summary>
        ///// 是否去除噪声
        ///// </summary>

        //public override bool Denoising
        //{
        //    get { return _denoising; }
        //    set { _denoising = value; }
        //}
        //[Detail(ParamaterType.depol, "是否去躁", true)]
        //public bool _denoising;
        ///// <summary>
        ///// 退偏因子
        ///// </summary>

        //public override float DepolFactor
        //{
        //    get { return _depolFactor; }
        //    set { _depolFactor = value; }
        //}
        //[Detail(ParamaterType.depol, "退偏因子", 0.3f)]
        //public float _depolFactor;
        ///// <summary>
        ///// 信噪比去噪阈值
        ///// </summary>

        //public override float SNRThreshDepol
        //{
        //    get { return _snrThreshDepol; }
        //    set { _snrThreshDepol = value; }
        //}
        //[Detail(ParamaterType.depol, "去躁阈值", 5)]
        //public float _snrThreshDepol;
        ///// <summary>
        ///// 无效点个数
        ///// </summary>

        //public override int RemovePoint
        //{
        //    get { return _removePoint; }
        //    set { _removePoint = value; }
        //}
        //[Detail(ParamaterType.correct, "无效点个数", 0)]
        //public int _removePoint;
        ///// <summary>
        ///// 消光校正系数A
        ///// </summary>

        //public override float ExtinCOE
        //{
        //    get { return _extinCOE; }
        //    set { _extinCOE = value; }
        //}
        //[Detail(ParamaterType.correct, "消光校正系数A", 1)]
        //public float _extinCOE;
        ///// <summary>
        ///// 消光校正系数B
        ///// </summary>

        //public override float ExtinCOE2
        //{
        //    get { return _extinCOE2; }
        //    set { _extinCOE2 = value; }
        //}
        //[Detail(ParamaterType.correct, "消光校正系数B", 0)]
        //public float _extinCOE2;
        ///// <summary>
        ///// pm10校正系数
        ///// </summary>

        //public override float PM10COE
        //{
        //    get { return _pm10COE; }
        //    set { _pm10COE = value; }
        //}
        //[Detail(ParamaterType.correct, "PM10校正系数", 1)]
        //public float _pm10COE;
        ///// <summary>
        ///// pm25校正系数
        ///// </summary>
        //public override float PM25COE
        //{
        //    get { return _pm25COE; }
        //    set { _pm25COE = value; }
        //}
        //[Detail(ParamaterType.correct, "PM25校正系数", 1)]
        //public float _pm25COE;
        ///// <summary>
        ///// 过渡区校正
        ///// </summary>

        //public override bool OverlapCorrect
        //{
        //    get { return _overlapCorrect; }
        //    set { _overlapCorrect = value; }
        //}
        //[Detail(ParamaterType.correct, "过渡区校正", false)]
        //public bool _overlapCorrect;

        ///// <summary>
        ///// 人眼阈值
        ///// </summary>
        //public override float EyeThresh
        //{
        //    get { return _eyeThresh; }
        //    set { _eyeThresh = value; }
        //}
        //[Detail(ParamaterType.visible, "人眼阈值", 0.02f)]
        //public float _eyeThresh;

        ///// <summary>
        ///// 增益值
        ///// </summary>
        //public override float GainValue
        //{
        //    get { return _gainValue; }
        //    set { _gainValue = value; }
        //}

        //[Detail(ParamaterType.visible, "增益值", 1f)]
        //public float _gainValue;

        ///// <summary>
        ///// 模式数
        ///// </summary>
        //public override float Mode
        //{
        //    get { return _mode; }
        //    set { _mode = value; }
        //}
        //[Detail(ParamaterType.visible, "模式数", 1f)]
        //public float _mode;
        #endregion
       

    }
}
