using Abp.Logging;
using AlgorithmEx;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Models;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Application.Tools;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindyDataStandardFormatLib;

namespace AnalysisSystem.Application.Algorithms
{
    public class AlgorithmServiceWindy : IAlgorithmService<WindyDetectionTask>
    {
        private readonly ILogger<AlgorithmServiceWindy> _logger;
        private readonly IConfigurationService _configuration;
        private readonly IDetectionTaskRepository<WindyDeviceStatus> _windyDeviceStatusRepository;
        public AppSettings AppConfig
        {
            get
            {
                lock (this)
                {
                    if (appSettings == null)
                        appSettings = _configuration.GetAppSettingsAsync().Result;
                    return appSettings;
                }

            }
        }
        private AppSettings appSettings;
        public AlgorithmServiceWindy(
            ILogger<AlgorithmServiceWindy> logger, 
            IConfigurationService configuration,
            IDetectionTaskRepository<WindyDeviceStatus> windyDeviceStatusRepository)
        {
            _logger = logger;
            _configuration = configuration;
            _windyDeviceStatusRepository = windyDeviceStatusRepository;
        }

        public async Task<WindyDetectionTask> AnalyzeFileAsync(string filePath)
        {
            var type = (Enum.GetValues(typeof(FileType))).OfType<FileType>()
                .FirstOrDefault(o => Path.GetFileName(filePath).Contains(o.ToString()));
            return await AnalysisFilesLessAcc(type, filePath);
        }

        public async Task<WindyDetectionTask> AnalyzeFilesAsync(List<string> filePaths)
        {
            if (filePaths == null || filePaths.Count == 0)
            {
                _logger.LogWarning("文件列表为空");
                return null;
            }

            WindyDetectionTask windyDetectionTask = null;
            for (int i = 0; i < filePaths.Count; i++)
            {
                windyDetectionTask = await AnalyzeFileAsync(filePaths[i]);
            }
            return windyDetectionTask;
        }

