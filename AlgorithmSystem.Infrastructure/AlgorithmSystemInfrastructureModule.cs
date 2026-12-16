using AlgorithmSystem.Infrastructure.Repositories;
using AnalysisSystem.Domain;
using AnalysisSystem.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Modularity;

namespace AlgorithmSystem.Infrastructure
{
    [DependsOn(typeof(AlgorithmSystemDomainModule))]
    public class AlgorithmSystemInfrastructureModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // 或者使用 AddScoped
            //context.Services.AddScoped<IDetectionTaskRepository, DetectionTaskRepository>();
        }
    }
}
