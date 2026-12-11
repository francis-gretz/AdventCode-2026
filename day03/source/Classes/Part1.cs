using NLog;

namespace day03.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetSquares(Map map)
    {
        foreach (var posA in map.Positions)
        {
            foreach (var posB in map.Positions)
            {
                if (posA.X == posB.X || posA.Y == posB.Y)
                {
                    continue;
                }

                // It's a square?
                if (Math.Abs(posA.X - posB.X) != Math.Abs(posA.Y - posB.Y))
                {
                    continue;
                }

                var square = new Square(posA, posB);
                if (map.Squares.Contains(square))
                {
                    continue;
                }

                var hasHorizontal = map.Positions.Any(p => p.X == posA.X && p.Y == posB.Y);
                if (!hasHorizontal)
                {
                    continue;
                }

                var hasVertical = map.Positions.Any(p => p.Y == posA.Y && p.X == posB.X);
                if (!hasVertical)
                {
                    continue;
                }

                Logger.Info($"-------- Find square with points: {posA} and {posB}");

                map.Squares.Add(square);
            }
        }

        foreach (var square in map.Squares)
        {
            Logger.Info($"-------- Square: {square}");
        }

        return map.Squares.Count;
    }
}
