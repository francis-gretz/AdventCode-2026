using NLog;

namespace day10.Classes;

public class Map(List<Region> regions)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public List<Region> Regions = regions;

    public long GetFewestMovements()
    {
        long moves = 1;
        foreach (var region in Regions)
        {
            moves *= region.GetFewestMovements();
        }

        Logger.Info($"Map: GetFewestMovements: {moves}");

        return moves;
    }

    public void Print()
    {
        Logger.Info("");
        Logger.Info("###########");
        Logger.Info("Map");
        Logger.Info("###########");
        Logger.Info("");

        foreach (var region in Regions)
        {
            region.Print();
        }
    }
}
