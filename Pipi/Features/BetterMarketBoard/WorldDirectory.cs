// SPDX-License-Identifier: AGPL-3.0-only

using System;
using System.Collections.Generic;

namespace Pipi.Features.BetterMarketBoard;

/// <summary>
/// 把 Universalis 返回的数据中心列表整理成 区域 - 大区 - 服务器ID - 服务器名 的结构。
/// Universalis 和游戏本地 World 表都把国服所有服务器归到"陆行鸟"一个大区，
/// 所以国服服务器按下面的固定表拆分到真实大区，其余服务器沿用 Universalis 的大区名。
/// </summary>
internal static class WorldDirectory
{
    public readonly record struct RemoteDataCenter
    (
        string              Region,
        string              Name,
        IReadOnlyList<uint> Worlds
    );

    // 国服各大区服务器 ID（新开服务器不在表里时会留在 Universalis 给的大区下）
    private static readonly Dictionary<uint, string> ChinaDataCenters = BuildChinaDataCenters();

    private static Dictionary<uint, string> BuildChinaDataCenters()
    {
        var map = new Dictionary<uint, string>();

        void Add(string dc, params uint[] worlds)
        {
            foreach (var world in worlds)
                map[world] = dc;
        }

        // 红玉海 神意之地 拉诺西亚 幻影群岛 萌芽池 宇宙和音 沃仙曦染 晨曦王座
        Add("陆行鸟", 1167, 1081, 1042, 1044, 1060, 1173, 1174, 1175);
        // 白银乡 白金幻象 神拳痕 潮风亭 旅人栈桥 拂晓之间 龙巢神殿 梦羽宝境
        Add("莫古力", 1172, 1076, 1171, 1170, 1113, 1121, 1166, 1176);
        // 紫水栈桥 延夏 静语庄园 摩杜纳 海猫茶屋 柔风海湾 琥珀原
        Add("猫小胖", 1043, 1169, 1106, 1045, 1177, 1178, 1179);
        // 水晶塔 银泪湖 太阳海岸 伊修加德 红茶川
        Add("豆豆柴", 1192, 1183, 1180, 1186, 1201);

        return map;
    }

    public static string GetDataCenterName(uint worldID, string fallback) =>
        ChinaDataCenters.TryGetValue(worldID, out var name) ? name : fallback;

    public static Dictionary<string, Dictionary<string, Dictionary<uint, string>>> Build
    (
        IEnumerable<RemoteDataCenter> dataCenters,
        Func<uint, string>            getWorldName
    )
    {
        var result    = new Dictionary<string, Dictionary<string, Dictionary<uint, string>>>();
        var seenWorld = new HashSet<uint>();

        foreach (var dc in dataCenters)
        {
            if (!result.TryGetValue(dc.Region, out var region))
                result[dc.Region] = region = [];

            foreach (var worldID in dc.Worlds)
            {
                // 同一个服务器只归入一个大区
                if (!seenWorld.Add(worldID))
                    continue;

                var dcName = GetDataCenterName(worldID, dc.Name);

                if (!region.TryGetValue(dcName, out var worlds))
                    region[dcName] = worlds = [];

                worlds[worldID] = getWorldName(worldID);
            }
        }

        return result;
    }
}
