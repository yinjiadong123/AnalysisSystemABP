using AlgorithmEx.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AlgorithmEx
{
    /// <summary>
    /// 基于 [RadarType] 特性的算法工厂注册表。
    /// 扫描已加载程序集中继承 <see cref="AlgorithmBase"/> 且标注 <see cref="RadarTypeAttribute"/> 的类型，
    /// 按 <see cref="LIDARTYPE"/> 建立映射，实现新增雷达零侵入扩展。
    /// </summary>
    /// <remarks>
    /// 扩展方式：
    /// 1. 新建算法类继承 AlgorithmBase；
    /// 2. 在类上标注 [RadarType(LIDARTYPE.XXX)]；
    /// 3. 无需修改任何 switch / 工厂代码，重启即可生效。
    /// 对于无法通过特性扫描的场景（如外部插件 DLL），可调用 <see cref="Register"/> 手动注册。
    /// </remarks>
    public static class AlgorithmFactoryRegistry
    {
        private static readonly Dictionary<LIDARTYPE, Type> _registry = new Dictionary<LIDARTYPE, Type>();
        private static readonly object _lock = new object();
        private static bool _initialized = false;

        /// <summary>
        /// 确保注册表已初始化（首次访问时扫描已加载程序集）。
        /// </summary>
        public static void EnsureInitialized()
        {
            if (_initialized) return;
            lock (_lock)
            {
                if (_initialized) return;
                BuildRegistry();
                _initialized = true;
            }
        }

        /// <summary>
        /// 扫描已加载程序集，构建 雷达类型 -> 算法类型 映射。
        /// </summary>
        private static void BuildRegistry()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException)
                {
                    // 部分程序集类型加载失败时跳过，不影响其它程序集扫描
                    continue;
                }

                foreach (var type in types)
                {
                    if (type.IsAbstract) continue;
                    if (!typeof(AlgorithmBase).IsAssignableFrom(type)) continue;

                      // 一个实现可标注多个 [RadarType]，同一雷达类型只保留首次注册的实现
                    foreach (var attr in type.GetCustomAttributes<RadarTypeAttribute>())
                    {
                        if (!_registry.ContainsKey(attr.RadarType))
                        {
                            _registry[attr.RadarType] = type;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 根据雷达类型创建算法实例。
        /// </summary>
        /// <param name="radarType">雷达类型</param>
        /// <returns>算法实例</returns>
        /// <exception cref="NotSupportedException">未找到标注 [RadarType] 的算法实现时抛出。</exception>
        public static AlgorithmBase Create(LIDARTYPE radarType)
        {
            EnsureInitialized();

            if (_registry.TryGetValue(radarType, out var type))
            {
                return (AlgorithmBase)Activator.CreateInstance(type);
            }

            throw new NotSupportedException(
                $"不支持的雷达类型: {radarType}（未找到标注 [RadarType] 的算法实现）");
        }

        /// <summary>
        /// 手动注册算法类型（用于无法通过特性扫描的场景，如外部插件 DLL）。
        /// </summary>
        /// <param name="radarType">雷达类型</param>
        /// <param name="algorithmType">算法类型，必须继承 AlgorithmBase</param>
        public static void Register(LIDARTYPE radarType, Type algorithmType)
        {
            EnsureInitialized();
            if (!typeof(AlgorithmBase).IsAssignableFrom(algorithmType))
            {
                throw new ArgumentException(
                    $"类型 {algorithmType.FullName} 必须继承 {nameof(AlgorithmBase)}", nameof(algorithmType));
            }
            _registry[radarType] = algorithmType;
        }

        /// <summary>
        /// 获取所有已注册的雷达类型。
        /// </summary>
        public static IReadOnlyCollection<LIDARTYPE> GetRegisteredRadarTypes()
        {
            EnsureInitialized();
            return _registry.Keys.ToList().AsReadOnly();
        }
    }
}
