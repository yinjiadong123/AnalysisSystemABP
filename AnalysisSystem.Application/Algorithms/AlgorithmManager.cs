//using AlgorithmEx;
//using AlgorithmEx.Model;
//using AlgorithmEx.Tool;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Services;
using Volo.Abp.Guids;

namespace AnalysisSystem.Application.Algorithms
{
    [Dependency(ServiceLifetime.Singleton)]
    public class AlgorithmManager : DomainService
    {
        //private AlgorithmBase algorithmBase;

        public AlgorithmManager(IConfiguration configuration)
        {
           //var lidartype= configuration.GetValue<string>("LidarType");
           // algorithmBase = AssemblyHelper.GetChild<AlgorithmBase>(lidartype);
           // algorithmBase.LidarType =(LIDARTYPE)Enum.Parse(typeof(LIDARTYPE),lidartype);
        }
        // 模拟解析和反演逻辑
        //public async Task<AlgorithmBase> ProcessRawDataAsync(string rawDataPath)
        //{
        //    //// 1. 解析原始数据 (迁移原 WPF 逻辑)
        //    //var rawInfo = ParseRawFile(rawDataPath);

        //    //// 2. 创建算法任务实体
        //    //var algorithm = new Algorithm(GuidGenerator.Create(), rawInfo.Name, rawInfo.DeviceId, rawInfo.Time);

        //    //// 3. 调用算法反演 (Extinction)
        //    //var extinctionData = CalculateExtinction(rawInfo.Data);
        //    //algorithm.AddDataProduct("Extinction", "1/km", extinctionData, 100);

        //    //// 4. 调用算法反演 (Depolarization)
        //    //var depolData = CalculateDepolarization(rawInfo.Data);
        //    //algorithm.AddDataProduct("Depolarization", "", depolData, 100);

        //    // 5. 触发领域事件 (新增)
        //    // 实际项目中，建议在 AggregateRoot 内部 AddLocalEvent，或者在这里 Publish
        //    // await EventBus.PublishAsync(new AlgorithmProcessedEvent(algorithm.Id));
        //    algorithmBase.DataAnalsis(rawDataPath);
        //    return algorithmBase;
        //}

        private dynamic ParseRawFile(string path)
        {
            // 实现文件读取逻辑
            return new { Name = "Obs_001", DeviceId = "Lidar_A", Time = DateTime.Now, Data = new double[1000] };
        }

        private double[] CalculateExtinction(double[] rawData)
        {
            // 实现消光算法
            return new double[100];
        }

        private double[] CalculateDepolarization(double[] rawData)
        {
            // 实现退偏算法
            return new double[100];
        }
    }
}
