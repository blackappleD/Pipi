// SPDX-License-Identifier: AGPL-3.0-only

using System;
using System.Collections.Generic;

namespace Pipi.Features.BetterMarketBoard;

/// <summary>
/// 把 Universalis 返回的数据中心列表整理成 区域 - 大区 - 服务器ID - 服务器名 的结构。
/// Universalis 目前把国服所有服务器都归在一个"陆行鸟"数据中心下，
/// 所以大区名优先取游戏本地数据（World.DataCenter），取不到时才回退到 Universalis 的名字。
/// </summary>
internal static class WorldDirectory
{
    public readonly record struct RemoteDataCenter
    (
        string              Region,
        string              Name,
        IReadOnlyList<uint> Worlds
    );

    public static Dictionary<string, Dictionary<string, Dictionary<uint, string>>> Build
    (
        IEnumerable<RemoteDataCenter> dataCenters,
        Func<uint, string>            getWorldName,
        Func<uint, string?>           getLocalDataCenterName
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

                var localName = getLocalDataCenterName(worldID);
                var dcName = string.IsNullOrWhiteSpace(localName) ?
                                 dc.Name :
                                 localName;

                if (!region.TryGetValue(dcName, out var worlds))
                    region[dcName] = worlds = [];

                worlds[worldID] = getWorldName(worldID);
            }
        }

        return result;
    }
}
