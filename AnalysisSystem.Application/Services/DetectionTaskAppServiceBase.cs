using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace AnalysisSystem.Application.Services
{
    public abstract class DetectionTaskAppServiceBase<T, TDto> : ApplicationService,  IDetectionTaskAppService
        where T : class, IEntity<string>
        where TDto : class
    {
        protected readonly IDetectionTaskRepository<T> _detectionTaskRepository;
        protected readonly IMapper _mapper;
        protected readonly ILogger<DetectionTaskAppServiceBase<T, TDto>> _logger;

        protected DetectionTaskAppServiceBase(
            IDetectionTaskRepository<T> detectionTaskRepository,
            IMapper mapper,
            ILogger<DetectionTaskAppServiceBase<T, TDto>> logger)
        {
            _detectionTaskRepository = detectionTaskRepository;
            _mapper = mapper;
            _logger = logger;
        }


        public Task<ListResultDto<DetectionTaskDtoBase>> AnalysisAndSaveFilesAsync(List<string> files)
        {
            throw new NotImplementedException();
        }

        //public virtual async Task<ListResultDto<TDto>> GetListAsync(
        //    DateTime? startTime = null,
        //    DateTime? endTime = null,
        //    bool includeProcessedDatas = false)
        //{
        //    var tasks = await _detectionTaskRepository.GetListAsync(
        //        startTime ?? DateTime.MinValue,
        //        endTime ?? DateTime.MaxValue,
        //        includeProcessedDatas);

        //    var dtos = _mapper.Map<List<TDto>>(tasks);

        //    return new ListResultDto<TDto>(dtos);
        //}

        //public virtual async Task<ListResultDto<TDto>> GetByDeviceAsync(
        //    string deviceCode,
        //    DateTime? startTime = null,
        //    DateTime? endTime = null)
        //{
        //    var tasks = await _detectionTaskRepository.GetListAsync(
        //        startTime ?? DateTime.MinValue,
        //        endTime ?? DateTime.MaxValue,
        //        false);

        //    var dtos = _mapper.Map<List<TDto>>(tasks);

        //    return new ListResultDto<TDto>(dtos);
        //}

        public async Task<ListResultDto<DetectionTaskDtoBase>> GetListAsync(DateTime? startTime = null, DateTime? endTime = null, bool includeProcessedDatas = false)
        {
            try
            {
                var tasks = await _detectionTaskRepository.GetListAsync(
                       startTime ?? DateTime.MinValue,
                       endTime ?? DateTime.MaxValue,
                       includeProcessedDatas);

                var dtos = _mapper.Map<List<DetectionTaskDtoBase>>(tasks);

                return new ListResultDto<DetectionTaskDtoBase>(dtos);
            }
            catch (Exception e)
            {
                _logger.LogError($"查询任务{startTime}-{endTime}失败：原因{e.Message}");
                throw;
            }
        }

        public abstract  Task<DetectionTaskDtoBase> GetTaskDataByTaskIdAsync(string taskId, DateTime? startTime = null, DateTime? endTime = null, bool includeProcessedDatas = false);
        //{
        //    throw new NotImplementedException();
        //}
    }
}
