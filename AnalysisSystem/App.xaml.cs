using AnalysisSystem.Application.BackgroundWorkers;
using AnalysisSystem.Application.Configuration;
using AnalysisSystem.Domain.Repositories;
using AnalysisSystem.EntityFrameworkCore;
using AnalysisSystem.Provider;
using AnalysisSystem.ViewModels;
using Castle.Windsor.Installer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using System;
using System.Configuration;
using System.Data;
using System.Windows;
using Volo.Abp;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.EntityFrameworkCore;

namespace AnalysisSystem
{

    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        // 保存为静态变量，全局访问
        private static IConfigurationRoot _globalConfiguration;
        private static AppSettings _globalAppSettings;
        private IAbpApplicationWithInternalServiceProvider _abpApplication;
        //private IBackgroundWorkerManager _backgroundWorkerManager;
        private DataParseBackgroundWorker _dataParseBackgroundWorker;
        protected override async void OnStartup(StartupEventArgs e)
        {
            // 构建配置
            _globalConfiguration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            // 主配置文件 - 启用热重载
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddResilientJsonFile("appsettings.custom.json", optional: true, reloadOnChange: true)
                //.AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
                .AddEnvironmentVariables()
                .AddCommandLine(e.Args)
                .Build();

            // 配置Serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(_globalConfiguration)
                .Enrich.FromLogContext()
                .CreateLogger();

            try
            {
                Log.Information("应用程序启动中...");

                _globalAppSettings = new AppSettings();
                _globalConfiguration.Bind(_globalAppSettings);


                // 1. 创建ABP应用
                _abpApplication = await AbpApplicationFactory
                    .CreateAsync<AnalysisSystemModule>(options =>
                    {
                        // 关键：传递我们构建的配置
                        options.Services.AddSingleton<IConfiguration>(_globalConfiguration);
                        options.Services.AddSingleton(_globalAppSettings);
                        options.UseAutofac(); // 使用Autofac作为DI容器
                        
                        // 关键：将 Serilog 集成到 Microsoft.Extensions.Logging
                        // 这样 ILogger<T> 的日志会通过 Serilog 输出到文件
                        options.Services.AddLogging(loggingBuilder =>
                        {
                            loggingBuilder.ClearProviders();
                            loggingBuilder.AddSerilog(Log.Logger, dispose: false);
                        });
                    });
                // 2. 初始化ABP
                await _abpApplication.InitializeAsync();

                // 通过DI解析主窗口
                //var mainWindow = _abpApplication.ServiceProvider.GetService<MainWindow>();
                //mainWindow.Show();
                //await StartBackWorker();
                // 3. 测试仓储
                //await TestRepositoriesAsync();
                //3.启动后台任务
                await StartBackgroundWorks();

                // 3. 从DI容器解析主窗口
                var mainWindow = _abpApplication.ServiceProvider.GetRequiredService<MainWindow>();

                // 4. 设置主窗口的DataContext
                var mainViewModel = _abpApplication.ServiceProvider.GetRequiredService<MainViewModel>();
                mainWindow.DataContext = mainViewModel;

                // 5. 显示主窗口
                mainWindow.Show();

                base.OnStartup(e);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "应用程序启动失败");
                throw;
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("应用程序正在关闭...");
            Log.CloseAndFlush();
            base.OnExit(e);
        }

        private async Task StartBackgroundWorks()
        {
            // 方法1：获取 IBackgroundWorker（推荐）
            var backgroundWorkers = _abpApplication.ServiceProvider
                .GetServices<IBackgroundWorker>();

            foreach (var worker in backgroundWorkers)
            {
                if (worker is DataParseBackgroundWorker dataParseWorker)
                {
                    _dataParseBackgroundWorker = dataParseWorker;
                    break;
                }
            }
            // 启动后台工作器
            await StartBackgroundWorkersAsync();
        }
        private async Task StartBackgroundWorkersAsync()
        {
            try
            {
                await _dataParseBackgroundWorker.StartAsync();
                //LogInfo("后台工作器已启动");
            }
            catch (Exception ex)
            {
                //LogError($"启动后台工作器失败: {ex.Message}");
            }
        }
        private async Task StartBackWorker()
        {
            // 强制添加并启动工作器
            var worker = _abpApplication.ServiceProvider.GetRequiredService<DataParseBackgroundWorker>();
            var manager = _abpApplication.ServiceProvider.GetRequiredService<IDataParseBackgroundWorker>();
        }


    }

}
