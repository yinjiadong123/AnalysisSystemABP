using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.ValueObjects;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Profiles
{
    public class DataProductProfile : Profile
    {
        public DataProductProfile() {
            CreateMap<DataProduct, DataProductDto>()
                .ForMember(dest => dest.OrigionalA,
                          opt => opt.MapFrom(src => src.OrigionalA))
                         .ForMember(dest => dest.OrigionalB,
                          opt => opt.MapFrom(src => src.OrigionalB))
                         .ForMember(dest => dest.OrigionalC,
                          opt => opt.MapFrom(src => src.OrigionalC))
                         .ForMember(dest => dest.ChAPRR,
                          opt => opt.MapFrom(src => src.ChAPRR))
                         .ForMember(dest => dest.OrigionalA,
                          opt => opt.MapFrom(src => src.OrigionalA))
                         .ForMember(dest => dest.ChBPRR,
                          opt => opt.MapFrom(src => src.ChBPRR))
                         .ForMember(dest => dest.ChCPRR,
                          opt => opt.MapFrom(src => src.ChCPRR))
                         .ForMember(dest => dest.CO3,
                          opt => opt.MapFrom(src => src.CO3))
                         .ForMember(dest => dest.ExtinO3,
                          opt => opt.MapFrom(src => src.ExtinO3))
                         .ForMember(dest => dest.Extin532,
                          opt => opt.MapFrom(src => src.Extin532))
                         .ForMember(dest => dest.Extin355,
                          opt => opt.MapFrom(src => src.Extin355))
                         .ForMember(dest => dest.ChASNR,
                          opt => opt.MapFrom(src => src.ChASNR))
                         .ForMember(dest => dest.ChBSNR,
                          opt => opt.MapFrom(src => src.ChBSNR))
                         .ForMember(dest => dest.Depol,
                          opt => opt.MapFrom(src => src.Depol))
                         .ForMember(dest => dest.PM10,
                          opt => opt.MapFrom(src => src.PM10))
                         .ForMember(dest => dest.PM2dot5,
                          opt => opt.MapFrom(src => src.PM2dot5))
                         .ForMember(dest => dest.PBL,
                          opt => opt.MapFrom(src => src.PBL))
                         .ForMember(dest => dest.Visibility,
                          opt => opt.MapFrom(src => src.Visibility))
                          .ForMember(dest => dest.AOD,
                          opt => opt.MapFrom(src => src.AOD))
                           .ForMember(dest => dest.CloudBase,
                          opt => opt.MapFrom(src => src.CloudBase))
                            .ForMember(dest => dest.CloudTop,
                          opt => opt.MapFrom(src => src.CloudTop))
                             .ForMember(dest => dest.CloudPeak,
                          opt => opt.MapFrom(src => src.CloudPeak))
                              .ForMember(dest => dest.Visibilities,
                          opt => opt.MapFrom(src => src.Visibilities))
                               .ForMember(dest => dest.Feature,
                          opt => opt.MapFrom(src => src.Feature))
                                .ForMember(dest => dest.NorthAngle,
                          opt => opt.MapFrom(src => src.NorthAngle))
                                 .ForMember(dest => dest.Hangle,
                          opt => opt.MapFrom(src => src.Hangle))
                                  .ForMember(dest => dest.Vangle,
                          opt => opt.MapFrom(src => src.Vangle))
                                          .ForMember(dest => dest.Longitude,
                          opt => opt.MapFrom(src => src.Longitude))
                                                  .ForMember(dest => dest.Latitude,
                          opt => opt.MapFrom(src => src.Latitude))
                                                          .ForMember(dest => dest.Altitude,
                          opt => opt.MapFrom(src => src.Altitude));
        }
    }
}
