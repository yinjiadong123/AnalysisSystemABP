using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;

namespace AnalysisSystem.Controls;

/// <summary>具备图标与文本的工具栏单选按钮。</summary>
public class ToolbarIconRadioButton : RadioButton
{
    public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<ToolbarIconRadioButton, string?>(nameof(Text));
    public static readonly StyledProperty<string?> IconDataProperty = AvaloniaProperty.Register<ToolbarIconRadioButton, string?>(nameof(IconData));
    public string? Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string? IconData { get => GetValue(IconDataProperty); set => SetValue(IconDataProperty, value); }
    protected override Type StyleKeyOverride => typeof(RadioButton);

    public ToolbarIconRadioButton()
    {
        Classes.Add("toolbar-mode");
        var icon = new PathIcon { Width = 14, Height = 14, VerticalAlignment = VerticalAlignment.Center };
        icon.Bind(PathIcon.DataProperty, new Binding(nameof(IconData)) { Source = this, Converter = IconGeometryConverter.Instance });
        icon.Bind(ForegroundProperty, new Binding(nameof(Foreground)) { Source = this });
        var label = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        label.Bind(TextBlock.TextProperty, new Binding(nameof(Text)) { Source = this });
        Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, Children = { icon, label } };
    }
}
