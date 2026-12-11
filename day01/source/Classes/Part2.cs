// using NLog;

namespace day01.Classes;

public static class Part2
{
    // private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetProductOfThreeLessCommonIDs(IEnumerable<ContainerId> map)
    {
        var bottomThreeProduct = map
            .OrderBy(x => x.Count)
            .Take(3)
            .Aggregate(1, (mul, x) => mul * x.Id);

        return bottomThreeProduct;
    }
}