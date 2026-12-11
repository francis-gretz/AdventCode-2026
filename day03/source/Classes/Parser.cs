using NLog;

namespace day03.Classes;

public static class Parser
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static Map GetMap(string fileName)
    {
        Logger.Info($"*** GetMap using file: '{fileName}'");

        var lines = File
            .ReadAllLines(fileName);

        var positions = new List<Position>();

        var x = 0;
        var y = 0;
        foreach (var line in lines)
        {
            x = 0;
            foreach (var ch in line)
            {
                if (ch == '#')
                {
                    positions.Add(new Position(x, y));
                }

                x++;
            }

            y++;
        }

        var maxX = lines[0].Length - 1;
        var maxY = lines.Count() - 1;

        return new Map(maxX, maxY, positions);
    }

    public static string RepeatText(string str, int numTabs)
    {
        IEnumerable<string> tabs = Enumerable.Repeat(str, numTabs);
        return (numTabs > 0) ? tabs.Aggregate((sum, next) => sum + next) : "";
    }
}
