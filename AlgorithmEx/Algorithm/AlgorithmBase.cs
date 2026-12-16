using AlgorithmEx.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AlgorithmEx
{
    [Serializable]
    public abstract class AlgorithmBase 
    {

        #region 方位信息
        /// <summary>
        /// 雷达类型
        /// </summary>
        public LIDARTYPE LidarType {
            get { return _lidartype; } set {
                if (_lidartype != value)
                {
                    _lidartype = value;
                }
                paramaters = ParamatersBase.GetInstance(value);
            } }

        private LIDARTYPE _lidartype;

        internal ParamatersBase paramaters { get;private set;}
        /// <summary>
        /// 探测过程id
        /// </summary>
        public string PROCESSID { get; set; }
        /// <summary>
        /// 雷达MAC地址
        /// </summary>
        public string MacAddress { get; set; }
        /// <summary>
        /// 探测模式
        /// </summary>
        public SCAN_MODE ScanModel { get; set; }
        /// <summary>
        /// 探测模式
        /// </summary>
        public short DetectMode { get; set; }
        /// <summary>
        /// 站点信息
        /// </summary>
        public string SiteName { get; protected set; }
        /// <summary>
        /// 时间间隔
        /// </summary>
        public int TimeInterval { get; private set; }
        /// <summary>
        /// 扫描角度范围
        /// </summary>
        public int FullAngle { get; set; }
        /// <summary>
        /// 扫描角度范围
        /// </summary>
        public int AngleStep { get; set; }
        /// <summary>
        /// 正北偏角
        /// </summary>
        public int NorthAngle { get; set; }
        /// <summary>
        /// 总的显示时间
        /// </summary>
        public int TimeTicks { get; set; }
        //水平扫描文件角度
        public Dictionary<DateTime, float> H_Angles { get; set; }
        //水平扫描垂直定角
        public Dictionary<DateTime, float> V_Angles { get; protected set; }
        public Dictionary<DateTime, PointF> GPS_Points { get; protected set; }
        /// <summary>
        /// 文件对应时间
        /// </summary>
        public List<DateTime> FileDates { get; protected set; }
        /// <summary>
        /// 单位米（m）
        /// </summary>
        public float HeightInverval { get; set; }
        /// <summary>
        /// 海拔
        /// </summary>
        public int Sealevel { get; set; }
        /// <summary>
        /// 文件数量
        /// </summary>
        //public int DataCount { get; internal set; }
        #endregion

        #region 数据产品
        //原始信号数据
        [AlgrithmAttribute(DataType.OrigionalA)]
        public Dictionary<DateTime, List<long>> Origional532P { get; private set; }
        //[AlgrithmAttribute(Algrithm.original2)]
        [AlgrithmAttribute(DataType.OrigionalB)]
        public Dictionary<DateTime, List<long>> Origional532S { get; private set; }
        public Dictionary<DateTime, List<long>> Origional532Min { get; private set; }
        //[AlgrithmAttribute(Algrithm.original2)]
        public Dictionary<DateTime, List<long>> Origional532N { get; private set; }
        //回波信号通道数据
        [AlgrithmAttribute(DataType.ChAPRR)]
        public Dictionary<DateTime, List<float>> dataEcho1 { get; private set; }
        [AlgrithmAttribute(DataType.ChBPRR)]
        public Dictionary<DateTime, List<float>> dataEcho2 { get; private set; }
       
        //信噪比信号通道数据
        [AlgrithmAttribute(DataType.ChASNR)]
        public Dictionary<DateTime, List<float>> dataSnrP { get; private set; }
        [AlgrithmAttribute(DataType.ChBSNR)]
        public Dictionary<DateTime, List<float>> dataSnrS { get; private set; }
        //消光系数532波长数据
        [AlgrithmAttribute(DataType.Extin532)]
        public Dictionary<DateTime, List<float>> dataExtinc532 { get; private set; }
        ////后向散射系数
        [AlgrithmAttribute(DataType.BackScatter)]
        public Dictionary<DateTime, List<float>> dataReflectExtion532 { get { return dataExtinc532.Select((o) => { return new KeyValuePair<DateTime, List<float>>(o.Key, o.Value.Select((v) => { return v / (paramaters!=null? paramaters.LR:50); }).ToList()); }).ToDictionary(x => x.Key, y => y.Value); } }
        //退偏振比数据
        [AlgrithmAttribute(DataType.Depol)]
        public Dictionary<DateTime, List<float>> dataDepol { get; private set; }
        ////消光系数梯度数据
        //[AlgrithmAttribute(Algrithm.gradient)]
        //public Dictionary<DateTime, List<float>> dataGradient { get; private set; }
        //颗粒物质量浓度时空分布
        [AlgrithmAttribute(DataType.PM10)]
        public Dictionary<DateTime, List<float>> dataPmConcentration { get; private set; }
        //pm2.5
        [AlgrithmAttribute(DataType.PM2dot5)]
        public Dictionary<DateTime, List<float>> dataPm25Concentration { get; private set; }
        [AlgrithmAttribute(DataType.Visibilities)]
        public Dictionary<DateTime, List<float>> dataVisibilities { get; private set; }
        //[AlgrithmAttribute(Algrithm.PBL)]
        public Dictionary<DateTime, List<float>> datachopbl { get; private set; }
        //光学厚度数据
        [AlgrithmAttribute(DataType.AOD)]
        public Dictionary<DateTime, float> dataAOD { get; private set; }
        //光学厚度数据
        public Dictionary<DateTime, float> dataSpatialResolution { get; private set; }
        //能见度数据
        [AlgrithmAttribute(DataType.Visibility)]
        public Dictionary<DateTime, float> dataVisibility { get; private set; }
        //云底高类型变为数组
        [AlgrithmAttribute(DataType.CloudBase)]
        public Dictionary<DateTime, float> CloudBase { get; private set; }
        //云顶
        public Dictionary<DateTime, float> CloudTop { get; private set; }
        //云峰
        public Dictionary<DateTime, float> CloudPeak { get; private set; }
        //边界层
        [AlgrithmAttribute(DataType.PBL)]
        public Dictionary<DateTime, float> PBL { get; private set; }
        //特征值
        [AlgrithmAttribute(DataType.Feature)]
        public Dictionary<DateTime, float> Feature { get; protected set; }

        protected float[] CorrectionFactor { get; set; }
        public Dictionary<DateTime, List<float>> dataPollution { get; set; }
        #endregion
        public AlgorithmBase()
        {
            Initialize();
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public void Initialize()
        {
            H_Angles = new Dictionary<DateTime, float>();
            V_Angles = new Dictionary<DateTime, float>();
            GPS_Points = new Dictionary<DateTime, PointF>();
            FileDates = new List<DateTime>();

            Origional532P = new Dictionary<DateTime, List<long>>();
            Origional532S = new Dictionary<DateTime, List<long>>();
            Origional532Min = new Dictionary<DateTime, List<long>>();
            Origional532N = new Dictionary<DateTime, List<long>>();
            dataEcho1 = new Dictionary<DateTime, List<float>>();
            dataEcho2 = new Dictionary<DateTime, List<float>>();
            dataSnrP = new Dictionary<DateTime, List<float>>();
            dataSnrS = new Dictionary<DateTime, List<float>>();
            dataExtinc532 = new Dictionary<DateTime, List<float>>();
            //dataReflectExtion532 = new Dictionary<DateTime, List<float>>();
            dataPmConcentration = new Dictionary<DateTime, List<float>>();
            dataPm25Concentration = new Dictionary<DateTime, List<float>>();
            dataDepol = new Dictionary<DateTime, List<float>>();
            dataVisibilities = new Dictionary<DateTime, List<float>>();
            //dataGradient = new Dictionary<DateTime, List<float>>();
            datachopbl = new Dictionary<DateTime, List<float>>();
            dataAOD = new Dictionary<DateTime, float>();
            dataSpatialResolution = new Dictionary<DateTime, float>();
            dataVisibility = new Dictionary<DateTime, float>();
            CloudBase = new Dictionary<DateTime, float>();
            CloudPeak = new Dictionary<DateTime, float>();
            CloudTop = new Dictionary<DateTime, float>();
            PBL = new Dictionary<DateTime, float>();
            Feature = new Dictionary<DateTime, float>();
            dataPollution = new Dictionary<DateTime, List<float>>();
            string CorrectFile = string.Format(@"{0}\Overlap.txt", Directory.GetCurrentDirectory());
            if (!File.Exists(CorrectFile))
                BuildCorrectFile(CorrectFile);
            string[] CorrectionString = File.ReadAllText(CorrectFile).Split(new string[] { ","," ","\t" }, StringSplitOptions.RemoveEmptyEntries);
            CorrectionFactor = CorrectionString.Select(o => { return Convert.ToSingle(o); }).ToArray();
            TimeTicks = 86400;
            //paramaters = ParamatersBase.GetInstance(LidarType);
        }
        public abstract void DataAnalsis(string filename);
        /// <summary>
        /// 计算导入查看pbl值(边界层修改)
        /// </summary>       
        public Dictionary<DateTime, List<float>> GETPBLAPPLY(Dictionary<DateTime, List<float>> datachopbl)
        {
            Dictionary<DateTime, List<float>> BOUNDARY = new Dictionary<DateTime, List<float>>();
            //实例化PBLproc
            PBLproc PBLAPPLY = new PBLproc();
            //调用类中GetPBL接口函数
            BOUNDARY = PBLAPPLY.GetPBL(datachopbl, 27, 70);
            // datachopbl.Clear();
            return BOUNDARY;
        }

        /// <summary>
        /// 异步解析
        /// </summary>
        /// <param name="filenames"></param>
        public void AsyncAnalysis(string[] filenames)
        {
            try
            {
                
                this.ClearCache();
                this.PROCESSID = DateTime.Now.ToString("yyyyMMddHHmmss");
                //Algorithm.LidarType = FileHelper.GetLidarType(filenames.First());
                Thread.Sleep(200);
                Parallel.For(0, filenames.Length, i =>
                {
                    Thread.Sleep(50);

                    this.DataAnalsis(filenames[i]);
                });
                //this.DataAnalsis(filenames);
                //for (int i = 0; i < filenames.Length; i++)
                //{
                //    this.DataAnalsis(filenames[i]);
                //}
                if (H_Angles.GroupBy(p => p.Value).Count() > H_Angles.Count/2)
                {
                    this.ScanModel = SCAN_MODE.H_SCAN;
                    this.PROCESSID = FileDates.Min().ToString("yyyyMMddHHmmssfff");
                    FullAngle=(int)(H_Angles.Values.Max()- H_Angles.Values.Min());
            }
                else if (V_Angles.GroupBy(p => p.Value).Count() > V_Angles.Count/2)
                {
                    this.ScanModel = SCAN_MODE.V_SCAN;
                    this.PROCESSID = FileDates.Min().ToString("yyyyMMddHHmmssfff");
                    FullAngle = (int)(V_Angles.Values.Max() - V_Angles.Values.Min());
                }
                else if (GPS_Points.GroupBy(p => p.Value.X).Count() > GPS_Points.Count/2)
                {
                    this.ScanModel = SCAN_MODE.V_VEHICLE;
                    this.PROCESSID = FileDates.Min().ToString("yyyyMMddHHmmssfff");
                }
                else
                {
                    this.ScanModel = SCAN_MODE.STILL;
                    this.PROCESSID = "0000000000";
                }
                //LogHelper.Debug($"异步解析完成！数量{filenames.Length}");
                ////数据扣点

                //LogHelper.Debug($"扣点数：{paramater.RemovePoint}");
                if (paramaters.RemovePoint > 0)
                {
                    foreach (var time in this.FileDates)
                    {
                        //Algorithm.dataVisibilities[time].RemoveRange(0, paramater.RemovePoint);
                       if( this.dataExtinc532.ContainsKey(time))
                            this.dataExtinc532[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataDepol.ContainsKey(time))
                            this.dataDepol[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataEcho1.ContainsKey(time))
                            this.dataEcho1[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataEcho2.ContainsKey(time))
                            this.dataEcho2[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataPm25Concentration.ContainsKey(time))
                            this.dataPm25Concentration[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataPmConcentration.ContainsKey(time))
                            this.dataPmConcentration[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataSnrP.ContainsKey(time))
                            this.dataSnrP[time].RemoveRange(0, paramaters.RemovePoint);
                        if (this.dataSnrS.ContainsKey(time))
                            this.dataSnrS[time].RemoveRange(0, paramaters.RemovePoint);
                    }
                }
                //LogHelper.Debug($"消光产品数据：{Algorithm.dataExtinc532.Count}");

                //排序
                this.Sort();
                //Algorithm.AnalysisPBL();

                //this.MacAddress = Security.Value();
                //数据平滑
                this.DataSmooth();
                //LogHelper.Debug($"消光产品数据：{Algorithm.dataExtinc532.Count}");
                //return Algorithm;
            }
            catch (Exception e)
            {
                //LogHelper.Error("解析原始数据失败！", e);
                //return null;
                throw e;
            }

        }
        
        /// <summary>
        /// 同步解析
        /// </summary>
        /// <param name="files"></param>
        public virtual void DataAnalsis(string[] files)
        {
            for (int i = 0; i < files.Length; i++)
            {
                DataAnalsis(files[i]);
            }
        }

        /// <summary>
        /// 获取指定数据类型的数据
        /// </summary>
        /// <param name="algrithm"></param>
        /// <returns></returns>
        public object GetDataByAlgrithm(DataType algrithm)
        {
            PropertyInfo[] Properties = this.GetType().GetProperties();
            for (int i = 0; i < Properties.Length; i++)
            {
                AlgrithmAttribute attr = Properties[i].GetCustomAttribute(typeof(AlgrithmAttribute)) as AlgrithmAttribute;
                if (attr != null && attr.Type is DataType && (DataType)attr.Type == algrithm)
                {
                    return Properties[i].GetValue(this);
                }
            }
            return null;
            //PropertyInfo property= Properties.FirstOrDefault(o => (o.GetCustomAttribute(typeof(AlgrithmAttribute)) as AlgrithmAttribute).Type == algrithm);
            //return property.GetValue(this);
        }

        /// <summary>
        /// 给指定数据类型的属性赋值
        /// </summary>
        /// <param name="data"></param>
        /// <param name="type"></param>
        public void SaveProductData(Dictionary<DateTime, List<float>> data, DataType type)
        {
            PropertyInfo[] Properties = this.GetType().GetProperties();
            for (int i = 0; i < Properties.Length; i++)
            {
                AlgrithmAttribute attr = Properties[i].GetCustomAttribute(typeof(AlgrithmAttribute)) as AlgrithmAttribute;
                if (attr.Type is DataType&& (DataType)attr.Type == type)
                {
                    Properties[i].SetValue(this, data, null);
                    break;
                }
            }
        }
        

        /// <summary>
        /// 将数据库Datatable转化为数据实例对象Algrithm
        /// </summary>
        /// <param name="table"></param>
        public void SaveProductData(DataTable table)
        {
            for (int i = 0; i < table.Rows.Count; i++)
            {
                PropertyInfo[] Properties = this.GetType().GetProperties();
                for (int j = 0; j < Properties.Length; j++)
                {
                    DateTime date = Convert.ToDateTime(table.Rows[i]["DetectTime"].ToString());
                    AlgrithmAttribute attr = Properties[i].GetCustomAttribute(typeof(AlgrithmAttribute)) as AlgrithmAttribute;
                    if (attr != null)
                    {
                        List<float> product = table.Rows[i][attr.Type.ToString()].ToString().Split(',').ToList().ConvertAll(o => Convert.ToSingle(o)).ToList();
                        Dictionary<DateTime, List<float>> hlines = Properties[i].GetValue(this) as Dictionary<DateTime, List<float>>;
                        if (hlines == null)
                            hlines = new Dictionary<DateTime, List<float>>();
                        hlines.Add(date, product);
                        Properties[i].SetValue(this, hlines, null);
                    }
                }
            }
        }

        /// <summary>
        /// 将数据库数据转化为数据实例对象Algrithm
        /// </summary>
        /// <param name="sqlReader"></param>
        public void SaveProductData(IDataReader sqlReader)
        {
            PropertyInfo[] Properties = this.GetType().GetProperties();
            while (sqlReader.Read())
            {
                DateTime date = Convert.ToDateTime(sqlReader["DetectTime"].ToString());
                if (!FileDates.Contains(date))
                {
                    FileDates.Add(date);

                    for (int i = 0; i < sqlReader.FieldCount; i++)
                    {
                        if (sqlReader.GetName(i) == "Hangle")
                        {
                            if (!H_Angles.Keys.Contains(date))
                                H_Angles.Add(date, Convert.ToSingle(sqlReader[i]));
                        }
                        else if (sqlReader.GetName(i) == "Vangle")
                        {
                            if (!V_Angles.Keys.Contains(date))
                                V_Angles.Add(date, Convert.ToSingle(sqlReader[i]));
                        }
                        else if (sqlReader.GetName(i) == "PROCESS_ID")
                        {
                            PROCESSID = sqlReader[i].ToString();
                        }
                        else if (sqlReader.GetName(i) == "NorthAngle")
                        {
                            if (!(sqlReader[i] is DBNull))
                                NorthAngle = Convert.ToInt16(sqlReader[i]);
                        }
                        else if (sqlReader.GetName(i) == "HeightInterval")
                        {
                            HeightInverval = Convert.ToSingle(sqlReader[i]);
                        }
                        else if (sqlReader.GetName(i) == "Longitude")
                        {
                            if (!GPS_Points.Keys.Contains(date))
                            {
                                GPS_Points.Add(date, new PointF(Convert.ToSingle(sqlReader[i] is DBNull ? 0 : sqlReader[i]), 0));
                            }
                            else
                            {
                                PointF gps = new PointF(Convert.ToSingle(sqlReader[i] is DBNull ? 0 : sqlReader[i]), GPS_Points[date].Y);
                                GPS_Points[date] = gps;
                            }
                        }
                        else if (sqlReader.GetName(i) == "Latitude")
                        {
                            if (!GPS_Points.Keys.Contains(date))
                            {
                                GPS_Points.Add(date, new PointF(0, Convert.ToSingle(sqlReader[i] is DBNull ? 0 : sqlReader[i])));
                            }
                            else
                            {
                                PointF gps = new PointF(GPS_Points[date].X, Convert.ToSingle(sqlReader[i] is DBNull ? 0 : sqlReader[i]));
                                GPS_Points[date] = gps;
                            }
                        }
                        else
                        {
                            if (!((sqlReader[i] is DBNull) || string.IsNullOrEmpty(sqlReader[i].ToString())))
                            {
                                var a = sqlReader[i].ToString();
                                PropertyInfo property = Properties.FirstOrDefault(o => o.GetCustomAttribute(typeof(AlgrithmAttribute)) != null && (o.GetCustomAttribute(typeof(AlgrithmAttribute)) as AlgrithmAttribute).Type.ToString().ToLower() == sqlReader.GetName(i).ToLower());
                                if (property != null)
                                {
                                    if (property.GetValue(this) is Dictionary<DateTime, List<float>>)
                                    {
                                        var data = sqlReader[i].ToString().Split(',').ToList().ConvertAll(o => Convert.ToSingle(o)).ToList();
                                        var hlines = property.GetValue(this) as Dictionary<DateTime, List<float>>;
                                        if (hlines == null)
                                            hlines = new Dictionary<DateTime, List<float>>();
                                        if(!hlines.Keys.Contains(date))
                                            hlines.Add(date, data);
                                    }
                                    else if (property.GetValue(this) is Dictionary<DateTime, List<long>>)
                                    {
                                        var data = sqlReader[i].ToString().Split(',').ToList().ConvertAll(o => Convert.ToInt64(o)).ToList();
                                        var hlines = property.GetValue(this) as Dictionary<DateTime, List<long>>;
                                        if (hlines == null)
                                            hlines = new Dictionary<DateTime, List<long>>();
                                        if (!hlines.Keys.Contains(date))
                                            hlines.Add(date, data);
                                    }
                                    else
                                    {
                                        var data = sqlReader[i].ToString().Split(',').ToList().ConvertAll(o => Convert.ToSingle(o)).ToList();
                                        var hlines = property.GetValue(this) as Dictionary<DateTime, float>;
                                        if (hlines == null)
                                            hlines = new Dictionary<DateTime, float>();
                                        if (!hlines.Keys.Contains(date))
                                            hlines.Add(date, data[0]);
                                    }

                                }

                            }
                        }
                    }
                }
                
            }
            sqlReader.Close();
            sqlReader.Dispose();
        }

        /// <summary>
        /// 数据按照时间排序
        /// </summary>
        public virtual void Sort()
        {
            GPS_Points = GPS_Points.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            H_Angles = H_Angles.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            V_Angles.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            FileDates = FileDates.OrderBy(o => o).ToList();
            dataSnrP = dataSnrP.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataSnrS = dataSnrS.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataExtinc532 = dataExtinc532.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataPmConcentration = dataPmConcentration.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataPm25Concentration = dataPm25Concentration.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataDepol = dataDepol.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataVisibilities = dataVisibilities.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            datachopbl = datachopbl.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataAOD = dataAOD.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataVisibility = dataVisibility.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            CloudBase = CloudBase.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            CloudPeak = CloudPeak.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            CloudTop = CloudTop.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            dataEcho1 = dataEcho1.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            Feature= Feature.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
            PBL = PBL.OrderBy(o => o.Key).ToDictionary(x => x.Key, y => y.Value);
        }
        public abstract void AnalysisPBL();

        /// <summary>
        /// 数据平滑
        /// </summary>
        public virtual void DataSmooth()
        {
            if (dataExtinc532.Count >= 3)
                dataExtinc532 = SmoothData(dataExtinc532);
            if (dataDepol.Count >= 3)
                dataDepol = SmoothData(dataDepol);
            if (dataPmConcentration.Count >= 3)
                dataPmConcentration = SmoothData(dataPmConcentration);
            if (dataPm25Concentration.Count >= 3)
                dataPm25Concentration = SmoothData(dataPm25Concentration);
            if (dataVisibilities.Count >= 3)
                dataVisibilities = SmoothData(dataVisibilities);
        }

        public async virtual Task DataSmoothAsync()
        {
        }

        public virtual void ClearCache()
        {
            if (Origional532P != null) Origional532P.Clear();
            if (Origional532S != null) Origional532S.Clear();
            if (Origional532N != null) Origional532N.Clear();
            if (Origional532Min != null) Origional532Min.Clear();
            if (dataEcho1 != null) dataEcho1.Clear();
            if (dataEcho2 != null) dataEcho2.Clear();
            if (dataSnrP != null) dataSnrP.Clear();
            if (dataSnrS != null) dataSnrS.Clear();
            if (dataExtinc532 != null) dataExtinc532.Clear();
            if (dataReflectExtion532 != null) dataReflectExtion532.Clear();
            if (dataPmConcentration != null) dataPmConcentration.Clear();
            if (dataPm25Concentration != null) dataPm25Concentration.Clear();
            if (dataDepol != null) dataDepol.Clear();
            //if (dataGradient != null) dataGradient.Clear();
            if (dataVisibilities != null) dataVisibilities.Clear();
            if (datachopbl != null) datachopbl.Clear();
            if (dataAOD != null) dataAOD.Clear();
            if (dataSpatialResolution != null) dataSpatialResolution.Clear();
            if (dataVisibility != null) dataVisibility.Clear();
            if (CloudBase != null) CloudBase.Clear();
            if (CloudPeak != null) CloudPeak.Clear();
            if (CloudTop != null) CloudTop.Clear();
            if (H_Angles != null) H_Angles.Clear();
            if (V_Angles != null) V_Angles.Clear();
            if (PBL != null) PBL.Clear();
            if (Feature != null) Feature.Clear();
            if (GPS_Points != null) GPS_Points.Clear();
            if (FileDates != null) FileDates.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        //public void ClearCache()
        //{
        //    Clear();
        //    //Dispose();
        //    GC.Collect();
        //    GC.WaitForPendingFinalizers();
        //}
        protected void BuildCorrectFile(string FileName)
        {
            int[] array = new int[2001];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = 1;
            }
            string correctString = string.Join(",", array);
            File.WriteAllText(FileName, correctString);
        }

        #region 平滑算法
        /// <summary>
        /// 中值滤波数据平滑
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        protected Dictionary<DateTime, List<T>> SmoothData<T>(Dictionary<DateTime, List<T>> data)
        {
            Dictionary<DateTime, List<T>> datanew = new Dictionary<DateTime, List<T>>();
            int dataLength = data.First().Value.Count;
            T[,] hdata = new T[data.Count + 3, dataLength];
            int j = 0;
            foreach (DateTime time in data.Keys)
            {
                int count = Math.Min(dataLength, data[time].Count);
                for (int i = 0; i < count; i++)
                {
                    hdata[j, i] = data[time][i];
                }
                j++;
            }
            //将最后1条数据复制排到后面（3次）实现最后一条数据平滑效果
            for (int k = 0; k < 3; k++)
            {
                for (int i = 0; i < data.Last().Value.Count; i++)
                {
                    hdata[j, i] = data.Last().Value[i];
                }
                j++;
            }
            j = 0;
            MedianFilter(hdata, data.Count+3, dataLength, 3, 3, 1, 1);
            foreach (DateTime time in data.Keys)
            {
                List<T> dataY = new List<T>();
                int count = Math.Min(dataLength, data[time].Count);
                for (int i = 0; i < count; i++)
                {
                    dataY.Add(hdata[j, i]);
                }
                datanew.Add(time, dataY);
                j++;
            }

            return datanew;
        }
        private void MedianFilter<T>(T[,] pTo, int count, int height, int nFilterH, int nFilterW, int nFilterMY, int nFilterMX)
        {
            // pTo = new float[count,2048]; //初始化目标图像

            int i, j, k, l;

            int nHeight = height;
            int nWidth = count;

            T nGray;

            double[] pAryGray; //邻域像素数组
            pAryGray = new double[nFilterH * nFilterW];

            // 逐行扫描图像，进行中值滤波	
            for (i = nFilterMY; i < nHeight - nFilterH + nFilterMY + 1; i++)// 行(除去边缘几行)
            {
                for (j = nFilterMX; j < nWidth - nFilterW + nFilterMX + 1; j++)// 列(除去边缘几列)
                {
                    // 读取滤波器数组
                    for (k = 0; k < nFilterH; k++)
                    {
                        for (l = 0; l < nFilterW; l++)
                        {
                            //原图像第i + k - nFilterMY行，第j + l - nFilterMX列的像素值
                            nGray = pTo[j + l - nFilterMX, i + k - nFilterMY];
                             double v=(double)Convert.ChangeType(nGray, typeof(double));
                            // 保存象素值
                            pAryGray[k * nFilterW + l] = v;
                        }//l
                    }//k
                    if (!pAryGray.Contains(double.NaN))
                    {
                        double v2 = GetMedianValue(pAryGray, nFilterH * nFilterW);
                        nGray = (T)Convert.ChangeType(v2, typeof(T)); //通过排序获取中值

                        pTo[j, i] = nGray; //以中值作为响应	
                    }		
                }//j
            }//i
        }
        private double GetMedianValue(double[] pAryGray, int nFilterLen)
        {
            int i, j;
            double nMedianValue;
            int nTemp; //中间变量
            double sum;
            sum = 0;
            //排序
            /*for (j=0; j < nFilterLen - 1; j++)
            {
                for (i=0; i < nFilterLen - j - 1; i++)
                {
                    if (pAryGray[i] > pAryGray[i + 1])
                    {
                        // 交换位置
                        nTemp = pAryGray[i];
                        pAryGray[i] = pAryGray[i + 1];
                        pAryGray[i + 1] = nTemp;
                    }//if
			
                }//for i
            }//for j
	
            // 计算中值
            if ((nFilterLen & 1) > 0)
            {
                // 数组有奇数个元素，返回中间一个元素
                nMedianValue = pAryGray[(nFilterLen + 1) / 2];
		
            }
            else
            {
                // 数组有偶数个元素，返回中间两个元素平均值
                nMedianValue = (pAryGray[nFilterLen / 2] + pAryGray[nFilterLen / 2 + 1]) / 2;
		
            }
            */
            //for (j = 0; j < nFilterLen - 1; j++)
            //{
            //    sum = sum + pAryGray[j];
            //}
            //nMedianValue = sum / 9;
            #region 使用高斯分布的方法赋予权重 ［1 2 1 2 3 2 1 2 1］/15
            sum = (double)pAryGray[0] + (double)pAryGray[1] * 2 + (double)pAryGray[2] + (double)pAryGray[3] * 2 + (double)pAryGray[4] * 3 + (double)pAryGray[5] * 2 + (double)pAryGray[6] * 1 + (double)pAryGray[7] * 2 + (double)pAryGray[8];
            nMedianValue = sum / 15;
            #endregion
            // 返回中值
            return nMedianValue;
        }

        #endregion

        

        /// <summary>
        /// 解析数据产品
        /// </summary>
        public virtual void DataAnalsisProduct(Dictionary<DateTime, long[]> origional0, Dictionary<DateTime, long[]> origional1, Dictionary<DateTime, long[]> origional2)
        {

        }

        /// <summary>
        /// 解析数据产品
        /// </summary>
        public virtual void DataAnalsisOrigional(string[] fileNames)
        {

        }

        public virtual void SetOverlap(double[] overlap)
        { 
        
        }

    }
    public class AlgrithmAttribute : Attribute
    {
        public AlgrithmAttribute(object type)
        {
            theType = type;
        }

        // Keep a variable internally ...
        protected object theType;

        // .. and show a copy to the outside world.
        public object Type
        {
            get { return theType; }
            set { theType = value; }
        }
    }
}
