using AnalysisSystem.Domain.Aggregates;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.EntityFrameworkCore.EntityConfigurations
{
    //internal class StillDataConfiguration : IEntityTypeConfiguration<StillData>
    //{
    //    public void Configure(EntityTypeBuilder<StillData> builder)
    //    {
    //        builder.ToTable("lidar_data_v_still");

    //        //builder.HasOne(x => x.DetectionTask)
    //        //    .WithMany(x => x.StillDatas)
    //        //    .HasForeignKey(x => x.ProcessID) // 如果 ProcessID 是字符串
    //        //    .HasPrincipalKey(x => x.ProcessId) // 明确指定引用 DetectionTask.ProcessId
    //        //    .OnDelete(DeleteBehavior.Cascade);

    //        builder.Property(x => x.ProcessID)
    //            .IsRequired()
    //            .HasMaxLength(255);
    //        builder.Property(x => x.LidarCode)
    //            .HasMaxLength(50);
    //        builder.Property(x => x.OrigionalA)
    //            .HasColumnType("longtext");

    //        builder.Property(x => x.OrigionalB)
    //            .HasColumnType("longtext");

    //        builder.Property(x => x.OrigionalC)
    //             .HasColumnType("longtext");
    //        builder.Property(x => x.ChAPRR)
    //            .HasColumnType("longtext");
    //        builder.Property(x => x.ChBPRR)
    //            .HasColumnType("longtext");
    //        builder.Property(x => x.ChCPRR)
    //            .HasColumnType("longtext");
    //        builder.Property(x => x.CO3)
    //            .HasColumnType("longtext");
    //        builder.Property(x => x.ExtinO3)
    //            .HasColumnType("longtext");
    //        builder.Property(x => x.Extin532)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.Extin355)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.ChASNR)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.ChBSNR)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.Depol)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.Pm10)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.PM2dot5)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.PBL)
    //            .HasMaxLength(255);
    //        builder.Property(x => x.Visibility)
    //          .HasColumnType("float");
    //        builder.Property(x => x.AOD)
    //          .HasColumnType("float");
    //        builder.Property(x => x.CloudBase)
    //          .HasColumnType("float");
    //        builder.Property(x => x.CloudTop)
    //          .HasColumnType("float");
    //        builder.Property(x => x.CloudPeak)
    //          .HasColumnType("float");
    //        builder.Property(x => x.Visibilities)
    //          .HasColumnType("longtext");
    //        builder.Property(x => x.Feature)
    //         .HasColumnType("float");
    //        builder.Property(x => x.NorthAngle)
    //         .HasColumnType("float");
    //        builder.Property(x => x.HeightInterval)
    //         .HasColumnType("float");
    //        builder.Property(x => x.Hangle)
    //         .HasColumnType("float");
    //        builder.Property(x => x.Vangle)
    //         .HasColumnType("float");
    //        builder.Property(x => x.Longitude)
    //         .HasColumnType("float");
    //        builder.Property(x => x.Latitude)
    //        .HasColumnType("float");
    //        builder.Property(x => x.Altitude)
    //        .HasColumnType("float");
    //        builder.Property(x => x.DetectTime)
    //        .HasColumnType("datetime");
    //    }
    //}
}
