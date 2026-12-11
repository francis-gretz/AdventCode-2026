namespace day07.Classes;

public static class PositionHelpers
{
    public static Position GetFrom(Position pos, Position delta)
    {
        return new Position(pos.X + delta.X, pos.Y + delta.Y);
    }

    public static Position GetFromReverse(Position pos, Position delta)
    {
        return new Position(pos.X - delta.X, pos.Y - delta.Y);
    }

    public static Position GetBetween(Position posA, Position posB)
    {
        var X = (posA.X + posB.X) / 2;
        var Y = (posA.Y + posB.Y) / 2;

        return new Position(X, Y);
    }
}