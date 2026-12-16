# ABP 技术架构培训 - PPT 大纲

> **培训对象**：软件组全体开发人员
> **培训目标**：
> 1. 掌握 ABP 框架技术特点与使用方法
> 2. 熟悉最新分析软件（AnalysisSystem）技术平台架构与设计理念
> **建议时长**：3-4 小时（含实操）
> **配套项目**：`AnalysisSystemABP0611`

---

## 第 0 章：开场与课程概览（5 分钟）

### Slide 0.1：培训目标
- **目标 1**：理解 ABP 框架的设计哲学与核心能力
- **目标 2**：熟悉本项目（AnalysisSystem）的架构分层
- **目标 3**：掌握常见业务场景的实现方式（CRUD、后台任务、配置、文件监控）

### Slide 0.2：培训议程
| 时间 | 内容 | 形式 |
|------|------|------|
| 0:00 - 0:30 | 开场 + 源码架构导读 + ABP 框架概览 | 讲解 |
| 0:30 - 1:30 | ABP 核心模块（DI/模块/配置/事件总线） | 讲解 + Demo |
| 1:30 - 1:45 | 茶歇 | - |
| 1:45 - 2:30 | AnalysisSystem 项目架构解读 | 讲解 + 代码走读 |
| 2:30 - 3:00 | 关键业务场景实战 | Demo + 实操 |
| 3:00 - 3:30 | 单元测试最佳实践（基于本项目 91 个测试） | 讲解 |
| 3:30 - 4:00 | Q&A + 总结 | 互动 |


### Slide 0.3：分析软件平台源码地图

**建议画面**：打开 `AnalysisSystemABP/AnalysisSystem.sln`，按四层顺序标出项目与入口。先认目录，再讲 ABP 如何把这些项目装配到一起。

| 层级 | 源码入口 | 模块职责与兼容性 |
|---|---|---|
| 表现层 | [Host 启动入口](../AnalysisSystem.HttpApi.Host/Program.cs)、[任务 API](../AnalysisSystem.HttpApi/Controllers/TaskController.cs)、[上位机入口](../AnalysisSystem.Winform/App.axaml.cs) | Host 装配并启动服务，API 提供任务查询和导出，Avalonia 上位机负责操作与展示。客户端通过配置指定服务地址，通过接口契约访问数据。 |
| 应用层 | [解析服务工厂](../AnalysisSystem.Application/Services/DetectionTaskAppServiceFactory.cs)、[解析后台工作器](../AnalysisSystem.Application/BackgroundWorkers/DataParseBackgroundWorker.cs) | 工作器从队列取文件，工厂按雷达类型选择任务应用服务。已有任务流程可以复用于兼容型号。 |
| 领域层 | [测风任务](../AnalysisSystem.Domain/Aggregates/WindyDetectionTask.cs)、[仓储契约](../AnalysisSystem.Domain/Repositories/IDetectionTaskRepository.cs) | 统一表达探测任务、关联数据及读写需求。更换数据存储时，可按同一任务标识和时间范围核对业务结果。 |
| 基础设施层 | [EF Core 映射](../AnalysisSystem.EntityFrameworkCore/EntityConfigurations/WindyDetectionTaskConfiguration.cs)、[仓储装配](../AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs)、[算法注册表](../AlgorithmEx/Algorithm/AlgorithmFactoryRegistry.cs) | EF Core 映射实体和表，`AlgorithmSystem.Infrastructure` 提供具体仓储实现，算法库提供算法类型注册。数据库和算法的差异可在对应实现处处理。 |

### Slide 0.4：跟一批测风文件走两条代码链路

```text
后台解析  原始文件 → DataParseBackgroundWorker → DetectionTaskAppServiceFactory
                   → WindyDetectionTaskAppService → AlgorithmServiceWindy → 批量写入仓储

上位机查询  AnalysisApiClient → TaskController → 对应任务应用服务
                            → 仓储查询 → 任务 DTO → 上位机展示或导出
```

- **新增雷达型号**：先确认应用服务工厂选中了正确的任务流程，再检查实际解析入口。测风服务按文件类型分派，气溶胶算法服务通过算法注册表选择实现。
- **切换数据库**：从 Host 的 `DataAccess:Provider` 查看测风仓储绑定。MySQL 使用 EF Core 仓储，金仓使用直连仓储。使用同一任务和时间范围验证查询与导出。
- **讲解材料**：模块职责、配置项和排查入口见[分析软件平台源代码说明](分析软件平台源代码说明.md)。需要投屏逐行讲解时，可使用[分层培训大纲中的源码摘录](测风分析平台ABP分层技术培训PPT大纲.md)。

