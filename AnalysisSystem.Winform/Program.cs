using Avalonia;

namespace AnalysisSystem.Winform;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        App.UseGraphDemo = args.Any(a => string.Equals(a, "--graph-demo", StringComparison.OrdinalIgnoreCase));
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args.Where(a => !string.Equals(a, "--graph-demo", StringComparison.OrdinalIgnoreCase)).ToArray());
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
