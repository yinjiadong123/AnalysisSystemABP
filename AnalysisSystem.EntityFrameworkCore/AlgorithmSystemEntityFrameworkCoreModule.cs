using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp;
using Microsoft.Extensions.DependencyInjection;
using AnalysisSystem.Domain;
using Volo.Abp.EntityFrameworkCore.MySQL;
using Microsoft.EntityFrameworkCore;
using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp.Data;

namespace AnalysisSystem.EntityFrameworkCore
{
    /// <summary>
    /// EF Core 模块：统一下沉数据库 Provider 装配。
    /// 支持 MySQL（默认 / 回滚）与 Kingbase（人大金仓 V009R001）双 Provider，
    /// 通过 <c>Database:Provider</c> 配置项切换；连接串分别位于
    /// <c>ConnectionStrings:Default / Windy</c>，Kingbase 走同一组连接名
    /// （即 Kdbndp 兼容 PostgreSQL 连接串风格），如需区分可在 appsettings 中
    /// 改用 <c>ConnectionStrings:Kingbase_Default / Kingbase_Windy</c>。
    /// </summary>
    [DependsOn(
        typeof(AlgorithmSystemDomainModule),
        typeof(AbpEntityFrameworkCoreModule),
        typeof(AbpEntityFrameworkCoreMySQLModule)
    )]
    public class AlgorithmSystemEntityFrameworkCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();

            // 解析 Provider：默认 MySql，向下兼容
            var provider = configuration["Database:Provider"];
            if (string.IsNullOrWhiteSpace(provider))
            {
                provider = "MySql";
            }

            var defaultConnection = ResolveConnectionString(configuration, provider, "Default");
            var windyConnection   = ResolveConnectionString(configuration, provider, "Windy");

            var mySqlVersion = ResolveMySqlVersion(configuration);

            Configure<AbpDbContextOptions>(options =>
            {
                options.Configure<AnalysisSystemDbContext>(abpContext =>
                {
                    ApplyProvider(
                        abpContext.DbContextOptions,
                        provider,
                        defaultConnection,
                        mySqlVersion);
                });

                options.Configure<WindyAnalysisSystemDbContext>(abpContext =>
                {
                    ApplyProvider(
                        abpContext.DbContextOptions,
                        provider,
                        windyConnection,
                        mySqlVersion);
                });
            });
        }

        public override void OnPostApplicationInitialization(ApplicationInitializationContext context)
        {
            // 应用启动时自动迁移数据库（可选）
            //var dbContext = context.ServiceProvider.GetRequiredService<AnalysisSystemDbContext>();
            //dbContext.Database.Migrate();
        }

        /// <summary>
        /// 根据 <paramref name="provider"/> 选择 MySQL 或 Kingbase 装配。
        /// </summary>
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

        private static string ResolveConnectionString(
            IConfiguration configuration,
            string provider,
            string name)
        {
            // 优先使用 Provider 专属连接名（Kingbase_Default / MySql_Default 等），
            // 缺省时回退到统一的 Default / Windy。
            var providerSpecific = configuration.GetConnectionString($"{provider}_{name}");
            if (!string.IsNullOrWhiteSpace(providerSpecific))
            {
                return providerSpecific;
            }

            return configuration.GetConnectionString(name);
        }

        private static ServerVersion ResolveMySqlVersion(IConfiguration configuration)
        {
            var versionString = configuration["Database:MySql:Version"];
            if (!string.IsNullOrWhiteSpace(versionString)
                && Version.TryParse(versionString, out var version))
            {
                return new MySqlServerVersion(version);
            }

            // 默认按 8.0 装配，避免启动期主动连接数据库探测版本
            return new MySqlServerVersion(new Version(8, 0, 21));
        }
    }
}
