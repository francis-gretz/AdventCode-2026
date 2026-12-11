using day22.Classes;
using NLog;
using static CommonTools.Tools;

internal class Program
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    private static void Main(string[] args)
    {
        InitLog();

        //var fileName = "input0.txt";
        //var fileName = "input0.txt";
        var fileName = "input1.txt";

        var start = DateTime.Now;
        Logger.Info($"start: {start}");

        var map = Parser.GetMap(fileName);

        var part1 = new Part1(map);
        var resultPart1 = part1.TwoThousand();
        Beep();

        Logger.Info("");
        Logger.Info("");
        Logger.Info($"Part1 result: {resultPart1}");

        //map.SetRobot(1, 2);

        //map.Print();

        //map.DoMovement(MovementType.East);
        ////map.DoAllMovements();
        //map.Print("AFTER");

        //map.DoMovement(MovementType.East);
        ////map.DoAllMovements();
        //map.Print("AFTER");

        // Logger.Info("");
        // Logger.Info("--------------------------------");

        //var part1 = new Part1(map);
        //var resultPart1 = part1.GetSafetyFactor(numberOfSeconds);
        //Beep();

        //Logger.Info("");
        //Logger.Info("");
        //Logger.Info($"Part1 result: {resultPart1}");

        // var part2 = new Part2(map);
        // var resultPart2 = part2.GetMinimunTokens();
        // Beep();

        // Logger.Info("");
        // Logger.Info("");
        // Logger.Info($"Part2 result: {resultPart2}");
    }
}