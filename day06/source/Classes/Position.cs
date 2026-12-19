namespace day06.Classes;

public sealed record Position : IComparable<Position>, IEquatable<Position>
{
    public int Y { get; set; }

    public int X { get; set; }

    public Position(int Y, int X)
    {
        this.Y = Y;
        this.X = X;
    }

    public Position Copy()
    {
        return new Position(Y, X);
    }

    public void Deconstruct(out int y, out int x)
    {
        y = this.Y;
        x = this.X;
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

        return Y == other.Y ? X.CompareTo(other.X) : Y.CompareTo(other.Y);
    }

    public void Swap()
    {
        (this.Y, this.X) = (this.X, this.Y);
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
