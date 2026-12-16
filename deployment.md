# AnalysisSystemABP 部署手册

## 1. 系统概述

AnalysisSystemABP 是一个基于 Volo ABP 框架的多雷达兼容 lidar 数据处理后端平台。

### 1.1 支持的雷达类型
- **MPL**: 多波长拉曼激光雷达
- **Windy**: 风场探测雷达
- **HPL**: 高功率激光雷达
- **O3/O3_2**: 臭氧探测激光雷达
- **VIS**: 可见光激光雷达
- **AGHJ**: 大气气体激光雷达
- **Multi**: 多功能雷达
- **Flux**: 通量测量雷达

### 1.2 技术栈
| 组件 | 技术 |
|------|------|
| 框架 | ASP.NET Core 8.0 + ABP 8.3.0 |
| 数据库 | MySQL 8.0 |
| ORM | Entity Framework Core (MySQL Provider) |
| 日志 | Serilog |
| API文档 | Swagger/OpenAPI |
| 依赖注入 | Autofac |

### 1.3 项目架构
```
AnalysisSystemABP/
├── AnalysisSystem.sln
├── AnalysisSystem/                     # WPF 桌面应用
├── AnalysisSystem.Application/         # 应用层
├── AnalysisSystem.Application.Contracts/# 应用层接口定义
├── AnalysisSystem.Domain/              # 领域层
├── AnalysisSystem.EntityFrameworkCore/ # 实体框架层
├── AnalysisSystem.HttpApi.Host/        # HTTP API 主机
├── AlgorithmSystem.Infrastructure/     # 算法系统基础设施层
├── AlgorithmEx/                       # 算法执行模块
└── WindyDataStandardFormatLib/         # Windy 数据标准格式库
```

## 2. 环境要求

### 2.1 运行时要求
- **.NET SDK**: 8.0 或更高版本
- **.NET Runtime**: net8.0-windows (用于 WPF)
- **数据库**: MySQL 8.0.28 或兼容版本

### 2.2 开发环境要求
- Windows 10/11
- Visual Studio 2022 (推荐) 或 VS Code
- MySQL Server (本地或远程)

## 3. 数据库配置

### 3.1 创建数据库
```sql
-- 创建主数据库 (Visual Lidar Data)
CREATE DATABASE IF NOT EXISTS AnalysisSystem
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- 创建 Windy 雷达数据库
CREATE DATABASE IF NOT EXISTS AnalysisSystemWindy
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- 创建用户并授权
CREATE USER 'analysissystem'@'localhost' IDENTIFIED BY 'YourStrongPassword!';
GRANT ALL PRIVILEGES ON AnalysisSystem.* TO 'analysissystem'@'localhost';
GRANT ALL PRIVILEGES ON AnalysisSystemWindy.* TO 'analysissystem'@'localhost';
FLUSH PRIVILEGES;
```

### 3.2 连接字符串配置
文件: `AnalysisSystem.HttpApi.Host/appsettings.json`
```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Port=3306;Database=AnalysisSystem;User=root;Password=CHANGE_ME;",
    "Windy": "Server=localhost;Port=3306;Database=AnalysisSystemWindy;User=root;Password=CHANGE_ME;"
  }
}
```

## 4. 部署步骤

### 4.1 获取源代码
```bash
git clone <repository_url>
cd AnalysisSystemABP
```

### 4.2 还原依赖项
```bash
dotnet restore AnalysisSystem.sln
```

### 4.3 编译项目
```bash
# Debug 模式编译
dotnet build AnalysisSystem.sln --configuration Debug

# Release 模式编译
dotnet build AnalysisSystem.sln --configuration Release
```

### 4.4 运行数据库迁移
```bash
# 使用 EF Core 工具迁移
dotnet ef database update --project AnalysisSystem.EntityFrameworkCore

# 或手动执行 SQL 脚本（如果提供）
```

## 5. 启动服务

### 5.1 开发环境启动
```bash
cd AnalysisSystem.HttpApi.Host
dotnet run
```

服务启动后将显示:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:55887
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:55888
info: Microsoft.Hosting.Lifetime[0]
      Application started.
```

### 5.2 生产环境部署

#### 5.2.1 发布应用
```bash
# 发布到文件夹
dotnet publish AnalysisSystem.HttpApi.Host/AnalysisSystem.HttpApi.Host.csproj \
  --configuration Release \
  --output ./publish

# 自包含发布（包含 .NET 运行时）
dotnet publish AnalysisSystem.HttpApi.Host/AnalysisSystem.HttpApi.Host.csproj \
  --configuration Release \
  --runtime win-x64 \
  --self-contained true \
  --output ./publish
