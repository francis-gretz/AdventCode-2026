using NLog;

namespace day02.Classes;

public class Map
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public char[] Waypoints { get; set; }

    public char[] Program { get; set; }

    public int CurrentPosition { get; set; }

    public int Distance { get; set; }

    public Map(char[] waypoints, char[] program, int currentPosition, int distance)
    {
        Waypoints = waypoints;
        Program = program;
        CurrentPosition = currentPosition;
        Distance = distance;
    }

    public void Print()
    {
        Logger.Info($"*** Waypoints: {new string(Waypoints)}");
        Logger.Info($"*** Program: {new string(Program)}");
        Logger.Info($"*** CurrentPosition: {CurrentPosition}");
        Logger.Info($"*** Distance: {Distance}");
        Logger.Info("");
    }
}
