using NLog;

namespace day02.Classes;

public static class Parser
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static Map GetMap(string fileName)
    {
        Logger.Info($"*** GetMap using file: '{fileName}'");

        var program = File
            .ReadAllText(fileName)
            .ToCharArray();

        var length = program.Length;

        var waypoints = RepeatText("roygbv", length).ToCharArray();

        return new Map(waypoints, program, 0, 0);
    }

    public static string RepeatText(string str, int numTabs)
    {
        IEnumerable<string> tabs = Enumerable.Repeat(str, numTabs);
        return (numTabs > 0) ? tabs.Aggregate((sum, next) => sum + next) : "";
    }
}
