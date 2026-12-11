namespace day10.Classes;

public struct Position
{
    public Position(int y, int x)
    {
        Y = y;
        X = x;
    }

    public int Y { get; set; }

    public int X { get; set; }

    public override string ToString()
    {
        return $"Y: {Y} - X: {X}";
    }

    public bool Equals(Position other)
    {
        return Y == other.Y && X == other.X;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Y, X);
    }

    public override bool Equals(object? obj)
    {
        return obj != null && obj is Position other && Y == other.Y && X == other.X;
    }

    public static bool operator ==(Position x, Position y)
    {
        return x.Equals(y);
    }

    public static bool operator !=(Position x, Position y)
    {
        return !(x == y);
    }

    public Position Clone()
    {
        return new Position(Y, X);
    }

    public IEnumerable<Position> GetAdjacentPositions()
    {
        int y = this.Y;
        int x = this.X;

        yield return new Position(y - 1, x - 1);
        yield return new Position(y - 1, x);
        yield return new Position(y - 1, x + 1);
        yield return new Position(y + 1, x - 1);
        yield return new Position(y + 1, x);
        yield return new Position(y + 1, x + 1);
        yield return new Position(y, x - 1);
        yield return new Position(y, x + 1);
    }
}
