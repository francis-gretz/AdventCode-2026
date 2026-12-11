using NLog;

namespace day02.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetTotalDistance(Map map)
    {
        var reorderedMap = ReorderProgram(map);

        return InternalGetTotalDistance(reorderedMap);
    }

    public static int InternalGetTotalDistance(Map map)
    {
        Logger.Info($"*** CurrentPosition: {map.CurrentPosition}");
        Logger.Info($"*** Distance: {map.Distance}");
        var restingWaypoints = map.Waypoints.Skip(map.CurrentPosition + 1).ToArray();

        //var currentValue = 'r';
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

    private static int GetIndexMaxDistance(char[] restingProgram, char currentValue)
    {
        Logger.Info($"*** GetIndexMaxDistance for currentValue: {currentValue}");

        // Maximum distance is with the same current value, so we first check if the current value is in the remaining program
        var indexInProgram = restingProgram.IndexOf(currentValue);
        if (indexInProgram != -1)
        {
            return indexInProgram;
        }

        string possibleWaypoints = Parser.RepeatText("roygbv", 2);

        var indexInWaypoints = possibleWaypoints.IndexOf(currentValue);

        // Remove current value and get next 6 waypoints
        var cicleWaypoints = possibleWaypoints.Skip(indexInWaypoints).Take(6);
        var orderedWaypoints = cicleWaypoints.Reverse().ToArray();

        foreach (var searchValue in orderedWaypoints)
        {
            indexInProgram = restingProgram.IndexOf(searchValue);
            if (indexInProgram != -1)
            {
                return indexInProgram;
            }
        }

        return -1;
    }

    private static Map ReorderProgram(Map map)
    {
        Logger.Info($"*** ReorderProgram");

        var program = map.Program;
        var waypoints = map.Waypoints;

        var reorderedProgram = new char[program.Length];
        var currentValue = 'r';

        var restingProgram = program;
        for (var i = 0; i < program.Length; i++)
        {
            var indexMaxDistance = GetIndexMaxDistance(restingProgram, currentValue);
            if (indexMaxDistance == -1)
            {
                Logger.Warn($"*** No more waypoints found for currentValue: {currentValue}");
                break;
            }

            var valueMaxDistance = restingProgram[indexMaxDistance];
            reorderedProgram[i] = valueMaxDistance;
            currentValue = valueMaxDistance;

            //remove index
            restingProgram = restingProgram.Where((c, i) => i != indexMaxDistance).ToArray();
        }

        return new Map(waypoints, reorderedProgram, 0, 0);
    }
}
