
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx.Model
{
    [Serializable]
    public class ParamaterMulti : ParamatersBase
    {

        #region 属性
        //public override string DefaultFilename
        //{
        //    get { return _defaultFilename; }
        //    set { _defaultFilename = value; }
        //}
        //public string _defaultFilename= string.Format("{0}\\paramaters-multi.ini", AppDomain.CurrentDomain.BaseDirectory);


        /// <summary>
        /// 是否剔除云
        /// </summary>

        public virtual bool IsAODOutCloud
        {
            get { return _isAODOutCloud; }
            set { _isAODOutCloud = value; }
        }
        [Detail(ParamaterType.aod, "剔除云", false)]
        public bool _isAODOutCloud;

        /// <summary>
        /// 低信噪比阈值355
        /// </summary>

        public double   MaskforLowSNR355P
        {
            get { return _maskforLowSNR355P; }
            set { _maskforLowSNR355P = value; }
        }
        [Detail(ParamaterType.prr, "低信噪比阈值355P", 3)]
        public  double _maskforLowSNR355P;
        /// <summary>
        /// S通道低信噪比阈值
        /// </summary>

        public double MaskforLowSNR355S
        {
            get { return _maskforLowSNR355S; }
            set { _maskforLowSNR355S = value; }
        }

        [Detail(ParamaterType.prr, "低信噪比阈值355S", 3d)]
        public double _maskforLowSNR355S;
        /// <summary>
        /// 低信噪比阈值386
        /// </summary>

        public  double   MaskforLowSNR386
        {
            get { return _maskforLowSNR386; }
            set { _maskforLowSNR386 = value; }
        }
        [Detail(ParamaterType.prr, "低信噪比阈值386", 1)]
        public  double   _maskforLowSNR386;

        /// <summary>
        /// 低信噪比阈值386
        /// </summary>

        public  double   MaskforLowSNR607
        {
            get { return _maskforLowSNR607; }
            set { _maskforLowSNR607 = value; }
        }
        [Detail(ParamaterType.prr, "低信噪比阈值607", 1)]
        public  double   _maskforLowSNR607;

        /// <summary>
        /// 低信噪比阈值1064
        /// </summary>

        public  double   MaskforLowSNR1064
        {
            get { return _maskforLowSNR1064; }
            set { _maskforLowSNR1064 = value; }
        }
        [Detail(ParamaterType.prr, "低信噪比阈值1064", 3)]
        public  double   _maskforLowSNR1064;

        /// <summary>
        /// 低信噪比阈值532
        /// </summary>

        public  double MaskforLowSNR532P
        {
            get { return _maskforLowSNR532P; }
            set { _maskforLowSNR532P = value; }
        }
        [Detail(ParamaterType.prr, "低信噪比阈值532P", 3)]
        public  double _maskforLowSNR532P;

        /// <summary>
        /// 低信噪比阈值532
        /// </summary>

        public double MaskforLowSNR532S
        {
            get { return _maskforLowSNR532S; }
            set { _maskforLowSNR532S = value; }
        }
        [Detail(ParamaterType.prr, "低信噪比阈值532S", 3)]
        public double _maskforLowSNR532S;

        /// <summary>
        /// MaskforLowSNR_H：407通道低信噪比阈值
        /// </summary>
        public double MaskforLowSNR407
        {
            get { return _maskforLowSNR407; }
            set { _maskforLowSNR407 = value; }
        }

        [Detail(ParamaterType.prr, "低信噪比阈值407", 1)]
        public double _maskforLowSNR407;

        /// <summary>
        /// 消光雷达比355
        /// </summary>

        public  double   extinRac355
        {
            get { return _extinRac355; }
            set { _extinRac355 = value; }
        }
        [Detail(ParamaterType.extin, "消光雷达比355", 60)]
        public  double   _extinRac355;

        /// <summary>
        /// 消光雷达比1064
        /// </summary>

        public  double   extinRac1064
        {
            get { return _extinRac1064; }
            set { _extinRac1064 = value; }
        }
        [Detail(ParamaterType.extin, "消光雷达比1064", 60)]
        public  double   _extinRac1064;
        /// <summary>
        /// 消光雷达比532
        /// </summary>

        public  double   extinRac532
        {
            get { return _extinRac532; }
            set { _extinRac532 = value; }
        }
        [Detail(ParamaterType.extin, "消光雷达比532", 60)]
        public  double   _extinRac532;

        ///// <summary>
        ///// 拉曼散射 波长355 默认参考距离（km）
        ///// </summary>
        //public  double   refDistance355L
        //{
        //    get { return _refDistance355L; }
        //    set { _refDistance355L = value; }
        //}
        //[Detail(ParamaterType.raman, "拉曼散射默认参考距离km(波长355)", 4)]
        //public  double   _refDistance355L;

        ///// <summary>
        ///// 计算参考距离的信噪比355-拉曼
        ///// </summary>

        //public  double   refDistanceSNR355L
        //{
        //    get { return _refDistanceSNR355L; }
        //    set { _refDistanceSNR355L = value; }
        //}
        //[Detail(ParamaterType.raman, "计算参考距离的信噪比(拉曼355)", 0)]
        //public  double   _refDistanceSNR355L;

        ///// <summary>
        ///// 消光滤噪信噪比355-拉曼
        ///// </summary>

        //public  double   extinDenoiseSNR355L
        //{
        //    get { return _extinDenoiseSNR355L; }
        //    set { _extinDenoiseSNR355L = value; }
        //}
        //[Detail(ParamaterType.raman, "消光滤噪信噪比(拉曼355)", 0)]
        //public  double   _extinDenoiseSNR355L;

        ///// <summary>
        ///// 波长指数355-拉曼
        ///// </summary>

        //public  double   extinRac355L
        //{
        //    get { return _extinRac355L; }
        //    set { _extinRac355L = value; }
        //}
        //[Detail(ParamaterType.raman, "波长指数(拉曼355)", 0)]
        //public  double   _extinRac355L;


        ///// <summary>
        ///// 拉曼散射 波长532 默认参考距离（km）
        ///// </summary>
        //public  double   refDistance532L
        //{
        //    get { return _refDistance532L; }
        //    set { _refDistance532L = value; }
        //}
        //[Detail(ParamaterType.raman, "拉曼散射默认参考距离km(波长532)", 4)]
        //public  double   _refDistance532L;

        ///// <summary>
        ///// 计算参考距离的信噪比532-拉曼
        ///// </summary>

        //public  double   refDistanceSNR532L
        //{
        //    get { return _refDistanceSNR532L; }
        //    set { _refDistanceSNR532L = value; }
        //}
        //[Detail(ParamaterType.raman, "计算参考距离的信噪比(拉曼532)", 0)]
        //public  double   _refDistanceSNR532L;

        ///// <summary>
        ///// 消光滤噪信噪比532-拉曼
        ///// </summary>

        //public  double   extinDenoiseSNR532L
        //{
        //    get { return _extinDenoiseSNR532L; }
        //    set { _extinDenoiseSNR532L = value; }
        //}
        //[Detail(ParamaterType.raman, "消光滤噪信噪比(拉曼532)", 0)]
        //public  double   _extinDenoiseSNR532L;

        ///// <summary>
        ///// 波长指数532-拉曼
        ///// </summary>

        //public  double   extinRac532L
        //{
        //    get { return _extinRac532L; }
        //    set { _extinRac532L = value; }
        //}
        //[Detail(ParamaterType.raman, "波长指数(拉曼532)", 0)]
        //public  double   _extinRac532L;


        /// <summary>
        /// 532退偏因子
        /// </summary>

        public  double   DepolFactor532
        {
            get { return _depolFactor532; }
            set { _depolFactor532 = value; }
        }
        [Detail(ParamaterType.depol, "退偏因子532", 0.3d)]
        public  double   _depolFactor532;

        public double DepolFactor532_2
        {
            get { return _depolFactor532_2; }
            set { _depolFactor532_2 = value; }
        }
        [Detail(ParamaterType.depol, "退偏因子532_2", 0.01d)]
        public double _depolFactor532_2;

        /// <summary>
        /// 退偏因子
        /// </summary>

        public double DepolFactor355
        {
            get { return _depolFactor355; }
            set { _depolFactor355 = value; }
        }
        [Detail(ParamaterType.depol, "退偏因子355", 0.25d)]
        public double _depolFactor355;

        public double DepolFactor355_2
        {
            get { return _depolFactor355_2; }
            set { _depolFactor355_2 = value; }
        }
        [Detail(ParamaterType.depol, "退偏因子355_2", 0.01d)]
        public double _depolFactor355_2;

        ///// <summary>
        ///// 355退偏滤噪信噪比
        ///// </summary>

        //public  double   depolDenoise355
        //{
        //    get { return _depolDenoise355; }
        //    set { _depolDenoise355 = value; }
        //}
        //[Detail(ParamaterType.depol, "355退偏滤噪信噪比", 60)]
        //public  double   _depolDenoise355;

        ///// <summary>
        ///// 532退偏滤噪信噪比
        ///// </summary>

        //public  double   depolDenoise532
        //{
        //    get { return _depolDenoise532; }
        //    set { _depolDenoise532 = value; }
        //}
        //[Detail(ParamaterType.depol, "532退偏滤噪信噪比", 60)]
        //public  double   _depolDenoise532;

        /// <summary>
        /// 湿度校准常数
        /// </summary>

        //public  double   dampCorrect
        //{
        //    get { return _dampCorrect; }
        //    set { _dampCorrect = value; }
        //}
        //[Detail(ParamaterType.setting, "湿度校准常数", 1)]
        //public  double   _dampCorrect;

        /// <summary>
        /// 是否湿度校准
        /// </summary>

        public bool RHornotAOD
        {
            get { return _rHornotAOD; }
            set { _rHornotAOD = value; }
        }
        [Detail(ParamaterType.setting, "是否湿度校准AOD", false)]
        public bool _rHornotAOD;

        /// <summary>
        /// 是否湿度校准
        /// </summary>

        public bool RHornotVIS
        {
            get { return _rHornotVIS; }
            set { _rHornotVIS = value; }
        }
        [Detail(ParamaterType.setting, "是否湿度校准VIS", false)]
        public bool _rHornotVIS;

        /// <summary>
        /// 是否湿度校准
        /// </summary>

        public bool RHornotPM10
        {
            get { return _rHornotPM10; }
            set { _rHornotPM10 = value; }
        }
        [Detail(ParamaterType.setting, "是否湿度校准PM10", false)]
        public bool _rHornotPM10;

        /// <summary>
        /// 是否湿度校准
        /// </summary>

        public bool RHornotPM25
        {
            get { return _rHornotPM25; }
            set { _rHornotPM25 = value; }
        }
        [Detail(ParamaterType.setting, "是否湿度校准PM2.5", false)]
        public bool _rHornotPM25;


        /// <summary>
        /// 是否扣除云层
        /// </summary>

        public bool CLDornotVIS
        {
            get { return _cLDornotVIS; }
            set { _cLDornotVIS = value; }
        }
        [Detail(ParamaterType.setting, "是否扣除云层VIS", false)]
        public bool _cLDornotVIS;

        /// <summary>
        /// 是否扣除云层
        /// </summary>

        public bool CLDornotPM10
        {
            get { return _cLDornotPM10; }
            set { _cLDornotPM10 = value; }
        }
        [Detail(ParamaterType.setting, "是否扣除云层PM10", false)]
        public bool _cLDornotPM10;

        /// <summary>
        /// 是否扣除云层
        /// </summary>

        public bool CLDornotPM25
        {
            get { return _cLDornotPM25; }
            set { _cLDornotPM25 = value; }
        }
        [Detail(ParamaterType.setting, "是否扣除云层PM2.5", false)]
        public bool _cLDornotPM25;


        /// <summary>
        /// 边界层最大高度（km）
        /// </summary>

        public double PblMaxHeight
        {
            get { return _pblMaxHeight; }
            set { _pblMaxHeight = value; }
        }
        [Detail(ParamaterType.pbl, "最大高度边界层", 4d)]
        public double _pblMaxHeight;
        /// <summary>
        /// 边界层最小高度（km）
        /// </summary>

        public double PblMinHeight
        {
            get { return _pblMinHeight; }
            set { _pblMinHeight = value; }
        }
        [Detail(ParamaterType.pbl, "起始高度边界层", 0.2d)]
        public double _pblMinHeight;


        
       
        public double PM25MaxHeight
        {
            get { return _pM25MaxHeight; }
            set { _pM25MaxHeight = value; }
        }
        [Detail(ParamaterType.pm25, "最大高度PM2.5", 3)]
        public double _pM25MaxHeight;

        /// <summary>
        /// 光学厚度计算的最大距离（km）
        /// </summary>

        public double PM25MinHeight
        {
            get { return _pM25MinHeight; }
            set { _pM25MinHeight = value; }
        }
        [Detail(ParamaterType.pm25, "起始高度PM2.5", 0.4d)]
        public double _pM25MinHeight;

        /// <summary>
        /// 光学厚度计算的最大距离（km）
        /// </summary>

        public double PM10MaxHeight
        {
            get { return _pM10MaxHeight; }
            set { _pM10MaxHeight = value; }
        }
        [Detail(ParamaterType.pm10, "最大高度PM10", 3)]
        public double _pM10MaxHeight;

        /// <summary>
        /// 光学厚度计算的最大距离（km）
        /// </summary>

        public double PM10MinHeight
        {
            get { return _pM10MinHeight; }
            set { _pM10MinHeight = value; }
        }
        [Detail(ParamaterType.pm10, "起始高度PM10", 0.4d)]
        public double _pM10MinHeight;

        /// <summary>
        /// Pm25系数a
        /// </summary>

        public double PM25RatioA
        {
            get { return _pm25RatioA; }
            set { _pm25RatioA = value; }
        }
        [Detail(ParamaterType.pm25, "系数a", 40)]
        public double _pm25RatioA;
        /// <summary>
        /// Pm25系数b
        /// </summary>

        public double PM25RatioB
        {
            get { return _pm25RatioB; }
            set { _pm25RatioB = value; }
        }
        [Detail(ParamaterType.pm25, "系数b", 1)]
        public double _pm25RatioB;
        /// <summary>
        /// Pm25系数c
        /// </summary>

        public double PM25RatioC
        {
            get { return _pm25RatioC; }
            set { _pm25RatioC = value; }
        }
        [Detail(ParamaterType.pm25, "系数c", 16)]
        public double _pm25RatioC;


        /// <summary>
        /// Pm10系数a
        /// </summary>

        public double PM10RatioA
        {
            get { return _pm10RatioA; }
            set { _pm10RatioA = value; }
        }
        [Detail(ParamaterType.pm10, "系数a", 40)]
        public double _pm10RatioA;
        /// <summary>
        /// Pm10系数b
        /// </summary>

        public double PM10RatioB
        {
            get { return _pm10RatioB; }
            set { _pm10RatioB = value; }
        }
        [Detail(ParamaterType.pm10, "系数b", 1)]
        public double _pm10RatioB;
        /// <summary>
        /// Pm10系数c
        /// </summary>

        public double PM10RatioC
        {
            get { return _pm10RatioC; }
            set { _pm10RatioC = value; }
        }
        [Detail(ParamaterType.pm10, "系数c", 16)]
        public double _pm10RatioC;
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
        ///// <summary>
        ///// 使用何种参数计算:拉曼消光系数   或    米散射消光系数
        ///// </summary>

        //public string paramType
        //{
        //    get { return _paramType; }
        //    set { _paramType = value; }
        //}
        //[Detail(ParamaterType.setting, "使用何种参数计算", "米散射消光系数")]
        //public string _paramType;

        /// <summary>
        /// 噪声区间的起始值，单位km，数值value（ double  ）
        /// </summary>

        public double   NoisekmMin
        {
            get { return _noisekmMin; }
            set { _noisekmMin = value; }
        }
        [Detail(ParamaterType.setting, "噪声区间的起始值，单位km", 20)]
        public  double   _noisekmMin;

        /// <summary>
        /// 噪声区间的结束值，单位km，数值value（ double  ）
        /// </summary>

        public  double   NoisekmMax
        {
            get { return _noisekmMax; }
            set { _noisekmMax = value; }
        }
        [Detail(ParamaterType.setting, "噪声区间的结束值，单位km", 22)]
        public  double   _noisekmMax;

        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero355p
        {
            get { return _fixZero355p; }
            set { _fixZero355p = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)355p", 0.45d)]
        public  double   _fixZero355p;

        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero355s
        {
            get { return _fixZero355s; }
            set { _fixZero355s = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)355s", 0.45d)]
        public  double   _fixZero355s;


        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero532p
        {
            get { return _fixZero532p; }
            set { _fixZero532p = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)532p", 0.45d)]
        public  double   _fixZero532p;

        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero532s
        {
            get { return _fixZero532s; }
            set { _fixZero532s = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)532s", 0.45d)]
        public  double   _fixZero532s;
        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero386
        {
            get { return _fixZero386; }
            set { _fixZero386 = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)386", 0.45d)]
        public  double   _fixZero386;

        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero407
        {
            get { return _fixZero407; }
            set { _fixZero407 = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)407", 0.45d)]
        public  double   _fixZero407;

        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public  double   FixZero607
        {
            get { return _fixZero607; }
            set { _fixZero607 = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)607", 0.45d)]
        public  double   _fixZero607;

        /// <summary>
        /// 0点校正(km)
        /// </summary>

        public double FixZero1064
        {
            get { return _fixZero1064; }
            set { _fixZero1064 = value; }
        }
        [Detail(ParamaterType.correct, "0点校正(km)1064", 0.45d)]
        public double _fixZero1064;

        /// <summary>
        /// 雷达常数
        /// </summary>

        public  double   LC355
        {
            get { return _lC355; }
            set { _lC355 = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数355", 100000d)]

        public  double   _lC355;

        public double LC355S
        {
            get { return _lC355S; }
            set { _lC355S = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数355S", 100000d)]
        public double _lC355S;

        /// <summary>
        /// 雷达常数
        /// </summary>

        public  double   LC532
        {
            get { return _lC532; }
            set { _lC532 = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数532", 100000d)]
        public  double   _lC532;


        public double LC532S
        {
            get { return _lC532S; }
            set { _lC532S = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数532S", 100000d)]
        public double _lC532S;

        /// <summary>
        /// 雷达常数
        /// </summary>

        public double LC386
        {
            get { return _lC386; }
            set { _lC386 = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数386", 10000d)]
        public double _lC386;

        public double LC407
        {
            get { return _lC407; }
            set { _lC407 = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数3407", 10000d)]
        public double _lC407;

        public double LC607
        {
            get { return _lC607; }
            set { _lC607 = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数607", 10000d)]
        public double _lC607;

        public  double   LC1064
        {
            get { return _lC1064; }
            set { _lC1064 = value; }
        }
        [Detail(ParamaterType.correct, "雷达常数1064", 100000d)]
        public  double _lC1064;
         
        /// <summary>
        /// 纯净大气分子退偏振比
        /// </summary>

        public  double   DepMol355
        {
            get { return _depMol355; }
            set { _depMol355 = value; }
        }

        [Detail(ParamaterType.depol, "纯净大气分子退偏振比355", 0.0035d)]
        public  double   _depMol355;

        /// <summary>
        /// 纯净大气分子退偏振比
        /// </summary>

        public double DepMol532
        {
            get { return _depMol532; }
            set { _depMol532 = value; }
        }

        [Detail(ParamaterType.depol, "纯净大气分子退偏振比532", 0.0035d)]
        public double _depMol532;

        /// <summary>
        /// 平滑窗口（点数）
        /// </summary>

        public int SmoothLen355S
        {
            get { return _smoothLen355S; }
            set { _smoothLen355S = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度355S", 5)]
        public int _smoothLen355S;

        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL355P
        {
            get { return _isOL355P; }
            set { _isOL355P = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正355P", false)]
        public bool _isOL355P;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL355S
        {
            get { return _isOL355S; }
            set { _isOL355S = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正355S", false)]
        public bool _isOL355S;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL532P
        {
            get { return _isOL532P; }
            set { _isOL532P = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正532P", false)]
        public bool _isOL532P;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL532S
        {
            get { return _isOL532S; }
            set { _isOL532S = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正532S", false)]
        public bool _isOL532S;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL386
        {
            get { return _isOL386; }
            set { _isOL386 = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正386", false)]
        public bool _isOL386;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL407
        {
            get { return _isOL407; }
            set { _isOL407 = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正407", false)]
        public bool _isOL407;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL607
        {
            get { return _isOL607; }
            set { _isOL607 = value; }
        }
        [Detail(ParamaterType.correct, "是否Overlap校正607", false)]
        public bool _isOL607;
        /// <summary>
        /// 是否Overlap 355P校正
        /// </summary>
        public bool IsOL1064
        {
            get { return _isOL1064; }
            set { _isOL1064 = value; }
        }

        

        [Detail(ParamaterType.correct, "是否Overlap校正1064", false)]
        public bool _isOL1064;

        /// <summary>
        /// 水汽常数，单位g/kg
        /// </summary>
        public  double   Wvconst
        {
            get { return _wvconst; }
            set { _wvconst = value; }
        }

        [Detail(ParamaterType.setting, "水汽常数", 396)]
        public  double   _wvconst;

        /// <summary>
        /// 环境压强，单位hPa
        /// </summary>
        public  double   Pressure_hPa0
        {
            get { return _pressure_hPa0; }
            set { _pressure_hPa0 = value; }
        }

        [Detail(ParamaterType.setting, "环境压强", 1009d)]
        public  double   _pressure_hPa0;

        /// <summary>
        /// Temperature_Cen0：环境温度，单位℃
        /// </summary>
        public  double   Temperature_Cen0
        {
            get { return _temperature_Cen0; }
            set { _temperature_Cen0 = value; }
        }

        [Detail(ParamaterType.setting, "环境温度", 25)]
        public  double   _temperature_Cen0;

        /// <summary>
        /// 垂直抬角，单位°
        /// </summary>
        public  double   Vcir
        {
            get { return _vcir; }
            set { _vcir = value; }
        }

        [Detail(ParamaterType.setting, "垂直抬角", 90)]
        public  double   _vcir;

    


        /// <summary>
        /// SmoothLen_H：407通道平滑窗口长度
        /// </summary>
        public int SmoothLen407
        {
            get { return _smoothLen_H; }
            set { _smoothLen_H = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度407", 5)]
        public int _smoothLen_H;

        /// <summary>
        /// 计算区间的最小高度，km
        /// </summary>
        public double HKmMinAOD
        {
            get { return _hKmMinAOD; }
            set { _hKmMinAOD = value; }
        }

        [Detail(ParamaterType.aod, "起始高度AOD", 0.4d)]
        public double _hKmMinAOD;

        /// <summary>
        /// 计算区间的最大高度，km
        /// </summary>
        public double HKmMaxAOD
        {
            get { return _hKmMaxAOD; }
            set { _hKmMaxAOD = value; }
        }

        [Detail(ParamaterType.aod, "最大高度AOD", 4d)]
        public double _hKmMaxAOD;

        /// <summary>
        /// 增益修正值，数值value
        /// </summary>
        public float GainValueAOD
        {
            get { return _gainValueAOD; }
            set { _gainValueAOD = value; }
        }

        [Detail(ParamaterType.aod, "增益修正值AOD", 2)]
        public float _gainValueAOD;


        /// <summary>
        /// 计算区间的最小高度，km
        /// </summary>
        public double HKmMinVIS
        {
            get { return _hKmMinVIS; }
            set { _hKmMinVIS = value; }
        }

        [Detail(ParamaterType.visible, "起始高度VIS", 0.4d)]
        public double _hKmMinVIS;

        /// <summary>
        /// 计算区间的最大高度，km
        /// </summary>
        public double HKmMaxVIS
        {
            get { return _hKmMaxVIS; }
            set { _hKmMaxVIS = value; }
        }

        [Detail(ParamaterType.visible, "最大高度VIS", 4d)]
        public double _hKmMaxVIS;

        /// <summary>
        /// 增益修正值，数值value
        /// </summary>
        public float GainValueVIS
        {
            get { return _gainValueVIS; }
            set { _gainValueVIS = value; }
        }

        [Detail(ParamaterType.visible, "增益修正值VIS", 3)]
        public float _gainValueVIS;

        /// <summary>
        /// 增益修正值，数值value
        /// </summary>
        public string GainValuePM10
        {
            get { return _gainValuePM10; }
            set { _gainValuePM10 = value; }
        }

        [Detail(ParamaterType.pm10, "增益修正值PM10", "10,1,1")]
        public string _gainValuePM10;
        /// <summary>
        /// 增益修正值，数值value
        /// </summary>
        public string GainValuePM25
        {
            get { return _gainValuePM25; }
            set { _gainValuePM25 = value; }
        }

        [Detail(ParamaterType.pm25, "增益修正值PM25", "10,1,1")]
        public string _gainValuePM25;
        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        public int SmoothLen355P
        {
            get { return _smoothLen355P; }
            set { _smoothLen355P = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度355P", 5)]
        public int _smoothLen355P;


        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        public int SmoothLen386
        {
            get { return _smoothLen386; }
            set { _smoothLen386 = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度386", 5)]
        public int _smoothLen386;
        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        public int SmoothLen532P
        {
            get { return _smoothLen532P; }
            set { _smoothLen532P = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度532P", 5)]
        public int _smoothLen532P;

        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        public int SmoothLen532S
        {
            get { return _smoothLen532S; }
            set { _smoothLen532S = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度532S", 5)]
        public int _smoothLen532S;
        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        public int SmoothLen607
        {
            get { return _smoothLen607; }
            set { _smoothLen607 = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度607", 5)]
        public int _smoothLen607;
        /// <summary>
        /// 平滑窗口长度
        /// </summary>
        public int SmoothLen1064
        {
            get { return _smoothLen1064; }
            set { _smoothLen1064 = value; }
        }

        [Detail(ParamaterType.prr, "平滑窗口长度1064", 5)]
        public int _smoothLen1064;
        /// <summary>
        /// 固定参考点（km）Refkm
        /// </summary>
        public  double   Refkm355 { 
            get { return _refkm355; }
            set { _refkm355 = value; }
        }

        [Detail(ParamaterType.prr, "固定参考点（km）355", 4)]
        public  double   _refkm355;

        /// <summary>
        /// 固定参考点（km）Refkm
        /// </summary>
        public  double   Refkm532
        {
            get { return _refkm532; }
            set { _refkm532 = value; }
        }

        [Detail(ParamaterType.prr, "固定参考点（km）532", 4)]
        public  double   _refkm532;

        /// <summary>
        /// 固定参考点（km）Refkm
        /// </summary>
        public  double   Refkm1064
        {
            get { return _refkm1064; }
            set { _refkm1064 = value; }
        }

        [Detail(ParamaterType.prr, "固定参考点（km）1064", 4)]
        public  double   _refkm1064;

        /// <summary>
        /// 参考点信噪比
        /// </summary>
        public double   SNRforRef355
        {
            get { return _sNRforRef355; }
            set { _sNRforRef355 = value; }
        }

        [Detail(ParamaterType.prr, "参考点的信噪比阈值355", 5)]
        public  double   _sNRforRef355;

        /// <summary>
        /// 参考点信噪比
        /// </summary>
        public double   SNRforRef532
        {
            get { return _sNRforRef532; }
            set { _sNRforRef532 = value; }
        }

        [Detail(ParamaterType.prr, "参考点的信噪比阈值532", 5)]
        public  double   _sNRforRef532;

        /// <summary>
        /// 参考点信噪比
        /// </summary>
        public double   SNRforRef1064
        {
            get { return _sNRforRef1064; }
            set { _sNRforRef1064 = value; }
        }

        [Detail(ParamaterType.prr, "参考点的信噪比阈值1064", 5)]
        public  double   _sNRforRef1064;

        /// <summary>
        /// 图像平移点数
        /// </summary>
        public int FigFix
        {
            get { return _figFix; }
            set { _figFix = value; }
        }

        [Detail(ParamaterType.correct, "图像平移点数", 0)]
        public int _figFix;

        /// <summary>
        /// 使用通道
        /// </summary>
        public string CNAOD
        {
            get { return _cNAOD; }
            set { _cNAOD = value; }
        }

        [Detail(ParamaterType.aod, "计算AOD使用通道类型", "E532P")]
        public string _cNAOD;

        /// <summary>
        /// 使用通道
        /// </summary>
        public string CNVIS
        {
            get { return _cNVIS; }
            set { _cNVIS = value; }
        }

        [Detail(ParamaterType.visible, "计算能见度使用通道类型", "E532P")]
        public string _cNVIS;

        /// <summary>
        /// 使用通道
        /// </summary>
        public string CNPBL
        {
            get { return _cNPBL; }
            set { _cNPBL = value; }
        }

        [Detail(ParamaterType.pbl, "计算边界层使用通道类型", "E532P")]
        public string _cNPBL;

        /// <summary>
        /// 使用通道
        /// </summary>
        public string CNPM10
        {
            get { return _cNPM10; }
            set { _cNPM10 = value; }
        }

        [Detail(ParamaterType.pm10, "计算PM10使用通道类型", "E532P")]
        public string _cNPM10;

        /// <summary>
        /// 使用通道
        /// </summary>
        public string CNPM25
        {
            get { return _cNPM25; }
            set { _cNPM25 = value; }
        }

        [Detail(ParamaterType.pm25, "计算PM25使用通道类型", "E532P")]
        public string _cNPM25;

        /// <summary>
        /// 是否剔除云
        /// </summary>

        public virtual bool IsVisibilityOutCloud
        {
            get { return _isVisibilityOutCloud; }
            set { _isVisibilityOutCloud = value; }
        }
        [Detail(ParamaterType.visible, "剔除云", false)]
        public bool _isVisibilityOutCloud;


        #endregion
        public ParamaterMulti() : base()
        {
            DefaultFilename = string.Format("{0}\\paramaters-multi.ini", AppDomain.CurrentDomain.BaseDirectory);
            LoadParamaters(DefaultFilename);
        }
    }
}
