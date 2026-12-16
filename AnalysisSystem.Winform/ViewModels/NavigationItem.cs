namespace AnalysisSystem.Winform.ViewModels;

/// <summary>
/// 侧边导航项：标题 + 对应的页面视图模型。
/// </summary>
public sealed class NavigationItem
{
    public NavigationItem(string title, ViewModelBase viewModel)
    {
        Title = title;
        ViewModel = viewModel;
    }

    public string Title { get; }

    public ViewModelBase ViewModel { get; }
}
