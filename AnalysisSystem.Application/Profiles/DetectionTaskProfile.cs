using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.ValueObjects;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Profiles
{
    public class DetectionTaskProfile : Profile
    {
        public DetectionTaskProfile()
        {
            
            // DetectionTask 到 DetectionTaskDto 的映射
            CreateMap<DetectionTask, DetectionTaskDto>()
                .ForMember(dest => dest.ProcessId,
                          opt => opt.MapFrom(src => src.ProcessId))
                .ForMember(dest => dest.DetectMode,
                          opt => opt.MapFrom(src => src.DetectMode))
                .ForMember(dest => dest.StartTime,
                          opt => opt.MapFrom(src => src.StartTime))
                .ForMember(dest => dest.EndTime,
                          opt => opt.MapFrom(src => src.EndTime))
                .ForMember(dest => dest.FullAngle,
                          opt => opt.MapFrom(src => src.FullAngle))
                .ForMember(dest => dest.Remark,
                          opt => opt.MapFrom(src => src.Remark));

            // ProcessedData 到 ProcessedDataDto 的映射
            CreateMap<ProcessedData, ProcessedDataDto>()
                         //.ForMember(dest => dest.ProcessID,
                         // opt => opt.MapFrom(src => src.))
                         .ForMember(dest => dest.DataProduct,
                          opt => opt.MapFrom(src => src.Content))
                         
                .ForMember(dest => dest.DetectTime,
                          opt => opt.MapFrom(src => src.DetectTime));

            // StillData 到 StillDataDto 的映射
            CreateMap<StillData, StillDataDto>()
                .ForMember(dest => dest.DetectTime,
                          opt => opt.MapFrom(src => src.DetectTime))
                .ForMember(dest => dest.LidarCode,
                          opt => opt.MapFrom(src => src.LidarCode))
             .ForMember(dest => dest.Content,
                          opt => opt.MapFrom(src => src.Content));
            // DataProduct 到 DataProductDto 的映射
            //CreateMap<DataProduct, DataProductDto>();
            CreateMap<DetectionTask, DetectionTaskDtoBase>();

            // WindyDetectionTask 到 WindyDetectionTaskDto 的映射
            //CreateMap<WindyDetectionTask, WindyDetectionTaskDto>()
            //    .ForMember(dest => dest.ProcessId,
            //              opt => opt.MapFrom(src => src.ProcessId))
            //    .ForMember(dest => dest.DetectMode,
            //              opt => opt.MapFrom(src => src.DetectMode))
            //    .ForMember(dest => dest.StartTime,
            //              opt => opt.MapFrom(src => src.StartTime))
            //    .ForMember(dest => dest.EndTime,
            //              opt => opt.MapFrom(src => src.EndTime))
            //    .ForMember(dest => dest.StartAngle,
            //              opt => opt.MapFrom(src => src.StartAngle))
            //    .ForMember(dest => dest.EndAngle,
            //              opt => opt.MapFrom(src => src.EndAngle))
            //    .ForMember(dest => dest.StepAngle,
            //              opt => opt.MapFrom(src => src.StepAngle))
            //    .ForMember(dest => dest.Remark,
            //              opt => opt.MapFrom(src => src.Remark));

            //// WindyRawData 到 WindyRawDataDto 的映射
            //CreateMap<WindyRawData, WindyRawDataDto>();
        }
    }
}

