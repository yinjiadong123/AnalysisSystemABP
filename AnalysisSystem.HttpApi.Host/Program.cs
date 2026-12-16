using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using Serilog;
using Volo.Abp;
using AnalysisSystem.HttpApi;
using AnalysisSystem.Application.Configuration;

namespace AnalysisSystem.HttpApi.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. 加载日志配置
            var logPath = Path.Combine(AppContext.BaseDirectory, "Logs", "log-.txt");
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(logPath, rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("Starting AnalysisSystem HTTP API Host...");
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static Microsoft.Extensions.Hosting.IHostBuilder CreateHostBuilder(string[] args) =>
            Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
                .UseAutofac()
                .ConfigureAppConfiguration((hostContext, config) =>
                {
                    // 加载应用配置（与 ASP.NET Core 默认配置合并）
                    // 加载顺序：appsettings.json → appsettings.{Environment}.json → appsettings.custom.json
                    // 后加载的覆盖先加载的，所以业务运行时配置应放在 appsettings.custom.json 中
                    config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                    var env = hostContext.HostingEnvironment.EnvironmentName;
                    if (!string.IsNullOrEmpty(env))
                    {
                        config.AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true);
                    }
                    // 业务运行时配置（运维可改、不污染 appsettings.json）
                    config.AddJsonFile("appsettings.custom.json", optional: true, reloadOnChange: true);
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                })
                .ConfigureServices((hostContext, services) =>
                {
                    // 读取强类型配置
                    var appSettings = new AppSettings();
                    hostContext.Configuration.Bind(appSettings);
                    services.AddSingleton(appSettings);

                    // 初始化 ABP 应用模块（创建统一的 DI 容器）
                    services.AddApplication<AnalysisSystemHttpApiHostModule>();

                    // 日志集成
                    services.AddLogging(loggingBuilder =>
                    {
                        loggingBuilder.ClearProviders();
                        loggingBuilder.AddSerilog(Log.Logger, dispose: false);
                    });
                });

    }

    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers(options =>
            {
                // 注册自定义 text/plain InputFormatter，让 [FromBody] string 能接收 text/plain
                options.InputFormatters.Insert(0, new TextPlainInputFormatter());
            })
            // WindyDetectionTaskDto.HorizontalSpeed 等 object[] 里会出现 NaN/Infinity，
            // System.Text.Json 默认拒绝写入，需要放宽 number handling 到 AllowNamedFloatingPointLiterals
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals;
            });
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "AnalysisSystem API",
                    Version = "v1",
                    Description = @"
## Overview
AnalysisSystem is a multi-radar compatible backend platform for lidar data processing.

## Supported Radar Types
- **MPL**: Multi-wavelength Raman Lidar
- **Windy**: Wind Detection Radar
- **HPL**: High Power Lidar
- **O3/O3_2**: Ozone Detection Lidars
- **VIS**: Visible Light Lidar
- **AGHJ**: Atmospheric Gas Lidar
- **Multi**: Multi-function Radar
- **Flux**: Flux Measurement Radar
"
                });

                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "API Key authentication",
                    Name = "X-Api-Key",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey
                });
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // 初始化 ABP 应用（必须在 UseConfiguredEndpoints 之前调用）
            app.InitializeApplication();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "AnalysisSystem API v1");
                c.RoutePrefix = "swagger";
                c.DocumentTitle = "AnalysisSystem API Documentation";
            });

            app.UseRouting();
            app.UseConfiguredEndpoints();
        }
    }
}
