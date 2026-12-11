using day01.Classes;
using NLog;
using static CommonTools.Tools;

internal class Program
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    private static void Main(string[] args)
    {
        InitLog();

        // var fileName = "input0.txt";
        var fileName = "input1.txt";

        var start = DateTime.Now;
        Logger.Info($"start: {start}");

        var map = Parser.GetMap(fileName);

        var resultPart1 = Part1.GetProductOfThreeMostCommonIDs(map);

        Beep();

        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part1 result: {resultPart1}");

        var resultPart2 = Part2.GetProductOfThreeLessCommonIDs(map);
        Beep();

        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part2 result: {resultPart2}");
    }
}