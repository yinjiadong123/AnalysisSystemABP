using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AnalysisSystem.Provider
{
    public class ResilientJsonConfigurationProvider : JsonConfigurationProvider
    {
        public ResilientJsonConfigurationProvider(JsonConfigurationSource source) : base(source)
        {
        }

        public override void Load(Stream stream)
        {
            try
            {
                stream.Position = 0;
                using var reader = new StreamReader(stream);
                var json = reader.ReadToEnd();

                // 修复JSON
                json = FixJson(json);

                // 重新解析
                var bytes = Encoding.UTF8.GetBytes(json);
                using var fixedStream = new MemoryStream(bytes);
                base.Load(fixedStream);
                //base.Load(stream);
            }
            catch (JsonReaderException ex)
            {
                // 如果JSON解析失败，尝试修复
                
            }
        }

        private string FixJson(string json)
        {
            // 修复常见的JSON问题
            // 1. 修复未转义的反斜杠
            json = Regex.Replace(json, @"""([^""\\]*(?:\\.[^""\\]*)*)""", match =>
            {
                var value = match.Groups[1].Value;
                var fixedValue = value
                    .Replace("\\", "\\\\")        // 反斜杠
                    .Replace("\"", "\\\"")       // 双引号
                    .Replace("\n", "\\n")        // 换行
                    .Replace("\r", "\\r")        // 回车
                    .Replace("\t", "\\t");       // 制表符

                return $"\"{fixedValue}\"";
            }, RegexOptions.Singleline);

            return json;
        }
    }

    public class ResilientJsonConfigurationSource : JsonConfigurationSource
    {
        public override IConfigurationProvider Build(IConfigurationBuilder builder)
        {
            EnsureDefaults(builder);
            return new ResilientJsonConfigurationProvider(this);
        }
    }

    // 扩展方法
    public static class ResilientJsonConfigurationExtensions
    {
        public static IConfigurationBuilder AddResilientJsonFile(
            this IConfigurationBuilder builder,
            string path,
            bool optional = true,
            bool reloadOnChange = false)
        {
            var source = new ResilientJsonConfigurationSource
            {
                Path = path,
                Optional = optional,
                ReloadOnChange = reloadOnChange
            };

            builder.Add(source);
            return builder;
        }
    }

    // 使用
    
}
