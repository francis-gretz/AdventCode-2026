using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using NLog;

namespace day10.Classes;

public class Maze(
    int maxY,
    int maxX,
    bool[,] spaces,
    Position robot,
    Position startingPos,
    Position shelter
)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public bool[,] Spaces { get; set; } = spaces;

    public int MaxY { get; set; } = maxY;
    public int MaxX { get; set; } = maxX;

    public Position Robot { get; set; } = robot;

    public Position StartingPos { get; set; } = startingPos;

    public Position Shelter { get; set; } = shelter;

    public long GetFewestMovements()
    {
        var path = Maze.FindPathBFS(Spaces, StartingPos, Shelter);

        Logger.Info($"Map: GetFewestMovements: {path.Length} - {path}");

        return path.Length;
    }

    // - false represents a walkable cell.
    // - true represents a wall.
    public static Dictionary<Position, List<(string Direction, Position Position)>> Maze2Graph(
        bool[,] maze
    )
    {
        int height = maze.GetLength(0);
        int width = maze.GetLength(1);

        var graph = new Dictionary<Position, List<(string Direction, Position Position)>>();

        // Create a graph node for every walkable cell (false).
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (!maze[i, j])
                {
                    graph[new Position(i, j)] = new List<(string, Position)>();
                }
            }
        }

        // Add connections between adjacent walkable cells.
        foreach (var position in graph.Keys.ToList())
        {
            int row = position.Y;
            int col = position.X;

            // South
            if (row < height - 1 && !maze[row + 1, col])
            {
                graph[position].Add(("S", new Position(row + 1, col)));
                graph[new Position(row + 1, col)].Add(("N", position));
            }

            // East
            if (col < width - 1 && !maze[row, col + 1])
            {
                graph[position].Add(("E", new Position(row, col + 1)));
                graph[new Position(row, col + 1)].Add(("W", position));
            }
        }

        return graph;
    }

    /*
    bool[,] maze =
    {
        { false, false, true  },
        { true,  false, false },
        { false, false, false }
    };

    The resulting graph dictionary contains:
    (0, 0):
        ("E", (0, 1))

    (0, 1):
        ("W", (0, 0))
        ("S", (1, 1))
    ...
    and more
    ...
    */

    public static string FindPathBFS(bool[,] maze, Position start, Position goal)
    {
        var queue = new Queue<(string Path, Position Current)>();
        queue.Enqueue(("", start));

        var visited = new HashSet<Position>();

        var graph = Maze2Graph(maze);

        while (queue.Count > 0)
        {
            var (path, current) = queue.Dequeue();

            if (current == goal)
                return path;

            if (visited.Contains(current))
                continue;

            visited.Add(current);

            foreach (var (direction, neighbour) in graph[current])
            {
                queue.Enqueue((path + direction, neighbour));
            }
        }

        return "NO WAY!";
    }

    public void Print()
    {
        var sb = new StringBuilder();

        for (var j = 0; j < MaxY; j++)
        {
            for (var x = 0; x < MaxX; x++)
            {
                if (StartingPos.Y == j && StartingPos.X == x)
                {
                    sb.Append('@');
                    continue;
                }

                if (Shelter.Y == j && Shelter.X == x)
                {
                    sb.Append('S');
                    continue;
                }

                if (Spaces[j, x])
                {
                    sb.Append('#');
                }
                else
                {
                    sb.Append('.');
                }
            }

            Logger.Info(sb.ToString());
            sb.Clear();
        }
    }
}
