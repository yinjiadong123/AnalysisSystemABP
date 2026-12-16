using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Aggregates;
using AlgorithmEx.Model;

namespace AnalysisSystem.Application.Services
{
    public interface IDetectionTaskAppServiceFactory
    {
        IDetectionTaskAppService GetAppService(LIDARTYPE radarType);
    }
}
