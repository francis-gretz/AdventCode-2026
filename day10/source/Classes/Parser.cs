namespace day10.Classes;

public static class Parser
{
    public static Map GetMap(string fileName)
    {
        var regions = new List<Region>();
        var regionLines = new List<string>();

        foreach (var line in File.ReadAllLines(fileName))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (regionLines.Count > 0)
                {
                    regions.Add(ParseRegion(regionLines));
                    regionLines.Clear();
                }

                continue;
            }

            regionLines.Add(line);
        }

        if (regionLines.Count > 0)
        {
            regions.Add(ParseRegion(regionLines));
        }

        return new Map(regions);
    }

    private static Region ParseRegion(List<string> lines)
    {
        int height = lines.Count;
        int width = lines[0].Length;

        if (lines.Any(line => line.Length != width))
        {
            throw new FormatException("All rows in a region must have the same width.");
        }

        var maze = new bool[height, width];
        var robots = new List<Position>();
        var shelters = new List<Position>();

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                char tile = lines[row][col];
                var position = new Position(row, col);

                switch (tile)
                {
                    case '#':
                        maze[row, col] = true;
                        break;
                    case '.':
                        maze[row, col] = false;
                        break;
                    case '@':
                        robots.Add(position);
                        break;
                    case 'S':
                        shelters.Add(position);
                        break;
                    default:
                        throw new FormatException(
                            $"Unexpected tile '{tile}' at row {row}, column {col}."
                        );
                }
            }
        }

        var wallColumns = Enumerable
            .Range(0, width)
            .Where(col => Enumerable.Range(0, height).All(row => maze[row, col]))
            .ToList();

        if (wallColumns.Count == 0 || wallColumns[0] != 0)
        {
            wallColumns.Insert(0, 0);
        }

        if (wallColumns[^1] != width - 1)
        {
            wallColumns.Add(width - 1);
        }

        var mazes = new List<Maze>();
        for (int i = 0; i < wallColumns.Count - 1; i++)
        {
            int left = wallColumns[i];
            int right = wallColumns[i + 1];
            var mazeRobots = robots.Where(position => position.X >= left && position.X <= right).ToList();
            var mazeShelters = shelters.Where(position => position.X >= left && position.X <= right).ToList();

            if (mazeRobots.Count == 0 && mazeShelters.Count == 0)
            {
                continue;
            }

            if (mazeRobots.Count != 1 || mazeShelters.Count != 1)
            {
                throw new FormatException(
                    "Each wall-separated maze must contain exactly one robot and one shelter."
                );
            }

            int mazeWidth = right - left + 1;
            var mazeSpaces = new bool[height, mazeWidth];
            for (int row = 0; row < height; row++)
            {
                for (int col = 0; col < mazeWidth; col++)
                {
                    mazeSpaces[row, col] = maze[row, left + col];
                }
            }

            Position robot = new(mazeRobots[0].Y, mazeRobots[0].X - left);
            Position shelter = new(mazeShelters[0].Y, mazeShelters[0].X - left);
            mazes.Add(new Maze(height, mazeWidth, mazeSpaces, robot, robot, shelter));
        }

        return new Region(mazes);
    }
}
