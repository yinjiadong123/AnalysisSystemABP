
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AlgorithmEx.Model
{
    [Serializable]
    public class ParamaterAGHJ : ParamatersBase
    {
        public ParamaterAGHJ() : base()
        {
            DefaultFilename = string.Format("{0}\\paramaters-aghj.ini", AppDomain.CurrentDomain.BaseDirectory);
            LoadParamaters(DefaultFilename);
        }
        #region 属性
       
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

        public float PM10RatioA
        {
            get { return _pm10RatioA; }
            set { _pm10RatioA = value; }
        }
        [Detail(ParamaterType.pm10, "系数a", 200)]
        public float _pm10RatioA;
        /// <summary>
        /// Pm10系数b
        /// </summary>

        public float PM10RatioB
        {
            get { return _pm10RatioB; }
            set { _pm10RatioB = value; }
        }
        [Detail(ParamaterType.pm10, "系数b", 1)]
        public float _pm10RatioB;
        /// <summary>
        /// Pm10系数c
        /// </summary>

        public float PM10RatioC
        {
            get { return _pm10RatioC; }
            set { _pm10RatioC = value; }
        }
        [Detail(ParamaterType.pm10, "系数c", 1)]
        public float _pm10RatioC;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public  bool IsPM10OutCloud
        //{
        //    get { return _isPM10OutCloud; }
        //    set { _isPM10OutCloud = value; }
        //}
        //[Detail(ParamaterType.pm10, "剔除云", false)]
        //public bool _isPM10OutCloud;
        /// <summary>
        /// Pm25系数a
        /// </summary>

        public float PM25RatioA
        {
            get { return _pm25RatioA; }
            set { _pm25RatioA = value; }
        }
        [Detail(ParamaterType.pm25, "系数a", 40)]
        public float _pm25RatioA;
        /// <summary>
        /// Pm25系数b
        /// </summary>

        public float PM25RatioB
        {
            get { return _pm25RatioB; }
            set { _pm25RatioB = value; }
        }
        [Detail(ParamaterType.pm25, "系数b", 1)]
        public float _pm25RatioB;
        /// <summary>
        /// Pm25系数c
        /// </summary>

        public float PM25RatioC
        {
            get { return _pm25RatioC; }
            set { _pm25RatioC = value; }
        }
        [Detail(ParamaterType.pm25, "系数c", 16)]
        public float _pm25RatioC;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public  bool IsPM25OutCloud
        //{
        //    get { return _isPM25OutCloud; }
        //    set { _isPM25OutCloud = value; }
        //}
        //[Detail(ParamaterType.pm25, "剔除云", false)]
        //public bool _isPM25OutCloud;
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
            set { _echoStart = value; RaisePropertyChanged("EchoStart"); }
        }
        [Detail(ParamaterType.prr, "起始高度", 18)]
        public float _echoStart;
        /// <summary>
        /// 回波背景范围结束
        /// </summary>
        
        public  float EchoEnd
        {
            get { return _echoEnd; }
            set { _echoEnd = value; RaisePropertyChanged("EchoEnd"); }
        }
        [Detail(ParamaterType.prr, "结束高度", 20)]
        public float _echoEnd;
        /// <summary>
        /// 回波背景范围结束
        /// </summary>
        
        public  bool IsEchoDefault
        {
            get { return _isEchoDefault; }
            set { _isEchoDefault = value; RaisePropertyChanged("IsEchoDefault"); }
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
            set { _windowLength = value; RaisePropertyChanged("WindowLength"); }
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
        
        //public  int RemovePoint
        //{
        //    get { return _removePoint; }
        //    set { _removePoint = value; RaisePropertyChanged("RemovePoint"); }
        //}
        //[Detail(ParamaterType.correct, "无效点个数", 0)]
        //public int _removePoint;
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
            set { _overlapCorrect = value; RaisePropertyChanged("OverlapCorrect"); }
        }
        [Detail(ParamaterType.correct, "过渡区校正", false)]
        public bool _overlapCorrect;

        /// <summary>
        /// 人眼阈值
        /// </summary>
        public  float EyeThresh
        {
            get { return _eyeThresh; }
            set { _eyeThresh = value; RaisePropertyChanged("EyeThresh"); }
        }
        [Detail(ParamaterType.visible, "人眼阈值", 0.02f)]
        public float _eyeThresh;

        /// <summary>
        /// 增益值
        /// </summary>
        public  float GainValue
        {
            get { return _gainValue; }
            set { _gainValue = value; RaisePropertyChanged("GainValue"); }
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

        /// <summary>
        /// 待对比背景起始高度
        /// </summary>
        public double BackStartHeight
        {
            get { return _backStartHeight; }
            set { _backStartHeight = value; }
        }
        [Detail(ParamaterType.visible, "待对比背景起始高度", 18.0)]
        public double _backStartHeight;

        /// <summary>
        /// 待对比背景结束高度
        /// </summary>
        public double BackEndHeight
        {
            get { return _backEndHeight; }
            set { _backEndHeight = value; }
        }
        [Detail(ParamaterType.visible, "待对比背景结束高度", 20.0)]
        public double _backEndHeight;

        /// <summary>
        /// 电学延迟距离
        /// </summary>
        public double Fixkm
        {
            get { return _fixkm; }
            set { _fixkm = value; }
        }
        [Detail(ParamaterType.visible, "电学延迟距离", 0.0675)]
        public double _fixkm;

        /// <summary>
        /// 原始机电学延迟距离
        /// </summary>
        public double HisFixkm
        {
            get { return _hisFixkm; }
            set { _hisFixkm = value; }
        }
        [Detail(ParamaterType.visible, "原始机电学延迟距离", 0.0675)]
        public double _hisFixkm;

        /// <summary>
        /// 原始机背景起始高度
        /// </summary>
        public double HisStartHeight
        {
            get { return _hisStartHeight; }
            set { _hisStartHeight = value; }
        }
        [Detail(ParamaterType.visible, "原始机背景起始高度", 18.0)]
        public double _hisStartHeight;

        /// <summary>
        /// 原始机背景结束高度
        /// </summary>
        public double HisEndHeight
        {
            get { return _hisEndHeight; }
            set { _hisEndHeight = value; }
        }
        [Detail(ParamaterType.visible, "原始机背景结束高度", 20.0)]
        public double _hisEndHeight;

        /// <summary>
        /// 比对区间起始高度
        /// </summary>
        public double Range1
        {
            get { return _range1; }
            set { _range1 = value; }
        }
        [Detail(ParamaterType.visible, "比对区间起始高度", 0.2)]
        public double _range1;

        /// <summary>
        /// 比对区间结束高度
        /// </summary>
        public double Range2
        {
            get { return _range2; }
            set { _range2 = value; }
        }
        [Detail(ParamaterType.visible, "比对区间结束高度", 0.5)]
        public double _range2;

        /// <summary>
        /// 是否剔除云
        /// </summary>

        public virtual bool IsPM25OutCloud
        {
            get { return _isPM25OutCloud; }
            set { _isPM25OutCloud = value; }
        }
        [Detail(ParamaterType.pm25, "剔除云", false)]
        private bool _isPM25OutCloud;

        /// <summary>
        /// 是否剔除云
        /// </summary>

        public virtual bool IsPM10OutCloud
        {
            get { return _isPM10OutCloud; }
            set { _isPM10OutCloud = value; }
        }
        [Detail(ParamaterType.pm10, "剔除云", false)]
        private bool _isPM10OutCloud;

        #endregion


    }
}
