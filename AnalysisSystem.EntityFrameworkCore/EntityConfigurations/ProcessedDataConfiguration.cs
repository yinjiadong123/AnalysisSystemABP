using AnalysisSystem.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.EntityFrameworkCore.EntityConfigurations
{
    //public class ProcessedDataConfiguration
    //: IEntityTypeConfiguration<ProcessedData>
    //{
    //    public void Configure(EntityTypeBuilder<ProcessedData> builder)
    //    {
    //        builder.ToTable("lidar_data_process");

    //        builder.HasKey(x => new { x.ProcessID, x.DetectTime });

    //        builder.Property(x => x.ProcessID)
    //               .HasColumnName("PROCESS_ID")
    //               .HasMaxLength(255)
    //               .IsRequired();

    //        builder.Property(x => x.DetectTime)
    //               .HasColumnName("DetectTime")
    //               .IsRequired();

            
    //    }
    //}

    //internal class ProcessedDataConfiguration : IEntityTypeConfiguration<ProcessedData>
    //{
    //    public void Configure(EntityTypeBuilder<ProcessedData> builder)
    //    {
    //        // 使用 ProcessId 作为外键，引用 DetectionTask.ProcessId
    //        //builder.HasOne(x => x.DetectionTask)
    //        //    .WithMany(x => x.ProcessedDatas)
    //        //    .HasForeignKey(x => x.ProcessID) // 如果 ProcessID 是字符串
    //        //    .HasPrincipalKey(x => x.ProcessId) // 明确指定引用 DetectionTask.ProcessId
    //        //    .OnDelete(DeleteBehavior.Cascade);
    //        builder.ToTable("lidar_data_process");
    //        builder.Ignore("ConcurrencyStamp");
    //        builder.Ignore("CreationTime");
    //        builder.Ignore("CreatorId");
    //        builder.Ignore("DeleterId");
    //        builder.Ignore("DeletionTime");
    //        builder.Ignore("ExtraProperties");
    //        builder.Ignore("IsDeleted");
    //        builder.Ignore("LastModificationTime");
    //        builder.Ignore("LastModifierId");
    //        builder.Ignore("LidarDeviceId");
    //        builder.Ignore("Id");
    //        builder.Ignore(x => x.Id);
    //        builder.HasKey(x => new { x.ProcessID, x.DetectTime });
    //        //builder.HasAlternateKey(x => new { x.ProcessID, x.DetectTime });
    //        builder.Property(x => x.ProcessID)
    //            .IsRequired()
    //            .HasColumnName("PROCESS_ID")
    //            .HasMaxLength(255);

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
    //        builder.Property(x => x.PM10)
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
