using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Platform.Storage;

namespace AnalysisSystem.Controls;

/// <summary>可绑定的路径输入框，浏览按钮选择本地文件夹。</summary>
public class PathSelector : UserControl
{
    public static readonly StyledProperty<string?> PathProperty = AvaloniaProperty.Register<PathSelector, string?>(nameof(Path), defaultBindingMode: BindingMode.TwoWay);
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<PathSelector, bool>(nameof(IsReadOnly));
    public static readonly StyledProperty<bool> IsBrowseEnabledProperty = AvaloniaProperty.Register<PathSelector, bool>(nameof(IsBrowseEnabled), true);
    public string? Path { get => GetValue(PathProperty); set => SetValue(PathProperty, value); }
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public bool IsBrowseEnabled { get => GetValue(IsBrowseEnabledProperty); set => SetValue(IsBrowseEnabledProperty, value); }

    public PathSelector()
    {
        var input = new TextBox { Name = "PathTextBox", MinWidth = 0, VerticalContentAlignment = VerticalAlignment.Center };
        input.Bind(TextBox.TextProperty, new Binding(nameof(Path)) { Source = this, Mode = BindingMode.TwoWay });
        input.Bind(TextBox.IsReadOnlyProperty, new Binding(nameof(IsReadOnly)) { Source = this });
        var browse = new Button { Name = "BrowseButton", Content = new PathIcon { Width = 14, Height = 14,
            Data = Avalonia.Media.Geometry.Parse("M1,4 L6,4 L8,6 L15,6 L13,13 L1,13 Z M1,4 L1,2 L6,2 L8,4") }, Padding = new Thickness(6, 3) };
        browse.Bind(IsEnabledProperty, new Binding(nameof(IsBrowseEnabled)) { Source = this });
        browse.Click += async (_, _) =>
        {
            if (TopLevel.GetTopLevel(this) is not { } top) return;
            var folders = await top.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "选择文件夹", AllowMultiple = false });
            if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } selected)
                SetCurrentValue(PathProperty, selected);
        };
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        Grid.SetColumn(browse, 1);
        grid.Children.Add(input); grid.Children.Add(browse);
        Content = grid;
    }
}
