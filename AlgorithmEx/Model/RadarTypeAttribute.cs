using System;

namespace AlgorithmEx.Model
{
    /// <summary>
    /// 标注某类型所服务的雷达类型。供 <see cref="AlgorithmEx.AlgorithmFactoryRegistry"/>
    /// 及业务层服务工厂统一发现并注册，算法层与应用服务层共用同一套注册概念。
    /// 新增雷达类型只需在相应实现上标注本特性（可标注多个），无需修改任何 switch 分支。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class RadarTypeAttribute : Attribute
    {
        /// <summary>
        /// 该实现所支持的雷达类型
        /// </summary>
        public LIDARTYPE RadarType { get; }

        public RadarTypeAttribute(LIDARTYPE radarType)
        {
            RadarType = radarType;
        }
    }
}
