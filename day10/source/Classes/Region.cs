using NLog;

namespace day10.Classes;

public class Region(List<Maze> mazes)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();
        
    public List<Maze> Mazes = mazes;

    public long GetFewestMovements()
    {
        long sum = 0;
        foreach (var maze in Mazes)
        {
            sum += maze.GetFewestMovements();
        }

        Logger.Info($"Region: GetFewestMovements: {sum}");

        return sum;
    }

    public void Print()
    {
        Logger.Info("");
        Logger.Info("###########");
        Logger.Info("Region");
        Logger.Info("###########");
        Logger.Info("");
        
        foreach (var maze in Mazes)
        {
            maze.Print();
        }
    }
}
