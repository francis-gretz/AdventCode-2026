namespace day03.Classes;

public sealed record Position : IComparable<Position>, IEquatable<Position>
{
    public int Y { get; }

    public int X { get; }

    public Position(int Y, int X)
    {
        this.Y = Y;
        this.X = X;
    }

    public override string ToString()
    {
        return $"(Y: {Y}, X: {X})";
    }

    public int CompareTo(Position? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Y == other.Y
                ? X.CompareTo(other.X)
                : Y.CompareTo(other.Y);
    }

    public bool Equals(Position? other)
    {
        if (other == null)
        {
            return false;
        }

        return Y == other.Y && X == other.X;
    }

    // public bool Equals(object? obj)
    // {
    //     return obj is Position other && Equals(other);
    // }

    public override int GetHashCode()
    {
        return HashCode.Combine(Y, X);
    }
}