using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AnalysisSystem.Controls;
using AnalysisSystem.Winform.ViewModels;

namespace AnalysisSystem.Winform.Views;

public sealed class FileSettingsWindow : Window
{
    public FileSettingsWindow(AnalysisMainViewModel model)
    {
        Title = "设置"; Width = 560; Height = 250; MinWidth = 480;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var source = new PathSelector { Path = model.FileSettings?.RawDataDirectory, HorizontalAlignment = HorizontalAlignment.Stretch };
        var backup = new PathSelector { Path = model.FileSettings?.RawDataBackupDirectory, HorizontalAlignment = HorizontalAlignment.Stretch };
        var error = new TextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap, Foreground = Avalonia.Media.Brushes.Firebrick };
        var save = new Button { Content = "保存", MinWidth = 80 };
        var cancel = new Button { Content = "取消", MinWidth = 80 };
        var rows = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), RowDefinitions = new RowDefinitions("Auto,Auto"), ColumnSpacing = 8, RowSpacing = 8 };
        var sourceLabel = new TextBlock { Text = "数据来源：", VerticalAlignment = VerticalAlignment.Center };
        var backupLabel = new TextBlock { Text = "备份路径：", VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(source, 1); Grid.SetRow(backupLabel, 1); Grid.SetRow(backup, 1); Grid.SetColumn(backup, 1);
        rows.Children.Add(sourceLabel); rows.Children.Add(source); rows.Children.Add(backupLabel); rows.Children.Add(backup);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { save, cancel } };
        Content = new StackPanel { Margin = new Thickness(14), Spacing = 10, Children = { new TextBlock { Text = "数据解析" }, rows, new TextBlock { Text = "路径须为后端机器可访问的目录；浏览按钮选择的是当前前端机器的目录。", TextWrapping = Avalonia.Media.TextWrapping.Wrap, FontSize = 11 }, error, buttons } };
        cancel.Click += (_, _) => Close();
        save.Click += async (_, _) =>
        {
            save.IsEnabled = false;
            try { await model.SaveFileSettingsAsync(source.Path ?? "", backup.Path ?? ""); model.StatusMessage = "配置已保存，监控目录切换由后端执行。"; Close(); }
            catch (Exception ex) { error.Text = $"保存失败：{ex.Message}"; }
            finally { save.IsEnabled = true; }
        };
    }
}
