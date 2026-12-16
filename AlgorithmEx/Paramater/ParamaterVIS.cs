using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    [Serializable]
    public class ParamaterVIS : ParamatersBase
    {
        public ParamaterVIS() 
        {
            DefaultFilename = string.Format("{0}\\paramaters-vis.ini", AppDomain.CurrentDomain.BaseDirectory);
            LoadParamaters(DefaultFilename);
        }

        public float RefHeight532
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
        /// 信噪比去噪阈值
        /// </summary>

        public float SNRThreshExtin
        {
            get { return _snrThreshExtin; }
            set { _snrThreshExtin = value; }
        }
        [Detail(ParamaterType.extin, "去躁阈值", 5)]
        public float _snrThreshExtin;

        /// <summary>
        /// 人眼阈值
        /// </summary>
        public float EyeThresh
        {
            get { return _eyeThresh; }
            set { _eyeThresh = value; RaisePropertyChanged("EyeThresh"); }
        }
        [Detail(ParamaterType.visible, "人眼阈值", 0.02f)]
        public float _eyeThresh;

        /// <summary>
        /// 增益值
        /// </summary>
        public float GainValue
        {
            get { return _gainValue; }
            set { _gainValue = value; RaisePropertyChanged("GainValue"); }
        }

        [Detail(ParamaterType.visible, "增益值", 1f)]
        public float _gainValue;



        /// <summary>
        /// 平滑窗口长度
        /// </summary>

        public virtual int WindowLength
        {
            get { return _windowLength; }
            set { _windowLength = value; }
        }
        [Detail(ParamaterType.prr, "窗口长度", 3)]
        public int _windowLength;

        /// <summary>
        /// 是否进行窗口平滑 0或1
        /// </summary>

        public virtual bool IsWindow
        {
            get { return _isWindow; }
            set { _isWindow = value; RaisePropertyChanged("IsWindow"); }
        }
        [Detail(ParamaterType.prr, "是否进行平滑", false)]
        public bool _isWindow;


        /// <summary>
        /// 横向窗口长度
        /// </summary>

        public virtual int WindowLengthL
        {
            get { return _windowLengthL; }
            set { _windowLengthL = value; }
        }
        [Detail(ParamaterType.prr, "横向窗口长度", 3)]
        public int _windowLengthL;

        /// <summary>
        /// 纵向窗口长度
        /// </summary>

        public virtual int WindowLengthP
        {
            get { return _windowLengthP; }
            set { _windowLengthP = value; }
        }
        [Detail(ParamaterType.prr, "纵向窗口长度", 3)]
        public int _windowLengthP;

        /// <summary>
        /// 平滑次数
        /// </summary>

        public int SmoothTimes
        {
            get { return _smoothTimes; }
            set { _smoothTimes = value; }
        }
        [Detail(ParamaterType.prr, "平滑次数", 1)]
        public int _smoothTimes;
        /// <summary>
        /// 回波背景范围起始
        /// </summary>

        public float EchoStart
        {
            get { return _echoStart; }
            set { _echoStart = value; RaisePropertyChanged("EchoStart"); }
        }
        [Detail(ParamaterType.prr, "起始高度", 18)]
        public float _echoStart;
        /// <summary>
        /// 回波背景范围结束
        /// </summary>

        public float EchoEnd
        {
            get { return _echoEnd; }
            set { _echoEnd = value; RaisePropertyChanged("EchoEnd"); }
        }
        [Detail(ParamaterType.prr, "结束高度", 20)]
        public float _echoEnd;

        //public ParamaterVIS() : base()
        //{
        //    LoadParamaters(DefaultFilename);
        //}
        /// <summary>
        /// 能见度最大值
        /// </summary>
        public float ValueMax
        {
            get { return _valueMax; }
            set { _valueMax = value; RaisePropertyChanged("ValueMax"); }
        }
        [Detail(ParamaterType.visible, "能见度最大值", 20f)]
        public float _valueMax;

        /// <summary>
        /// 雷达常数
        /// </summary>
        public double VISRaz
        {
            get { return _vISRaz; }
            set { _vISRaz = value; RaisePropertyChanged("VISRaz"); }
        }
        [Detail(ParamaterType.visible, "雷达常数", 0.079e16d)]
        public double _vISRaz;
        /// <summary>
        /// 参考点信噪比阈值
        /// </summary>

        public virtual float SNRforRefkm
        {
            get { return _sNRforRefkm; }
            set { _sNRforRefkm = value; RaisePropertyChanged("SNRforRefkm"); }
        }
        [Detail(ParamaterType.extin, "参考点信噪比阈值", -1)]
        public float _sNRforRefkm;

        /// <summary>
        /// 强通道索引(0,1,2,3)
        /// </summary>

        public virtual int HChannelIndex
        {
            get { return _hchannelIndex; }
            set { _hchannelIndex = value; RaisePropertyChanged("HChannelIndex"); }
        }
        [Detail(ParamaterType.extin, "强通道(0,1,2,3)", 0)]
        public int _hchannelIndex;

        /// <summary>
        /// 弱通道索引(0,1,2,3)
        /// </summary>

        public virtual int LChannelIndex
        {
            get { return _lchannelIndex; }
            set { _lchannelIndex = value; RaisePropertyChanged("LChannelIndex"); }
        }
        [Detail(ParamaterType.extin, "弱通道(0,1,2,3)", 1)]
        public int _lchannelIndex;

        /// <summary>
        /// 是否进行强弱信号拼接 0或1
        /// </summary>

        public virtual int IfMerge
        {
            get { return _ifMerge; }
            set { _ifMerge = value; RaisePropertyChanged("IfMerge"); }
        }
        [Detail(ParamaterType.correct, "是否进行强弱信号拼接", 0)]
        public int _ifMerge;


        /// <summary>
        /// 拼接距离起
        /// </summary>

        public virtual double MergeRangeStart
        {
            get { return _mergeRangeStart; }
            set { _mergeRangeStart = value; RaisePropertyChanged("MergeRangeStart"); }
        }
        [Detail(ParamaterType.correct, "拼接距离起", 1)]
        public double _mergeRangeStart;

        /// <summary>
        /// 拼接距离止
        /// </summary>

        public virtual double MergeRangeEnd
        {
            get { return _mergeRangeEnd; }
            set { _mergeRangeEnd = value; RaisePropertyChanged("MergeRangeEnd"); }
        }
        [Detail(ParamaterType.correct, "拼接距离止", 1.5)]
        public double _mergeRangeEnd;

        /// <summary>
        /// 是否采用固定系数拼接 0或1
        /// </summary>

        public virtual int IfFixedCoef
        {
            get { return _ifFixedCoef; }
            set { _ifFixedCoef = value; RaisePropertyChanged("IfFixedCoef"); }
        }
        [Detail(ParamaterType.correct, "是否采用固定系数拼接", 0)]
        public int _ifFixedCoef;

        /// <summary>
        /// 拼接系数
        /// </summary>

        public virtual double MergeCoef
        {
            get { return _mergeCoef; }
            set { _mergeCoef = value; RaisePropertyChanged("MergeCoef"); }
        }
        [Detail(ParamaterType.correct, "拼接系数", 100)]
        public double _mergeCoef;

        /// <summary>
        /// 是否进行死时校正 0或1
        /// </summary>

        public virtual int IfDTCorrect
        {
            get { return _ifDTCorrect; }
            set { _ifDTCorrect = value; RaisePropertyChanged("IfDTCorrect"); }
        }
        [Detail(ParamaterType.correct, "是否进行死时校正", 0)]
        public int _ifDTCorrect;

        /// <summary>
        /// 死时间
        /// </summary>

        public virtual double DeadTime
        {
            get { return _deadTime; }
            set { _deadTime = value; RaisePropertyChanged("DeadTime"); }
        }
        [Detail(ParamaterType.correct, "死时间", 22)]
        public double _deadTime;

        /// <summary>
        /// 解析方式
        /// </summary>

        public virtual int AnalyticMode
        {
            get { return analyticmode; }
            set { analyticmode = value; RaisePropertyChanged("AnalyticMode"); }
        }
        [Detail(ParamaterType.correct, "解析方式", 0)]
        public int analyticmode;


        /// <summary>
        /// 脉冲数
        /// </summary>

        public virtual double PulseNum
        {
            get { return _pulseNum; }
            set { _pulseNum = value; RaisePropertyChanged("PulseNum"); }
        }
        [Detail(ParamaterType.correct, "脉冲数", 60000)]
        public double _pulseNum;

        /// <summary>
        /// 参考点消光
        /// </summary>

        public virtual double ExtforRefkm
        {
            get { return _extforRefkm; }
            set { _extforRefkm = value; RaisePropertyChanged("ExtforRefkm"); }
        }
        [Detail(ParamaterType.correct, "参考点消光", -1)]
        public double _extforRefkm;

        /// <summary>
        /// OL为1参考点设置
        /// </summary>

        public virtual double MinOLRefkm
        {
            get { return _minOLRefkm; }
            set { _minOLRefkm = value; RaisePropertyChanged("MinOLRefkm"); }
        }
        [Detail(ParamaterType.correct, "OL为1参考点设置", -1)]
        public double _minOLRefkm;

        /// <summary>
        /// 反演方法选取 可选0/1/2/3
        /// </summary>

        public virtual double InverseAlgorithm
        {
            get { return _inverseAlgorithm; }
            set { _inverseAlgorithm = value; RaisePropertyChanged("InverseAlgorithm"); }
        }
        [Detail(ParamaterType.correct, "反演方法选取(可选0/1/2/3)", 1)]
        public double _inverseAlgorithm;

        /// <summary>
        /// 小信号拼接探测距离限制(km)
        /// </summary>

        public virtual double Merge_LowDetectKm
        {
            get { return _merge_LowDetectKm; }
            set { _merge_LowDetectKm = value; RaisePropertyChanged("Merge_LowDetectKm"); }
        }
        [Detail(ParamaterType.correct, "小信号拼接探测距离限制", 1.5)]
        public double _merge_LowDetectKm;

        /// <summary>
        /// 校正常数
        /// </summary>

        public virtual double Calibration_Contant
        {
            get { return _calibration_Contant; }
            set { _calibration_Contant = value; RaisePropertyChanged("Calibration_Contant"); }
        }
        [Detail(ParamaterType.correct, "校正常数", 1.22e6)]
        public double _calibration_Contant;

        /// <summary>
        /// 极限探测距离
        /// </summary>

        public virtual double LimitDetect
        {
            get { return _limitDetect; }
            set { _limitDetect = value; RaisePropertyChanged("LimitDetect"); }
        }
        [Detail(ParamaterType.correct, "极限探测距离", 2)]
        public double _limitDetect;

        /// <summary>
        /// 是否进行参考点算法校正
        /// </summary>

        public virtual double IsRefCorrect
        {
            get { return _isRefCorrect; }
            set { _isRefCorrect = value; RaisePropertyChanged("IsRefCorrect"); }
        }
        [Detail(ParamaterType.correct, "是否进行参考点算法校正", 0)]
        public double _isRefCorrect;

        /// <summary>
        /// 遮挡信号补充窗口
        /// </summary>

        public virtual int BlockWindowLength
        {
            get { return _blockWindowLength; }
            set { _blockWindowLength = value; RaisePropertyChanged("BlockWindowLength"); }
        }
        [Detail(ParamaterType.correct, "遮挡信号补充窗口", 0)]
        public int _blockWindowLength;


        /// <summary>
        /// 是否进行遮挡校正
        /// </summary>

        public virtual bool IsBlockCorrect
        {
            get { return _isBlockCorrect; }
            set { _isBlockCorrect = value; RaisePropertyChanged("IsBlockCorrect"); }
        }
        [Detail(ParamaterType.correct, "是否进行遮挡校正", false)]
        public bool _isBlockCorrect;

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

        /// <summary>
        /// pm10校正系数
        /// </summary>

        public float PM10COE
        {
            get { return _pm10COE; }
            set { _pm10COE = value; }
        }
        [Detail(ParamaterType.correct, "PM10校正系数", 1)]
        public float _pm10COE;
        /// <summary>
        /// pm25校正系数
        /// </summary>

        public float PM25COE
        {
            get { return _pm25COE; }
            set { _pm25COE = value; }
        }
        [Detail(ParamaterType.correct, "PM25校正系数", 1)]
        public float _pm25COE;

        /// <summary>
        /// 空采距离
        /// </summary>

        public float EmptyDistance
        {
            get { return _emptyDistance; }
            set { _emptyDistance = value; }
        }
        [Detail(ParamaterType.prr, "空采距离", 0f)]
        public float _emptyDistance;

        /// <summary>
        /// 退偏因子
        /// </summary>

        public float DepolFactor
        {
            get { return _depolFactor; }
            set { _depolFactor = value; }
        }
        [Detail(ParamaterType.depol, "退偏因子", 0.3f)]
        public float _depolFactor;
        /// <summary>
        /// 信噪比去噪阈值
        /// </summary>

        public float SNRThreshDepol
        {
            get { return _snrThreshDepol; }
            set { _snrThreshDepol = value; }
        }
        [Detail(ParamaterType.depol, "去躁阈值", 5)]
        public float _snrThreshDepol;

        /// <summary>
        /// 是否去除噪声
        /// </summary>

        public bool Denoising
        {
            get { return _denoising; }
            set { _denoising = value; }
        }
        [Detail(ParamaterType.depol, "是否去躁", true)]
        public bool _denoising;
    }
}
