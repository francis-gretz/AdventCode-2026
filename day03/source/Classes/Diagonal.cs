namespace day03.Classes;

public sealed record Diagonal : IEquatable<Diagonal>
{
    public Position PositionA { get; }

    public Position PositionB { get; }

    public Diagonal(Position positionA, Position positionB)
    {
        this.PositionA = positionA;
        this.PositionB = positionB;
    }

    public override string ToString()
    {
        return $"(Diagonal A: {PositionA} -> B: {PositionB})";
    }

    public bool Equals(Diagonal? other)
    {
        if (other is null)
        {
            return false;
        }

        return (PositionA == other.PositionA && PositionB == other.PositionB)
            || (PositionA == other.PositionB && PositionB == other.PositionA);
    }

    // public bool Equals(object? obj)
    // {
    //     return obj is Position other && Equals(other);
    // }

    public override int GetHashCode()
    {
        if (PositionA.CompareTo(PositionB) != 1)
        {
            return HashCode.Combine(PositionA, PositionB);
        }

        return HashCode.Combine(PositionB, PositionA);
    }
}
