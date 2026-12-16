using AlgorithmSystem.Infrastructure;
using AlgorithmSystem.Infrastructure.Repositories;
using AnalysisSystem.Application;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.EntityFrameworkCore;
using AnalysisSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using Volo.Abp.Autofac;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.MySQL;
using Volo.Abp.Modularity;


namespace AnalysisSystem
{
    [DependsOn(
        typeof(AlgorithmSystemApplicationModule),
    typeof(AlgorithmSystemEntityFrameworkCoreModule),
       typeof( AlgorithmSystemInfrastructureModule),
        typeof(AbpAutofacModule),
        typeof(AbpEntityFrameworkCoreMySQLModule)
        )]
    internal class AnalysisSystemModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // 配置SQLite本地数据库
            //Configure<AbpDbContextOptions>(options =>
            //{
            //    options.UseMySQL();
            //});
            //1. 注册ViewModel
            context.Services.AddTransient<MainViewModel>();

            //2. 注册View（窗口）
            context.Services.AddTransient<MainWindow>();
            //context.Services.AddTransient<DataPlotWindow>();

          
            context.Services.AddAbpDbContext<AnalysisSystemDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
                options.AddRepository<DetectionTask, DetectionTaskRepository>();
            });
            //使用自定义泛型接口时，必须 显式注册 该接口到实现的映射关系。ABP的 AddRepository 只注册标准仓储接口，不会自动注册自定义的泛型接口。
            context.Services.AddSingleton<IDetectionTaskRepository<DetectionTask>, DetectionTaskRepository>();
            context.Services.AddAbpDbContext<WindyAnalysisSystemDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
                options.AddRepository<WindyDetectionTask, WindyDetectionTaskRepository>();
                options.AddRepository<WindyDeviceStatus, WindyDeviceStatusRepository>();
            });
            context.Services.AddSingleton<IDetectionTaskRepository<WindyDetectionTask>, WindyDetectionTaskRepository>();
            context.Services.AddSingleton<IDetectionTaskRepository<WindyDeviceStatus>, WindyDeviceStatusRepository>();
           
            // 或者使用 AddScoped
            //context.Services.AddScoped<IDetectionTaskRepository, DetectionTaskRepository>();
            //context.Services.AddScoped<IDetectionTaskAppService, DetectionTaskAppService>();
        }
    }
}
