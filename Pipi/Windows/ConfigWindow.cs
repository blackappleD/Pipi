using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Pipi.Features.BetterMarketBoard.Compat;
using Pipi.Features.DockCollapse;
using Pipi.Features.MultipleGames;

namespace Pipi.Windows;

internal sealed class ConfigWindow : Window
{
    private readonly Configuration config;
    private readonly DockCollapser dockCollapser;
    private readonly BetterMarketBoardHost marketBoard;
    private readonly Action saveConfig;

    public ConfigWindow(Configuration config, DockCollapser dockCollapser, BetterMarketBoardHost marketBoard, Action saveConfig)
        : base("Pipi 设置###PipiConfig")
    {
        this.config = config;
        this.dockCollapser = dockCollapser;
        this.marketBoard = marketBoard;
        this.saveConfig = saveConfig;

        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(320, 160) };
    }

    public override void Draw()
    {
        ImGui.TextUnformatted("停靠折叠");
        ImGui.Separator();

        var doubleClickEnabled = config.DockCollapse.DoubleClickEnabled;
        if (ImGui.Checkbox("双击标签栏空白处或右下角缩放手柄折叠/展开停靠组", ref doubleClickEnabled))
        {
            config.DockCollapse.DoubleClickEnabled = doubleClickEnabled;
            saveConfig();
        }

        if (ImGui.Button("全部折叠"))
            dockCollapser.RequestCollapseAll();
        ImGui.SameLine();
        if (ImGui.Button("全部展开"))
            dockCollapser.RequestExpandAll();

        ImGui.Spacing();
        ImGui.TextDisabled("指令：/pipi fold 切换，/pipi fold on 全部折叠，/pipi fold off 全部展开");
        ImGui.TextDisabled("可以把指令写进用户宏，放到热键栏上当快捷键用。");

        ImGui.Spacing();
        ImGui.Spacing();
        DrawMultipleGames();

        ImGui.Spacing();
        ImGui.Spacing();
        ImGui.TextUnformatted("市场布告板（移植自 Daily Routines）");
        ImGui.Separator();

        if (ImGui.Button("打开市场布告板") && marketBoard.Overlay is { } overlay)
            overlay.Toggle();

        marketBoard.DrawConfig();
    }

    private void DrawMultipleGames()
    {
        ImGui.TextUnformatted("游戏多开（移植自 Daily Routines）");
        ImGui.Separator();

        var enabled = config.AllowMultipleGames;
        if (ImGui.Checkbox("自动解除游戏多开限制", ref enabled))
        {
            config.AllowMultipleGames = enabled;
            saveConfig();
            if (enabled)
                MultipleGamesUnlocker.Unlock();
        }
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("游戏默认最多同时开两个客户端。开启后插件加载时会释放本客户端占用的多开名额，\n" +
                             "已在运行的客户端都装了 Pipi 并开启此项，就能继续开新的客户端。");

        if (!config.AllowMultipleGames)
            return;

        ImGui.SameLine();
        if (ImGui.SmallButton("立即解除"))
            MultipleGamesUnlocker.Unlock();

        if (MultipleGamesUnlocker.LastError is { } error)
            ImGui.TextColored(new Vector4(1f, 0.4f, 0.4f, 1f), $"解除失败：{error}");
        else if (!MultipleGamesUnlocker.HasRun)
            ImGui.TextDisabled("状态：尚未执行");
        else if (MultipleGamesUnlocker.ClosedCount > 0)
            ImGui.TextDisabled($"状态：已解除（关闭了 {MultipleGamesUnlocker.ClosedCount} 个互斥体句柄）");
        else
            ImGui.TextDisabled("状态：未找到多开限制互斥体（可能已被其他插件解除）");
    }
}
