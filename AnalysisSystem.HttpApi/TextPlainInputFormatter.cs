using Microsoft.AspNetCore.Mvc.Formatters;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AnalysisSystem.HttpApi
{
    /// <summary>
    /// 支持 text/plain 的 InputFormatter
    /// 用于让 [FromBody] string 能接收 text/plain 请求体
    /// </summary>
    public class TextPlainInputFormatter : TextInputFormatter
    {
        public TextPlainInputFormatter()
        {
            SupportedMediaTypes.Add("text/plain");
            SupportedMediaTypes.Add("text/plain; charset=utf-8");
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedEncodings.Add(Encoding.Unicode);
        }

        protected override bool CanReadType(Type type)
        {
            return type == typeof(string);
        }

        public override async Task<InputFormatterResult> ReadRequestBodyAsync(
            InputFormatterContext context,
            Encoding encoding)
        {
            string data;
            using (var reader = new StreamReader(context.HttpContext.Request.Body, encoding))
            {
                data = await reader.ReadToEndAsync();
            }

            return InputFormatterResult.Success(data ?? string.Empty);
        }
    }
}