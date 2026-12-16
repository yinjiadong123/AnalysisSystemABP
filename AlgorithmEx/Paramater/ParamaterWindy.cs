using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Paramater
{
    [Serializable]
    public class ParamaterWindy : ParamatersBase
    {
        public ParamaterWindy() : base()
        {
            DefaultFilename = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "paramaters-windy.ini");
            LoadParamaters(DefaultFilename);
        }
        #region 参数
        /// <summary>
        /// 回波背景范围结束
        /// </summary>

        public virtual bool IsEchoDefault
        {
            get { return _isEchoDefault; }
            set { _isEchoDefault = value; }
        }
        [Detail(ParamaterType.prr, "缺省值", true)]
        public bool _isEchoDefault;
        public double NoisekmMinInput
        {
            get { return _noisekmMinInput; }
            set { _noisekmMinInput = value; }
        }
        /// <summary>
        /// 背景计算起点
        /// </summary>
        [Detail(ParamaterType.prr, "背景计算起点，单位km", 2)]
        public double _noisekmMinInput;

        public double NoisekmMaxInput
        {
            get { return _noisekmMaxInput; }
            set { _noisekmMaxInput = value; }
        }
        /// <summary>
        /// 背景计算终点
        /// </summary>
        [Detail(ParamaterType.prr, "背景计算终点，单位km", 4)]
        public double _noisekmMaxInput;

        public double LCInput
        {
            get { return _lcInput; }
            set { _lcInput = value; }
        }
        /// <summary>
        /// 雷达常数
        /// </summary>
        [Detail(ParamaterType.prr, "雷达常数", 2)]
        public double _lcInput;


        public double FixZerokmInput
        {
            get { return _fixZerokmInput; }
            set { _fixZerokmInput = value; }
        }
        /// <summary>
        /// 延迟距离校正
        /// </summary>
        [Detail(ParamaterType.pbl, "延迟距离校正，保留，默认0", 0)]
        public double _fixZerokmInput;

        public double BGInput
        {
            get { return _bgInput; }
            set { _bgInput = value; }
        }
        /// <summary>
        /// 噪声水平
        /// </summary>
        [Detail(ParamaterType.prr, "噪声水平，默认0", 0)]
        public double _bgInput;

        public double PBLMinKmInput
        {
            get { return _pBLMinKmInput; }
            set { _pBLMinKmInput = value; }
        }
        /// <summary>
        /// PBL范围的最小值
        /// </summary>
        [Detail(ParamaterType.pbl, "PBL范围的最小值，单位km", 0)]
        public double _pBLMinKmInput;

        public double PBLMaxKmInput
        {
            get { return _pBLMaxKmInput; }
            set { _pBLMaxKmInput = value; }
        }
        /// <summary>
        /// PBL范围的最小值
        /// </summary>
        [Detail(ParamaterType.pbl, "PBL范围的最大值，单位km", 3)]
        public double _pBLMaxKmInput;

        public double Atmospheric_Pressure
        {
            get { return _atmospheric_Pressure; }
            set { _atmospheric_Pressure = value; }
        }
        /// <summary>
        /// 环境压强
        /// </summary>
        [Detail(ParamaterType.extin, "环境压强，单位hPa", 1000)]
        public double _atmospheric_Pressure;


        public double Temperature
        {
            get { return _temperature; }
            set { _temperature = value; }
        }
        /// <summary>
        /// 环境压强
        /// </summary>
        [Detail(ParamaterType.extin, "环境温度，单位℃", 25)]
        public double _temperature;

        public double Wave_Length
        {
            get { return _wave_Length; }
            set { _wave_Length = value; }
        }
        /// <summary>
        /// 波长
        /// </summary>
        [Detail(ParamaterType.extin, "波长，默认1050，单位nm", 1050)]
        public double _wave_Length;

        public double SNR_Threshold
        {
            get { return _snr_Threshold; }
            set { _snr_Threshold = value; }
        }
        /// <summary>
        /// 信噪比阈值
        /// </summary>
        [Detail(ParamaterType.extin, "信噪比阈值", 3)]
        public double _snr_Threshold;

        public double Smooth_Window_Lenght
        {
            get { return _smooth_Window_Lenght; }
            set { _smooth_Window_Lenght = value; }
        }
        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        [Detail(ParamaterType.extin, "平滑窗口长度", 5)]
        public double _smooth_Window_Lenght;

        public double Fix_Ref_Height
        {
            get { return _fix_Ref_Height; }
            set { _fix_Ref_Height = value; }
        }
        /// <summary>
        /// 固定参考点高度
        /// </summary>
        [Detail(ParamaterType.extin, "固定参考点高度，单位km", 3)]
        public double _fix_Ref_Height;

        public double Auto_Ref_SNR_Threshold
        {
            get { return _auto_Ref_SNR_Threshold; }
            set { _auto_Ref_SNR_Threshold = value; }
        }
        /// <summary>
        /// 自动参考点的信噪比阈值
        /// </summary>
        [Detail(ParamaterType.extin, "自动参考点的信噪比阈值",0.1)]
        public double _auto_Ref_SNR_Threshold;


        public double Vertical_Angle
        {
            get { return _vertical_Angle; }
            set { _vertical_Angle = value; }
        }
        /// <summary>
        /// 垂直抬角
        /// </summary>
        [Detail(ParamaterType.extin, "垂直抬角，单位°", 90)]
        public double _vertical_Angle;

        public double Correct_Constant
        {
            get { return _correct_Constant; }
            set { _correct_Constant = value; }
        }
        /// <summary>
        /// 校正常数
        /// </summary>
        [Detail(ParamaterType.extin, "校正常数", -1)]
        public double _correct_Constant;

        public double CLDornotInput
        {
            get { return _cLDornotInput; }
            set { _cLDornotInput = value; }
        }
        /// <summary>
        /// 是否进行云层校正
        /// </summary>
        [Detail(ParamaterType.correct, "是否进行云层校正(1为校正，0不校正)", 1)]
        public double _cLDornotInput;
        
        public double ModeType
        {
            get { return _modeType; }
            set { _modeType = value; }
        }
        /// <summary>
        /// 反演方法选取
        /// </summary>
        [Detail(ParamaterType.correct, "反演方法选取(DBS默认-1，PPI模式默认选1)", -1)]
        public double _modeType;

        public double GainValueInput
        {
            get { return _gainValueInput; }
            set { _gainValueInput = value; }
        }
        /// <summary>
        /// 无效点个数
        /// </summary>
        public virtual int RemovePoint
        {
            get { return _removePoint; }
            set { _removePoint = value; }
        }
        [Detail(ParamaterType.correct, "无效点个数", 0)]
        public int _removePoint;
        /// <summary>
        /// 过渡区校正
        /// </summary>

        public virtual bool OverlapCorrect
        {
            get { return _overlapCorrect; }
            set { _overlapCorrect = value; }
        }
        [Detail(ParamaterType.correct, "过渡区校正", false)]
        public bool _overlapCorrect;

        /// <summary>
        /// 雷达比
        /// </summary>

        public float LR
        {
            get { return _lR; }
            set { _lR = value; RaisePropertyChanged("LR"); }
        }
        [Detail(ParamaterType.correct, "雷达比", 40f)]
        public float _lR;


        /// <summary>
        /// 增益值
        /// </summary>
        [Detail(ParamaterType.extin, "增益值", 1)]
        public double _gainValueInput;

        public double PMparaInputA
        {
            get { return _pMparaInputA; }
            set { _pMparaInputA = value; }
        }
        /// <summary>
        /// 校正系数A
        /// </summary>
        [Detail(ParamaterType.pm10, "PM10校正系数A", 200)]
        public double _pMparaInputA;

        public double PMparaInputB
        {
            get { return _pMparaInputB; }
            set { _pMparaInputB = value; }
        }
        /// <summary>
        /// 校正系数B
        /// </summary>
        [Detail(ParamaterType.pm10, "PM10校正系数B", 1)]
        public double _pMparaInputB;

        public double PMparaInputC
        {
            get { return _pMparaInputC; }
            set { _pMparaInputC = value; }
        }
        /// <summary>
        /// 校正系数C
        /// </summary>
        [Detail(ParamaterType.pm10, "PM10校正系数C", 1)]
        public double _pMparaInputC;


        public double PM25paraInputA
        {
            get { return _pM25paraInputA; }
            set { _pM25paraInputA = value; }
        }
        /// <summary>
        /// PM2.5校正系数A
        /// </summary>
        [Detail(ParamaterType.pm25, "PM2.5校正系数A", 40)]
        public double _pM25paraInputA;

        public double PM25paraInputB
        {
            get { return _pM25paraInputB; }
            set { _pM25paraInputB = value; }
        }
        /// <summary>
        /// PM2.5校正系数B
        /// </summary>
        [Detail(ParamaterType.pm25, "PM2.5校正系数B", 1)]
        public double _pM25paraInputB;

        public double PM25paraInputC
        {
            get { return _pM25paraInputC; }
            set { _pM25paraInputC = value; }
        }
        /// <summary>
        /// PM2.5校正系数C
        /// </summary>
        [Detail(ParamaterType.pm25, "PM2.5校正系数C", 16)]
        public double _pM25paraInputC;
        #endregion
    }
}
