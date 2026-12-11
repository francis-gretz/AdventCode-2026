using NLog;

namespace day02.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetTotalDistance(Map map)
    {
        Logger.Info($"*** CurrentPosition: {map.CurrentPosition}");
        Logger.Info($"*** Distance: {map.Distance}");
        var restingWaypoints = map.Waypoints.Skip(map.CurrentPosition + 1).ToArray();

        foreach (var searchValue in map.Program)
        {
            Logger.Info($"----------------------------");
            Logger.Info($">>> searchValue: {searchValue}");
            Logger.Info($">>> Remaining Waypoints: {new string(restingWaypoints)}");

            var offset = map.Waypoints.Skip(map.CurrentPosition + 1).ToArray().IndexOf(searchValue);

            map.CurrentPosition += offset + 1;
            restingWaypoints = [.. map.Waypoints.Skip(map.CurrentPosition)];

            Logger.Info($"*** offset: {offset}");
            Logger.Info($"*** CurrentPosition: {map.CurrentPosition}");
        }

        return map.CurrentPosition;
    }
}
