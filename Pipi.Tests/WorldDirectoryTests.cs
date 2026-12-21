using Pipi.Features.BetterMarketBoard;
using Xunit;
using DC = Pipi.Features.BetterMarketBoard.WorldDirectory.RemoteDataCenter;

namespace Pipi.Tests;

public class WorldDirectoryTests
{
    // Universalis /api/v2/data-centers 当前返回的国服数据：28 个服务器全部在"陆行鸟"下
    private static readonly uint[] UniversalisChinaWorlds =
    [
        1167, 1081, 1042, 1044, 1060, 1173, 1174, 1175,
        1172, 1076, 1171, 1170, 1113, 1121, 1166, 1176,
        1043, 1169, 1106, 1045, 1177, 1178, 1179,
        1192, 1183, 1180, 1186, 1201
    ];

    private static Dictionary<string, Dictionary<string, Dictionary<uint, string>>> Build(params DC[] dcs) =>
        WorldDirectory.Build(dcs, id => $"W{id}");

    [Fact]
    public void SplitsLumpedChinaDataCenterIntoRealDataCenters()
    {
        var china = Build(new DC("中国", "陆行鸟", UniversalisChinaWorlds))["中国"];

        Assert.Equal(["陆行鸟", "莫古力", "猫小胖", "豆豆柴"], china.Keys);
        Assert.Equal(8, china["陆行鸟"].Count);
        Assert.Equal(8, china["莫古力"].Count);
        Assert.Equal(7, china["猫小胖"].Count);
        Assert.Equal(5, china["豆豆柴"].Count);
        Assert.Contains(1042u, china["陆行鸟"].Keys); // 拉诺西亚
        Assert.Contains(1176u, china["莫古力"].Keys); // 梦羽宝境
        Assert.Contains(1179u, china["猫小胖"].Keys); // 琥珀原
        Assert.Contains(1180u, china["豆豆柴"].Keys); // 太阳海岸
        Assert.Equal("W1180", china["豆豆柴"][1180]);
    }

    [Fact]
    public void UnknownChinaWorldStaysUnderRemoteDcName()
    {
        var china = Build(new DC("中国", "陆行鸟", [1042, 1999]))["中国"];

        Assert.Equal([1042u, 1999u], china["陆行鸟"].Keys);
    }

    [Fact]
    public void OtherRegionsKeepRemoteDcName()
    {
        var result = Build(new DC("Japan", "Elemental", [90, 68]));

        Assert.Equal([90u, 68u], result["Japan"]["Elemental"].Keys);
    }

    [Fact]
    public void WorldListedTwiceIsKeptOnce()
    {
        var result = Build(new DC("中国", "陆行鸟", [1042]), new DC("中国", "陆行鸟", [1042]));

        Assert.Single(result["中国"]["陆行鸟"]);
    }
}
