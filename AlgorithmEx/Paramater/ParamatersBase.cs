/**************************************************
 * 文 件 名：ParamatersBase.cs
 * 版    本：V1.0
 * 创 建 人：殷佳东
 * 日    期：2018/5/22
 * 说    明：算法参数配置
 
 * 修 改 人：
 * 日    期：
 * 描    述：
 **************************************************/
using AlgorithmEx.Model;
using AlgorithmEx.Tool;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmEx
{
    [Serializable]
    public class ParamatersBase:INotifyPropertyChanged
    {
        public void RaisePropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
                //var field = e.GetType().GetProperty(propertyName);
                //if (field !=null)
                //{
                //    operations.Add((o)=>field.SetValue(field, o), foreValue);
                //}

            }
        }
        protected static string ConfigRoot { get; set; }
        //private static ParamatersBase _instance;
        public static ParamatersBase GetInstance(LIDARTYPE type,string configRoot=null)
        {
            if (configRoot != null)
                ConfigRoot = configRoot;
         
            if (Parms.Keys.Contains(type))
			{
                return Parms[type];
            }              
            else
            {
                var parm = AssemblyHelper.GetChild<ParamatersBase>(type.ToString());
                Parms.Add(type, parm);
                return parm;
            }
            //if (_instance == null)
            //    _instance = new ParamatersBase(LIDARTYPE.MPL);
            //    //_instance = AssemblyHelper.GetChild<ParamatersBase>(LIDARTYPE.MPL.ToString());
            //return _instance;
        }

        private static Dictionary<LIDARTYPE, ParamatersBase> Parms = new Dictionary<LIDARTYPE, ParamatersBase>();

        //public LIDARTYPE LidarType
        //{
        //    set
        //    {
        //        if (_lidartype != value)
        //        {
        //            _instance = new ParamatersBase(value);
        //            _lidartype = value;
        //        }
        //    }
        //}

        //private LIDARTYPE _lidartype = LIDARTYPE.MPL;

        
        public ParamatersBase()
        {
            type = this.GetType();
            
        }

        Type type;
        static Dictionary<ParamaterType, List<string>> ParamaterList;
        #region 属性
        public virtual string DefaultFilename
        {
            get { return _defaultFilename; }
            set { _defaultFilename = value; }
        }
        private string _defaultFilename;


        ///// <summary>
        ///// 是否自动参考高度（true，自动参考点；false:读取配置文件的参考高度）
        ///// </summary>
        //public virtual bool FixReferHeight
        //{
        //    get { return _fixReferHeight; }
        //    set { _fixReferHeight = value; RaisePropertyChanged("FixReferHeight"); }
        //}
        //[Detail(ParamaterType.extin, "自动参考点", true)]

        //private bool _fixReferHeight;

        ///// <summary>
        ///// 是否信号拼接
        ///// </summary>

        //public virtual bool SignalSplicing
        //{
        //    get { return _signalSplicing; }
        //    set { _signalSplicing = value; }
        //}
        //[Detail(ParamaterType.extin, "是否信号拼接", false)]
        //private bool _signalSplicing;
        ///// <summary>
        ///// 计算标准大气模式
        ///// </summary>
        //public virtual string AtmosphericalMethod
        //{
        //    get { return _atmosphericalMethod; }
        //    set { _atmosphericalMethod = value; }
        //}
        //[Detail(ParamaterType.extin, "大气模式计算方法", "Atmo.model")]
        //private string _atmosphericalMethod;
        ///// <summary>
        ///// 计算消光的方法
        ///// </summary>
        //public virtual string ExtinAlgorithmType
        //{
        //    get { return _extinAlgorithmType; }
        //    set { _extinAlgorithmType = value; }
        //}
        //[Detail(ParamaterType.extin, "计算方法", "Fernald_integral")]
        //private string _extinAlgorithmType;
        ///// <summary>
        ///// 云层消光
        ///// </summary>

        //public virtual float CloudExtThresh
        //{
        //    get { return _cloudExtThresh; }
        //    set { _cloudExtThresh = value; }
        //}
        //[Detail(ParamaterType.extin, "云消光", 1)]
        //private float _cloudExtThresh;
        ///// <summary>
        ///// 信噪比去噪阈值
        ///// </summary>

        //public virtual float SNRThreshExtin
        //{
        //    get { return _snrThreshExtin; }
        //    set { _snrThreshExtin = value; }
        //}
        //[Detail(ParamaterType.extin, "去躁阈值", 5)]
        //private float _snrThreshExtin;
        ///// <summary>
        ///// 参考点信噪比阈值
        ///// </summary>

        //public virtual float SNRforRefkm
        //{
        //    get { return _sNRforRefkm; }
        //    set { _sNRforRefkm = value; RaisePropertyChanged("SNRforRefkm"); }
        //}
        //[Detail(ParamaterType.extin, "参考点信噪比阈值", -1)]
        //public float _sNRforRefkm;
        /// <summary>
        /// 是否去除噪声
        /// </summary>

        public virtual bool DenoisingExtin
        {
            get { return _denoisingExtin; }
            set { _denoisingExtin = value; }
        }
        [Detail(ParamaterType.extin, "是否去躁", false)]
        private bool _denoisingExtin;
        ///// <summary>
        ///// 是否云下修正消光
        ///// </summary>

        //public virtual bool FixUCloudyExtin
        //{
        //    get { return _fixUCloudyExtin; }
        //    set { _fixUCloudyExtin = value; }
        //}
        //[Detail(ParamaterType.extin, "云下修正", false)]
        //private bool _fixUCloudyExtin;
        ///// <summary>
        ///// Pm10系数a
        ///// </summary>

        //public virtual float PM10RatioA
        //{
        //    get { return _pm10RatioA; }
        //    set { _pm10RatioA = value; }
        //}
        //[Detail(ParamaterType.pm10, "系数a", 200)]
        //public float _pm10RatioA;
        ///// <summary>
        ///// Pm10系数b
        ///// </summary>

        //public virtual float PM10RatioB
        //{
        //    get { return _pm10RatioB; }
        //    set { _pm10RatioB = value; }
        //}
        //[Detail(ParamaterType.pm10, "系数b", 1)]
        //public float _pm10RatioB;
        ///// <summary>
        ///// Pm10系数c
        ///// </summary>

        //public virtual float PM10RatioC
        //{
        //    get { return _pm10RatioC; }
        //    set { _pm10RatioC = value; }
        //}
        //[Detail(ParamaterType.pm10, "系数c", 1)]
        //public float _pm10RatioC;
        /// <summary>
        /// 是否剔除云
        /// </summary>

        //public virtual bool IsPM10OutCloud
        //{
        //    get { return _isPM10OutCloud; }
        //    set { _isPM10OutCloud = value; }
        //}
        //[Detail(ParamaterType.pm10, "剔除云", false)]
        //private bool _isPM10OutCloud;
        ///// <summary>
        ///// Pm25系数a
        ///// </summary>

        //public virtual float PM25RatioA
        //{
        //    get { return _pm25RatioA; }
        //    set { _pm25RatioA = value; }
        //}
        //[Detail(ParamaterType.pm25, "系数a", 40)]
        //public float _pm25RatioA;
        ///// <summary>
        ///// Pm25系数b
        ///// </summary>

        //public virtual float PM25RatioB
        //{
        //    get { return _pm25RatioB; }
        //    set { _pm25RatioB = value; }
        //}
        //[Detail(ParamaterType.pm25, "系数b", 1)]
        //public float _pm25RatioB;
        ///// <summary>
        ///// Pm25系数c
        ///// </summary>

        //public virtual float PM25RatioC
        //{
        //    get { return _pm25RatioC; }
        //    set { _pm25RatioC = value; }
        //}
        //[Detail(ParamaterType.pm25, "系数c", 16)]
        //public float _pm25RatioC;
        /// <summary>
        /// 是否剔除云
        /// </summary>

        //public virtual bool IsPM25OutCloud
        //{
        //    get { return _isPM25OutCloud; }
        //    set { _isPM25OutCloud = value; }
        //}
        //[Detail(ParamaterType.pm25, "剔除云", false)]
        //private bool _isPM25OutCloud;

        ///// <summary>
        ///// 人眼阈值
        ///// </summary>
        //public virtual float EyeThresh
        //{
        //    get { return _eyeThresh; }
        //    set { _eyeThresh = value;  }
        //}
        //[Detail(ParamaterType.visible, "人眼阈值", 0.02f)]
        //private float _eyeThresh;

        ///// <summary>
        ///// 增益值
        ///// </summary>
        //public virtual float GainValue
        //{
        //    get { return _gainValue; }
        //    set { _gainValue = value;  }
        //}
        //[Detail(ParamaterType.visible, "增益值", 1f)]
        //private float _gainValue;

        ///// <summary>
        ///// 模式数
        ///// </summary>
        //public virtual float Mode
        //{
        //    get { return _mode; }
        //    set { _mode = value; }
        //}
        //[Detail(ParamaterType.visible, "模式数", 1f)]
        //private float _mode;
        ///// <summary>
        ///// 能见度起始高度
        ///// </summary>

        //public virtual float VisibilityStartH
        //{
        //    get { return _visibilityStartH; }
        //    set { _visibilityStartH = value; }
        //}
        //[Detail(ParamaterType.visible, "起始高度", 0.3f)]
        //private float _visibilityStartH;
        ///// <summary>
        ///// 能见度结束高度
        ///// </summary>

        //public virtual float VisibilityEndH
        //{
        //    get { return _visibilityEndH; }
        //    set { _visibilityEndH = value; }
        //}
        //[Detail(ParamaterType.visible, "结束高度", 3)]
        //private float _visibilityEndH;
        ///// <summary>
        ///// 能见度缺省值
        ///// </summary>

        //public virtual bool IsVisibilityDefault
        //{
        //    get { return _isVisibilityDefault; }
        //    set { _isVisibilityDefault = value; }
        //}
        //[Detail(ParamaterType.visible, "缺省值", true)]
        //private bool _isVisibilityDefault;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public virtual bool IsVisibilityOutCloud
        //{
        //    get { return _isVisibilityOutCloud; }
        //    set { _isVisibilityOutCloud = value; }
        //}
        //[Detail(ParamaterType.visible, "剔除云", false)]
        //private bool _isVisibilityOutCloud;
        ///// <summary>
        ///// 光学厚度起始高度
        ///// </summary>

        //public virtual float AODStartLimit
        //{
        //    get { return _aodStartLimit; }
        //    set { _aodStartLimit = value; }
        //}
        //[Detail(ParamaterType.aod, "起始高度", 0.3f)]
        //private float _aodStartLimit;
        ///// <summary>
        ///// 光学厚度结束高度
        ///// </summary>

        //public virtual float AODEndLimit
        //{
        //    get { return _aodEndLimit; }
        //    set { _aodEndLimit = value; }
        //}
        //[Detail(ParamaterType.aod, "结束高度", 0.5f)]
        //private float _aodEndLimit;
        ///// <summary>
        ///// 是否剔除云
        ///// </summary>

        //public virtual bool IsAODOutCloud
        //{
        //    get { return _isAODOutCloud; }
        //    set { _isAODOutCloud = value; }
        //}
        //[Detail(ParamaterType.aod, "剔除云", false)]
        //private bool _isAODOutCloud;
        ///// <summary>
        ///// AOD缺省值
        ///// </summary>

        //public virtual bool IsAODDefault
        //{
        //    get { return _isAODDefault; }
        //    set { _isAODDefault = value; }
        //}
        //[Detail(ParamaterType.aod, "缺省值", true)]
        //private bool _isAODDefault;
        ///// <summary>
        ///// 回波背景范围起始
        ///// </summary>

        //public virtual float EchoStart
        //{
        //    get { return _echoStart; }
        //    set { _echoStart = value; RaisePropertyChanged("EchoStart"); }
        //}
        //[Detail(ParamaterType.prr, "起始高度", 18)]
        //private float _echoStart;
        ///// <summary>
        ///// 回波背景范围结束
        ///// </summary>

        //public virtual float EchoEnd
        //{
        //    get { return _echoEnd; }
        //    set { _echoEnd = value;  }
        //}
        //[Detail(ParamaterType.prr, "结束高度", 20)]
        //private float _echoEnd;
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
        ///// <summary>
        ///// 是否平滑
        ///// </summary>

        //public virtual bool IsSmooth
        //{
        //    get { return _isSmooth; }
        //    set { _isSmooth = value; }
        //}
        //[Detail(ParamaterType.prr, "是否平滑", false)]
        //private bool _isSmooth;
        ///// <summary>
        ///// 空采距离
        ///// </summary>

        //public virtual float EmptyDistance
        //{
        //    get { return _emptyDistance; }
        //    set { _emptyDistance = value; }
        //}
        //[Detail(ParamaterType.prr, "空采距离", 0f)]
        //private float _emptyDistance;
        ///// <summary>
        ///// 平滑窗口长度
        ///// </summary>

        //public virtual int WindowLength
        //{
        //    get { return _windowLength; }
        //    set { _windowLength = value;  }
        //}
        //[Detail(ParamaterType.prr, "窗口长度", 3)]
        //private int _windowLength;
        ///// <summary>
        ///// 平滑次数
        ///// </summary>

        //public virtual int SmoothTimes
        //{
        //    get { return _smoothTimes; }
        //    set { _smoothTimes = value; }
        //}
        //[Detail(ParamaterType.prr, "平滑次数", 1)]
        //private int _smoothTimes;
        ///// <summary>
        ///// 是否去除噪声
        ///// </summary>

        //public virtual bool Denoising
        //{
        //    get { return _denoising; }
        //    set { _denoising = value; }
        //}
        //[Detail(ParamaterType.depol, "是否去躁", true)]
        //private bool _denoising;
        ///// <summary>
        ///// 退偏因子
        ///// </summary>

        //public virtual float DepolFactor
        //{
        //    get { return _depolFactor; }
        //    set { _depolFactor = value; }
        //}
        //[Detail(ParamaterType.depol, "退偏因子", 0.3f)]
        //private float _depolFactor;
        ///// <summary>
        ///// 信噪比去噪阈值
        ///// </summary>

        //public virtual float SNRThreshDepol
        //{
        //    get { return _snrThreshDepol; }
        //    set { _snrThreshDepol = value; }
        //}
        //[Detail(ParamaterType.depol, "去躁阈值", 5)]
        //private float _snrThreshDepol;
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
        ///// <summary>
        ///// 消光校正系数A
        ///// </summary>

        //public virtual float ExtinCOE
        //{
        //    get { return _extinCOE; }
        //    set { _extinCOE = value; }
        //}
        //[Detail(ParamaterType.correct, "消光校正系数A", 1)]
        //private float _extinCOE;
        ///// <summary>
        ///// 消光校正系数B
        ///// </summary>

        //public virtual float ExtinCOE2
        //{
        //    get { return _extinCOE2; }
        //    set { _extinCOE2 = value; }
        //}
        //[Detail(ParamaterType.correct, "消光校正系数B", 0)]
        //private float _extinCOE2;
        ///// <summary>
        ///// pm10校正系数
        ///// </summary>

        //public virtual float PM10COE
        //{
        //    get { return _pm10COE; }
        //    set { _pm10COE = value; }
        //}
        //[Detail(ParamaterType.correct, "PM10校正系数", 1)]
        //private float _pm10COE;
        ///// <summary>
        ///// pm25校正系数
        ///// </summary>

        //public virtual float PM25COE
        //{
        //    get { return _pm25COE; }
        //    set { _pm25COE = value; }
        //}
        //[Detail(ParamaterType.correct, "PM25校正系数", 1)]
        //private float _pm25COE;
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

        public event PropertyChangedEventHandler PropertyChanged;
        #endregion
        /// <summary>
        /// 获取算法实例的所有属性（包括基类、派生类）
        /// </summary>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        private FieldInfo[] GetFields(Type type)
        {
            List<FieldInfo> fieldInfos = new List<FieldInfo>();
            fieldInfos.AddRange(type.GetFields());
            var basetype = type.BaseType;
            if (basetype != null)
            {
                fieldInfos.AddRange( basetype.GetFields());
            }
            return fieldInfos.ToArray();
        }

        public void SaveParamaters(string filename=null)
        {
            //Type type = base.GetType();//typeof(this.GetType);
            FieldInfo[] fields = GetFields( type);
            ParamaterList = new Dictionary<ParamaterType, List<string>>();
            foreach (var field in fields)
            {
                object[] attrs = field.GetCustomAttributes(typeof(DetailAttribute), false);

                if (attrs != null)
                {
                    foreach (Attribute attr in attrs)
                    {
                        DetailAttribute detail = attr as DetailAttribute;
                        if (detail != null && detail.Show)
                        {
                            if (ParamaterList.Keys.Contains(detail.Type))
                                ParamaterList[detail.Type].Add(string.Format("{0} {1}", detail.Content, field.GetValue(this)));
                            else
                            {
                                List<string> AttrString = new List<string>();
                                AttrString.Add(string.Format("{0} {1}", detail.Content, field.GetValue(this)));
                                ParamaterList.Add(detail.Type, AttrString);
                            }
                            //SaveParamatersIni(detail,"");
                        }
                    }

                }

            }
            using (StreamWriter sw = new StreamWriter(filename==null?DefaultFilename: filename,false,Encoding.UTF8))
            {
                foreach (var Paramater in ParamaterList)
                {
                    sw.WriteLine("[" + Paramater.Key.ToString() + "]");
                    foreach (var subItem in Paramater.Value)
                    {
                        sw.WriteLine(subItem);
                    }
                }
            }
        }

        public virtual bool UpdateParamaters(string paramsString)
        {
            try
            {
                string[] infos = paramsString.Split(new string[] { "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                LoadParamatersFromString(infos);
                SaveParamaters();
                return true;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public virtual string GetParamaters()
        {
            return File.ReadAllText(DefaultFilename);
        }


        /// <summary>
        /// 从算法参数配置字符串读取算法配置
        /// </summary>
        /// <param name="paramaterString"></param>
        public void LoadParamatersFromString(string[] paramaterstring)
        {
            Dictionary<ParamaterType, Dictionary<string, object>> paramaters = new Dictionary<ParamaterType, Dictionary<string, object>>();
            ParamaterType datatype = ParamaterType.extin;

            foreach (var item in paramaterstring)
            {
                try
                {
                    string[] subs = item.Split(' ');
                    if (subs.Length > 1)
                    {
                        if (paramaters.Keys.Contains(datatype))
                        {
                            paramaters[datatype].Add(subs[0], subs[1]);
                        }
                        else
                        {
                            Dictionary<string, object> para = new Dictionary<string, object>();
                            para.Add(subs[0], subs[1]);
                            paramaters.Add(datatype, para);
                        }
                    }

                    else
                        datatype = (ParamaterType)Enum.Parse(typeof(ParamaterType), subs[0].Replace("[", "").Replace("]", ""));
                }
                catch (Exception e)
                {

                }


            }
            FieldInfo[] fields = type.GetFields();
            foreach (var field in fields)
            {
                object[] attrs = field.GetCustomAttributes(typeof(DetailAttribute), false);

                if (attrs != null)
                {
                    foreach (Attribute attr in attrs)
                    {
                        DetailAttribute detail = attr as DetailAttribute;

                        if (paramaters.Keys.Contains(detail.Type))
                        {
                            try
                            {
                                if (paramaters[detail.Type].Keys.Contains(detail.Content))
                                {
                                    var obj = paramaters[detail.Type][detail.Content];
                                    //if (obj is Enum)
                                    //    field.SetValue(this, Enum.Parse(field.FieldType, paramaters[detail.Type][detail.Content].ToString()));
                                    //else
                                    field.SetValue(this, Convert.ChangeType(paramaters[detail.Type][detail.Content], field.FieldType));
                                }
                                else
                                {
                                    field.SetValue(this, Convert.ChangeType(detail.DefaultValue, field.FieldType));
                                }
                            }
                            catch
                            {
                                try
                                {
                                    field.SetValue(this, Enum.Parse(field.FieldType, paramaters[detail.Type][detail.Content].ToString()));

                                }
                                catch (Exception)
                                {


                                }
                            }
                        }
                    }
                }
            }
        }
        //public  void SaveDefaultParamaters(string defaultFile)
        //{
        //    //string ParamaterFileName = string.Format("{0}\\paramaters.ini", Directory.GetCurrentDirectory());
        //    SaveParamaters(defaultFile);
        //}

        /// <summary>
        /// 设置默认参数
        /// </summary>
        public void SetDefault()
        {
            //Type type = typeof(ParamatersBase);
            FieldInfo[] fields = type.GetFields();
            foreach (var field in fields)
            {
                object[] attrs = field.GetCustomAttributes(typeof(DetailAttribute), false);
                if (attrs != null)
                {
                    foreach (Attribute attr in attrs)
                    {
                        DetailAttribute detail = attr as DetailAttribute;
                        field.SetValue(this, Convert.ChangeType(detail.DefaultValue, field.FieldType) );
                    }
                }
            }
        }



        //public void LoadDefaultParamaters(string filename)
        //{
        //    //string ParamaterFileName = string.Format("{0}\\paramaters.ini", Directory.GetCurrentDirectory());
        //    //查询当前根目录下是否存在默认配置文件
        //    if (File.Exists(filename))
        //        LoadParamaters(filename);
        //    else
        //    {
        //        SetDefault();
        //        SaveParamaters(filename);
        //    }

        //}


        public void LoadParamaters(string filename)
        {
            if (File.Exists(filename))
            {
                string[] paramaterstring = File.ReadAllLines(filename,Encoding.UTF8);
                Dictionary<ParamaterType, Dictionary<string, object>> paramaters = new Dictionary<ParamaterType, Dictionary<string, object>>();
                ParamaterType datatype = ParamaterType.extin;

                foreach (var item in paramaterstring)
                {
                    try
                    {
                        string[] subs = item.Split(' ');
                        if (subs.Length > 1)
                        {
                            if (paramaters.Keys.Contains(datatype))
                            {
                                paramaters[datatype].Add(subs[0], subs[1]);
                            }
                            else
                            {
                                Dictionary<string, object> para = new Dictionary<string, object>();
                                para.Add(subs[0], subs[1]);
                                paramaters.Add(datatype, para);
                            }
                        }

                        else
                            datatype = (ParamaterType)Enum.Parse(typeof(ParamaterType), subs[0].Replace("[", "").Replace("]", ""));
                    }
                    catch (Exception e)
                    {

                    }


                }
                //Type type = typeof(ParamatersBase);
                FieldInfo[] fields = type.GetFields();
                foreach (var field in fields)
                {
                    object[] attrs = field.GetCustomAttributes(typeof(DetailAttribute), false);

                    if (attrs != null)
                    {
                        foreach (Attribute attr in attrs)
                        {
                            DetailAttribute detail = attr as DetailAttribute;

                            if (paramaters.Keys.Contains(detail.Type))
                            {
                                try
                                {
                                    if (paramaters[detail.Type].Keys.Contains(detail.Content))
                                    {
                                        var obj = paramaters[detail.Type][detail.Content];
                                        if (obj is Enum)
                                            field.SetValue(this, Enum.Parse(field.FieldType, paramaters[detail.Type][detail.Content].ToString()));
                                        else
                                            field.SetValue(this, Convert.ChangeType(paramaters[detail.Type][detail.Content], field.FieldType));
                                    }
                                    else
                                    {
                                        field.SetValue(this,Convert.ChangeType( detail.DefaultValue, field.FieldType));
                                    }
                                }
                                catch
                                {
                                    field.SetValue(this, Enum.Parse(field.FieldType, paramaters[detail.Type][detail.Content].ToString()));
                                }
                            }
                        }
                    }
                }
                //SaveParamaters(filename);
            }
            else
            {
                SetDefault();
                SaveParamaters(filename);
            }
        }

        public object GetFieldDefaultValue(string fieldName)
        {
            FieldInfo targetField = type.GetFields().FirstOrDefault(o => o.Name == fieldName);
            try
            {
                DetailAttribute field = targetField.GetCustomAttributes(typeof(DetailAttribute), false).FirstOrDefault(o => o is DetailAttribute) as DetailAttribute;
                return field.DefaultValue;
            }
            catch
            {
                return null;
            }
        }
    }
    public enum ParamaterType
    {
        //noise,
        extin,
        depol,
        prr,
        pm10,
        pm25,
        visible,
        aod,
        pbl,
        correct,
        setting,
        o3,
        raman
    }
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
    public class DetailAttribute : Attribute
    {
        private readonly ParamaterType _type;
        private readonly string _content;
        private readonly object _dafaultvalue;
        private readonly bool _show;
        public DetailAttribute(ParamaterType type, string content, object value, bool show = true)
        {
            _type = type;
            _content = content;
            _dafaultvalue = value;
            _show = show;
        }

        public ParamaterType Type { get { return _type; } }
        public string Content { get { return _content; } }

        public object DefaultValue { get { return _dafaultvalue; } }

        public bool Show { get { return _show; } }
    }
}
