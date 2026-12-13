using day11.Classes;
using NLog;
using static CommonTools.Tools;

internal class Program
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    private static void Main(string[] args)
    {
        InitLog();

        var fileName = "input0.txt";
        // var fileName = "inputA.txt";

        var start = DateTime.Now;
        Logger.Info($"start: {start}");

        var map = Parser.GetMap(fileName);
        map.Print();

        // var resultPart1 = Part1.GetLocationId(map, 2026);
        // Logger.Info("");
        // Logger.Info("");
        // Logger.Info($"Part1 result: {resultPart1}");
        // Beep();

        var resultPart2 = Part2.GetHowManyLocationIdsProduceNumber(map, 2026);
        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part2 result: {resultPart2}");
        Beep();
    }
}
