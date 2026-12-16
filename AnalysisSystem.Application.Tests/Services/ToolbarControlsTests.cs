using AnalysisSystem.Winform.ViewModels;
using AnalysisSystem.Winform.Views;
using Avalonia.Controls;
using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Headless;
using Xunit;
using AnalysisSystem.Controls;
using Avalonia.Media;

namespace AnalysisSystem.Application.Tests.Services;

public class ToolbarControlsTests
{
    [AvaloniaFact]
    public void Main_toolbar_uses_reusable_icon_buttons_radio_buttons_and_path_selector()
    {
        Avalonia.Application.Current!.Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
        Avalonia.Application.Current.Styles.Add(new Avalonia.Markup.Xaml.Styling.StyleInclude(new Uri("avares://AnalysisSystem.Controls/")) { Source = new Uri("avares://AnalysisSystem.Controls/Themes/ToolbarStyles.axaml") });
        var model = new AnalysisMainViewModel();
        var window = new AnalysisMainWindow { DataContext = model };
        window.Show();
        var open = window.FindControl<Control>("OpenFileButton");
        var history = window.FindControl<RadioButton>("HistoryModeButton");
        var path = window.FindControl<Control>("DataSourcePath");
        Assert.NotNull(open);
        Assert.Equal("ToolbarIconButton", open!.GetType().Name);
        var content = Assert.IsType<StackPanel>(((Button)open).Content);
        Assert.NotNull(Assert.IsType<PathIcon>(content.Children[0]).Data);
        Assert.Equal("打开文件", Assert.IsType<TextBlock>(content.Children[1]).Text);
        Assert.NotNull(history);
        Assert.Equal("ToolbarIconRadioButton", history!.GetType().Name);
        Assert.NotNull(path);
        Assert.Equal("PathSelector", path!.GetType().Name);
        window.UpdateLayout();
        var historyPoint = history.TranslatePoint(new Avalonia.Point(history.Bounds.Width / 2, history.Bounds.Height / 2), window);
        Assert.NotNull(historyPoint);
        window.MouseDown(historyPoint.Value, Avalonia.Input.MouseButton.Left);
        window.MouseUp(historyPoint.Value, Avalonia.Input.MouseButton.Left);
        Assert.True(history.IsChecked);
        Assert.True(model.IsHistory);
        Assert.True(open.IsEnabled);
        Assert.Equal(Color.Parse("#437EEA"), Assert.IsAssignableFrom<ISolidColorBrush>(history.Background).Color);
        var dual = window.FindControl<RadioButton>("DualViewButton")!;
        var dualPoint = dual.TranslatePoint(new Avalonia.Point(dual.Bounds.Width / 2, dual.Bounds.Height / 2), window);
        Assert.NotNull(dualPoint);
        window.MouseDown(dualPoint.Value, Avalonia.Input.MouseButton.Left);
        window.MouseUp(dualPoint.Value, Avalonia.Input.MouseButton.Left);
        Assert.True(dual.IsChecked);
        Assert.True(model.IsDualView);
        var output = Environment.GetEnvironmentVariable("WINDY_TOOLBAR_TEST_IMAGE");
        if (!string.IsNullOrEmpty(output))
        {
            using var image = new Avalonia.Media.Imaging.RenderTargetBitmap(new Avalonia.PixelSize((int)window.Bounds.Width, (int)window.Bounds.Height));
            image.Render(window);
            image.Save(output);
        }
        window.Close();
    }

    [AvaloniaFact]
    public void Path_selector_binds_input_and_respects_browse_and_readonly_settings()
    {
        var selector = new PathSelector { Path = "/data/one", IsReadOnly = false, IsBrowseEnabled = true };
        var grid = Assert.IsType<Grid>(selector.Content);
        var input = Assert.IsType<TextBox>(grid.Children[0]);
        var browse = Assert.IsType<Button>(grid.Children[1]);
        Assert.Equal("/data/one", input.Text);
        input.Text = "/data/two";
        Assert.Equal("/data/two", selector.Path);
        selector.IsReadOnly = true;
        selector.IsBrowseEnabled = false;
        Assert.True(input.IsReadOnly);
        Assert.False(browse.IsEnabled);
    }
}
