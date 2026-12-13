using NLog;

namespace day03.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    // public static int GetSquares(Map map)
    // {
    //     HashSet<Diagonal> diagonals = [];
    //     foreach (var posA in map.Positions)
    //     {
    //         foreach (var posB in map.Positions)
    //         {
    //             if (posA == posB)
    //             {
    //                 continue;
    //             }

    //             var diagonal = new Diagonal(posA, posB);
    //             if (diagonals.Contains(diagonal))
    //             {
    //                 continue;
    //             }

    //             var rotatedDiagonal = PositionHelper.RotateDiagonal90(diagonal);
    //             if (diagonal == rotatedDiagonal)
    //             {
    //                 continue;
    //             }

    //             if (diagonals.Contains(rotatedDiagonal))
    //             {
    //                 continue;
    //             }

    //             if (
    //                 (!map.Positions.Any(p => p == rotatedDiagonal.PositionA))
    //                 || (!map.Positions.Any(p => p == rotatedDiagonal.PositionB))
    //             )
    //             {
    //                 continue;
    //             }

    //             Logger.Info("");
    //             Logger.Info($"Diagonal: {diagonal}");
    //             Logger.Info($"Rotated : {rotatedDiagonal}");
    //             Logger.Info("");

    //             var clonedMap = CloneMap(
    //                 map,
    //                 posA,
    //                 posB,
    //                 rotatedDiagonal.PositionA,
    //                 rotatedDiagonal.PositionB
    //             );
    //             BoardPrinter.Print(clonedMap);

    //             Logger.Info("");
    //             Logger.Info("-------------------------");
    //             Logger.Info("");

    //             diagonals.Add(diagonal);
    //         }
    //     }

    //     return diagonals.Count;
    // }

    public static int GetSquares(Map map)
    {
        // HashSet<Diagonal> diagonals = [];
        var squares = 0;

        for (var y = 0; y <= map.MaxY; y++)
        {
            for (var x = 0; x <= map.MaxX; x++)
            {
                // foreach (var pos in map.Positions)
                // {
                //     var x = pos.X;
                // var y = pos.Y;

                for (var size = 1; size <= map.MaxX; size++)
                {
                    for (var rot = 0; rot <= size - 1; rot++)
                    {
                        if (
                            ExistPosition(map, x + rot, y)
                            && ExistPosition(map, x + size, y + rot)
                            && ExistPosition(map, x, y + size - rot)
                            && ExistPosition(map, x + size - rot, y + size)
                        )
                        {
                            squares++;
                        }
                    }
                }

                // with size going from 1 width-x and rot going from 0 (no rotation) to size-1
            }
        }

        return squares;
    }

    private static bool ExistPosition(Map map, int x, int y)
    {
        return map.Positions.Any(p => p == new Position(y, x));
    }

    private static Map CloneMap(Map map, Position posA, Position posB, Position posC, Position posD)
    {
        return new Map(map.MaxX, map.MaxY, [posA, posB, posC, posD]);
    }
}
