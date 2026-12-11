// using NLog;

namespace day01.Classes;

public static class Part1
{
    // private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetProductOfThreeMostCommonIDs(IEnumerable<ContainerId> map)
    {
        var topThreeProduct = map
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Aggregate(1, (mul, x) => mul * x.Id);

        return topThreeProduct;
    }
}