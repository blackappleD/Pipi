using Pipi.Features.BetterMarketBoard;
using Xunit;
using DC = Pipi.Features.BetterMarketBoard.WorldDirectory.RemoteDataCenter;

namespace Pipi.Tests;

public class WorldDirectoryTests
{
    private static readonly Dictionary<uint, string> Names = new()
    {
        [1042] = "拉诺西亚", [1060] = "萌芽池",
        [1076] = "白金幻象", [1176] = "梦羽宝境",
        [1179] = "琥珀原",
        [1192] = "水晶塔",
        [90]   = "Aegis",
    };

    private static readonly Dictionary<uint, string> LocalDCs = new()
    {
        [1042] = "陆行鸟", [1060] = "陆行鸟",
        [1076] = "莫古力", [1176] = "莫古力",
        [1179] = "猫小胖",
        [1192] = "豆豆柴",
    };

    private static Dictionary<string, Dictionary<string, Dictionary<uint, string>>> Build(params DC[] dcs) =>
        WorldDirectory.Build(dcs, id => Names.GetValueOrDefault(id, ""), id => LocalDCs.GetValueOrDefault(id));

    [Fact]
    public void SplitsLumpedChinaDataCenterByLocalDcName()
    {
        var result = Build(new DC("中国", "陆行鸟", [1042, 1060, 1076, 1176, 1179, 1192]));

        var china = result["中国"];
        Assert.Equal(["陆行鸟", "莫古力", "猫小胖", "豆豆柴"], china.Keys);
        Assert.Equal([1042u, 1060u], china["陆行鸟"].Keys);
        Assert.Equal([1076u, 1176u], china["莫古力"].Keys);
        Assert.Equal("琥珀原", china["猫小胖"][1179]);
        Assert.Equal("水晶塔", china["豆豆柴"][1192]);
    }

    [Fact]
    public void FallsBackToRemoteDcNameWhenLocalMissing()
    {
        var result = Build(new DC("Japan", "Elemental", [90]));

        Assert.Equal("Aegis", result["Japan"]["Elemental"][90]);
    }

    [Fact]
    public void WorldListedTwiceIsKeptOnce()
    {
        var result = Build(new DC("中国", "陆行鸟", [1042]), new DC("中国", "陆行鸟", [1042]));

        Assert.Single(result["中国"]["陆行鸟"]);
    }
}
