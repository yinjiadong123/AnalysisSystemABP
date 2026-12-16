using AnalysisSystem.Application;
using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.EntityFrameworkCore;
using AnalysisSystem.HttpApi;
using AlgorithmSystem.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.Conventions;
using Volo.Abp.Autofac;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.MySQL;
using Volo.Abp.Json.SystemTextJson;
using Volo.Abp.Modularity;
using AlgorithmSystem.Infrastructure.Repositories;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.Application.Configuration;

namespace AnalysisSystem.HttpApi.Host
{
    [DependsOn(
        typeof(AbpAspNetCoreMvcModule),
        typeof(AbpAutofacModule),
        typeof(AbpEntityFrameworkCoreMySQLModule),
        typeof(AlgorithmSystemApplicationModule),
        typeof(AlgorithmSystemInfrastructureModule),
        typeof(AlgorithmSystemEntityFrameworkCoreModule),
        typeof(AnalysisSystemHttpApiModule))]
    public class AnalysisSystemHttpApiHostModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();

            // 配置 AppSettings（用于 ConfigurationService）
            context.Services.Configure<AppSettings>(configuration);

            // 配置 FilePathSettings
            context.Services.Configure<FilePathSettings>(configuration.GetSection("FilePaths"));

            // WindyDetectionTaskDto.HorizontalSpeed 等 object[] 会出现 NaN/Infinity，
            // ABP 默认的 System.Text.Json 序列化器会拒绝写非有限数，
            // 这里放宽 ABP 使用的 JsonSerializerOptions 的 number handling
            Configure<AbpSystemTextJsonSerializerOptions>(options =>
            {
                options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals;
            });

            context.Services.AddAbpDbContext<AnalysisSystemDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
                options.AddRepository<DetectionTask, DetectionTaskRepository>();
            });
            //使用自定义仓储接口时，必须使用显式注入 该接口的实现映射关系。ABP的 AddRepository 只注册标准仓储接口，不自动注册自定义泛型接口。
            context.Services.AddSingleton<IDetectionTaskRepository<DetectionTask>, DetectionTaskRepository>();
            context.Services.AddAbpDbContext<WindyAnalysisSystemDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
                options.AddRepository<WindyDetectionTask, WindyDetectionTaskRepository>();
                options.AddRepository<WindyDeviceStatus, WindyDeviceStatusRepository>();
            });

            // 风雷达数据访问链路二选一：
            //   "MySql"    → EF Core 8 + Pomelo MySQL（原始实现，保留）
            //   "Kingbase" → Dapper + Kdbndp_V9 直连 KingbaseES V009R001（新增）
            // 通过 DataAccess:Provider 配置项切换；默认 MySql
            var dbProvider = configuration["DataAccess:Provider"] ?? "MySql";
            if (dbProvider.Equals("Kingbase", StringComparison.OrdinalIgnoreCase))
            {
                context.Services.AddSingleton<IDetectionTaskRepository<WindyDetectionTask>,
                    AlgorithmSystem.Infrastructure.Repositories.Kingbase.KingbaseWindyDetectionTaskRepository>();
                context.Services.AddSingleton<IDetectionTaskRepository<WindyDeviceStatus>,
                    AlgorithmSystem.Infrastructure.Repositories.Kingbase.KingbaseWindyDeviceStatusRepository>();
            }
            else
            {
                context.Services.AddSingleton<IDetectionTaskRepository<WindyDetectionTask>, WindyDetectionTaskRepository>();
                context.Services.AddSingleton<IDetectionTaskRepository<WindyDeviceStatus>, WindyDeviceStatusRepository>();
            }
        }
        public override void OnPostApplicationInitialization(ApplicationInitializationContext context)
        {
            // 同步版本作为占位
            context.AddBackgroundWorkerAsync<DataParseBackgroundWorker>();
        }
        public override async Task OnPostApplicationInitializationAsync(ApplicationInitializationContext context)
        {
            await context.AddBackgroundWorkerAsync<DataParseBackgroundWorker>();
        }
    }
}