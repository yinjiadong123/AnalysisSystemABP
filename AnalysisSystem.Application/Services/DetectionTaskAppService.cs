using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Volo.Abp.EventBus;
using AlgorithmEx;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.EventHandlers;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Events;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.EventBus.Local;
using System.Diagnostics;
using Abp.Logging;

namespace AnalysisSystem.Application.Services
{
    [RadarType(LIDARTYPE.AGHJ)]
    [RadarType(LIDARTYPE.HPL)]
    [RadarType(LIDARTYPE.MPL)]
    [RadarType(LIDARTYPE.O3)]
    [RadarType(LIDARTYPE.O3_2)]
    [RadarType(LIDARTYPE.VIS)]
    [RadarType(LIDARTYPE.Flux)]
    [RadarType(LIDARTYPE.Multi)]
    public class DetectionTaskAppService : DetectionTaskAppServiceBase<DetectionTask, DetectionTaskDto>, IAerosolDetectionTaskAppService
    {

        private readonly IAlgorithmService<DetectionTask> _algorithm;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILocalEventBus _eventBus;
        private readonly IMapper _mapper;
        private readonly ILogger<DetectionTaskAppService> _logger;

        public DetectionTaskAppService(
            IDetectionTaskRepository<DetectionTask> detectionTaskRepository,
            IAlgorithmService<DetectionTask> algorithm,
            IServiceProvider serviceProvider,
            ILocalEventBus eventBus,
            ILogger<DetectionTaskAppService> logger,
            IMapper mapper)
            : base(detectionTaskRepository, mapper, logger)
        {
            _algorithm = algorithm;
            _serviceProvider = serviceProvider;
            _eventBus = eventBus;
            _mapper = mapper;
            _logger= logger;
        }

