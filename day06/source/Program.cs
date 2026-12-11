using day06.Classes;
using NLog;
using static CommonTools.Tools;

internal class Program
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    private static void Main(string[] args)
    {
        InitLog();

        // var fileName = "input0.txt";
        var fileName = "inputA.txt";

        var start = DateTime.Now;
        Logger.Info($"start: {start}");

        var map = Parser.GetMap(fileName);
        // map.Print();
        foreach (var (node, neighbours) in map.OrderBy(x => x.Key))
        {
            Logger.Info($"{node}->{string.Join(",", neighbours)}");
        }

        var resultPart1 = Part1.GetMiddle(map);
        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part1 result: {resultPart1}");
        Beep();

        // var resultPart2 = Part2.GetSumReachables(map);
        // Logger.Info("");
        // Logger.Info("");
        // Logger.Info($"Part2 result: {resultPart2}");
        // Beep();
    }
}
