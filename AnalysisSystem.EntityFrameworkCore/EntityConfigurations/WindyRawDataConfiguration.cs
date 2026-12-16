using AnalysisSystem.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalysisSystem.EntityFrameworkCore.EntityConfigurations
{
    public class WindyRawDataConfiguration : IEntityTypeConfiguration<WindyRawData>
    {
        public void Configure(EntityTypeBuilder<WindyRawData> builder)
        {
            builder.ToTable("t_lidar_data");

            builder.Ignore(x => x.lidar_code);

            //builder.Property(x => x.lidar_code)
            //    .HasColumnName("lidar_code")
            //    .HasMaxLength(255);

            builder.Property(x => x.process_id)
                .HasColumnName("process_id")
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.detect_time)
                .HasColumnName("detect_time")
                .IsRequired();

            builder.Property(x => x.data_path)
                .HasColumnName("data_path")
                .HasMaxLength(500);

            builder.Property(x => x.source_type)
                .HasColumnName("source_type");

            builder.Property(x => x.data_type)
                .HasColumnName("data_type");

            builder.HasKey("process_id", "detect_time", "data_type");
        }
    }
}
