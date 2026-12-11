using NLog;

namespace day07.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static Position GetShovelCoordinates(Map map)
    {
        var shovel = map.Nodes.First(x => x.Name == "SHOVEL");

        Logger.Info($"----------------------------");
        Logger.Info($">>> shovel: {shovel}");

        return shovel.GetPosition(map, []);
    }
}
