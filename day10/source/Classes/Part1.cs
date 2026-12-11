using System.Text;
using NLog;

namespace day10.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static long GetFewestMovements(Map map)
    {
        return map.GetFewestMovements();
    }
}
