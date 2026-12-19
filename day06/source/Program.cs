using day06.Classes;
using NLog;
using static CommonTools.Tools;

internal class Program
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    private static void Main(string[] args)
    {
        InitLog();

        // bool dev = false;
        bool dev = true;

        string fileName;
        int target;
        List<Rule> rules;

        if (!dev)
        {
            fileName = "inputA.txt";
            target = 2026;

            rules =
            [
                new(1, new Position(30, 47)),
                new(2, new Position(59, 29)),
                new(3, new Position(35, 56)),
            ];
        }
        else
        {
            fileName = "input0.txt";
            target = 7;

            rules =
            [
                new(1, new Position(20, 11)),
                new(2, new Position(22, 10)),
                new(3, new Position(20, 12)),
            ];
        }

        var start = DateTime.Now;
        Logger.Info($"start: {start}");

        var map = Parser.GetMap(fileName, rules);
        map.Print();

        var resultPart1 = Part1.GetMiddle(map);
        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part1 result: {resultPart1}");
        Beep();

        var resultPart2 = Part2.GetPositionLight(map, target);
        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part2 result: {resultPart2}");
        Beep();
    }
}
