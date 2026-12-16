using AnalysisSystem.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.EntityFrameworkCore.EntityConfigurations
{
    public class WindyDeviceStatusConfiguration : IEntityTypeConfiguration<WindyDeviceStatus>
    {
        public void Configure(EntityTypeBuilder<WindyDeviceStatus> builder)
        {
            builder.ToTable("t_device_status");

            builder.Ignore(x => x.Id);
            builder.Ignore(x => x.FullName);
            //builder.Ignore(x => x.ConcurrencyStamp);
            //builder.Ignore(x => x.ExtraProperties);
            builder.Property(c => c.StatusInfo)
                                 .HasColumnName("statusInfo")
                    .HasColumnType("longtext");

            builder.HasKey(x => x.FileName);
            builder.HasIndex(x => x.FileName).IsUnique();
            builder.Property(x => x.FileName)
                .HasColumnName("fileName")
                .HasMaxLength(200);
            builder.Property<DateTime>(x => x.CreateTime)
                   .HasColumnName("createTime");
            builder.Property(x => x.LidarCode)
                .HasColumnName("lidarCode")
                .HasMaxLength(200);

        }
    }
}
