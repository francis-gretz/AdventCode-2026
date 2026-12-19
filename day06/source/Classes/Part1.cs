using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NLog;

namespace day06.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static string GetMiddle(Dictionary<string, HashSet<string>> nodes)
    {
        var result = GraphCenterFinder.FindGraphCenter(nodes);
        return string.Join("----", result);
    }

    public static void GetCoordinatesLight2026()
    {
        
    }
}

public static class GraphCenterFinder
{
    public static List<string> FindGraphCenter(Dictionary<string, HashSet<string>> adjList)
    {
        int n = adjList.Count;
        var eccentricities = new Dictionary<string, int>();

        // Run BFS from every node to compute its eccentricity
        foreach (var startNode in adjList.Keys)
        {
            var distances = new Dictionary<string, int>();
            foreach (var node in adjList.Keys)
            {
                distances[node] = -1; // -1 indicates unvisited
            }

            distances[startNode] = 0;
            var queue = new Queue<string>();
            queue.Enqueue(startNode);

            while (queue.Count > 0)
            {
                var curr = queue.Dequeue();

                foreach (var neighbor in adjList[curr])
                {
                    if (distances[neighbor] == -1)
                    {
                        distances[neighbor] = distances[curr] + 1;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            // If any node wasn"t reached, the graph is disconnected
            if (distances.ContainsValue(-1))
            {
                eccentricities[startNode] = int.MaxValue;
            }
            else
            {
                eccentricities[startNode] = distances.Values.Max();
            }
        }

        if (eccentricities.Count == 0)
        {
            return [];
        }

        int minEcc = eccentricities.Values.Min();

        // If the minimum eccentricity is MaxValue, the graph is disconnected
        if (minEcc == int.MaxValue)
        {
            return [];
        }

        return eccentricities.Where(kvp => kvp.Value == minEcc).Select(kvp => kvp.Key).ToList();
    }

    // public static void Main()
    // {
    //     // Example graph: 0 - 1 - 2 - 3 - 4 (Node 2 is the middle)
    //     var graph = new Dictionary<string, HashSet<string>>
    //     {
    //         {
    //             "0",
    //             new HashSet<string> { "1" }
    //         },
    //         {
    //             "1",
    //             new HashSet<string> { "0", "2" }
    //         },
    //         {
    //             "2",
    //             new HashSet<string> { "1", "3" }
    //         },
    //         {
    //             "3",
    //             new HashSet<string> { "2", "4" }
    //         },
    //         {
    //             "4",
    //             new HashSet<string> { "3" }
    //         },
    //     };

    //     List<string> centerNodes = FindGraphCenter(graph);
    //     Console.WriteLine("Center node(s): " + string.Join(", ", centerNodes)); // Output: 2
    // }
}
