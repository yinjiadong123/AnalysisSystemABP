using AnalysisSystem.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;

namespace AnalysisSystem.EntityFrameworkCore.EntityConfigurations
{
    public class WindyDetectionTaskConfiguration : IEntityTypeConfiguration<WindyDetectionTask>
    {
        public void Configure(EntityTypeBuilder<WindyDetectionTask> builder)
        {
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
            builder.Property(x => x.LidarCode)
               .HasColumnName("lidar_code")
               .HasMaxLength(10);
            builder.Property(x => x.DetectMode)
                .HasColumnName("detect_mode")
                .HasMaxLength(50);

            builder.Property(x => x.Remark)
                .HasColumnName("remark")
                .HasMaxLength(255);
            builder.Property(x => x.StartTime)
            .HasColumnName("start_time");
            builder.Property(x => x.EndTime)
            .HasColumnName("end_time");
            builder.Property(x => x.StartAngle)
                .HasColumnName("start_angle");
            builder.Property(x => x.EndAngle)
                .HasColumnName("end_angle");
            builder.Property(x => x.StepAngle)
                .HasColumnName("interval_angle");

            builder.HasMany(x => x.WindyRawDatas)
                .WithOne()
                .HasForeignKey("process_id")
                .HasPrincipalKey(x => x.ProcessId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
