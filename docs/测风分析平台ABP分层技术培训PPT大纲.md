# 测风分析软件平台技术培训 · PPT 大纲

**对象**：软件开发、测试和部署人员  
**时长**：83 分钟，共 20 页  
**讲解顺序**：表现层 → 应用层 → 领域层 → 基础设施层

全程使用同一批测风原始文件，串起后台解析、入库、上位机查询和结果导出。代码块直接摘自当前 `AnalysisSystemABP` 源码，来源链接指向对应文件，行号标出摘录范围。

## 01 · ABP 模块依赖与宿主装配（3 分钟）

ABP 模块以 `AbpModule` 表达可装配的功能。宿主使用 `UseAutofac()` 接入 DI 容器，以 `AddApplication<AnalysisSystemHttpApiHostModule>()` 指定根模块。框架沿 `[DependsOn]` 发现依赖，同一生命周期阶段先处理依赖模块，再处理依赖它的模块。

源码 [AnalysisSystemHttpApiHostModule.cs](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs#L27)，第 27–35 行

```csharp
    [DependsOn(
        typeof(AbpAspNetCoreMvcModule),
        typeof(AbpAutofacModule),
        typeof(AbpEntityFrameworkCoreMySQLModule),
        typeof(AlgorithmSystemApplicationModule),
        typeof(AlgorithmSystemInfrastructureModule),
        typeof(AlgorithmSystemEntityFrameworkCoreModule),
        typeof(AnalysisSystemHttpApiModule))]
    public class AnalysisSystemHttpApiHostModule : AbpModule
```

- 【讲解】Host 依赖 HTTP API、应用、基础设施和 EF Core 模块；应用模块继续依赖 Domain、事件总线、后台工作器和 AutoMapper。用依赖图解释为什么 Host 可以统一装配这些服务。
- 【设计】项目引用决定编译时可访问的类型，`[DependsOn]` 决定 ABP 运行时纳入的模块及其处理顺序。[宿主入口](../AnalysisSystem.HttpApi.Host/Program.cs#L42) · [应用模块依赖](../AnalysisSystem.Application/AlgorithmSystemApplicationModule.cs#L36) · [ABP 模块文档](https://github.com/abpframework/abp/blob/dev/docs/en/framework/architecture/modularity/basics.md)

## 02 · 模块加载顺序与 DI 生命周期（4 分钟）

| 阶段 | 顺序 | 在本项目中的用途 |
|---|---|---|
| 模块发现 | `AddApplication` → 沿 `[DependsOn]` 发现并排序模块 | 确定启动模块和依赖模块 |
| 服务注册 | `PreConfigureServices` → `ConfigureServices` → `PostConfigureServices` | 依次完成各阶段后进入下一阶段。`ConfigureServices` 注册应用服务、Options 和仓储绑定 |
| 应用初始化 | 容器就绪 → `OnPreApplicationInitialization` → `OnApplicationInitialization` → `OnPostApplicationInitialization` | 可从 `IServiceProvider` 取得已注册服务，Host 在后置阶段加入后台工作器 |
| 应用关闭 | `OnApplicationShutdown` | 框架随宿主关闭执行模块清理 |

当前 Host 调用 `app.InitializeApplication()`，ABP 8.3.0 的同步初始化路径调用同步生命周期方法。若改用异步初始化入口，则走对应的 `Async` 回调。Host 源码同时声明了两种后置方法，授课时以实际入口判断走哪条路径。[项目启动入口](../AnalysisSystem.HttpApi.Host/Program.cs#L134) · [ABP 8.3.0 初始化入口](https://github.com/abpframework/abp/blob/8.3.0/framework/src/Volo.Abp.AspNetCore/Microsoft/AspNetCore/Builder/AbpApplicationBuilderExtensions.cs) · [ABP 8.3.0 生命周期实现](https://github.com/abpframework/abp/blob/8.3.0/framework/src/Volo.Abp.Core/Volo/Abp/Modularity/DefaultModuleLifecycleContributor.cs)

源码 [AlgorithmSystemApplicationModule.cs](../AnalysisSystem.Application/AlgorithmSystemApplicationModule.cs#L71)，第 71–73 行

```csharp
            context.Services.AddTransient<IAerosolDetectionTaskAppService, DetectionTaskAppService>();
            context.Services.AddTransient<IWindyDetectionTaskAppService, WindyDetectionTaskAppService>();
            context.Services.AddTransient<IDetectionTaskAppServiceFactory, DetectionTaskAppServiceFactory>();
```

- **Transient**：每次从容器解析时创建实例。项目显式将测风、气溶胶应用服务及其工厂注册为瞬态。
- **Scoped**：一个 DI 作用域内共享实例。HTTP 请求与后台每批处理各有作用域。依赖需要作用域管理的对象时，在对应作用域内解析和使用。
- **Singleton**：容器生命周期内共享。项目显式将配置服务和算法服务注册为单例，Host 也将测风自定义仓储接口映射注册为单例。评审这类服务时检查共享状态的并发访问，避免单例长期持有作用域对象。[应用层注册](../AnalysisSystem.Application/AlgorithmSystemApplicationModule.cs#L53) · [仓储绑定](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs#L69)

## 03 · ABP 后台工作器如何启动和调度（3 分钟）

源码 [AnalysisSystemHttpApiHostModule.cs](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs#L87)，第 87–95 行

```csharp
        public override void OnPostApplicationInitialization(ApplicationInitializationContext context)
        {
            // 同步版本作为占位
            context.AddBackgroundWorkerAsync<DataParseBackgroundWorker>();
        }
        public override async Task OnPostApplicationInitializationAsync(ApplicationInitializationContext context)
        {
            await context.AddBackgroundWorkerAsync<DataParseBackgroundWorker>();
        }
```

- 【讲解】Host 的后置初始化方法把工作器加入 ABP 的后台工作器机制。当前同步入口调用了返回任务的注册方法，源码在该同步方法里没有等待返回任务。异步重载会等待注册完成。
- 【运行过程】`DataParseBackgroundWorker` 继承 `AsyncPeriodicBackgroundWorkerBase`。定时器配置为启动时运行，初始周期为 30 秒，业务执行时再按 `FilePaths.IntervalTime` 更新。文件监听将新文件加入队列，周期任务批量取出并在独立服务作用域内解析应用服务。后续应用层页继续走读队列代码。[工作器构造](../AnalysisSystem.Application/BackgroundWorkers/DataParseBackgroundWorker.cs#L62) · [周期调度](../AnalysisSystem.Application/BackgroundWorkers/DataParseBackgroundWorker.cs#L147)

## 04 · 分析软件平台源码架构（3 分钟）

**建议画面**：打开 [AnalysisSystem.sln](../AnalysisSystem.sln)，先在解决方案资源管理器中按四层标出代码位置，再从 Host 和上位机两个入口进入。

| 层级 | 项目与阅读入口 | 模块职责 |
|---|---|---|
| 表现层 | `AnalysisSystem.HttpApi.Host` 的 [Program.cs](../AnalysisSystem.HttpApi.Host/Program.cs)、`AnalysisSystem.HttpApi` 的 [TaskController.cs](../AnalysisSystem.HttpApi/Controllers/TaskController.cs)、`AnalysisSystem.Winform` 的 [App.axaml.cs](../AnalysisSystem.Winform/App.axaml.cs) | Host 启动和装配服务，API 接收查询与导出请求，Avalonia 上位机提供操作和展示。 |
| 应用层 | `AnalysisSystem.Application` 的 [DataParseBackgroundWorker.cs](../AnalysisSystem.Application/BackgroundWorkers/DataParseBackgroundWorker.cs) 与 [DetectionTaskAppServiceFactory.cs](../AnalysisSystem.Application/Services/DetectionTaskAppServiceFactory.cs)；[Application.Contracts](../AnalysisSystem.Application.Contracts/AnalysisSystem.Application.Contracts.csproj) | 后台工作器调度文件，工厂按雷达类型选择任务流程，应用服务组织解析、入库与查询。契约项目提供跨项目共享的 DTO。 |
| 领域层 | `AnalysisSystem.Domain` 的 [WindyDetectionTask.cs](../AnalysisSystem.Domain/Aggregates/WindyDetectionTask.cs) 与 [IDetectionTaskRepository.cs](../AnalysisSystem.Domain/Repositories/IDetectionTaskRepository.cs) | 定义探测任务、关联数据和仓储契约，让应用服务与各仓储实现使用相同的业务概念。 |
| 基础设施层 | `AnalysisSystem.EntityFrameworkCore` 的 [测风实体映射](../AnalysisSystem.EntityFrameworkCore/EntityConfigurations/WindyDetectionTaskConfiguration.cs)、`AlgorithmSystem.Infrastructure` 的 [MySQL 仓储](../AlgorithmSystem.Infrastructure/Repositories/WindyDetectionTaskRepository.cs) 与 [金仓仓储](../AlgorithmSystem.Infrastructure/Repositories/Kingbase/KingbaseWindyDetectionTaskRepository.cs)、`AlgorithmEx` 的 [算法注册表](../AlgorithmEx/Algorithm/AlgorithmFactoryRegistry.cs) | EF Core 管理数据库映射，仓储实现封装数据库访问差异，独立算法库管理注册与选择。 |

- 【讲解】在 [Host 模块](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs) 中指出仓储绑定和后台工作器注册的位置，再切回项目树。应用服务工厂决定任务流程，算法注册表用于选择具体算法实现。
- 【兼容性】新增型号从任务服务映射和对应解析入口查起；切换数据库从 Host 的仓储绑定查起，再通过同一组查询验证上位机结果。
- 【配套材料】[分析软件平台源代码说明](分析软件平台源代码说明.md) 汇总了配置键、源码入口与联调步骤。

## 05 · 一批测风数据如何经过四层（3 分钟）

- **解析路径**：原始文件 → 后台工作器 → 应用服务工厂 → 对应的任务应用服务 → 算法解析与仓储写入。
- **查询路径**：上位机 → HTTP API → 任务应用服务 → 仓储查询 → 返回任务数据或导出文件。
- 【讲解】在图上把两条路径分别画出来，领域模型放在应用服务和仓储之间，表示双方共同使用的业务对象。全课用两个问题检查分层效果：新增雷达型号要改哪里？切换数据库时要验证什么？

## 表现层（10 分钟）

### 06 · Host 宿主如何启动平台

源码 [Program.cs](../AnalysisSystem.HttpApi.Host/Program.cs#L72)，第 72 行

```csharp
                    services.AddApplication<AnalysisSystemHttpApiHostModule>();
```

源码 [Program.cs](../AnalysisSystem.HttpApi.Host/Program.cs#L134)，第 134 行

```csharp
            app.InitializeApplication();
```

- 【讲解】`AddApplication` 注册以 `AnalysisSystemHttpApiHostModule` 为入口的 ABP 应用，`InitializeApplication` 初始化模块。结合部署图说明 API 与后台工作器的装配位置。
- 【兼容性】宿主集中处理服务端运行时、配置和依赖装配。部署迁移时可按宿主启动、服务注册、API 连通三个阶段排查。

### 07 · API 如何提供任务数据

源码 [TaskController.cs](../AnalysisSystem.HttpApi/Controllers/TaskController.cs#L126)，第 126–151 行

```csharp
        [HttpGet("{processId}/data")]
        [ProducesResponseType(typeof(TaskDataResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<DetectionTaskDtoBase> GetDataAsync(
            string processId,
            [FromQuery] string? dataType = "Extin532",
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] float? heightMin = null,
            [FromQuery] float? heightMax = null)
        {
            var radarType = _configuration.GetRadarType();
            var appService = _appServiceFactory.GetAppService(radarType);

            var taskData = await appService.GetTaskDataByTaskIdAsync(
                processId,
                startTime ?? DateTime.MinValue,
                endTime ?? DateTime.MaxValue,
                true);

            if (taskData == null)
            {
                throw new BusinessException("TASK_NOT_FOUND").WithData("processId", processId);
            }
            return taskData;
        }
```

- 【讲解】跟着 `GetDataAsync` 走一遍：从路由取得 `processId`，按配置选择雷达应用服务，传递时间范围，返回任务 DTO。找不到任务时抛出带 `processId` 的业务异常。签名里的 `dataType`、`heightMin`、`heightMax` 在这段方法中没有传入下游。
- 【兼容性】用相同请求比对切库前后的 DTO 字段、时间范围行为与空结果。列表、详情和导出可进一步用各自接口做回归。

### 08 · UI 上位机如何连接服务端

源码 [App.axaml.cs](../AnalysisSystem.Winform/App.axaml.cs#L44)，第 44–51 行

```csharp
        // 后端 API 客户端
        var apiOptions = configuration.GetSection("Api").Get<Services.ApiOptions>() ?? new Services.ApiOptions();
        services.AddSingleton(apiOptions);
        services.AddHttpClient<Services.IAnalysisApiClient, Services.AnalysisApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiOptions.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(apiOptions.TimeoutSeconds);
        });
```

- 【讲解】`AnalysisSystem.Winform` 项目中的 Avalonia 客户端入口读取 `Api` 配置，并给类型化 HTTP 客户端设置地址和超时。演示选中任务、查看数据、导出结果。
- 【兼容性】服务地址可以随部署环境配置。客户端能否在目标操作系统启动，以及指标和文件是否能正确显示或导出，分别验证。

## 应用层（15 分钟）

### 09 · 解析服务工厂如何选择业务流程

源码 [DetectionTaskAppServiceFactory.cs](../AnalysisSystem.Application/Services/DetectionTaskAppServiceFactory.cs#L13)，第 13–42 行

```csharp
    public class DetectionTaskAppServiceFactory : IDetectionTaskAppServiceFactory
    {
        private readonly Dictionary<LIDARTYPE, IDetectionTaskAppService> _appServices = new();

        public DetectionTaskAppServiceFactory(
            IAerosolDetectionTaskAppService aerosolAppService,
            IWindyDetectionTaskAppService windyAppService)
        {
            Register(aerosolAppService);
            Register(windyAppService);
        }

        private void Register(IDetectionTaskAppService appService)
        {
            foreach (var attr in appService.GetType().GetCustomAttributes<RadarTypeAttribute>())
            {
                _appServices[attr.RadarType] = appService;
            }
        }

        public IDetectionTaskAppService GetAppService(LIDARTYPE radarType)
        {
            if (_appServices.TryGetValue(radarType, out var appService))
            {
                return appService;
            }

            throw new NotSupportedException($"未注册雷达类型 {radarType} 的应用服务（请在对应服务上标注 [RadarType]）");
        }
    }
```

- 【讲解】构造函数接收测风和气溶胶应用服务。注册方法读取具体服务上的 `[RadarType]`，按枚举值建立映射。调用者只传雷达类型即可取得对应应用服务。
- 【兼容性】新型号可以复用已有应用服务的流程。新增独立应用服务时还需将其接入工厂。未匹配到的类型会抛出异常，可沿着配置值、枚举值、注入与特性标记排查。

### 10 · 解析后台服务如何调度文件

源码 [DataParseBackgroundWorker.cs](../AnalysisSystem.Application/BackgroundWorkers/DataParseBackgroundWorker.cs#L201)，第 201–222 行

```csharp
                if (AddedFiles.Count > 0)
                {
                    // 从队列中取出所有待处理的文件
                    var filesToProcess = new List<string>();
                    while (AddedFiles.TryDequeue(out var filePath))
                    {
                        filesToProcess.Add(filePath);
                    }

                    if (filesToProcess.Count > 0)
                    {
                        _logger.LogInformation("开始处理 {FileCount} 个文件", filesToProcess.Count);
                        
                        using var scope = _serviceScopeFactory.CreateScope();
                        var radarType = _configuration.GetRadarType();
                        var appServiceFactory = scope.ServiceProvider.GetRequiredService<IDetectionTaskAppServiceFactory>();
                        var appService = appServiceFactory.GetAppService(radarType);
                        await appService.AnalysisAndSaveFilesAsync(filesToProcess);
                        
                        _logger.LogInformation("已完成处理 {FileCount} 个文件", filesToProcess.Count);
                    }
                }
```

- 【讲解】工作器从 `AddedFiles` 批量出队，为本轮处理创建依赖注入作用域，再调用所选服务的 `AnalysisAndSaveFilesAsync`。用时序图标出工作器调度、应用服务解析与保存的分界。
- 【兼容性】新型号可以沿用后台调度，接入时分别验证文件识别、文件名时间提取和后台服务选择。解析失败时从日志和文件样本定位具体阶段。


### 11 · 配置热更新如何到达后台工作器

```text
PUT /api/v1/configuration/file-paths 或直接编辑 appsettings.custom.json
  → JSON 配置源重新加载 → IOptionsMonitor<AppSettings>.OnChange
  → ConfigurationService 更新缓存、发出 ConfigurationChanged
  → DataParseBackgroundWorker 清空本地配置缓存、停止旧监听
  → 按 IsStartup 决定是否用新路径和过滤规则重建监听
```

源码 [Program.cs](../AnalysisSystem.HttpApi.Host/Program.cs#L45)，第 45–59 行

```csharp
                .ConfigureAppConfiguration((hostContext, config) =>
                {
                    // 加载应用配置（与 ASP.NET Core 默认配置合并）
                    // 加载顺序：appsettings.json → appsettings.{Environment}.json → appsettings.custom.json
                    // 后加载的覆盖先加载的，所以业务运行时配置应放在 appsettings.custom.json 中
                    config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                    var env = hostContext.HostingEnvironment.EnvironmentName;
                    if (!string.IsNullOrEmpty(env))
                    {
                        config.AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true);
                    }
                    // 业务运行时配置（运维可改、不污染 appsettings.json）
                    config.AddJsonFile("appsettings.custom.json", optional: true, reloadOnChange: true);
                })
```

源码 [ConfigurationService.cs](../AnalysisSystem.Application/Configuration/ConfigurationService.cs#L51)，第 51–60 行

```csharp
            _optionsMonitor.OnChange(settings =>
            {
                _logger.LogInformation("检测到配置变更，重新加载配置");

                var oldSettings = _cachedSettings;
                _cachedSettings = settings;
                _lastLoadTime = DateTime.Now;

                OnConfigurationChanged("Global", oldSettings, settings);
            });
```

- 【写入端】路径更新 API 将 DTO 交给配置服务，默认备份并写入应用目录中的 `appsettings.custom.json`。Host 按基础、环境、自定义三个 JSON 源加载，后加载的自定义文件覆盖之前的同名键。Host 使用 `Configure<AppSettings>(configuration)` 绑定 Options，监控回调负责刷新服务缓存并通知订阅者。[配置 API](../AnalysisSystem.HttpApi/Controllers/ConfigurationController.cs#L75) · [配置写入](../AnalysisSystem.Application/Configuration/ConfigurationService.cs#L140) · [Options 注册](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs#L42)
- 【生效边界】工作器收到通知后异步重建监听器，执行周期由后续调度按新配置调整。接口写入成功只表示文件写入完成。仓储实现由启动时的 DI 注册决定，修改 `DataAccess:Provider` 后需重启宿主验证绑定。[工作器变更处理](../AnalysisSystem.Application/BackgroundWorkers/DataParseBackgroundWorker.cs#L89)
- 【演示】将监控目录从测试目录 A 改为 B，观察配置重载、旧监听停止、新监听启动日志。再往 B 放入样本验证，用 `IsStartup=false` 演示关闭监听。

## 领域层（12 分钟）

### 12 · 领域模型如何表达一次测风探测

源码 [WindyDetectionTask.cs](../AnalysisSystem.Domain/Aggregates/WindyDetectionTask.cs#L17)，第 17–38 行

```csharp
    public class WindyDetectionTask : Entity<string>
    {
        public string ProcessId { get; set; }
        public string? LidarCode { get; set; }

        public string? DetectMode { get; set; }
        public float StartAngle { get; set; }
        public float EndAngle { get; set; }
        public float StepAngle { get; set; }
        public string? Remark { get; set; }

        public DateTime StartTime
        {
            get;
        }

        public DateTime EndTime
        {
            get;set;
        }

        public ICollection<WindyRawData> WindyRawDatas { get; set; }
```

源码 [TaskTimeRange.cs](../AnalysisSystem.Domain/ValueObjects/TaskTimeRange.cs#L10)，第 10–31 行

```csharp
    public class TaskTimeRange : ValueObject
    {
        public DateTime StartTime { get;  set; }
        public DateTime EndTime { get;  set; }
        public TimeSpan Duration => EndTime - StartTime;
        public TaskTimeRange()
        { }
        public TaskTimeRange(DateTime startTime, DateTime endTime)
        {
            if (endTime <= startTime)
                throw new ArgumentException("结束时间必须大于开始时间");

            StartTime = startTime;
            EndTime = endTime;
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return StartTime;
            yield return EndTime;
        }
    }
```

- 【讲解】`WindyDetectionTask` 是测风任务实体，`ProcessId` 标识任务，`WindyRawDatas` 表达关联数据。`TaskTimeRange` 是时间段值对象，其带参构造校验起止顺序，起止值共同参与相等性判断。两段源码用于说明实体和值对象各自的作用。
- 【兼容性】以任务标识、雷达标识和探测时段作为业务对照基准。新设备格式和新数据库的结果都能按同一组业务含义核对。

### 13 · 领域模型与仓储接口如何分工

源码 [IDetectionTaskRepository.cs](../AnalysisSystem.Domain/Repositories/IDetectionTaskRepository.cs#L41)，第 41 行

```csharp
        Task<T> GetTaskByProcessIdAsync(string processId, DateTime start, DateTime end,bool includeDatas=false);
```

- 【讲解】按任务标识和时间范围取任务，调用方可以选择是否带回数据。领域层声明查询形状，实际读表、构造查询和映射对象由基础设施实现。
- 【兼容性】使用同一组参数检查 MySQL 与金仓实现，关注主任务、关联数据和时间边界的返回行为。


### 14 · 测风任务创建领域事件如何传递

```text
WindyDetectionTaskAppService 解析并调用 InsertBatchAsync
  → MySQL 仓储 SaveChangesAsync
  → ILocalEventBus.PublishAsync(WindyDetectionTaskCreatedEvent)
  → WindyDetectionTaskCreatedEventHandler.HandleEventAsync
  → 遍历关联数据，按路径执行文件归档
```

源码 [WindyDetectionTaskRepository.cs](../AlgorithmSystem.Infrastructure/Repositories/WindyDetectionTaskRepository.cs#L289)，第 289–295 行

```csharp
            // 单次提交
            await dbContext.SaveChangesAsync(cancellationToken);

            foreach (var task in affected)
            {
                await PublishDetectionTaskCreatedEventAsync(task);
            }
```

源码 [WindyDetectionTaskRepository.cs](../AlgorithmSystem.Infrastructure/Repositories/WindyDetectionTaskRepository.cs#L197)，第 197–203 行

```csharp
        private async Task PublishDetectionTaskCreatedEventAsync(WindyDetectionTask task)
        {
            if (_localEventBus != null && task != null)
            {
                await _localEventBus.PublishAsync(new WindyDetectionTaskCreatedEvent(task));
            }
        }
```

源码 [WindyDetectionTaskCreatedEventHandler.cs](../AnalysisSystem.Application/EventHandlers/WindyDetectionTaskCreatedEventHandler.cs#L48)，第 48–53 行

```csharp
        public async Task HandleEventAsync(WindyDetectionTaskCreatedEvent eventData)
        {
            _logger.LogInformation("处理数据产品创建事件: {DataProductId}", eventData.DetectionTask.ProcessId);

            MoveFile(eventData);
        }
```

- 【讲解】事件类型位于领域层，携带 `WindyDetectionTask`。测风 MySQL 仓储在批量 `SaveChangesAsync` 后调用本地事件总线，应用层处理器通过 `ILocalEventHandler<WindyDetectionTaskCreatedEvent>` 与 `ITransientDependency` 接入，并将文件操作放在处理器中。断点应按保存、发布、处理三个位置设置。[事件定义](../AnalysisSystem.Domain/Events/WindyDetectionTaskCreatedEvent.cs) · [处理器声明](../AnalysisSystem.Application/EventHandlers/WindyDetectionTaskCreatedEventHandler.cs#L18)
- 【生效边界】关注 `PublishAsync` 所在工作单元以及处理器真正执行的时点。`SaveChangesAsync` 后调用发布方法，仍需结合工作单元判断最终事务提交与事件派发时机。本地事件用于同一应用进程内协作；文件移动与数据库写入要分别验收。
- 【数据库兼容性】当前金仓测风批量仓储提交事务后记录日志，未调用对应事件发布方法。测风应用服务在解析阶段也有文件搬移逻辑。切库时按实际文件路径与处理器日志检查归档行为。[金仓批量仓储](../AlgorithmSystem.Infrastructure/Repositories/Kingbase/KingbaseWindyDetectionTaskRepository.cs#L264) · [应用服务文件处理](../AnalysisSystem.Application/Services/WindyDetectionTaskAppService.cs#L146)

## 基础设施层（18 分钟）

### 15 · Entity 配置如何映射数据库

源码 [WindyAnalysisSystemDbContext.cs](../AnalysisSystem.EntityFrameworkCore/WindyAnalysisSystemDbContext.cs#L12)，第 12–18 行

```csharp
    [ConnectionStringName("Windy")]
    public class WindyAnalysisSystemDbContext : AbpDbContext<WindyAnalysisSystemDbContext>
    {
        //public DbSet<LidarDevice> LidarDevices { get; set; }
        public DbSet<WindyDetectionTask> DetectionTasks { get; set; }
        public DbSet<WindyDeviceStatus> WindyDeviceStatuses { get; set; }
        public DbSet<WindyRawData> WindyRawDatas { get; set; }
```

源码 [WindyAnalysisSystemDbContext.cs](../AnalysisSystem.EntityFrameworkCore/WindyAnalysisSystemDbContext.cs#L22)，第 22–28 行

```csharp
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // 先确保 TaskTimeRange 不会被误认为实体
            builder.ApplyConfiguration(new WindyDetectionTaskConfiguration());
            builder.ApplyConfiguration(new WindyDeviceStatusConfiguration());
            builder.ApplyConfiguration(new WindyRawDataConfiguration());
```

源码 [WindyDetectionTaskConfiguration.cs](../AnalysisSystem.EntityFrameworkCore/EntityConfigurations/WindyDetectionTaskConfiguration.cs#L19)，第 19–30 行

```csharp
            builder.ToTable("t_detect_overview");
            //builder.Ignore(x => x.ConcurrencyStamp);
            //builder.Ignore(x => x.ExtraProperties);
            builder.Ignore(x => x.Id);

            builder.Property(x => x.ProcessId)
                .HasColumnName("process_id")
                .HasMaxLength(255)
                .IsRequired();

            builder.HasKey(x => x.ProcessId);
            builder.HasIndex(x => x.ProcessId).IsUnique();
```

- 【讲解】项目有 `AnalysisSystemDbContext` 与 `WindyAnalysisSystemDbContext` 两个上下文。测风上下文使用 `Windy` 连接名并加载实体配置。以 `WindyDetectionTask` 为例，从实体属性追踪到 `t_detect_overview.process_id`、字段长度、必填约束和主键。
- 【兼容性】物理表名和字段规则集中在映射配置中。迁移时可按映射逐项核对主键、长度、可空性和时间精度。

### 16 · MySQL 与人大金仓如何切换

源码 [AnalysisSystemHttpApiHostModule.cs](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs#L69)，第 69–85 行

```csharp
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
```

源码 [AlgorithmSystemEntityFrameworkCoreModule.cs](../AnalysisSystem.EntityFrameworkCore/AlgorithmSystemEntityFrameworkCoreModule.cs#L85)，第 85–105 行

```csharp
        private static void ApplyProvider(
            DbContextOptionsBuilder dbContextOptions,
            string provider,
            string connectionString,
            ServerVersion mySqlVersion)
        {
            if (string.Equals(provider, "Kingbase", StringComparison.OrdinalIgnoreCase))
            {
                // 方案 C：人大金仓 V009R001 直连仓储。
                // 由于官方 V009 EF Core 8 方言包未发布、10.0.x 方言包仅支持 EF Core 10，
                // 这里不再走 EF Core Provider；由 KingbaseDirectRepository（基于 Kdbndp_V9 ADO.NET 驱动）
                // 直接访问 Kingbase，原 MySQL DbContext 不参与该链路。
                // 当前连接装配使用 MySQL 兼容参数，便于回滚到 MySQL；
                // 真正访问 Kingbase 的代码位于 Application/Repositories/Kingbase 文件夹。
                dbContextOptions.UseMySql(connectionString, mySqlVersion);
                return;
            }

            // 默认 MySQL 装配（保留回滚路径）。
            dbContextOptions.UseMySql(connectionString, mySqlVersion);
        }
```

- 【讲解】Host 用 `DataAccess:Provider` 为测风任务与设备状态仓储选择实现。MySQL 选择 EF Core 仓储，金仓选择 Dapper 与 `Kdbndp_V9` 直连仓储。EF Core 模块也读取 `Database:Provider`，但展示的 `ApplyProvider` 在两条分支都调用 `UseMySql`。讲解时结合 Host 的实际仓储注入确认访问路径。
- 【兼容性】仓储实现可以随环境配置切换。验收时分别核对仓储绑定、连接配置、目标表结构、历史数据和查询导出结果。

### 17 · 两种仓储如何实现同一项查询

**MySQL 实现**

源码 [WindyDetectionTaskRepository.cs](../AlgorithmSystem.Infrastructure/Repositories/WindyDetectionTaskRepository.cs#L43)，第 43–53 行

```csharp
        public async Task<WindyDetectionTask> GetAsync(string id, bool includeProcessedDatas = false)
        {
            var query = (await dbContextProvider1.GetDbContextAsync()).DetectionTasks.AsQueryable();

            if (includeProcessedDatas)
            {
                query = query.Include(x => x.WindyRawDatas);
            }

            return await query.FirstOrDefaultAsync(x => x.ProcessId == id);
            //throw new NotImplementedException();
```

**金仓实现**

源码 [KingbaseWindyDetectionTaskRepository.cs](../AlgorithmSystem.Infrastructure/Repositories/Kingbase/KingbaseWindyDetectionTaskRepository.cs#L46)，第 46–60 行

```csharp
        public async Task<WindyDetectionTask> GetAsync(string id, bool includeProcessedDatas = false)
        {
            const string sql = @"
SELECT process_id, lidar_code, detect_mode, start_time, end_time,
       start_angle, end_angle, interval_angle, remark
FROM t_detect_overview
WHERE process_id = @id
LIMIT 1;";
            await using var conn = await _connectionFactory.OpenAsync();
            var row = await conn.QueryFirstOrDefaultAsync<OverviewRow>(sql, new { id });
            if (row is null) return null;
            var task = MapToTask(row);
            if (includeProcessedDatas) await LoadRawDatasAsync(conn, task, DateTime.MinValue, DateTime.MaxValue);
            return task;
        }
```

- 【讲解】对照 `GetAsync`：MySQL 使用 EF Core 查询和按需加载，金仓执行带 `@id` 的参数化 SQL，将结果映射成任务，再按参数决定是否加载关联数据。
- 【兼容性】应用可通过统一接口读取两种数据库。使用相同任务和数据样本分别核对有无任务、关联数据加载、时间边界和字段精度。

### 18 · 算法解析工厂如何适配雷达型号

源码 [AlgorithmFactoryRegistry.cs](../AlgorithmEx/Algorithm/AlgorithmFactoryRegistry.cs#L59)，第 59–72 行

```csharp
                foreach (var type in types)
                {
                    if (type.IsAbstract) continue;
                    if (!typeof(AlgorithmBase).IsAssignableFrom(type)) continue;

                      // 一个实现可标注多个 [RadarType]，同一雷达类型只保留首次注册的实现
                    foreach (var attr in type.GetCustomAttributes<RadarTypeAttribute>())
                    {
                        if (!_registry.ContainsKey(attr.RadarType))
                        {
                            _registry[attr.RadarType] = type;
                        }
                    }
                }
```

源码 [AlgorithmFactoryRegistry.cs](../AlgorithmEx/Algorithm/AlgorithmFactoryRegistry.cs#L82)，第 82–93 行

```csharp
        public static AlgorithmBase Create(LIDARTYPE radarType)
        {
            EnsureInitialized();

            if (_registry.TryGetValue(radarType, out var type))
            {
                return (AlgorithmBase)Activator.CreateInstance(type);
            }

            throw new NotSupportedException(
                $"不支持的雷达类型: {radarType}（未找到标注 [RadarType] 的算法实现）");
        }
```

- 【讲解】`AlgorithmFactoryRegistry` 在已加载程序集里查找带 `[RadarType]` 的具体 `AlgorithmBase` 类型，按雷达类型选中并实例化实现。扫描中同一型号保留首次注册的实现。
- 【兼容性】**应用服务工厂选择任务流程，算法注册表选择具体算法。** 接入新型号时分别核对应用服务映射和算法注册，确认算法程序集已加载且样本可以解析。

## 综合实操（12 分钟）

### 19 · 接入新测风雷达

给定一份原始文件样本，让学员依次确认文件能否被发现、是否复用现有应用服务、算法注册表是否选中预期实现，以及结果是否能按现有领域对象保存并查询。使用一个旧型号样本验证原有流程。

### 20 · 对比 MySQL 与金仓的端到端结果

使用相同的任务标识、文件样本和时间范围，在两种数据库环境中执行解析、查询和导出。对照任务条数、首末时间、关联数据量和导出字段。发现差异时从界面或文件结果回溯到 API、应用调用和仓储查询。