        //private static IMapper CreateMapper()
        //{
        //    var configuration = new MapperConfiguration(cfg =>
        //    {
        //        cfg.CreateMap<ProcessedData, ProcessedDataDto>()
        //                 //.ForMember(dest => dest.ProcessID,
        //                 // opt => opt.MapFrom(src => src.))
        //                 .ForMember(dest => dest.OrigionalA,
        //                  opt => opt.MapFrom(src => src.Content.OrigionalA))
        //                 .ForMember(dest => dest.OrigionalB,
        //                  opt => opt.MapFrom(src => src.Content.OrigionalB))
        //                 .ForMember(dest => dest.OrigionalC,
        //                  opt => opt.MapFrom(src => src.Content.OrigionalC))
        //                 .ForMember(dest => dest.ChAPRR,
        //                  opt => opt.MapFrom(src => src.Content.ChAPRR))
        //                 .ForMember(dest => dest.OrigionalA,
        //                  opt => opt.MapFrom(src => src.Content.OrigionalA))
        //                 .ForMember(dest => dest.ChBPRR,
        //                  opt => opt.MapFrom(src => src.Content.ChBPRR))
        //                 .ForMember(dest => dest.ChCPRR,
        //                  opt => opt.MapFrom(src => src.Content.ChCPRR))
        //                 .ForMember(dest => dest.CO3,
        //                  opt => opt.MapFrom(src => src.Content.CO3))
        //                 .ForMember(dest => dest.ExtinO3,
        //                  opt => opt.MapFrom(src => src.Content.ExtinO3))
        //                 .ForMember(dest => dest.Extin532,
        //                  opt => opt.MapFrom(src => src.Content.Extin532))
        //                 .ForMember(dest => dest.Extin355,
        //                  opt => opt.MapFrom(src => src.Content.Extin355))
        //                 .ForMember(dest => dest.ChASNR,
        //                  opt => opt.MapFrom(src => src.Content.ChASNR))
        //                 .ForMember(dest => dest.ChBSNR,
        //                  opt => opt.MapFrom(src => src.Content.ChBSNR))
        //                 .ForMember(dest => dest.Depol,
        //                  opt => opt.MapFrom(src => src.Content.Depol))
        //                 .ForMember(dest => dest.PM10,
        //                  opt => opt.MapFrom(src => src.Content.PM10))
        //                 .ForMember(dest => dest.PM2dot5,
        //                  opt => opt.MapFrom(src => src.Content.PM2dot5))
        //                 .ForMember(dest => dest.PBL,
        //                  opt => opt.MapFrom(src => src.Content.PBL))
        //                 .ForMember(dest => dest.Visibility,
        //                  opt => opt.MapFrom(src => src.Content.Visibility))
        //                  .ForMember(dest => dest.AOD,
        //                  opt => opt.MapFrom(src => src.Content.AOD))
        //                   .ForMember(dest => dest.CloudBase,
        //                  opt => opt.MapFrom(src => src.Content.CloudBase))
        //                    .ForMember(dest => dest.CloudTop,
        //                  opt => opt.MapFrom(src => src.Content.CloudTop))
        //                     .ForMember(dest => dest.CloudPeak,
        //                  opt => opt.MapFrom(src => src.Content.CloudPeak))
        //                      .ForMember(dest => dest.Visibilities,
        //                  opt => opt.MapFrom(src => src.Content.Visibilities))
        //                       .ForMember(dest => dest.Feature,
        //                  opt => opt.MapFrom(src => src.Content.Feature))
        //                        .ForMember(dest => dest.NorthAngle,
        //                  opt => opt.MapFrom(src => src.Content.NorthAngle))
        //                         .ForMember(dest => dest.Hangle,
        //                  opt => opt.MapFrom(src => src.Content.Hangle))
        //                          .ForMember(dest => dest.Vangle,
        //                  opt => opt.MapFrom(src => src.Content.Vangle))
        //                                  .ForMember(dest => dest.Longitude,
        //                  opt => opt.MapFrom(src => src.Content.Longitude))
        //                                          .ForMember(dest => dest.Latitude,
        //                  opt => opt.MapFrom(src => src.Content.Latitude))
        //                                                  .ForMember(dest => dest.Altitude,
        //                  opt => opt.MapFrom(src => src.Content.Altitude))
        //        .ForMember(dest => dest.DetectTime,
        //                  opt => opt.MapFrom(src => src.DetectTime));
        //        cfg.CreateMap<StillData, StillDataDto>();
        //        cfg.CreateMap<DetectionTask, DetectionTaskDto>();
        //        cfg.CreateMap<DetectionTask, DetectionTaskDtoBase>();
        //    });
        //    return configuration.CreateMapper();
        //}

        public async Task<ListResultDto<DetectionTaskDtoBase>> AnalysisAndSaveFilesAsync(List<string> files)
        {

            var groups = files.GroupBy(f => Path.GetDirectoryName(f));
            var dtos = new List<DetectionTaskDtoBase>();

            foreach (var group in groups)
            {
                try
                {
                    var task = await _algorithm.AnalyzeFilesAsync(group.Select(o => o).ToList());
                    var taskInsertResult = await _detectionTaskRepository.InsertAsync(task, true);
                    var detectionTaskDto = _mapper.Map<DetectionTaskDto>(task);
                    dtos.Add(detectionTaskDto);
                }
                catch(Exception e)
                {
                    _logger.LogError($"������{group.FirstOrDefault()?.ToString()}������{e.Message}");
                }
            }
            return new ListResultDto<DetectionTaskDtoBase>(dtos);

        }

        public async Task<DetectionTask> GetByTaskIdAsync(string processId, SCAN_MODE sCAN_MODE, DateTime? startTime = null, DateTime? endTime = null)
        {
            DetectionTask task = await _detectionTaskRepository.GetAsync(processId, true);
            return task;
        }

        public override async Task<DetectionTaskDtoBase> GetTaskDataByTaskIdAsync(
            string taskId,
            DateTime? startTime = null,
            DateTime? endTime = null,
            bool includeProcessedDatas = false)
        {
            try
            {
                var task = await _detectionTaskRepository.GetAsync(taskId, includeProcessedDatas);

                if (task == null)
                {
                    return null;
                }

                var detectionTaskDto = _mapper.Map<DetectionTaskDto>(task);
                return detectionTaskDto;
            }
            catch (Exception e)
            {

                throw;
            }
        }



    }
}
