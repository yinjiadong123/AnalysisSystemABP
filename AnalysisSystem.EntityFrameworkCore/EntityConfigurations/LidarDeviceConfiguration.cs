using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnalysisSystem.Domain.Aggregates;

namespace AnalysisSystem.EntityFrameworkCore.EntityConfigurations
{
    // EntityFrameworkCore/EntityConfigurations/LidarDeviceConfiguration.cs
    public class LidarDeviceConfiguration : IEntityTypeConfiguration<LidarDevice>
    {
        public void Configure(EntityTypeBuilder<LidarDevice> builder)
        {
            builder.ToTable("lidarinfo");

            builder.HasKey(x => x.LidarCode);

            builder.Property(x => x.LidarCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.LidarType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.SiteName)
                .HasMaxLength(100);

            builder.Property(x => x.Contact)
                .HasMaxLength(50);

            builder.Property(x => x.Tel)
                .HasMaxLength(20);

            builder.Property(x => x.Tel)
                .HasMaxLength(20);
            // 值对象配置
            //builder.OwnsOne(x => x.Location, nav =>
            //{
            //    nav.Property(l => l.Longitude).HasColumnName("Lon");
            //    nav.Property(l => l.Latitude).HasColumnName("Lat");

            //});
            //builder.OwnsOne(x => x.Location, location =>
            //{
            //    location.Property(l => l.Longitude).HasColumnName("Longitude");
            //    location.Property(l => l.Latitude).HasColumnName("Latitude");
            //    //location.Property(l => l.Altitude).HasColumnName("Altitude");
            //});
            // 索引
            builder.HasIndex(x => x.LidarCode).IsUnique();
        }
    }

   
}
