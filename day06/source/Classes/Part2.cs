using NLog;

namespace day06.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static Position GetPositionLight2026(Map map)
    {
        // var corner = map.CornersValue().First();
        // var firstNode = corner.Neighbours.First();

        // var layout = map.GetLayout(corner.Name, firstNode);
        // layout.Print();

        return map.Place(map.Orient(), 2026);
    }
}