---

## 第 1 章：ABP 框架概览（25 分钟）

### Slide 1.1：什么是 ABP？
- **ABP Framework**：开源、成熟、企业级的 .NET 应用框架
- **官网**：[https://aspnetboilerplate.com](https://aspnetboilerplate.com)
- **本项目版本**：ABP 8.3.0 + .NET 8.0
- **设计目标**：
  - 可重复使用的通用基础设施
  - 关注点分离（SoC）
  - DRY 原则
  - 可测试性

### Slide 1.2：ABP 能为开发者做什么？
| 能力 | 对应 ABP 模块 |
|------|--------------|
| 依赖注入容器 | `AbpAutofacModule` |
| 自动审计（创建/修改时间） | `AuditedEntity` / `AuditingInterceptor` |
| 异常处理与本地化 | `AbpExceptionHandling` |
| 领域事件 / 集成事件 | `AbpEventBus` |
| 后台工作者 | `AbpBackgroundWorkers` |
| 设置中心 | `ISettingProvider` |
| 权限授权 | `AbpAuthorization` |
| 模块化启动 | `IAbpModule` |
| API 版本控制 | `AbpApiVersioning` |

### Slide 1.3：ABP 与传统三层架构对比
```
传统三层：             ABP 多层：
┌──────────┐           ┌──────────────────────────┐
│  UI 层   │           │ Presentation             │
│          │           │ (HttpApi / Web / MVC)    │
├──────────┤           ├──────────────────────────┤
│ BLL 层   │           │ Application              │
│          │           │ (AppServices + Workers)  │
├──────────┤           ├──────────────────────────┤
│  DAL 层  │           │ Domain                   │
│          │           │ (Entities + Repositories)│
└──────────┘           ├──────────────────────────┤
                       │ Infrastructure           │
                       │ (EF Core / 外部服务)     │
                       + Application.Contracts    │
                         (DTO + 接口定义)         │
```

> **本项目对应关系**：`AnalysisSystem.HttpApi.Host` 负责启动和依赖装配，控制器位于 `AnalysisSystem.HttpApi`。参见 Slide 0.3 和 Slide 3.1。

### Slide 1.4：项目当前使用的 ABP 模块
- **AbpAspNetCoreMvcModule** - ASP.NET Core MVC
- **AbpAutofacModule** - Autofac DI 容器
- **AbpEntityFrameworkCoreMySQLModule** - EF Core + MySQL
- **AbpBackgroundWorkersModule** - 后台工作者
- **AbpEventBusModule** - 事件总线

---

## 第 2 章：ABP 核心机制深度解析（60 分钟）

### Slide 2.1：模块化启动（`IAbpModule`）

#### 2.1.1 模块生命周期
- `PreInitialize` - 容器构建前
- `Initialize` - 注册服务
- `PostInitialize` - 解析服务
- `Shutdown` - 应用关闭

#### 2.1.2 模块依赖图（本项目）
```
AnalysisSystemHttpApiHostModule (启动模块)
    ├── AbpAspNetCoreMvcModule
    ├── AbpAutofacModule
    ├── AbpEntityFrameworkCoreMySQLModule
    ├── AbpBackgroundWorkersModule
    ├── AlgorithmSystemApplicationModule
    │     └── AlgorithmSystemDomainModule
    ├── AlgorithmSystemInfrastructureModule
    └── AlgorithmSystemEntityFrameworkCoreModule
```

#### 2.1.3 代码示例
```csharp
[DependsOn(typeof(AbpAspNetCoreMvcModule))]
public class AlgorithmSystemApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddSingleton<IConfigurationService, ConfigurationService>();
        context.Services.AddTransient<IDetectionTaskAppService, DetectionTaskAppService>();
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        // 启动后台工作者
        context.AddBackgroundWorkerAsync<DataParseBackgroundWorker>();
    }
}
```

### Slide 2.2：依赖注入（IoC/DI）

#### 2.2.1 ABP 中的生命周期
- `Singleton` - 单例（应用启动到关闭）
- `Scoped` - 作用域（每个 HTTP 请求）
- `Transient` - 瞬时（每次创建）

#### 2.2.2 本项目实际案例
```csharp
// 单例 - 全局共享
context.Services.AddSingleton<IConfigurationService, ConfigurationService>();

// 瞬时 - 每次解析新实例（业务服务）
context.Services.AddTransient<IDetectionTaskAppService, DetectionTaskAppService>();
```

#### 2.2.3 ⚠️ 重要原则
- **不要在 Singleton 中注入 Scoped/Transient 服务**
- 需要 Scoped/Transient 时，通过 `IServiceScopeFactory` 解析：

```csharp
public class DataParseBackgroundWorker
{
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public async Task ProcessAsync()
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var appService = scope.ServiceProvider
            .GetRequiredService<IDetectionTaskAppService>();
        // 使用 appService...
    }
}
```

### Slide 2.3：配置管理（`ISettingProvider`）

#### 2.3.1 三种配置源（按优先级）
```
1. ISettingProvider（ABP 设置中心）
   ↓ 未命中
2. IConfiguration（appsettings.json / 环境变量）
   ↓ 未命中
3. 默认值
```

#### 2.3.2 本项目的 `ConfigurationService` 设计
- **封装**：抽象底层的 `IConfiguration` 和 `ISettingProvider`
- **持久化**：自定义 JSON（`appsettings.custom.json`）
- **变更通知**：通过 `ConfigurationChanged` 事件让订阅者响应
- **类型安全**：泛型 `GetSectionAsync<T>()` + 中文命名策略

#### 2.3.3 代码示例
```csharp
// 获取配置
var settings = await _configService.GetAppSettingsAsync();
Console.WriteLine(settings.FilePaths.RawDataDirectory);

// 更新配置（自动持久化 + 触发事件）
await _configService.UpdateFilePathSettingsAsync(newSettings);

// 订阅变更
_configuration.ConfigurationChanged += OnConfigurationChanged;
```

### Slide 2.4：领域与集成事件（EventBus）

#### 2.4.1 两种事件总线
| 事件类型 | 用途 | 本项目使用 |
|---------|------|-----------|
| **本地事件（LocalEventBus）** | 进程内同步通信 | ✅ `DetectionTaskCreatedEvent` |
| **集成事件（DistributedEventBus）** | 跨进程/跨服务 | ⬜ 待使用 |

#### 2.4.2 本地事件 5 步使用法
1. **定义事件**：继承 `EntityCreatedEventData<T>` 或 `EventData`
2. **发布事件**：`await _localEventBus.PublishAsync(eventData)`
3. **订阅事件**：`context.LocalEventBus.Subscribe<MyEvent>(handler)`
4. **编写 Handler**：继承 `ILocalEventHandler<MyEvent>`
5. **注册 Handler**：ABP 自动扫描注入

### Slide 2.5：后台工作者（Background Workers）

#### 2.5.1 两种类型
| 类型 | 基类 | 用途 |
|------|------|------|
| **周期性** | `AsyncPeriodicBackgroundWorkerBase` | 定时任务 |
| **一次性** | `BackgroundWorkerBase` | 启动时执行一次 |

#### 2.5.2 本项目核心：`DataParseBackgroundWorker`
- 继承 `AsyncPeriodicBackgroundWorkerBase`
- 周期：30 秒（`Timer.Period = 30000`）
- 启动时立即执行（`Timer.RunOnStart = true`）
- 监听配置变更，路径变化时重启 `FileSystemWatcher`

#### 2.5.3 启动方式
```csharp
// 在 ABP 模块的 OnApplicationInitialization 中：
public override void OnApplicationInitialization(ApplicationInitializationContext context)
{
    context.AddBackgroundWorker<DataParseBackgroundWorker>();
}
```

---

## 第 3 章：AnalysisSystem 项目架构详解（45 分钟）

### Slide 3.1：项目全景

```text
AnalysisSystem.Winform（Avalonia 上位机）
  → AnalysisSystem.HttpApi（任务与配置控制器）
    → AnalysisSystem.Application（任务服务、后台工作器、配置）
      → AnalysisSystem.Domain（实体、值对象、事件、仓储接口）

AnalysisSystem.HttpApi.Host（启动与依赖装配）
  ├─ AnalysisSystem.EntityFrameworkCore（DbContext、实体映射）
  └─ AlgorithmSystem.Infrastructure（MySQL / 金仓仓储实现）

AnalysisSystem.Application.Contracts（DTO 与契约）
AlgorithmEx / WindyDataStandardFormatLib（算法与数据格式库）
```

应用服务通过仓储契约发起查询和写入。Host 的配置决定测风任务实际绑定的仓储实现。

### Slide 3.2：分层职责详解
| 层 | 职责 | 不应包含 |
|----|------|----------|
| **Domain** | 业务规则、领域逻辑 | UI/DB/外部服务依赖 |
| **Application.Contracts** | 接口定义、DTO | 实现 |
| **Application** | 用例编排、事务 | 业务规则 |
| **Infrastructure** | MySQL 与金仓仓储实现 | 业务逻辑 |
| **EntityFrameworkCore** | DbContext 与实体映射 | 业务规则 |
| **HttpApi.Host** | 启动、配置、依赖组装 | 业务逻辑 |

### Slide 3.3：领域驱动设计（DDD）的应用

#### 3.3.1 聚合根（Aggregate Root）
- `DetectionTask`（检测任务）
  - 包含：`ProcessedData[]`, `StillData[]`
  - 一致性边界：任务及其数据必须同时修改
  - ID：`string`（不是 GUID）

#### 3.3.2 值对象（Value Object）
- `ProcessedData`
- `StillData`

#### 3.3.3 仓储（Repository）
```csharp
public interface IDetectionTaskRepository<T> : IRepository<T, string> where T : class
{
    Task<T> GetAsync(string id, bool includeProcessedDatas = false);
    Task<List<T>> GetListAsync(DateTime startTime, DateTime endTime, ...);
    Task<T> InsertAsync(T entity, bool autoSave = false, CancellationToken ct = default);
}
```

### Slide 3.4：核心业务流程 - 文件解析

#### 3.4.1 流程图
```
文件监控 (FileSystemWatcher)
    ↓ 检测新文件
AddedFiles 队列
    ↓ 定时器触发 (30s)
DataParseBackgroundWorker.DoWork()
    ↓
    ├─ 检查路径下历史数据 (MakeupHistoryFilesByPathAsync)
    └─ 处理队列中的新文件
        ↓
        IServiceScopeFactory.CreateScope()
            ↓
            IDetectionTaskAppService.AnalysisAndSaveFilesAsync()
                ↓
                ├─ 按目录分组
                ├─ IAlgorithmService.AnalyzeFilesAsync()
                ├─ Repository.InsertAsync()
                └─ Mapper.Map<DetectionTaskDto>()
```

#### 3.4.2 多算法服务设计
- `IAlgorithmService<T>` 是泛型接口
- 具体实现：
  - `AlgorithmServiceMPL` - MPL 激光雷达
  - `AlgorithmServiceWindy` - 测风激光雷达
  - `AlgorithmServiceVIS` - 能见度雷达
- **工厂模式**：`IDetectionTaskAppServiceFactory.GetAppService(LIDARTYPE)`

### Slide 3.5：算法参数热更新机制
- **问题**：算法运行中如何修改参数？
- **方案**：
  1. Controller 接收 PUT 请求（`text/plain`）
  2. `IAlgorithmService.UpdateAlgorithmParamaters(json)`
  3. `AlgorithmBase.UpdateParamater(string)` 反序列化
  4. **运行时替换**`paramaters` 字段

### Slide 3.6：可扩展的设计模式

| 模式 | 应用 | 示例 |
|------|------|------|
| **工厂模式** | `IDetectionTaskAppServiceFactory` | 按 `LIDARTYPE` 创建服务 |
| **策略模式** | `IAlgorithmService<T>` | 不同雷达算法 |
| **观察者模式** | `ConfigurationChanged` 事件 | 配置变更通知 |
| **仓储模式** | `IDetectionTaskRepository<T>` | 数据访问抽象 |
| **依赖注入** | `IServiceScopeFactory` | 解决生命周期冲突 |
| **后台工作者** | `DataParseBackgroundWorker` | 文件监控 |

---

## 第 4 章：关键技术点实战（30 分钟）

### Slide 4.1：ABP 容器与 Autofac 的关系
- **ABP 默认容器**：`Microsoft.Extensions.DependencyInjection`
- **本项目使用**：`Autofac`（功能更强）
- **启用方式**：
```csharp
// Program.cs
.UseAutofac()    // 让 Host 使用 Autofac
```

### Slide 4.2：MySQL 数据库连接配置
- **配置位置**：`appsettings.json` 中的 `ConnectionStrings:Default`
- **关键点**：
  - 使用 `ServerVersion.Create(...)` 显式版本（避免启动时连接）
  - 字符集：`utf8mb4`（支持 emoji）
  - 平台：x86（C++ DLL 限制）

### Slide 4.3：文件监控与中文路径
- **挑战**：`FileSystemWatcher` 在中文路径下可能不触发事件
- **本项目方案**：
  - `Filter = ""`（空匹配所有）
  - `NotifyFilter = FileName | DirectoryName | Size | LastWrite`
  - 在事件处理中过滤目录事件

### Slide 4.4：C++ DLL 调用（P/Invoke）
- **限制**：必须 x86（项目平台）
- **场景**：`VISanalysis.dll`、`CPPDLL`
- **避坑**：使用 `[DllImport]` 时注意字符集

### Slide 4.5：中文 JSON 配置
- **方案**：`ChineseNamingPolicy` + `JsonPropertyName` 特性
- **示例**：
```csharp
public class FilePathSettings
{
    [JsonPropertyName("监控目录")]
    public string RawDataDirectory { get; set; }
}
```

### Slide 4.6：HTTP 接口的多 Content-Type 支持
- **场景**：前端用 `text/plain` 传参，Swagger 测试
- **方案**：自定义 `TextPlainInputFormatter`
```csharp
public class TextPlainInputFormatter : TextInputFormatter
{
    protected override bool CanReadType(Type type) => type == typeof(string);
    public override async Task<InputFormatterResult> ReadRequestBodyAsync(...) { ... }
}
```

---

## 第 5 章：单元测试最佳实践（30 分钟）

### Slide 5.1：测试金字塔
```
         /\
        /E2E\        ← 少量（系统测试）
       /────\
      / 集成 \      ← 适量（API/Service 测试）
     /────────\
    /  单元测试  \   ← 大量（业务逻辑）
   /──────────────\
```

### Slide 5.2：本项目测试现状
- **测试项目**：`AnalysisSystem.Application.Tests`
- **测试数**：91 个 ✅ 100% 通过
- **技术栈**：xUnit + FluentAssertions + Moq + coverlet

| 测试类 | 测试数 | 覆盖范围 |
|--------|--------|----------|
| `ChineseNamingPolicyTests` | 13 | JSON 反序列化 |
| `FilePathSettingsTests` | 13 | 配置实体 |
| `ConfigurationServiceTests` | 27 | 配置服务（事件/IO/异步/泛型） |
| `FileNameTimeExtractorTests` | 23 | 文件名时间解析 |
| `DetectionTaskAppServiceTests` | 15 | 业务服务 |

### Slide 5.3：测试模式分类
本项目覆盖 10 种接口类型测试模式：

| 模式 | 例子 |
|------|------|
| 1. 同步方法默认值 | `Default_ShouldHaveEmptyPaths` |
| 2. 异步方法 + Mock | `GetSettingAsync_FromSettingProvider_ShouldReturnValue` |
| 3. **事件订阅与触发** | `UpdateSettingAsync_ShouldTriggerConfigurationChangedEvent` |
| 4. **JSON 配置文件读取** | `Deserialize_ChineseJson_ShouldPopulateProperties` |
| 5. **真实文件 IO** | `LoadConfigurationFromFileAsync_ExistingFile_ShouldLoadSettings` |
| 6. **异常路径降级** | `ValidateSettingsAsync_NonExistingDirectory_ShouldReturnFalse` |
| 7. **泛型接口类型** | `GetSectionAsync_NonExistingSection_ShouldReturnDefaultInstance` |
| 8. **输入数据验证** | `ValidateSectionAsync_EmptyRawDataDirectory_ShouldHaveError` |
| 9. **RoundTrip 一致性** | `RoundTrip_SerializeThenDeserialize_ShouldPreserveValues` |
| 10. **参数化 Theory** | `Should_AcceptVariousDirectoryFormats` |

### Slide 5.4：测试架构亮点

#### 5.4.1 混合测试架构（真实 + Mock）
```csharp
// 真实 IConfiguration（处理扩展方法 Exists()）
var realConfig = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string>())
    .Build();

// 其他依赖用 Mock
var service = new ConfigurationService(
    realConfig, _settingProviderMock.Object, ...);
```

#### 5.4.2 测试隔离（`IDisposable`）
```csharp
public class ConfigurationServiceTests : IDisposable
{
    public ConfigurationServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(),
            "ConfigServiceTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }
}
```

#### 5.4.3 测试驱动发现 Bug
本项目测试已发现并修复 3 个真实 Bug：
1. `ConfigurationService` 反序列化缺少 `JsonSerializerOptions`
2. `FixStringEscapes` 把 `\\` 错误地变成 `\\\\`
3. Windy 文件名时间解析下标错误（`parts[4]` → `parts[3]+parts[4]`）

### Slide 5.5：如何为本项目添加测试

#### 5.5.1 简单场景（推荐 Mock）
```csharp
[Fact]
public async Task MyMethod_DependencyCalled_ShouldReturnResult()
{
    var dependency = new Mock<IDependency>();
    dependency.Setup(x => x.Do()).ReturnsAsync("ok");

    var service = new MyService(dependency.Object);
    var result = await service.MyMethod();

    result.Should().Be("ok");
}
```

#### 5.5.2 文件/IO 场景（推荐真实）
```csharp
[Fact]
public async Task ReadFile_RealFile_ShouldParseCorrectly()
{
    var tempFile = Path.Combine(_tempDir, "test.json");
    await File.WriteAllTextAsync(tempFile, "{\"name\":\"test\"}");

    var service = new MyService();
    var result = await service.ReadFileAsync(tempFile);

    result.Name.Should().Be("test");
}
```

---

## 第 6 章：常见陷阱与最佳实践（15 分钟）

### Slide 6.1：常见陷阱清单

#### ⚠️ 陷阱 1：在 Singleton 中注入 Scoped 服务
```csharp
// ❌ 错误
public class SingletonService
{
    private readonly DbContext _db;  // Scoped，不能注入 Singleton
}

// ✅ 正确
public class SingletonService
{
    private readonly IServiceScopeFactory _scopeFactory;
    public async Task DoWorkAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DbContext>();
    }
}
```

#### ⚠️ 陷阱 2：后台工作者直接 new
```csharp
// ❌ 错误
var worker = new MyBackgroundWorker();  // 没经过 DI

// ✅ 正确
context.AddBackgroundWorker<MyBackgroundWorker>();
```

#### ⚠️ 陷阱 3：异步方法中抛异常被吞
```csharp
// ❌ 错误
try
{
    DoWork();
}
catch
{
    // 静默失败
}

// ✅ 正确
try
{
    DoWork();
}
catch (Exception ex)
{
    _logger.LogError(ex, "执行失败");
    throw;  // 或安全降级
}
```

#### ⚠️ 陷阱 4：循环引用依赖
- 模块 A 依赖 B，B 又依赖 A → 启动失败
- 解决方案：提取第三个模块承载共享依赖

#### ⚠️ 陷阱 5：中文编码不一致
- IDE 用 GBK 读取 UTF-8 文件 → 乱码
- 解决：所有文件统一 UTF-8 BOM + IDE 配置 UTF-8

### Slide 6.2：最佳实践清单
✅ 使用 `[DependsOn]` 显式声明模块依赖
✅ 异步方法命名加 `Async` 后缀
✅ 使用 `ConfigureAwait(false)` 避免死锁（除 ASP.NET Core）
✅ 配置变更走事件，不要轮询
✅ 关键业务逻辑必须有单元测试
✅ 文件 IO 用 `using` 释放资源
✅ 日志使用 `_logger.LogInformation/Warning/Error` 等级
✅ ABP 异常包装：`throw new UserFriendlyException("提示")`

---

## 第 7 章：实操环节（30 分钟）

### Slide 7.1：实操 1 - 添加新的领域实体
**任务**：添加 `CalibrationRecord`（校准记录）领域实体
- 在 `Domain/Aggregates/` 添加 `CalibrationRecord`
- 在 `Domain/Repositories/` 添加 `ICalibrationRecordRepository`
- 在 `EntityFrameworkCore/` 添加 `CalibrationRecordEntityTypeConfiguration`
- 运行 `dotnet ef migrations add AddCalibrationRecord`

### Slide 7.2：实操 2 - 添加 AppService
**任务**：实现 `ICalibrationRecordAppService`
- 在 `Application.Contracts/` 添加接口 + DTO
- 在 `Application/` 添加实现，注入 `ICalibrationRecordRepository`
- 添加 `[Authorize]` 权限特性
- 编写 3-5 个单元测试

### Slide 7.3：实操 3 - 添加 HTTP Controller
**任务**：暴露 REST API
- 在 `AnalysisSystem.HttpApi/Controllers/` 添加 `CalibrationRecordController`
- 实现 CRUD 端点
- 在 Swagger 中测试

---

## 第 8 章：课程总结与 Q&A（10 分钟）

### Slide 8.1：今日要点回顾
- ✅ ABP 是企业级 .NET 框架，提供 DI/模块化/后台任务/事件总线等基础设施
- ✅ AnalysisSystem 采用标准 ABP 多层架构（Domain/Application/Infrastructure）
- ✅ 通过 `IServiceScopeFactory` 解决生命周期冲突
- ✅ 配置变更通过事件通知而非轮询
- ✅ 算法参数支持运行时热更新
- ✅ 单元测试覆盖核心业务（91 个测试，100% 通过）

### Slide 8.2：推荐学习资源
- **官方文档**：[https://docs.abp.io](https://docs.abp.io)
- **GitHub**：[https://github.com/abpframework/abp](https://github.com/abpframework/abp)
- **本项目测试代码**：[AnalysisSystem.Application.Tests](../AnalysisSystem.Application.Tests)
- **本项目技术规范**：[doc/测试方案.md](../AnalysisSystem.Application.Tests/doc/测试方案.md)
- **DDD 入门**：Vaughn Vernon《实现领域驱动设计》

### Slide 8.3：下期预告
- **主题**：AnalysisSystem 算法层深度剖析
- **内容**：
  - C++ DLL 与 C# 互操作
  - 算法参数序列化与热更新
  - Windy/MPL/VIS 算法差异
  - 性能优化与多线程

### Slide 8.4：Q&A

---

## 附录 A：关键文件清单

### A.1 启动相关
| 文件 | 作用 |
|------|------|
| `AnalysisSystem.HttpApi.Host/Program.cs` | 启动入口 |
| `AnalysisSystem.HttpApi.Host/AnalysisSystemHttpApiHostModule.cs` | 启动模块 |
| `appsettings.json` | 应用配置 |
| `appsettings.custom.json` | 用户自定义配置（持久化） |

### A.2 业务核心
| 文件 | 作用 |
|------|------|
| `Application/Services/DetectionTaskAppService.cs` | 检测任务服务 |
| `Application/BackgroundWorkers/DataParseBackgroundWorker.cs` | 文件监控 |
| `Application/Configuration/ConfigurationService.cs` | 配置服务 |
| `AnalysisSystem.HttpApi/Controllers/ConfigurationController.cs` | 配置 API |
| `Domain/Aggregates/DetectionTask.cs` | 检测任务聚合 |

### A.3 测试项目
| 文件 | 测试数 |
|------|--------|
| `AnalysisSystem.Application.Tests/Configuration/ConfigurationServiceTests.cs` | 27 |
| `AnalysisSystem.Application.Tests/BackgroundWorkers/FileNameTimeExtractorTests.cs` | 23 |
| `AnalysisSystem.Application.Tests/Services/DetectionTaskAppServiceTests.cs` | 15 |
| `AnalysisSystem.Application.Tests/Configuration/FilePathSettingsTests.cs` | 13 |
| `AnalysisSystem.Application.Tests/Configuration/ChineseNamingPolicyTests.cs` | 13 |

---

## 附录 B：培训准备清单

### B.1 培训前
- ☐ 准备 PPT（基于本大纲）
- ☐ 准备 Demo 项目（克隆代码库，确保能编译）
- ☐ 准备测试数据库（MySQL）
- ☐ 准备开发环境（Visual Studio / VS Code + .NET 8 SDK）

### B.2 培训中
- ☐ 投影/屏幕共享
- ☐ 实时演示：跑 `dotnet test` 看 91 个测试通过
- ☐ 演示一个完整的业务流程（修改配置 → 触发文件监控 → 算法解析 → 数据库）

### B.3 培训后
- ☐ 收集反馈表
- ☐ 分享培训录像
- ☐ 创建学习小组（钉钉/企业微信群）
- ☐ 布置课后作业（用 ABP 添加一个简单功能）

---

**文档版本**：V1.0
**适用项目版本**：AnalysisSystemABP0611（ABP 8.3.0 + .NET 8.0）
**作者建议**：根据实际项目情况调整时长和内容深度