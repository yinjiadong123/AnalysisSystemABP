using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Services
{
    public class WindyDeviceStatusAppService : DetectionTaskAppServiceBase<WindyDeviceStatus, WindyDeviceStatusDto>
    {
        public WindyDeviceStatusAppService(IDetectionTaskRepository<WindyDeviceStatus> detectionTaskRepository, IMapper mapper, ILogger<DetectionTaskAppServiceBase<WindyDeviceStatus, WindyDeviceStatusDto>> logger) : base(detectionTaskRepository, mapper, logger)
        {

        }

        public override Task<DetectionTaskDtoBase> GetTaskDataByTaskIdAsync(string taskId, DateTime? startTime = null, DateTime? endTime = null, bool includeProcessedDatas = false)
        {
            throw new NotImplementedException();
        }
    }
}
