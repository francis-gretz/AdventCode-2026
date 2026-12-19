using NLog;

namespace day06.Classes;

public class Node(int name, List<int> neighbours) : IComparable<Node>
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public int Name { get; set; } = name;

    public List<int> Neighbours { get; set; } = neighbours;

    public int Deg => Neighbours.Count;

    public void AddNeighbour(int neighbour)
    {
        if (!Neighbours.Contains(neighbour))
        {
            Neighbours.Add(neighbour);
        }
    }

    public int CompareTo(Node? other)
    {
        if (other is null)
        {
            return 1;
        }

        return this.Name.CompareTo(other.Name);
    }

    public void Print()
    {
        Logger.Info($"{Name} -> {string.Join(",", Neighbours)}    -> Deg: {Deg}");
    }
}
