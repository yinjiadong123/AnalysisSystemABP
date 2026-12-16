# 通用界面控件

`AnalysisSystem.Controls` 提供适用于 Avalonia 的工具栏控件。引用项目后，在应用的 `Application.Styles` 中引入 `avares://AnalysisSystem.Controls/Themes/ToolbarStyles.axaml`。

- `ToolbarIconButton`：使用 `Text` 和 `IconData` 设置文本及矢量图标，支持普通按钮的 `Command` 和 `Click`。
- `ToolbarIconRadioButton`：使用 `Text`、`IconData`、`GroupName` 和 `IsChecked`，工具栏样式具有选中、悬停和键盘焦点状态。
- `PathSelector`：`Path` 支持双向绑定，浏览按钮选择本机文件夹；`IsReadOnly` 控制输入框，`IsBrowseEnabled` 控制浏览按钮。

路径选择只更新绑定值，不会修改后端配置或移动文件。主窗体的服务端数据来源目前只读显示，不能用客户端文件夹选择器修改。
