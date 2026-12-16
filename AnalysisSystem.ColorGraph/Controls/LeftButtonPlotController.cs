using OxyPlot;

namespace AnalysisSystem.ColorGraph.Controls;

/// <summary>
/// 左键平移的 PlotController：把 OxyPlot 默认的"右键拖动平移"改为"左键拖动平移"，
/// 右键留给 ContextMenu 使用。
/// 滚轮缩放按 OxyPlot 默认约定保留（滚轮=缩放，Shift+滚轮=精细缩放），
/// 框选放大改为 Ctrl+左键拖动。
/// 数据拾取采用「悬停即显示」（PlotCommands.HoverTrack + OxyMouseEnterGesture），
/// 这样左键专用于平移，鼠标移入绘图区即可读出该位置的时间/高度/数值。
/// </summary>
public class LeftButtonPlotController : PlotController
{
    public LeftButtonPlotController()
    {
        // 清空 OxyPlot 默认绑定（默认为左键框选放大、右键平移、左键拾取）
        this.UnbindAll();

        // 左键拖动平移
        this.Bind(
            new OxyMouseDownGesture(OxyMouseButton.Left, OxyModifierKeys.None, 1),
            PlotCommands.PanAt);

        // Ctrl+左键框选放大
        this.Bind(
            new OxyMouseDownGesture(OxyMouseButton.Left, OxyModifierKeys.Control, 1),
            PlotCommands.ZoomRectangle);

        // 保留滚轮缩放
        this.Bind(new OxyMouseWheelGesture(OxyModifierKeys.None), PlotCommands.ZoomWheel);
        this.Bind(new OxyMouseWheelGesture(OxyModifierKeys.Shift), PlotCommands.ZoomWheelFine);

        // 悬停数据拾取：鼠标移入绘图区即显示当前点的信息
        this.Bind(new OxyMouseEnterGesture(), PlotCommands.HoverTrack);
    }
}