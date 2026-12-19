using NLog;

namespace day06.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static string GetMiddle(Dictionary<string, HashSet<string>> nodes)
    {
        var result = GraphCenterFinder.FindGraphCenter(nodes);
        return string.Join("----", result);
    }
}
