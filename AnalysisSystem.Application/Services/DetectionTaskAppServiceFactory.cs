using AlgorithmEx.Model;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace AnalysisSystem.Application.Services
{
    /// <summary>
    /// 依据各 AppService 实现上的 [RadarType] 特性建立 雷达类型 -> 应用服务 的映射，
    /// 与算法层 AlgorithmFactoryRegistry 采用同一套注册概念。新增雷达类型只需在相应
    /// AppService 上标注 [RadarType(...)]，无需修改本工厂。
    /// </summary>
    public class DetectionTaskAppServiceFactory : IDetectionTaskAppServiceFactory
    {
        private readonly Dictionary<LIDARTYPE, IDetectionTaskAppService> _appServices = new();

        public DetectionTaskAppServiceFactory(
            IAerosolDetectionTaskAppService aerosolAppService,
            IWindyDetectionTaskAppService windyAppService)
        {
            Register(aerosolAppService);
            Register(windyAppService);
        }

        private void Register(IDetectionTaskAppService appService)
        {
            foreach (var attr in appService.GetType().GetCustomAttributes<RadarTypeAttribute>())
            {
                _appServices[attr.RadarType] = appService;
            }
        }

        public IDetectionTaskAppService GetAppService(LIDARTYPE radarType)
        {
            if (_appServices.TryGetValue(radarType, out var appService))
            {
                return appService;
            }

            throw new NotSupportedException($"未注册雷达类型 {radarType} 的应用服务（请在对应服务上标注 [RadarType]）");
        }
    }
}
