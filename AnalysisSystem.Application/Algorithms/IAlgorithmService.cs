using Abp.Domain.Services;
using AlgorithmEx;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Algorithms
{
    // Domain/Interfaces/IAlgorithmService.cs
    public interface IAlgorithmService<T> : IDomainService
    {
        /// <summary>
        /// 解析单个雷达数据文件
        /// </summary>
        Task<T> AnalyzeFileAsync(string filePath);

        /// <summary>
        /// 批量解析雷达数据文件
        /// </summary>
        Task<T> AnalyzeFilesAsync(List<string> filePaths);


        Task SaveAsAlgorithm(T processedDatas);

        Task<string> GetAlgorithmParamatersString();

        Task<bool> UpdateAlgorithmParamaters(string paramatersString);

        /// <summary>
        /// 监控目录并自动解析新文件
        /// </summary>
        //Task StartDirectoryMonitoringAsync(string directoryPath, string algorithmType);

        /// <summary>
        /// 获取算法信息
        /// </summary>
        //AlgorithmInfo GetAlgorithmInfo(string algorithmType);
    }

    // Domain/Models/AlgorithmResult.cs
   
}
