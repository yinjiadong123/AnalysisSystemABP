using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using AlgorithmEx;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Services
{
    public interface IDetectionTaskAppService
    {
        Task<ListResultDto<DetectionTaskDtoBase>> GetListAsync(
            DateTime? startTime = null,
            DateTime? endTime = null,
            bool includeProcessedDatas = false);

        Task<DetectionTaskDtoBase> GetTaskDataByTaskIdAsync(
            string taskId,
            DateTime? startTime = null,
            DateTime? endTime = null,
            bool includeProcessedDatas = false);

        //Task<ListResultDto<object>> GetByDeviceAsync(
        //    string deviceCode,
        //    DateTime? startTime = null,
        //    DateTime? endTime = null);

        Task<ListResultDto<DetectionTaskDtoBase>> AnalysisAndSaveFilesAsync(List<string> files);
    }
}
