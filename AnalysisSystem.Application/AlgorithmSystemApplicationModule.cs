using AlgorithmEx.Model;
using AnalysisSystem.Application.Algorithms;
using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Application.EventHandlers;
using AnalysisSystem.Application.Services;
using AnalysisSystem.Domain;
using AnalysisSystem.Domain.Events;
using Castle.Components.DictionaryAdapter.Xml;
using Castle.Core.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.EventBus;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;
using AnalysisSystem.EntityFrameworkCore;
using System.Reflection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.MySQL;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Application.Contracts.Dtos;
using AnalysisSystem.Domain.Repositories;
using Volo.Abp.AutoMapper;

namespace AnalysisSystem.Application
{
    [DependsOn(
        typeof(AlgorithmSystemDomainModule),
        typeof(AbpEventBusModule), // 必须依赖事件总线模块
        typeof(AbpBackgroundWorkersModule),
        typeof(AbpAutoMapperModule))]
    public class AlgorithmSystemApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            // 2. 在启动项目中绑定配置
            context.Services.Configure<FilePathSettings>(configuration.GetSection("FilePaths"));

            var dbOptions = configuration.GetSection("FilePaths").Get<FilePathSettings>();
            // 1. 配置强类型绑定（关键！）
            //ConfigureAppSettings(context.Services, configuration);
            // 注册配置服务
            context.Services.AddSingleton<IConfigurationService, ConfigurationService>();
            // 注册数据库
            
            // 1. 首先验证配置是否能正确读取
            //ValidateConfiguration(configuration);
            //context.Services.AddSingleton(provider =>
            //    provider.GetRequiredService<IOptionsMonitor<AppSettings>>());
            context.Services.AddSingleton<IAlgorithmService<DetectionTask>, AlgorithmServiceAerosol>();
            context.Services.AddSingleton<IAlgorithmService<WindyDetectionTask>, AlgorithmServiceWindy>();
            //context.Services.AddSingleton<DataParseBackgroundWorker>();
            //context.Services.AddSingleton<IBackgroundWorker>(sp => sp.GetRequiredService<DataParseBackgroundWorker>());

            var filePathSettings = configuration.GetSection("FilePaths").Get<FilePathSettings>();
            var radarType = filePathSettings?.RadarType ?? LIDARTYPE.MPL;


            //-IDetectionTaskRepository 通过 DbContext 注册，默认是 Scoped
            //- DetectionTaskAppService 依赖IDetectionTaskRepository，因此必须注册为 Scoped 
            context.Services.AddTransient<IAerosolDetectionTaskAppService, DetectionTaskAppService>();
            context.Services.AddTransient<IWindyDetectionTaskAppService, WindyDetectionTaskAppService>();
            context.Services.AddTransient<IDetectionTaskAppServiceFactory, DetectionTaskAppServiceFactory>();

