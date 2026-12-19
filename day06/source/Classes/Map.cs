using System.Data;
using NLog;

namespace day06.Classes;

public class Map
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public Dictionary<int, Node> Nodes { get; set; }

    public int N { get; }

    public int Side { get; }

    public List<Rule> Rules { get; }

    public Map(Dictionary<int, Node> nodes, List<Rule> rules)
    {
        this.Nodes = nodes;
        this.Rules = rules;

        this.N = Nodes.ToList().Select(x => x.Value).Count(n => n.Deg > 0);

        this.Side = (int)(Math.Sqrt(this.N) + 0.5);
    }

    public IEnumerable<KeyValuePair<int, Node>> Corners()
    {
        return this.Nodes.ToList().Where(n => n.Value.Deg == 2);
    }

    public IEnumerable<int> CornersKey()
    {
        return this.Nodes.ToList().Where(n => n.Value.Deg == 2).Select(s => s.Key);
    }

    public IEnumerable<Node> CornersValue()
    {
        return this.Nodes.ToList().Where(n => n.Value.Deg == 2).Select(s => s.Value);
    }

    public Layout GetLayout(int c0, int first, int rows = int.MaxValue)
    {
        int n = this.N;

        var result = new Layout
        {
            Side = this.Side,
            N = n,
            X = [.. Enumerable.Repeat(-1, n + 1)],
            Y = [.. Enumerable.Repeat(-1, n + 1)],
        };

        var queue = new List<int> { c0, first };

        // Scan 'horizontally' c0-first to the next corner.
        while (this.Nodes[queue[^1]].Deg != 2)
        {
            var prev = queue[^2];
            var cur = queue[^1];

            foreach (var v in this.Nodes[cur].Neighbours)
            {
                if (v != prev && this.Nodes[v].Deg <= 3)
                {
                    queue.Add(v);
                    break;
                }
            }
        }

        for (var i = 0; i < queue.Count; i++)
        {
            int u = queue[i];
            result.X[u] = i;
            result.Y[u] = 0;
        }

        int idx = 0;

        // BFS which now executes row by row.
        while (idx < queue.Count)
        {
            var u = queue[idx++];

            if (result.Y[u] + 1 >= rows)
            {
                continue;
            }

            foreach (var v in this.Nodes[u].Neighbours)
            {
                if (result.Y[v] < 0)
                {
                    result.Y[v] = result.Y[u] + 1;
                    result.X[v] = result.X[u];
                    queue.Add(v);
                }
            }
        }

        return result;
    }

    public Layout Orient()
    {
        var corner = this.Corners().First();
        var firstNeighbour = corner.Value.Neighbours.First();
        var layout = this.GetLayout(corner.Key, firstNeighbour);

        for (var t = 0; t < 8; t++)
        {
            if (!layout.Fits(t, this.Rules))
            {
                continue;
            }

            for (var u = 0; u < layout.X.Length; u++)
            {
                if (layout.X[u] < 0)
                {
                    continue;
                }

                (layout.X[u], layout.Y[u]) = layout.Transform(t, layout.X[u], layout.Y[u]);
            }

            return layout;
        }

        throw new Exception("no orientation fits the rules");
    }

    public Position Place(Layout layout, int key)
    {
        var r0 = this.Rules.First();
        var u0 = r0.Key;
        var u = key;

        return new Position(
            r0.Position.Y - layout.Y[u0] + layout.Y[u],
            r0.Position.X - layout.X[u0] + layout.X[u]
        );
    }

    public void Print()
    {
        Logger.Info("");
        Logger.Info("###########");
        Logger.Info("Map");
        Logger.Info("###########");
        Logger.Info("");

        foreach (var node in Nodes.ToList().Select(x => x.Value).Order())
        {
            node.Print();
        }
    }
}
