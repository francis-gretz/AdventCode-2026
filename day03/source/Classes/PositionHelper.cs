namespace day03.Classes;

public static class PositionHelper
{
    public static Diagonal RotateDiagonal90(Diagonal line)
    {
        Position p1 = line.PositionA;
        Position p2 = line.PositionB;

        int midY = (p1.Y + p2.Y) / 2;
        int midX = (p1.X + p2.X) / 2;

        int dy = p2.Y - p1.Y;
        int dx = p2.X - p1.X;

        return new Diagonal(
            new Position(midY - dx / 2, midX + dy / 2),
            new Position(midY + dx / 2, midX - dy / 2)
        );
    }
}
