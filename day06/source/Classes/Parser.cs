namespace day06.Classes;

public static class Parser
{
    public static Dictionary<string, HashSet<string>> GetMap(string fileName)
    {
        var nodes = new Dictionary<string, HashSet<string>>();

        foreach (var line in File.ReadAllLines(fileName))
        {
            //5-7,6,2 means "light 5 is connected to light 7, light 6, and light 2" (but

            var part = line.Split("-");
            var name = part[0];
            var neighbours = part[1].Split(",").ToHashSet();

            nodes.TryAdd(name, neighbours);

            foreach (var neighbour in neighbours)
            {
                AddItem(neighbour, name);
            }
        }

        foreach (var (nodeName, neighbours) in nodes)
        {
            foreach (var neighbour in neighbours)
            {
                AddItem(neighbour, nodeName);

                AddItem(nodeName, neighbour);
            }
        }

        // return new Map(nodes);
        return nodes;

        void AddItem(string key, string value)
        {
            if (!nodes.TryGetValue(key, out var set))
            {
                set = [];
                nodes[key] = set;
            }

            set.Add(value);
        }
    }
}
