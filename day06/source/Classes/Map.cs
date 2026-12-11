using NLog;

namespace day06.Classes;

public class Map(List<Node> nodes)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public List<Node> Nodes = nodes;

    public void Print()
    {
        Logger.Info("");
        Logger.Info("###########");
        Logger.Info("Map");
        Logger.Info("###########");
        Logger.Info("");

        foreach (var node in Nodes)
        {
            node.Print();
        }
    }
}