            // 人大金仓 V009R001 直连链路（方案 C Demo）
            context.Services.AddSingleton<AlgorithmSystem.Infrastructure.Repositories.Kingbase.IKingbaseConnectionFactory,
                AlgorithmSystem.Infrastructure.Repositories.Kingbase.KingbaseConnectionFactory>();
            context.Services.AddTransient<AlgorithmSystem.Infrastructure.Repositories.Kingbase.KingbaseDetectionTaskRepository>();
            context.Services.AddTransient<KingbaseSampleAppService>();
            //context.Services.AddTransient<ILocalEventHandler<DataProductProcessedEvent>, DataProductProcessedEventHandler>();
            //context.Services.AddTransient<ILocalEventHandler<DataProductFailedEvent>, DataProductFailedEventHandler>();
            #region abp automap注册
            Configure<Volo.Abp.AutoMapper.AbpAutoMapperOptions>(options =>
            {
                options.AddMaps<AlgorithmSystemApplicationModule>(validate: true);
            });
            #endregion
        }
        //AnalysisSystemHttpApiHostModule.cs中已注入
        //public override void OnApplicationInitialization(ApplicationInitializationContext context)
        //{
        //    //base.OnApplicationInitialization(context);
        //    context.AddBackgroundWorkerAsync<DataParseBackgroundWorker>();
        //}
        public override void OnPostApplicationInitialization(ApplicationInitializationContext context)
        {
            // 尝试获取事件处理器
            var handlers = context.ServiceProvider.GetServices<
                ILocalEventHandler<DetectionTaskCreatedEvent>>();
            // 验证事件处理器注册
            //ValidateEventHandlersRegistration(context.ServiceProvider);
        }

        //private void ValidateEventHandlersRegistration(IServiceProvider serviceProvider)
        //{
        //    var logger = serviceProvider.GetService<ILogger<AlgorithmSystemApplicationModule>>();

        //    try
        //    {
        //        // 尝试获取事件处理器
        //        var handlers = serviceProvider.GetServices<
        //            IDomainEventHandler<DetectionTaskCreatedEvent>>();

        //        logger?.LogInformation("找到 {Count} 个 DetectionTaskCreatedEvent 处理器",
        //            handlers.Count());

        //        foreach (var handler in handlers)
        //        {
        //            logger?.LogInformation(" - {HandlerType}", handler.GetType().Name);
        //        }

        //        // 如果没有找到处理器，显示警告
        //        if (!handlers.Any())
        //        {
        //            logger?.LogWarning("⚠️ 未找到 DetectionTaskCreatedEvent 的事件处理器！");
        //            logger?.LogWarning("请检查：");
        //            logger?.LogWarning("1. 是否实现了 ITransientDependency");
        //            logger?.LogWarning("2. 是否继承了正确的接口");
        //            logger?.LogWarning("3. 是否在正确的程序集中");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        logger?.LogError(ex, "验证事件处理器注册失败");
        //    }
        //}
        private void ConfigureConventionalRegistrars(IServiceCollection services)
        {
           
            services.OnRegistered(context =>
            {
                // 自动注册所有实现了ILocalEventHandler<>的类
                if (context.ImplementationType.GetInterfaces()
                    .Any(i => i.IsGenericType &&
                             i.GetGenericTypeDefinition() == typeof(ILocalEventHandler<>)))
                {
                    context.Interceptors.TryAdd<UnitOfWorkInterceptor>();
                }
            });
        }
        private void ValidateConfiguration(IConfiguration configuration)
        {
            //var logger = _logger;

            // 验证1：检查配置文件是否存在
            var customConfigPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "appsettings.custom.json");
            //logger.LogInformation("配置文件路径: {Path}", customConfigPath);
            //logger.LogInformation("文件存在: {Exists}", File.Exists(customConfigPath));

            // 验证2：直接读取配置值
            var dbProvider = configuration["Database:Provider"];
            //logger.LogInformation("Database:Provider = {Value}", dbProvider);

            var commandTimeout = configuration["Database:CommandTimeout"];
            //logger.LogInformation("Database:CommandTimeout = {Value}", commandTimeout);

            var defaultAlgorithm = configuration["Algorithm:DefaultAlgorithm"];
            //logger.LogInformation("Algorithm:DefaultAlgorithm = {Value}", defaultAlgorithm);

            // 验证3：检查配置提供者
            if (configuration is IConfigurationRoot root)
            {
                //logger.LogInformation("配置提供者数量: {Count}", root.Providers.Count());
                foreach (var provider in root.Providers)
                {
                    //logger.LogInformation("提供者: {Name}", provider.GetType().Name);
                }
            }
        }
        private void ConfigureAppSettings(IServiceCollection services, IConfiguration configuration)
        {
            // 关键：这里绑定 AppSettings 到配置
            services.Configure<AppSettings>(configuration);
            services.Configure<FilePathSettings>(configuration.GetSection("FilePaths"));
        }
        //public override void OnPostApplicationInitialization(ApplicationInitializationContext context)
        //{
        //    var logger = context.ServiceProvider.GetRequiredService<ILogger<AlgorithmSystemApplicationModule>>();

            //    try
            //    {
            //        // 验证注册
            //        TestServiceRegistration(context.ServiceProvider);

            //        // 启动后台工作器
            //        var backgroundWorkerManager = context.ServiceProvider
            //            .GetRequiredService<IBackgroundWorkerManager>();

            //        backgroundWorkerManager.StartAsync();

            //        logger.LogInformation("后台工作器已启动");
            //    }
            //    catch (Exception ex)
            //    {
            //        logger.LogError(ex, "启动后台工作器失败");
            //    }
            //}

        private void TestServiceRegistration(IServiceProvider serviceProvider)
        {
            var logger = serviceProvider.GetRequiredService<ILogger<AlgorithmSystemApplicationModule>>();

            // 测试1：检查 IBackgroundWorker 注册
            var backgroundWorker = serviceProvider.GetService<IBackgroundWorker>();
            logger.LogInformation("IBackgroundWorker 服务: {Result}",
                backgroundWorker != null ? "已注册" : "未注册");

            // 测试2：检查具体类注册
            var dataParseWorker = serviceProvider.GetService<DataParseBackgroundWorker>();
            logger.LogInformation("DataParseBackgroundWorker 服务: {Result}",
                dataParseWorker != null ? "已注册" : "未注册");

            // 测试3：检查所有注册的 IBackgroundWorker
            var backgroundWorkers = serviceProvider.GetServices<IBackgroundWorker>();
            logger.LogInformation("找到 {Count} 个 IBackgroundWorker 实现",
                backgroundWorkers.Count());

            foreach (var worker in backgroundWorkers)
            {
                logger.LogInformation(" - {TypeName}", worker.GetType().Name);
            }
        }

    }
}
