using AnalysisSystem.Winform.ViewModels;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AnalysisSystem.Winform;

public partial class App : Avalonia.Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    public static bool UseGraphDemo { get; internal set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Services = BuildServices();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = UseGraphDemo
                ? new Views.MainWindow { DataContext = Services.GetRequiredService<MainWindowViewModel>() }
                : new Views.AnalysisMainWindow { DataContext = Services.GetRequiredService<AnalysisMainViewModel>() };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static IServiceProvider BuildServices()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);

        // 后端 API 客户端
        var apiOptions = configuration.GetSection("Api").Get<Services.ApiOptions>() ?? new Services.ApiOptions();
        services.AddSingleton(apiOptions);
        services.AddHttpClient<Services.IAnalysisApiClient, Services.AnalysisApiClient>(client =>
        {
            client.BaseAddress = new Uri(apiOptions.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(apiOptions.TimeoutSeconds);
        });

        // 视图模型
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<AnalysisMainViewModel>();

        return services.BuildServiceProvider();
    }
}
