using System.Data;

namespace day06.Classes;

public static class Parser
{
    public static Map GetMap(string fileName, List<Rule> rules)
    {
        var nodes = new Dictionary<int, Node>();

        foreach (var line in File.ReadAllLines(fileName))
        {
            //5-7,6,2 means "light 5 is connected to light 7, light 6, and light 2" (but
            var part = line.Split("-");
            var name = int.Parse(part[0]);
            var neighbours = part[1].Split(',').Select(int.Parse).ToList();

            var node = new Node(name, neighbours);
            nodes.Add(name, node);
        }

        foreach (var nodeX in nodes.ToList())
        {
            foreach (var neighbour in nodeX.Value.Neighbours)
            {
                AddItem(neighbour, nodeX.Key);
            }
        }

        return new Map(nodes, rules);

        void AddItem(int key, int value)
        {
            if (!nodes.TryGetValue(key, out Node? node))
            {
                node = new Node(key, []);
                nodes.Add(key, node);
            }

            node.AddNeighbour(value);
        }
    }
}
