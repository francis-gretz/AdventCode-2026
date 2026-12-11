using NLog;

namespace day07.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static Position GetShovelCoordinates(Map map)
    {
        var x = map.Nodes.First(x => x.Name == "X");

        Logger.Info($"----------------------------");
        Logger.Info($">>> X: {x}");

        return x.GetPosition(map, []);
    }
}
