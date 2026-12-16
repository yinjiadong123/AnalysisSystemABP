using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;

namespace AnalysisSystem.HttpApi
{
    /// <summary>
    /// AnalysisSystem HttpApi 模块
    /// 包含所有 API 控制器和 HTTP 输入格式化器
    /// </summary>
    [DependsOn(
        typeof(AbpAspNetCoreMvcModule))]
    public class AnalysisSystemHttpApiModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // 配置 MVC + JSON
            Configure<MvcOptions>(options =>
            {
                // 注册 text/plain InputFormatter 支持字符串 body
                options.InputFormatters.Insert(0, new TextPlainInputFormatter());
            });

            // 允许从 AnalysisSystem.HttpApi 程序集加载控制器
            // （ABP 默认会自动加载，但显式声明更清晰）
        }
    }
}