```

#### 5.2.2 创建 Windows 服务
```powershell
# 使用 NSSM 创建 Windows 服务
nssm install AnalysisSystemABP "C:\publish\AnalysisSystem.HttpApi.Host.exe"
nssm set AnalysisSystemABP AppDirectory "C:\publish"
nssm set AnalysisSystemABP DisplayName "AnalysisSystem ABP"
nssm set AnalysisSystemABP Description "Lidar Data Processing Backend Service"
```

#### 5.2.3 使用 IIS 部署
1. 安装 ASP.NET Core 模块
2. 创建站点并配置应用程序池
3. 配置反向代理或直接托管

### 5.3 Docker 部署（如适用）

#### Dockerfile 示例
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AnalysisSystem.HttpApi.Host/AnalysisSystem.HttpApi.Host.csproj", "AnalysisSystem.HttpApi.Host/"]
COPY ["AnalysisSystem.Application/AnalysisSystem.Application.csproj", "AnalysisSystem.Application/"]
COPY ["AnalysisSystem.EntityFrameworkCore/AnalysisSystem.EntityFrameworkCore.csproj", "AnalysisSystem.EntityFrameworkCore/"]
RUN dotnet restore "AnalysisSystem.HttpApi.Host/AnalysisSystem.HttpApi.Host.csproj"

COPY . .
WORKDIR "/src/AnalysisSystem.HttpApi.Host"
RUN dotnet build "AnalysisSystem.HttpApi.Host.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AnalysisSystem.HttpApi.Host.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AnalysisSystem.HttpApi.Host.dll"]
```

构建并运行:
```bash
docker build -t analysissystemabp .
docker run -d -p 55888:80 -p 55887:443 analysissystemabp
```

## 6. 配置说明

### 6.1 应用配置
文件: `AnalysisSystem.HttpApi.Host/appsettings.json`

| 配置项 | 说明 | 默认值 |
|--------|------|--------|
| `ConnectionStrings.Default` | 主数据库连接 | localhost:3306/AnalysisSystem |
| `ConnectionStrings.Windy` | Windy数据库连接 | localhost:3306/AnalysisSystemWindy |
| `App.SelfUrl` | 应用自URL | http://localhost:5000 |
| `App.CorsOrigins` | CORS允许的源 | localhost:3000,4200 |
| `Swagger.Enabled` | 是否启用Swagger | true |

### 6.2 日志配置
日志文件位置: `Logs/log-{Date}.txt`
- 控制台输出: 实时日志
- 文件输出: 按天滚动，保留30天
- 日志级别: Information (默认)

### 6.3 环境变量
```bash
# 设置数据库连接
export ConnectionStrings__Default="Server=myserver;Port=3306;Database=AnalysisSystem;User=root;Password=CHANGE_ME"

# 设置监听端口
export ASPNETCORE_URLS="http://0.0.0.0:55888"

# 设置环境
export ASPNETCORE_ENVIRONMENT="Production"
```

## 7. API 访问

### 7.1 端点列表

| 端点 | 方法 | 说明 |
|------|------|------|
| `/health` | GET | 健康检查 |
| `/swagger` | GET | Swagger UI |
| `/swagger/v1/swagger.json` | GET | OpenAPI 规范 |

### 7.2 API 文档
开发环境访问: http://localhost:55888/swagger

### 7.3 认证
API Key 认证:
- Header Name: `X-Api-Key`
- 在 Swagger UI 中配置

## 8. 安全配置

### 8.1 生产环境建议
1. **HTTPS**: 配置 SSL/TLS 证书
2. **防火墙**: 限制访问端口
3. **数据库**: 使用强密码，定期更换
4. **CORS**: 仅允许受信任的域名
5. **API Key**: 定期更新

### 8.2 SSL 证书配置
```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://0.0.0.0:55887",
        "Certificate": {
          "Path": "/path/to/certificate.pfx",
          "Password": "CHANGE_ME"
        }
      }
    }
  }
}
```

## 9. 监控与维护

### 9.1 日志位置
- 开发环境: `AnalysisSystem.HttpApi.Host/bin/Debug/net8.0/Logs/`
- 生产环境: `./Logs/`（与应用目录平级）

### 9.2 健康检查
```bash
curl http://localhost:55888/health
```

### 9.3 常见问题排查

| 问题 | 可能原因 | 解决方案 |
|------|----------|----------|
| 无法连接数据库 | MySQL服务未启动 | 检查MySQL服务状态 |
| 端口被占用 | 55887/55888已被占用 | 修改 `appsettings.json` 中的端口 |
| Swagger无法访问 | 未启用Swagger | 确认 `Swagger.Enabled: true` |
| 日志无输出 | 日志级别设置过低 | 调整 Serilog 配置 |

## 10. 项目结构详解

### 10.1 核心模块

#### AnalysisSystem.Domain
领域层，包含核心业务实体和接口。

#### AnalysisSystem.Application
应用层，实现业务逻辑和用例。

#### AnalysisSystem.Application.Contracts
应用层接口定义，供外部调用。

#### AnalysisSystem.EntityFrameworkCore
数据访问层，基于 EF Core 实现。

#### AnalysisSystem.HttpApi.Host
HTTP API 主机，运行 Web 服务。

### 10.2 算法模块

#### AlgorithmSystem.Infrastructure
算法系统基础设施，包含数据仓库实现。

#### AlgorithmEx
算法执行模块，处理具体算法逻辑。

#### WindyDataStandardFormatLib
Windy 数据标准格式库，数据解析和转换。

### 10.3 桌面应用

#### AnalysisSystem (WPF)
Windows 桌面应用程序，提供用户界面。

## 11. 版本信息

- .NET: 8.0
- ABP Framework: 8.3.0
- MySQL: 8.0.28
- Serilog: 8.0.0
- Swagger: 6.5.0

---

文档版本: 1.0
最后更新: 2026-06-02