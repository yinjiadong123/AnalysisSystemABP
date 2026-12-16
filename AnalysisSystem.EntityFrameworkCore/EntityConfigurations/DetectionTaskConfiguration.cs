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
    public class DetectionTaskConfiguration : IEntityTypeConfiguration<DetectionTask>
    {
        public DetectionTaskConfiguration() { }
        public void Configure(EntityTypeBuilder<DetectionTask> builder)
        {
            builder.ToTable("detect_overview");

            builder.Ignore(x => x.Id);
            //builder.Ignore(x => x.ConcurrencyStamp);
            //builder.Ignore(x => x.ExtraProperties);
            builder.Property(x => x.ProcessId)
                .HasColumnName("PROCESS_ID")
                .HasMaxLength(255)
                .IsRequired();

            builder.HasKey(x => x.ProcessId);
            builder.HasIndex(x => x.ProcessId).IsUnique();
            builder.Property(x => x.DetectMode)
                .HasMaxLength(10);

            builder.Property(x => x.Remark)
                .HasMaxLength(255);
            builder.Property(x => x.StartTime);
            builder.Property(x => x.EndTime);
            builder.Property(x => x.FullAngle);
            #region 解决cannot be configured as owned because it has already been configured as a non-owned. 报错
            // 🔥 关键：先清除可能的冲突配置
            var model = builder.Metadata.Model;
            var processedDataEntity = model.FindEntityType(typeof(ProcessedData));
            if (processedDataEntity != null && !processedDataEntity.IsOwned())
            {
                // 从模型中移除 ProcessedData 作为实体的配置
                model.RemoveEntityType(processedDataEntity);
            }


            var stillDataEntity = model.FindEntityType(typeof(StillData));
            if (stillDataEntity != null && !stillDataEntity.IsOwned())
            {
                // 从模型中移除 StillData 作为实体的配置
                model.RemoveEntityType(stillDataEntity);
            }
            #endregion
            // 🔥 关键：显式忽略 ProcessedData 作为独立实体
            builder.Metadata.Model.RemoveEntityType(typeof(ProcessedData));

            #region lidar_data_process
            builder.OwnsMany(x => x.ProcessedDatas, pd =>
            {
                pd.ToTable("lidar_data_process");
                builder.Ignore(x => x.Id);
                // ✅ Owned Entity 必须有影子主键
                //pd.Property<Guid>("Id");
                //pd.HasKey("Id");

                // ❗ 外键只在这里定义一次
                pd.WithOwner()
                  .HasForeignKey("PROCESS_ID");
                //pd.Ignore(x => x.Content);

                pd.Property<DateTime>(x => x.DetectTime)
                  .HasColumnName("DetectTime")
                  .IsRequired();
                pd.HasKey("PROCESS_ID", "DetectTime");
                // 其他业务字段……
                // ✅ 正确配置嵌套值对象
                pd.OwnsOne(
                              //x=>x.Location,
                              //loc => {
                              //    loc.Property(c => c.Longitude)
                              //     .HasColumnType("float");
                              //    loc.Property(c => c.Latitude)
                              //    .HasColumnType("float");
                              //    loc.Ignore(c => c.Altitude);

                              //}
                              x => x.Content,
                              content =>
                              {
                                  content.Property(c => c.OrigionalA)
                                  .HasColumnName("OrigionalA")
                     .HasColumnType("longtext");

                                  content.Property(c => c.OrigionalB)
                                  .HasColumnName("OrigionalB")
                                      .HasColumnType("longtext");

                                  content.Property(c => c.OrigionalC).HasColumnName("OrigionalC")
                                       .HasColumnType("longtext");
                                  content.Property(c => c.ChAPRR).HasColumnName("ChAPRR")
                                      .HasColumnType("longtext");
                                  content.Property(c => c.ChBPRR).HasColumnName("ChBPRR")
                                      .HasColumnType("longtext");
                                  content.Property(c => c.ChCPRR).HasColumnName("ChCPRR")
                                      .HasColumnType("longtext");
                                  content.Ignore(c => c.CO3);
                                  content.Ignore(c => c.ExtinO3);
                                  content.Property(c => c.Extin532).HasColumnName("Extin532")
                                    .HasColumnType("longtext");
                                  content.Ignore(c => c.Extin355);
                                  content.Property(c => c.ChASNR).HasColumnName("ChASNR")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.ChBSNR).HasColumnName("ChBSNR")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.Depol).HasColumnName("Depol")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.PM10).HasColumnName("PM10")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.PM2dot5).HasColumnName("PM2dot5")
                                    .HasColumnType("longtext");
                                  //content.Property(c => c.PBL).HasColumnName("PBL")
                                  //.HasColumnType("float");
                                  content.Ignore(c => c.PBL);
                                  content.Property(c => c.Visibility).HasColumnName("Visibility").HasColumnType("float");
                                  content.Property(c => c.AOD).HasColumnName("AOD").HasColumnType("float"); 
                                  content.Ignore(c => c.B19);

                                  content.Property(c => c.CloudBase).HasColumnName("CloudBase")
                                    .HasColumnType("float");
                                  content.Property(c => c.CloudTop).HasColumnName("CloudTop")
                                    .HasColumnType("float");
                                  content.Property(c => c.CloudPeak).HasColumnName("CloudPeak")
                                    .HasColumnType("float");
                                  content.Property(c => c.Visibilities).HasColumnName("Visibilities")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.Feature).HasColumnName("Feature")
                                   .HasColumnType("float");
                                  content.Property(c => c.NorthAngle).HasColumnName("NorthAngle")
                                   .HasColumnType("float");
                                  content.Property(c => c.HeightInterval).HasColumnName("HeightInterval")
                                   .HasColumnType("float");
                                  content.Property(c => c.Hangle).HasColumnName("Hangle")
                                   .HasColumnType("float");
                                  content.Property(c => c.Vangle).HasColumnName("Vangle")
                                   .HasColumnType("float");
                                  content.Property(c => c.Longitude).HasColumnName("Longitude")
                                   .HasColumnType("float");
                                  content.Property(c => c.Latitude).HasColumnName("Latitude")
                                  .HasColumnType("float");
                                  content.Property(c => c.Altitude).HasColumnName("Altitude")
                                  .HasColumnType("float");
                                  
                              }
                     );
            });
            #endregion

            #region lidar_data_v_still
            builder.OwnsMany(x => x.StillDatas, pd =>
            {
                pd.ToTable("lidar_data_v_still");
                //builder.Ignore(x => x.Id);
                pd.WithOwner()
                   .HasForeignKey("PROCESS_ID");
                //pd.Ignore(x => x.Content);

                pd.Property<DateTime>(x => x.DetectTime)
                  .HasColumnName("DetectTime")
                  .IsRequired();
                pd.HasKey("PROCESS_ID", "DetectTime");
                // 其他业务字段……
                // ✅ 正确配置嵌套值对象
                pd.OwnsOne(
                              
                              x => x.Content,
                              content =>
                              {
                                  content.Property(c => c.OrigionalA)
                                  .HasColumnName("OrigionalA")
                     .HasColumnType("longtext");
                                 
                                  content.Property(c => c.OrigionalB)
                                  .HasColumnName("OrigionalB")
                                      .HasColumnType("longtext");

                                  content.Property(c => c.OrigionalC).HasColumnName("OrigionalC")
                                       .HasColumnType("longtext");
                                  content.Property(c => c.ChAPRR).HasColumnName("ChAPRR")
                                      .HasColumnType("longtext");
                                  content.Property(c => c.ChBPRR).HasColumnName("ChBPRR")
                                      .HasColumnType("longtext");
                                  content.Property(c => c.ChCPRR).HasColumnName("ChCPRR")
                                      .HasColumnType("longtext");
                                  content.Ignore(c => c.CO3);
                                  content.Ignore(c => c.ExtinO3);
                                  content.Property(c => c.Extin532).HasColumnName("Extin532")
                                    .HasColumnType("longtext");
                                  content.Ignore(c => c.Extin355);
                                  content.Property(c => c.ChASNR).HasColumnName("ChASNR")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.ChBSNR).HasColumnName("ChBSNR")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.Depol).HasColumnName("Depol")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.PM10).HasColumnName("PM10")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.PM2dot5).HasColumnName("PM2dot5")
                                    .HasColumnType("longtext");
                                  //content.Property(c => c.PBL).HasColumnName("PBL")
                                  //.HasColumnType("float");
                                  content.Ignore(c=>c.PBL);
                                  content.Property(c => c.Visibility).HasColumnName("Visibility").HasColumnType("float");
                                  content.Property(c => c.AOD).HasColumnName("AOD").HasColumnType("float");
                                  content.Ignore(c => c.B19);
                                  content.Ignore(c => c.Feature);
                                  content.Property(c => c.CloudBase).HasColumnName("CloudBase")
                                    .HasColumnType("float");
                                  content.Property(c => c.CloudTop).HasColumnName("CloudTop")
                                    .HasColumnType("float");
                                  content.Property(c => c.CloudPeak).HasColumnName("CloudPeak")
                                    .HasColumnType("float");
                                  content.Property(c => c.Visibilities).HasColumnName("Visibilities")
                                    .HasColumnType("longtext");
                                  content.Property(c => c.NorthAngle).HasColumnName("NorthAngle")
                                   .HasColumnType("float");
                                  content.Property(c => c.HeightInterval).HasColumnName("HeightInterval")
                                   .HasColumnType("float");
                                  content.Ignore(c => c.Hangle);
                                  content.Ignore(c => c.NorthAngle);
                                  content.Property(c => c.Vangle).HasColumnName("Vangle")
                                   .HasColumnType("float");
                                  content.Property(c => c.Longitude).HasColumnName("Longitude")
                                   .HasColumnType("float");
                                  content.Property(c => c.Latitude).HasColumnName("Latitude")
                                  .HasColumnType("float");
                                  content.Property(c => c.Altitude).HasColumnName("Altitude")
                                  .HasColumnType("float");

                              }
                     );
            });
            #endregion
        }

       
    }
}
