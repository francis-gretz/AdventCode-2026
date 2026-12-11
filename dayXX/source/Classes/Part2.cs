using NLog;

namespace day22.Classes;

public class Part2(Map map)
{
    private Map map = map;

    private const int costButtonA = 3;

    private const int costButtonB = 1;

    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public long GetMinimunTokens()
    {
        long result = 0;

        // foreach (var machine in map.Machines)
        // {
        //     var cost = machine.GetMinimunTokensPart2(costButtonA, costButtonB);
        //     result += cost;
        // }

        return result;
    }
}