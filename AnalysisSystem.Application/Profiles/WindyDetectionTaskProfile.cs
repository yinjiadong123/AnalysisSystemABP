using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Profiles
{
    public class WindyDetectionTaskProfile : Profile
    {
        public WindyDetectionTaskProfile()
        {
            CreateMap<WindyDetectionTask, WindyDetectionTaskDto>()
                    .ForMember(dest => dest.ProcessId,
                              opt => opt.MapFrom(src => src.ProcessId))
                    .ForMember(dest => dest.DetectMode,
                              opt => opt.MapFrom(src => src.DetectMode))
                    .ForMember(dest => dest.StartTime,
                              opt => opt.MapFrom(src => src.StartTime))
                    .ForMember(dest => dest.EndTime,
                              opt => opt.MapFrom(src => src.EndTime))
                    .ForMember(dest => dest.StartAngle,
                              opt => opt.MapFrom(src => src.StartAngle))
                    .ForMember(dest => dest.EndAngle,
                              opt => opt.MapFrom(src => src.EndAngle))
                    .ForMember(dest => dest.StepAngle,
                              opt => opt.MapFrom(src => src.StepAngle))
                    .ForMember(dest => dest.Remark,
                              opt => opt.MapFrom(src => src.Remark))
                    // HorizontalSpeed 等字段由服务层在 AutoMapper 映射之后手动填充，
                    // 此处显式忽略，避免 validate:true 校验“未映射目标成员”报错
                    .ForMember(dest => dest.HorizontalSpeed, opt => opt.Ignore())
                    .ForMember(dest => dest.HorizontalDirection, opt => opt.Ignore())
                    .ForMember(dest => dest.PpiGridSizeX, opt => opt.Ignore())
                    .ForMember(dest => dest.PpiGridSizeY, opt => opt.Ignore())
                    .ForMember(dest => dest.PpiGridXResolution, opt => opt.Ignore())
                    .ForMember(dest => dest.PpiGridYResolution, opt => opt.Ignore())
                    .ForMember(dest => dest.PpiScanTime, opt => opt.Ignore())
                    // 垂直伪彩图时间序列（服务层在映射后从抽稀的产品文件手动填充）
                    .ForMember(dest => dest.HorizontalSpeedSeries, opt => opt.Ignore())
                    .ForMember(dest => dest.HorizontalDirectionSeries, opt => opt.Ignore())
                    .ForMember(dest => dest.HeightLevels, opt => opt.Ignore())
                    .ForMember(dest => dest.AerosolHeightLevels, opt => opt.Ignore())
                    .ForMember(dest => dest.ExtinctionSeries, opt => opt.Ignore())
                    .ForMember(dest => dest.BackscatterSeries, opt => opt.Ignore())
                    .ForMember(dest => dest.Pm10Series, opt => opt.Ignore())
                    .ForMember(dest => dest.Pm25Series, opt => opt.Ignore())
                    .ForMember(dest => dest.VisibilitySeries, opt => opt.Ignore())
                    .ForMember(dest => dest.AerosolCalculationWarning, opt => opt.Ignore())
                    .ForMember(dest => dest.VerticalSpeed, opt => opt.Ignore())
                    .ForMember(dest => dest.SpectralData, opt => opt.Ignore())
                    .ForMember(dest => dest.RadialSpeed, opt => opt.Ignore())
                    .ForMember(dest => dest.CNR, opt => opt.Ignore())
                    .ForMember(dest => dest.Bandwidth, opt => opt.Ignore())
                    .ForMember(dest => dest.HWind_Intensity, opt => opt.Ignore())
                    .ForMember(dest => dest.HWind_Shear, opt => opt.Ignore())
                    .ForMember(dest => dest.WindCalculationWarning, opt => opt.Ignore())
                    .ForMember(dest => dest.H_Angles, opt => opt.Ignore())
                    .ForMember(dest => dest.V_Angles, opt => opt.Ignore());

            CreateMap<WindyDetectionTask, DetectionTaskDtoBase>();
            CreateMap<WindyRawData, WindyRawDataDto>()
                // product_data 在 AutoMapper 映射之后由服务层手动解析填充，
                // 此处显式忽略，避免 validate:true 校验“未映射目标成员”报错
                .ForMember(dest => dest.product_data, opt => opt.Ignore());
            CreateMap<WindyDeviceStatus, WindyDeviceStatusDto>();
        }

    }
}
