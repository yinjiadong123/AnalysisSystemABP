using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AlgorithmEx;
using AlgorithmEx.Model;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Application.Models;
using AnalysisSystem.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Services
{
    public interface IWindyDetectionTaskAppService : IDetectionTaskAppService
    {
        Task<ListResultDto<WindyDeviceStatusRoot>> GetDeviceStatusList(DateTime start,DateTime end);
    }
}
