using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Models;
using AnalysisSystem.Domain.ValueObjects;
using AnalysisSystem.EntityFrameworkCore.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Volo.Abp.EntityFrameworkCore;

namespace AnalysisSystem.EntityFrameworkCore
{
    public class AnalysisSystemDbContext : AbpDbContext<AnalysisSystemDbContext>
    {
        //public DbSet<LidarDevice> LidarDevices { get; set; }
        public DbSet<DetectionTask> DetectionTasks { get; set; }
       
        private readonly ILogger<AnalysisSystemDbContext> _logger;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // 先确保 TaskTimeRange 不会被误认为实体

            builder.ApplyConfiguration(new DetectionTaskConfiguration());
           
            // 调试：查看 DetectionTask 的所有属性
            //builder.Ignore("LidarDeviceId1");
            //builder.Ignore<ProcessedData>();
            //禁止查询自动加载数据
            builder.Entity<DetectionTask>(b =>
            {
                // ... 其他配置
                b.Navigation(e => e.ProcessedDatas)
                    .AutoInclude(false); // ❌ 禁止自动加载
                b.Navigation(e => e.StillDatas)
                    .AutoInclude(false);
            });
        
        }
        //public DbSet<DetectOverview> DetectOverviews { get; set; }


        public AnalysisSystemDbContext(DbContextOptions<AnalysisSystemDbContext> options, ILogger<AnalysisSystemDbContext> logger) : base(options)
        {
            _logger = logger;
            _logger.LogInformation("AlgorithmSystemDbContext 已创建");
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        _logger.LogWarning("DbContextOptions 未配置，使用默认配置");

        //        // 开发环境默认配置
        //        optionsBuilder.UseMySql(
        //            "Server=127.0.0.1;Database=lidardb_vis;Uid=root;Pwd=CHANGE_ME;",
        //        new MySqlServerVersion(new Version(8, 0, 21)));

        //        // 启用详细日志
        //        optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        //        optionsBuilder.EnableSensitiveDataLogging();
        //        optionsBuilder.EnableDetailedErrors();
        //    }

        //    base.OnConfiguring(optionsBuilder);
        //}

    }
}
