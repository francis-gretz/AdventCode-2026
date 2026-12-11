using NLog;

namespace day06.Classes;

public class Node(string name, HashSet<string> neighbours)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public string Name { get; set; } = name;

    public HashSet<string> Neighbours { get; set; } = neighbours;

    public void AddNeighbour(string neighbour) => Neighbours.Add(neighbour);

    public void Print()
    {
        Logger.Info($"{Name}->{string.Join(",", Neighbours)}");
    }
}