        private WindyDetectionTask BaseFileRender(string filename)
        {
            WindyDataFormat dataFormat = new WindyDataFormat();
            bool result = false;
            var data = dataFormat.Read(filename, out result);
            if (result && data != null)
            {
                float angleStart = 0, angleEnd = 0, angleStep = 0;
                if (data.ScanMode == SCAN_MODE.PPI)
                {
                    angleStart = data.RadialDataList.Where(o => o.RadialInfo.IsFirstRadial).FirstOrDefault()?.RadialInfo.Azimuth ?? 0;
                    angleEnd = data.RadialDataList.Where(o => o.RadialInfo.IsLastRadial).FirstOrDefault()?.RadialInfo.Azimuth ?? 0;
                    angleStep = data.RadialDataList.Where(o => o.RadialInfo.IsLastRadial).FirstOrDefault()?.RadialInfo.AngularResolution ?? 0;
                }
                else if (data.ScanMode == SCAN_MODE.RHI)
                {
                    angleStart = data.RadialDataList.Where(o => o.RadialInfo.IsFirstRadial).FirstOrDefault()?.RadialInfo.Elevation ?? 0;
                    angleEnd = data.RadialDataList.Where(o => o.RadialInfo.IsLastRadial).FirstOrDefault()?.RadialInfo.Elevation ?? 0;
                    angleStep = data.RadialDataList.Where(o => o.RadialInfo.IsLastRadial).FirstOrDefault()?.RadialInfo.AngularResolution ?? 0;
                }
                WindyDetectionTask detectOverview = new WindyDetectionTask(
                    data.ProcessId,
                    data.ScanMode.ToString(),
                    data.EndTime,
                    data.EndTime,
                    angleStart,
                    angleEnd,
                    angleStep);
                string parentDirectory = filename.Replace(AppConfig.FilePaths.RawDataDirectory, "");
                WindyRawData windyRawData = new WindyRawData()
                {
                    detect_time = data.EndTime,
                    process_id = data.ProcessId,
                    source_type = 0,
                    data_path = parentDirectory,
                    data_type = (int)data.ProductsType
                };
                detectOverview.WindyRawDatas = new List<WindyRawData> { windyRawData };
                return detectOverview;
            }
            else
            {
                return null;
            }
        }
        private async Task<WindyDeviceStatus> StatusFileRender(string path)
        {
            
            string text =await File.ReadAllTextAsync(path);
            //WindyDeviceStatusDto deviceStatus = Tools.XmlHelper.XMLDeserialize<WindyDeviceStatusDto>(text);

            //deviceStatus.FileName = path.Split('\\').Last();
            //deviceStatus.LidarCode = deviceStatus.FileName.Split('_')[8];
            //deviceStatus.CreateTime = DateTime.ParseExact(deviceStatus.FileName.Split('_')[4], "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            WindyDeviceStatus windydeviceStatus = new WindyDeviceStatus
            {
                FileName = path.Split('\\').Last(),
                CreateTime = DateTime.ParseExact(path.Split('\\').Last().Split('_')[4], "yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                LidarCode = path.Split('\\').Last().Split('_')[8],
                StatusInfo = ZipHelper.GZipCompress(Tools.XmlHelper.XMLSerialize(Tools.XmlHelper.XMLDeserialize<WindyDeviceStatusRoot>(text))),
                FullName= path
            };
            return windydeviceStatus;
        }
        /// <summary>
        /// 解析L1数据产品文件 ppi、栅格
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private WindyDetectionTask ProductFileRender(string filename)
        {
            WindyDataFormat dataFormat = new WindyDataFormat();
            bool result = false;
            var data = dataFormat.Read(filename, out result);
            if (result && data != null)
            {
                string parentDirectory = filename.Replace(AppConfig.FilePaths.RawDataDirectory, "");// Common.GetRelativePath(AppConfig.FilePaths.RawDataBackupDirectory, filename);
                WindyRawData windyRawData = new WindyRawData()
                {
                    detect_time = data.EndTime,
                    process_id = data.ProcessId,
                    source_type = 0,
                    data_path = parentDirectory,
                    data_type = (int)data.ProductsType
                };
                WindyDetectionTask detectOverview = new WindyDetectionTask(
                    data.ProcessId,
                    data.ScanMode.ToString(),
                    data.EndTime,
                    data.EndTime,
                    0,
                    0,
                    0);
                detectOverview.WindyRawDatas = new List<WindyRawData> { windyRawData };
                return detectOverview;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 解析数据
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="file">文件</param>
        private async Task<WindyDetectionTask> AnalysisFilesLessAcc(FileType type, string file)
        {
            try
            {
                if (FileHelper.WaitOne(file))
                {
                    _logger.LogInformation("AnalysisFilesLessAcc:" + file + "文件被占用！");
                    return null;
                }
                WindyDetectionTask windyDetectionTask = null;
                switch (type)
                {
                    case FileType._B_:
                        windyDetectionTask = BaseFileRender(file);
                        break;
                    case FileType._P_:
                        windyDetectionTask = ProductFileRender(file);
                        break;
                    case FileType.STA:
                        var deviceStatus = await StatusFileRender(file);
                        if (deviceStatus != null)
                        {
                            await _windyDeviceStatusRepository.InsertAsync(deviceStatus, true);
                            _logger.LogInformation("状态文件已入库: {FileName}", deviceStatus.FileName);
                        }
                        break;
                }

               await Task.Delay(100);

                return windyDetectionTask;
            }
            catch (Exception ex)
            {
                Common.PrintErrorMessage(ex, "AnalysisFilesLessAcc:" + file);
                return null;
            }
        }

      
        public Task SaveAsAlgorithm(WindyDetectionTask processedDatas)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetAlgorithmParamatersString()
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAlgorithmParamaters(string paramatersString)
        {
            throw new NotImplementedException();
        }
    }
}
