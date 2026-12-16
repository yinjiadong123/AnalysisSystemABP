using AnalysisSystem.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace AnalysisSystem.Domain
{
    // Domain/AlgorithmSystemDomainModule.cs
    [DependsOn(
        typeof(AbpDddDomainModule)
       
    )]
    public class AlgorithmSystemDomainModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            

            // 注册仓储接口（实现类将在 EntityFrameworkCore 模块中注册）
            // 这里只是声明接口，实际实现在基础设施层
            //context.Services.AddTransient<IDetectionTaskRepository>();

            // 或者使用 AddScoped
             //context.Services.AddScoped<IDetectionTaskRepository, DetectionTaskRepository>();
        }
    }
}
