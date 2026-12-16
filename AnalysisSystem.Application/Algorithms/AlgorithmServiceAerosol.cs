using AlgorithmEx;
using AlgorithmEx.Algorithm;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Algorithms
{
    public class AlgorithmServiceAerosol : IAlgorithmService<DetectionTask>
    {
        private readonly Lazy<AlgorithmBase> _algorithm;

        public AlgorithmServiceAerosol(IConfigurationService configurationService, ILogger<AlgorithmServiceAerosol> logger)
        {
            // 延迟初始化：仅在真正处理数据时按当前雷达类型创建算法实例。
            // 避免 Windy 等不具备 AlgorithmBase 实现的类型（其算法为静态类，走 AlgorithmServiceWindy）
            // 在服务构造阶段触发 AlgorithmFactoryRegistry.Create 解析失败。
            _algorithm = new Lazy<AlgorithmBase>(() =>
            {
                var radarType = configurationService.GetRadarType();
                var alg = AlgorithmFactoryRegistry.Create(radarType);
                alg.LidarType = radarType;
                return alg;
            });
        }

        private AlgorithmBase algorithm => _algorithm.Value;

        public async Task<DetectionTask> AnalyzeFileAsync(string filePath)
        {
            return await AnalyzeFilesAsync(new List<string> { filePath });
        }

        public async Task<DetectionTask> AnalyzeFilesAsync(List<string> filePaths)
        {
            algorithm.ClearCache();
            algorithm.DataAnalsis(filePaths.ToArray());
            var task=await SaveAsProcessedDataList(algorithm);
            return task;
        }

        public Task<DetectionTask> AnalyzeFilesTaskAsync(List<string> filePaths)
        {
            algorithm.ClearCache();
            algorithm.AsyncAnalysis(filePaths.ToArray());

            throw new NotImplementedException();
        }

        public Task<string> GetAlgorithmParamatersString()
        {
            return Task.FromResult( algorithm.GetParamater());
        }

        public Task SaveAsAlgorithm(DetectionTask detectionTask)
        {
            algorithm.PROCESSID = detectionTask?.ProcessId;
            algorithm.ScanModel = (SCAN_MODE) Enum.Parse(typeof(SCAN_MODE), detectionTask?.DetectMode);
            var processedDatas = detectionTask.ProcessedDatas?.ToList();
            if (processedDatas != null)
            {
                PropertyInfo[] Properties = algorithm.GetType().GetProperties();
                for (int i = 0; i < processedDatas.Count; i++)
                {
                    DateTime dateTime = processedDatas[i].DetectTime;
                    foreach (PropertyInfo propertyInfo in Properties)
                    {
                        var dataProc = processedDatas[i].GetType().GetProperties().FirstOrDefault(p => p.ToString() == propertyInfo.ToString());
                        var dataItem = dataProc.GetValue(dataProc);
                        if (dataProc != null && dataItem != null)
                        {

                            if (propertyInfo.GetValue(propertyInfo) is Dictionary<DateTime, List<float>>)
                            {
                                var dicData = propertyInfo.GetValue(propertyInfo) as Dictionary<DateTime, List<float>>;
                                dicData.Add(dateTime, dataItem.ToString().Split(',').
                                    Select(o => Convert.ToSingle(o)).ToList());

                            }
                            else if (propertyInfo.GetValue(propertyInfo) is Dictionary<DateTime, float>)
                            {
                                var dicData = propertyInfo.GetValue(propertyInfo) as Dictionary<DateTime, float>;
                                dicData.Add(dateTime, Convert.ToSingle(dataItem.ToString()));
                            }
                        }
                    }
                }
                
            }
            return Task.FromResult(algorithm);
        }

        public Task<bool> UpdateAlgorithmParamaters(string paramatersString)
        {
           return Task.FromResult( algorithm.UpdateParamater(paramatersString));
        }

        private Task<DetectionTask> SaveAsProcessedDataList(AlgorithmBase algorithm)
        {
            return Task.Run(() =>
            {
                
                List<ProcessedData> ProcessedDatas = new List<ProcessedData>();
                List<StillData> stillDatas = new List<StillData>();
                try
                {
                    PropertyInfo[] Properties = algorithm.GetType().GetProperties().Where(p => p.GetCustomAttribute(typeof(AlgrithmAttribute)) is AlgrithmAttribute).ToArray();
                    var timeProperty = algorithm.GetType().GetProperties().FirstOrDefault(p => p.Name == "FileDates");
                    var filedates = timeProperty?.GetValue(algorithm);
                    
                    if (filedates is List<DateTime>)
                    {
                        var filedatesList = filedates as List<DateTime>;

                        for (int i = 0; i < filedatesList.Count; i++)
                        {
                            DataProduct productData = new DataProduct();
                            productData.Hangle = algorithm.H_Angles.ContainsKey(filedatesList[i])? algorithm.H_Angles[filedatesList[i]]:0;
                            productData.Vangle = algorithm.V_Angles.ContainsKey(filedatesList[i]) ? algorithm.V_Angles[filedatesList[i]]:0;
                            productData.Longitude= algorithm.GPS_Points.ContainsKey(filedatesList[i]) ? algorithm.GPS_Points[filedatesList[i]].X:0;
                            productData.Latitude = algorithm.GPS_Points.ContainsKey(filedatesList[i]) ? algorithm.GPS_Points[filedatesList[i]].Y:0;
                            productData.HeightInterval = algorithm.HeightInverval;
                            foreach (PropertyInfo propertyInfo in Properties)
                            {

                                var dataItem = propertyInfo.GetValue(algorithm);
                                var attr = propertyInfo.GetCustomAttribute(typeof(AlgrithmAttribute)) as AlgrithmAttribute;
                                var dtoProperty = productData.GetType().GetProperty(attr.Type.ToString());
                                if (dataItem != null && dtoProperty != null)
                                {
                                    if (dataItem is Dictionary<DateTime, List<long>>)
                                    {
                                        var dicData = dataItem as Dictionary<DateTime, List<long>>;
                                        if (dicData.ContainsKey(filedatesList[i]))
                                            dtoProperty.SetValue(productData, string.Join(",", dicData[filedatesList[i]]));

                                    }
                                    else if (dataItem is Dictionary<DateTime, List<float>>)
                                    {
                                        var dicData = dataItem as Dictionary<DateTime, List<float>>;
                                        if (dicData.ContainsKey(filedatesList[i]))
                                            dtoProperty.SetValue(productData, string.Join(",", dicData[filedatesList[i]]));

                                    }
                                    else if (dataItem is Dictionary<DateTime, float>)
                                    {
                                        var dicData = propertyInfo.GetValue(algorithm) as Dictionary<DateTime, float>;
                                        if (dicData.ContainsKey(filedatesList[i]))
                                            dtoProperty.SetValue(productData, dicData[filedatesList[i]]);
                                    }
                                }
                            }
                            if (algorithm.ScanModel == SCAN_MODE.STILL)
                            {
                                stillDatas.Add(new StillData(filedatesList[i], productData));
                            }
                            else
                            {
                                ProcessedDatas.Add(new ProcessedData(algorithm.PROCESSID, filedatesList[i], productData));
                            }
                               
                            //ProcessedDatas.Add(new ProcessedData(algorithm.PROCESSID, filedatesList[i]));
                        }
                    }
                    DetectionTask detectionTask = new DetectionTask(algorithm.PROCESSID, algorithm.ScanModel.ToString(), algorithm.FullAngle, algorithm.FileDates.Min(), algorithm.FileDates.Max(), ProcessedDatas, stillDatas);
                    return detectionTask;
                }
                catch (Exception e)
                {
                    return  new DetectionTask(algorithm.PROCESSID, algorithm.ScanModel.ToString(), algorithm.FullAngle, algorithm.FileDates.Min(), algorithm.FileDates.Max(),null);
                    //throw;
                }
            });

        }
    }
}
