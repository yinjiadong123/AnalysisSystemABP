using AnalysisSystem.Domain.Aggregates;
using AnalysisSystem.Domain.Models;
using AnalysisSystem.Domain.ValueObjects;
using AnalysisSystem.EntityFrameworkCore.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace AnalysisSystem.EntityFrameworkCore
{
    [ConnectionStringName("Windy")]
    public class WindyAnalysisSystemDbContext : AbpDbContext<WindyAnalysisSystemDbContext>
    {
        //public DbSet<LidarDevice> LidarDevices { get; set; }
        public DbSet<WindyDetectionTask> DetectionTasks { get; set; }
        public DbSet<WindyDeviceStatus> WindyDeviceStatuses { get; set; }
        public DbSet<WindyRawData> WindyRawDatas { get; set; }
       
        private readonly ILogger<WindyAnalysisSystemDbContext> _logger;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // 先确保 TaskTimeRange 不会被误认为实体
            builder.ApplyConfiguration(new WindyDetectionTaskConfiguration());
            builder.ApplyConfiguration(new WindyDeviceStatusConfiguration());
            builder.ApplyConfiguration(new WindyRawDataConfiguration());

            //禁止查询自动加载数据
            builder.Entity<WindyDetectionTask>(b =>
            {
                // ... 其他配置
                b.Navigation(e => e.WindyRawDatas)
                    .AutoInclude(false); // ❌ 禁止自动加载

            });

        }
        //public DbSet<DetectOverview> DetectOverviews { get; set; }


        public WindyAnalysisSystemDbContext(DbContextOptions<WindyAnalysisSystemDbContext> options, ILogger<WindyAnalysisSystemDbContext> logger) : base(options)
        {
            _logger = logger;
            _logger.LogInformation("AlgorithmSystemDbContext 已创建");
        }
       
    }
}
