namespace day03.Classes;

public sealed record Square : IEquatable<Square>
{
    public Position PointA { get; }

    public Position PointB { get; }

    public Position PointAPlus { get; }

    public Position PointBPlus { get; }

    public Square(Position PointA, Position PointB)
    {
        if (PointA.Y <= PointB.Y)
        {
            this.PointA = PointA;
            this.PointB = PointB;
        }
        else
        {
            this.PointA = PointB;
            this.PointB = PointA;
        }

        this.PointAPlus = new Position(this.PointB.Y, this.PointA.X);
        this.PointBPlus = new Position(this.PointA.Y, this.PointB.X);
    }

    public override string ToString()
    {
        return $"(A: {PointA}, B: {PointB})";
    }

    public int CompareTo(Square? other)
    {
        if (other == null)
        {
            return 1;
        }

        return PointA.CompareTo(other.PointA) == 0 && PointB.CompareTo(other.PointB) == 0
                ? 0
                : PointA.CompareTo(other.PointA) == 0
                    ? PointB.CompareTo(other.PointB)
                    : PointA.CompareTo(other.PointA);
    }

    public bool Equals(Square? other)
    {
        if (other == null)
        {
            return false;
        }

        return (PointA.Equals(other.PointA) && PointB.Equals(other.PointB))
            || (PointA.Equals(other.PointB) && PointB.Equals(other.PointA))
            || (PointA.Equals(other.PointAPlus) && PointB.Equals(other.PointBPlus))
            || (PointB.Equals(other.PointAPlus) && PointA.Equals(other.PointBPlus))
            ;
    }

    public override int GetHashCode()
    {
        var points = new[] { PointA, PointB, PointAPlus, PointBPlus };
        Array.Sort(points);

        var hash = new HashCode();
        foreach (var point in points)
        {
            hash.Add(point);
        }

        return hash.ToHashCode();
    }
}