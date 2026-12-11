namespace day07.Classes;

public static class InstructionUtils
{
    public static Position? GetBetween(Map map, string relativeA, string relativeB)
    {
        var nodeA = map.Nodes.FirstOrDefault(x => x.Name == relativeA);
        if (nodeA == null)
        {
            nodeA = map.AddMissingNode(relativeA);
        }

        var nodeB = map.Nodes.FirstOrDefault(x => x.Name == relativeB);
        if (nodeB == null)
        {
            nodeB = map.AddMissingNode(relativeB);
        }

        var posA = nodeA.GetPosition(map, []);
        var posB = nodeB.GetPosition(map, []);
        return PositionHelpers.GetBetween(posA, posB);
    }

    public static Position? GetFrom(Map map, string relative, Position delta, HashSet<string> visitedNodes)
    {
        var node = map.Nodes.FirstOrDefault(x => !visitedNodes.Contains(x.Name) && x.Name == relative);
        if (node == null)
        {
            node = map.AddMissingNode(relative);
            visitedNodes.Add(relative);
        }

        var pos = node.GetPosition(map, visitedNodes);
        return PositionHelpers.GetFrom(pos, delta);
        // visitedNodes.Add(relative);

        // return GetReverseFrom(map, relative, delta, visitedNodes);
    }

    public static Position? GetReverseFrom(Map map, string nodeName, Position delta, HashSet<string> visitedNodes)
    {
        var reverseName = map.Instructions
            .OfType<InstructionFrom>()
            .FirstOrDefault(x => x.Relative == nodeName && !visitedNodes.Contains(x.Relative))
            ?.Name;
        if (string.IsNullOrWhiteSpace(reverseName))
        {
            return null;
        }

        var node = map.Nodes.FirstOrDefault(x => x.Name == reverseName);
        if (node == null)
        {
            node = map.AddMissingNode(reverseName);
        }

        var pos = node.GetPosition(map, visitedNodes);
        return PositionHelpers.GetFromReverse(pos, delta);
    }
}