//using AlgorithmEx.Model;
using AnalysisSystem.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp;
using AlgorithmEx;
using AnalysisSystem.Domain.Aggregates;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;
using System.Security.Cryptography;

namespace AnalysisSystem.Application.Services
{
    public class DataParseDomainService : DomainService, IDataParseDomainService
    {
        //private AlgorithmBase algorithm;
        //public DataParseDomainService(AlgorithmBase algorithmbase)
        //{
        //    algorithm = algorithmbase;
        //}
        //public Task<AlgorithmBase> ParseRawData2TaskAsync(string[] rawData)
        //{
        //    try
        //    {
        //        algorithm.ClearCache();
        //        algorithm.AsyncAnalysis(rawData);
        //        return Task.FromResult(algorithm);
        //    }
        //    catch (Exception)
        //    {

        //        return null;
        //    }
        //}

        //public Task<DataProduct[]> ParseRawDataAsync(string[] rawData)
        //{
        //    //algorithm.AsyncAnalysis(rawData);
        //    //DataProduct[] dataProducts = new DataProduct[algorithm.FileDates.Count];
        //    //for (int i = 0; i < algorithm.FileDates.Count; i++)
        //    //{
        //    //    dataProducts[i] = new DataProduct()
        //    //    {

        //    //    };
        //    //}
        //    return null;
        //}

        //public async Task<RawDataFile> ReadRawDataFileAsync(string filePath)
        //{
        //    try
        //    {
        //        if (!File.Exists(filePath))
        //            throw new FileNotFoundException($"数据文件不存在: {filePath}");

        //        var fileInfo = new FileInfo(filePath);
        //        var fileContent = await File.ReadAllTextAsync(filePath);
        //        var fileFormat = await DetectFileFormatAsync(filePath);

        //        return new RawDataFile(
        //            Path.GetFileName(filePath),
        //            filePath,
        //            fileContent,
        //            fileFormat,
        //            fileInfo.Length,
        //            fileInfo.CreationTime,
        //            fileInfo.LastWriteTime
        //        );
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.LogError(ex, "读取原始数据文件失败: {FilePath}", filePath);
        //        throw new BusinessException("ReadRawDataFileFailed")
        //            .WithData("FilePath", filePath)
        //            .WithData("ErrorMessage", ex.Message);
        //    }
        //}

        //private Task<string> DetectFileFormatAsync(string rawdata)
        //{ 
        //    return Task.FromResult("MPL");
        //}


    }
}
