// Ported from the Daily Routines "BetterMarketBoard" module (authors: Fragile, AtmoOmen),
// https://github.com/Dalamud-DailyRoutines/DailyRoutines.ModulesPublic @ 7569a18, licensed under the GNU AGPL v3.
// Modified for Pipi by blackappleD, 2026-10-25: namespace/using changes; Daily Routines framework calls are
// served by Pipi's compatibility layer in Compat/; Daily Routines IPC providers removed.
// Modified for Pipi by blackappleD, 2026-12-22: data center names come from the local World sheet (Universalis lumps all CN worlds into one DC).
// SPDX-License-Identifier: AGPL-3.0-only

#nullable disable warnings

using Dalamud.Bindings.ImGui;
using Dalamud.Bindings.ImPlot;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface;
using FFXIVClientStructs.FFXIV.Client.Game;
using Pipi.Features.BetterMarketBoard.Compat;
using System.Drawing;
using IFramework = Dalamud.Plugin.Services.IFramework;
using static Pipi.Features.BetterMarketBoard.Compat.Globals;

namespace Pipi.Features.BetterMarketBoard;

public unsafe partial class BetterMarketBoard
{
    private static bool IsAbleToSearchMarket() =>
        IsAbleToSearchLocalMarket() &&
        (!ICondition.Instance().IsOccupiedInEvent ||
         ICondition.Instance()[ConditionFlag.OccupiedSummoningBell]) &&
        !ItemSearchResult->IsAddonAndNodesReady();

    private static bool IsAbleToSearchLocalMarket() =>
        GameState.IsLoggedIn                  &&
        GameState.ContentFinderCondition == 0 &&
        !ICondition.Instance()[ConditionFlag.OnFreeTrial];

    /// <summary>从游戏本地数据读取服务器所属大区名（如 陆行鸟/莫古力/猫小胖/豆豆柴），取不到返回 null。</summary>
    private static string? GetLocalDataCenterName
    (
        uint worldID
    )
    {
        if (!LuminaGetter.TryGetRow<Lumina.Excel.Sheets.World>(worldID, out var world))
            return null;

        if (world.DataCenter.RowId == 0 || world.DataCenter.ValueNullable is not { } dc)
            return null;

        var name = dc.Name.ToString();
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }

    private static bool IsOwnRetainer
    (
        ulong retainerID
    )
    {
        var manager = RetainerManager.Instance();

        if (manager == null) return false;

        for (var i = 0U; i < manager->GetRetainerCount(); i++)
        {
            var retainer = manager->GetRetainerBySortedIndex(i);
            if (retainer != null && retainer->RetainerId == retainerID)
                return true;
        }

        return false;
    }
}
