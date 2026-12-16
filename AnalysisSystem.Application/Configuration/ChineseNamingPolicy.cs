using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AnalysisSystem.Application.Configuration
{
    public class ChineseNamingPolicy : JsonNamingPolicy
    {
        // 缓存：JsonPropertyName值 -> C# 属性名（用于反序列化）
        private static readonly Dictionary<string, string> _jsonNameToCSharpName = BuildReverseMapping();

        private static Dictionary<string, string> BuildReverseMapping()
        {
            var map = new Dictionary<string, string>();
            var assembly = typeof(ChineseNamingPolicy).Assembly;

            // 扫描所有类型的 JsonPropertyName 特性
            var typesWithJsonProps = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.GetProperties().Length > 0);

            foreach (var type in typesWithJsonProps)
            {
                foreach (var prop in type.GetProperties())
                {
                    var jsonAttr = prop.GetCustomAttribute<JsonPropertyNameAttribute>();
                    if (jsonAttr != null && !string.IsNullOrEmpty(jsonAttr.Name))
                    {
                        // 中文名 → C# 属性名（用于反序列化）
                        if (!map.ContainsKey(jsonAttr.Name))
                        {
                            map[jsonAttr.Name] = prop.Name;
                        }
                    }
                }
            }

            return map;
        }

        public override string ConvertName(string name)
        {
            // 序列化时：传入 C# 属性名，返回 JsonPropertyName 的值
            // 反序列化时：传入 JsonPropertyName 的值，返回 C# 属性名
            // 这个方法是双向的，.NET 会自动处理

            // 优先检查反向映射
            if (_jsonNameToCSharpName.TryGetValue(name, out var csharpName))
            {
                return csharpName;
            }

            // 默认返回原名
            return name;
        }
    }
}