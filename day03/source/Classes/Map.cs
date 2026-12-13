using NLog;

namespace day03.Classes;

public class Map(int maxY, int maxX, List<Position> positions)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public int MaxY { get; } = maxY;

    public int MaxX { get; } = maxX;

    public List<Position> Positions { get; set; } = positions;

    public List<Square> Squares { get; set; } = [];

    public void Print()
    {
        Logger.Info($"*** MaxX: {MaxX} - MaxY: {MaxY}");
        Logger.Info($"*** Number of positions: {Positions.Count}");
        Logger.Info($"*** Number of squares: {Squares.Count}");
        Logger.Info("");

        BoardPrinter.Print(this);
        Logger.Info("");
        Logger.Info("");
    }
}
